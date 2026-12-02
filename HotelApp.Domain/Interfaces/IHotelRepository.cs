using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Hotel;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IHotelRepository : IBaseRepository<Hotel>
{
    Task<OperationResult> AddAsync(HotelAdd model);
    Task<OperationResult> UpdateAsync(HotelUpdate model);
}