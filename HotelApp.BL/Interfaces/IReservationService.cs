using HotelApp.BL.Dtos.Reservation;
using HotelApp.DAL.Models.Result;

namespace HotelApp.BL.Interfaces;

public interface IReservationService : IBaseService<SaveReservationDto, UpdateReservationDto>
{
    Task<OperationResult> BookAsync(BookReservationDto dto);
}