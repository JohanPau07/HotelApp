using HotelApp.BL.Dtos.Reservation;
using HotelApp.Domain.Models.Result;

namespace HotelApp.BL.Interfaces;

public interface IReservationService : IBaseService<SaveReservationDto, UpdateReservationDto>
{
    Task<OperationResult> BookAsync(BookReservationDto dto);

    // Cancela una reserva conservando todos sus datos y su precio
    Task<OperationResult> CancelAsync(Guid id);

    // RN-020: una reserva completada o cancelada ya no se puede modificar
    bool IsEditable(byte status);

    // Reserva vigente cuya salida es en los próximos días
    bool IsEndingSoon(byte status, DateOnly checkOut, DateOnly today);
}