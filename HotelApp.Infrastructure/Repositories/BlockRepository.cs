using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Block;
using HotelApp.Domain.Models.Result;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Repositories;

public class BlockRepository : BaseRepository<Block>, IBlockRepository
{
    public BlockRepository(HotelDbContext context) : base(context) { }

    public async Task<OperationResult> AddAsync(BlockAdd model)
    {
        var block = new Block
        {
            HotelId = model.HotelId,
            Name = model.Name,
            IsActive = model.IsActive
        };
        _context.Blocks.Add(block);
        return await SaveAsync("Bloque creado", block);
    }

    public Task<OperationResult> UpdateAsync(BlockUpdate model)
    {
        return UpdateEntityAsync(model.Id, "Bloque no encontrado", "Bloque actualizado", block =>
        {
            block.HotelId = model.HotelId;
            block.Name = model.Name;
            block.IsActive = model.IsActive;
        });
    }
    public async Task<bool> ExistsActiveAsync(Guid hotelId, string name, Guid? excludeId = null)
    {
        return await _context.Blocks.AnyAsync(b =>
            b.IsActive
            && b.HotelId == hotelId
            && b.Name == name
            && (excludeId == null || b.Id != excludeId));
    }
}