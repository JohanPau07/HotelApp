using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Floor;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IFloorRepository : IBaseRepository<Floor>
{
    Task<OperationResult> AddAsync(FloorAdd model);
    Task<OperationResult> UpdateAsync(FloorUpdate model);

    Task<bool> ExistsActiveAsync(Guid hotelId, Guid? blockId, int number, Guid? excludeId = null);
}