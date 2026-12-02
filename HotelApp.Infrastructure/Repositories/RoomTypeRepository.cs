using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.RoomType;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Infrastructure.Repositories;

public class RoomTypeRepository : BaseRepository<RoomType>, IRoomTypeRepository
{
    public RoomTypeRepository(HotelDbContext context) : base(context) { }

    public async Task<OperationResult> AddAsync(RoomTypeAdd model)
    {
        var roomType = new RoomType
        {
            Name = model.Name,
            BaseRate = model.BaseRate,
            Capacity = model.Capacity
        };
        _context.RoomTypes.Add(roomType);
        return await SaveAsync("Tipo de habitación creado", roomType);
    }

    public Task<OperationResult> UpdateAsync(RoomTypeUpdate model)
    {
        return UpdateEntityAsync(model.Id, "Tipo de habitación no encontrado", "Tipo de habitación actualizado", roomType =>
        {
            roomType.Name = model.Name;
            roomType.BaseRate = model.BaseRate;
            roomType.Capacity = model.Capacity;
        });
    }
}