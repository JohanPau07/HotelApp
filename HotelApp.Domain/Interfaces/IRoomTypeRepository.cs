using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.RoomType;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IRoomTypeRepository : IBaseRepository<RoomType>
{
    Task<OperationResult> AddAsync(RoomTypeAdd model);
    Task<OperationResult> UpdateAsync(RoomTypeUpdate model);
}