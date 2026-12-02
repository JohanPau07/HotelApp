using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Floor;
using HotelApp.Domain.Models.Result;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Repositories;

public class FloorRepository : BaseRepository<Floor>, IFloorRepository
{
    public FloorRepository(HotelDbContext context) : base(context) { }

    public async Task<OperationResult> AddAsync(FloorAdd model)
    {
        var floor = new Floor
        {
            HotelId = model.HotelId,
            BlockId = model.BlockId,
            Number = model.Number,
            IsActive = model.IsActive
        };
        _context.Floors.Add(floor);
        return await SaveAsync("Piso creado", floor);
    }

    public async Task<OperationResult> UpdateAsync(FloorUpdate model)
    {
        var floor = await _context.Floors.FindAsync(model.Id);
        if (floor is null) return OperationResult.Fail("Piso no encontrado");

        floor.HotelId = model.HotelId;
        floor.BlockId = model.BlockId;
        floor.Number = model.Number;
        floor.IsActive = model.IsActive;
        return await SaveAsync("Piso actualizado", floor);
    }
    public async Task<bool> ExistsActiveAsync(Guid hotelId, Guid? blockId, int number, Guid? excludeId = null)
    {
        return await _context.Floors.AnyAsync(f =>
            f.IsActive
            && f.HotelId == hotelId
            && f.BlockId == blockId
            && f.Number == number
            && (excludeId == null || f.Id != excludeId));
    }
}