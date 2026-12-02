using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Reservation;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IReservationRepository : IBaseRepository<Reservation>
{
    Task<OperationResult> AddAsync(ReservationAdd model);
    Task<OperationResult> UpdateAsync(ReservationUpdate model);
}