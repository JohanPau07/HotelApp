using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Ports;
using HotelApp.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Adapters;

// Adaptador de salida: implementa el puerto IRoomCatalog con Entity Framework
public sealed class EfRoomCatalog : IRoomCatalog
{
    private readonly HotelDbContext _context;

    public EfRoomCatalog(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<RoomInfo?> FindAsync(Guid roomId)
    {
        try
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .Where(r => r.Id == roomId)
                .Select(r => new { r.Id, r.Number, r.Capacity, r.Rate })
                .FirstOrDefaultAsync();

            return room is null ? null : new RoomInfo(room.Id, room.Number, room.Capacity, room.Rate);
        }
        catch (Exception ex)
        {
            throw new DataAccessException("No se pudo consultar la habitación. Inténtalo de nuevo más tarde.", ex);
        }
    }
}