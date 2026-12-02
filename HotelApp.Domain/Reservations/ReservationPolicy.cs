using HotelApp.Domain.Ports;

namespace HotelApp.Domain.Reservations;

public sealed class ReservationPolicy
{
    private readonly IRoomCatalog _rooms;
    private readonly IReservationStore _store;
    private readonly IClock _clock;

    public ReservationPolicy(IRoomCatalog rooms, IReservationStore store, IClock clock)
    {
        _rooms = rooms;
        _store = store;
        _clock = clock;
    }

    /// <summary>Reglas para crear una reserva. Si la base de datos falla, devuelve un error en lugar de lanzar una excepción.</summary>
    /// <param name="checkGuest">false cuando el titular todavía no existe (se crea después de validar).</param>
    /// 


    public async Task<PolicyOutcome> EvaluateNewAsync(ReservationRequest request, bool checkGuest = true)
    {
        try
        {
            return await EvaluateNewCoreAsync(request, checkGuest);
        }
        catch (DataAccessException ex)
        {
            return PolicyOutcome.Fail(ex.Message);
        }
    }

    /// <summary>Reglas para modificar o cancelar una reserva. Si la base de datos falla, devuelve un error.</summary>
    public async Task<PolicyOutcome> EvaluateUpdateAsync(Guid id, ReservationRequest request, CurrentReservation? current)
    {
        try
        {
            return await EvaluateUpdateCoreAsync(id, request, current);
        }
        catch (DataAccessException ex)
        {
            return PolicyOutcome.Fail(ex.Message);
        }
    }

    // checkGuest = false cuando el titular todavía no existe (se crea después de validar)
    private async Task<PolicyOutcome> EvaluateNewCoreAsync(ReservationRequest request, bool checkGuest)
    {
        var error = checkGuest ? ReservationRules.ValidateRequest(request) : ReservationRules.ValidateStay(request);
        if (error != null) return PolicyOutcome.Fail(error);

        error = ReservationRules.ValidateNotInPast(request.CheckIn, _clock.Today);
        if (error != null) return PolicyOutcome.Fail(error);

        var room = await _rooms.FindAsync(request.RoomId);
        if (room is null) return PolicyOutcome.Fail("La habitación seleccionada no existe.");

        error = ReservationRules.ValidateCapacity(room, request.GuestCount);
        if (error != null) return PolicyOutcome.Fail(error);

        var stays = await _store.GetStaysByRoomAsync(request.RoomId);
        error = ReservationRules.ValidateAvailability(request.CheckIn, request.CheckOut, stays);
        if (error != null) return PolicyOutcome.Fail(error);

        return PolicyOutcome.Ok(ReservationRules.CalculateTotal(room, request.CheckIn, request.CheckOut));
    }

    // Reglas para modificar o cancelar una reserva que ya existe
    private async Task<PolicyOutcome> EvaluateUpdateCoreAsync(Guid id, ReservationRequest request, CurrentReservation? current)
    {
        var error = ReservationRules.ValidateRequest(request);
        if (error != null) return PolicyOutcome.Fail(error);

        
        if (current is not null && ReservationStatus.IsFinal(current.Status))
            return PolicyOutcome.Fail("Una reserva completada o cancelada no puede modificarse.");

        var room = await _rooms.FindAsync(request.RoomId);
        if (room is null) return PolicyOutcome.Fail("La habitación seleccionada no existe.");

        error = ReservationRules.ValidateCapacity(room, request.GuestCount);
        if (error != null) return PolicyOutcome.Fail(error);

        // Al cancelar no se revisa la disponibilidad: liberar la habitación nunca puede chocar
        var isCancelling = request.Status == ReservationStatus.Cancelled;
        if (!isCancelling)
        {
            var stays = await _store.GetStaysByRoomAsync(request.RoomId);
            error = ReservationRules.ValidateAvailability(request.CheckIn, request.CheckOut, stays, id);
            if (error != null) return PolicyOutcome.Fail(error);
        }

        // Al cancelar se conserva el precio que ya tenía la reserva
        var total = isCancelling && current is not null
            ? current.TotalPrice
            : ReservationRules.CalculateTotal(room, request.CheckIn, request.CheckOut);

        return PolicyOutcome.Ok(total);
    }
}