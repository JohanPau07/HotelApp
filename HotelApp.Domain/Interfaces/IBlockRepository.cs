using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Block;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface IBlockRepository : IBaseRepository<Block>
{
    Task<OperationResult> AddAsync(BlockAdd model);
    Task<OperationResult> UpdateAsync(BlockUpdate model);
    Task<bool> ExistsActiveAsync(Guid hotelId, string name, Guid? excludeId = null);
}