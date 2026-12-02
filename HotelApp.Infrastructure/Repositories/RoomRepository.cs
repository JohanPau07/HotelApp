using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Room;
using HotelApp.Domain.Models.Result;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Repositories;

public class RoomRepository : BaseRepository<Room>, IRoomRepository
{
    public RoomRepository(HotelDbContext context) : base(context) { }

    public async Task<OperationResult> AddAsync(RoomAdd model)
    {
        var room = new Room
        {
            FloorId = model.FloorId,
            RoomTypeId = model.RoomTypeId,
            Number = model.Number,
            Capacity = model.Capacity,
            Rate = model.Rate,
            Status = model.Status,
            IsActive = model.IsActive,
            Description = model.Description
        };
        _context.Rooms.Add(room);
        return await SaveAsync("Habitación creada", room);
    }

    public Task<OperationResult> UpdateAsync(RoomUpdate model)
    {
        return UpdateEntityAsync(model.Id, "Habitación no encontrada", "Habitación actualizada", room =>
        {
            room.FloorId = model.FloorId;
            room.RoomTypeId = model.RoomTypeId;
            room.Number = model.Number;
            room.Capacity = model.Capacity;
            room.Rate = model.Rate;
            room.Status = model.Status;
            room.IsActive = model.IsActive;
            room.Description = model.Description;
        });
    }

    public async Task<bool> ExistsActiveAsync(Guid floorId, string number, Guid? excludeId = null)
    {
        return await _context.Rooms.AnyAsync(r =>
            r.IsActive
            && r.FloorId == floorId
            && r.Number == number
            && (excludeId == null || r.Id != excludeId));
    }
}