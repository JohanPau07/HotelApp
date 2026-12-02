using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Room;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IRoomRepository : IBaseRepository<Room>
{
    Task<OperationResult> AddAsync(RoomAdd model);
    Task<OperationResult> UpdateAsync(RoomUpdate model);

    Task<bool> ExistsActiveAsync(Guid floorId, string number, Guid? excludeId = null);
}