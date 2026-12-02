using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Guest;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IGuestRepository : IBaseRepository<Guest>
{
    Task<OperationResult> AddAsync(GuestAdd model);
    Task<OperationResult> UpdateAsync(GuestUpdate model);
}