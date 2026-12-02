using HotelApp.BL.Base;
using HotelApp.BL.Dtos.Reservation;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Base;
using HotelApp.Domain.Models.Objects.Reservation;
using HotelApp.Domain.Models.Result;
using HotelApp.Domain.Reservations;

namespace HotelApp.BL.Services;

public class ReservationService : BaseService<Reservation, SaveReservationDto, UpdateReservationDto>, IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IGuestService _guestService;
    private readonly ReservationPolicy _policy;
    private const int EndingSoonDays = 3;

    // Las reglas de negocio viven en HotelApp.Domain (ReservationPolicy). Este servicio solo
    // coordina: pide la decisión a la política y, si es válida, guarda con el repositorio.
    public ReservationService(IReservationRepository repository, IGuestService guestService,
        ReservationPolicy policy) : base(repository)
    {
        _reservationRepository = repository;
        _guestService = guestService;
        _policy = policy;
    }

    // Caso de uso del formulario: valida la estadía ANTES de crear al huésped
    public async Task<OperationResult> BookAsync(BookReservationDto dto)
    {
        var stay = new SaveReservationDto
        {
            RoomId = dto.RoomId,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            GuestCount = dto.GuestCount,
            Status = ReservationStatus.Confirmed
        };

        // El titular todavía no existe: se valida solo la estadía y después se crea el huésped
        var outcome = await _policy.EvaluateNewAsync(ToRequest(stay), checkGuest: false);
        if (!outcome.IsValid) return OperationResult.Fail(outcome.Error!);

        var guestResult = await FindOrCreateGuestAsync(dto);
        if (!guestResult.Success || guestResult.Data is not Guest guest)
            return guestResult.Success ? OperationResult.Fail("No se pudo obtener el huésped.") : guestResult;

        stay.GuestId = guest.Id;
        return await SaveAsync(stay);
    }

    public override async Task<OperationResult> SaveAsync(SaveReservationDto dto)
    {
        var outcome = await _policy.EvaluateNewAsync(ToRequest(dto));
        if (!outcome.IsValid) return OperationResult.Fail(outcome.Error!);

        return await _reservationRepository.AddAsync(new ReservationAdd
        {
            RoomId = dto.RoomId,
            GuestId = dto.GuestId,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            GuestCount = dto.GuestCount,
            TotalPrice = outcome.TotalPrice,
            Status = dto.Status
        });
    }

    public override async Task<OperationResult> UpdateAsync(UpdateReservationDto dto)
    {
        var request = ToRequest(dto);

        // Primero los datos básicos, luego se busca la reserva (mismo orden de siempre)
        var error = ReservationRules.ValidateRequest(request);
        if (error != null) return OperationResult.Fail(error);

        var current = await _reservationRepository.GetByIdAsync(dto.Id);
        if (!current.Success) return current;

        var existing = current.Data as Reservation;
        var snapshot = existing is null ? null : new CurrentReservation(existing.Status, existing.TotalPrice);

        var outcome = await _policy.EvaluateUpdateAsync(dto.Id, request, snapshot);
        if (!outcome.IsValid) return OperationResult.Fail(outcome.Error!);

        return await _reservationRepository.UpdateAsync(new ReservationUpdate
        {
            Id = dto.Id,
            RoomId = dto.RoomId,
            GuestId = dto.GuestId,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            GuestCount = dto.GuestCount,
            TotalPrice = outcome.TotalPrice,
            Status = dto.Status
        });
    }

    // Si el documento ya existe se reutiliza el huésped; si no, se crea
    private async Task<OperationResult> FindOrCreateGuestAsync(BookReservationDto dto)
    {
        var documentId = (dto.DocumentId ?? string.Empty).Trim();
        var all = await _guestService.GetAllAsync();
        var guests = all.Data as List<Guest> ?? new List<Guest>();

        var existing = guests.FirstOrDefault(g => g.DocumentId == documentId);
        if (existing is not null)
            return OperationResult.Ok("Huésped existente", existing);

        return await _guestService.SaveAsync(new Dtos.Guest.SaveGuestDto
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DocumentId = documentId,
            Email = dto.Email,
            Phone = dto.Phone
        });
    }
    public async Task<OperationResult> CancelAsync(Guid id)
    {
        var current = await _reservationRepository.GetByIdAsync(id);
        if (!current.Success || current.Data is not Reservation reservation)
            return OperationResult.Fail("La reserva no existe.");

        return await UpdateAsync(new UpdateReservationDto
        {
            Id = reservation.Id,
            RoomId = reservation.RoomId,
            GuestId = reservation.GuestId,
            CheckIn = reservation.CheckIn,
            CheckOut = reservation.CheckOut,
            GuestCount = reservation.GuestCount,
            TotalPrice = reservation.TotalPrice,
            Status = ReservationStatus.Cancelled
        });
    }

    public bool IsEditable(byte status)
    {
        return !ReservationStatus.IsFinal(status);
    }

    public bool IsEndingSoon(byte status, DateOnly checkOut, DateOnly today)
    {
        var isOngoing = ReservationStatus.IsOngoing(status);
        return isOngoing && checkOut >= today && checkOut <= today.AddDays(EndingSoonDays);
    }

    // Traduce el DTO de la capa BL al modelo puro del dominio
    private static ReservationRequest ToRequest(ReservationBase dto)
    {
        return new ReservationRequest(dto.RoomId, dto.GuestId, dto.CheckIn, dto.CheckOut, dto.GuestCount, dto.Status);
    }


}