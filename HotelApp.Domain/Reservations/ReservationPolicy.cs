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

    // checkGuest = false cuando el titular todavía no existe (se crea después de validar)
    public async Task<PolicyOutcome> EvaluateNewAsync(ReservationRequest request, bool checkGuest = true)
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
    public async Task<PolicyOutcome> EvaluateUpdateAsync(Guid id, ReservationRequest request, CurrentReservation? current)
    {
        var error = ReservationRules.ValidateRequest(request);
        if (error != null) return PolicyOutcome.Fail(error);

        // RN-020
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