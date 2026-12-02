using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Ports;
using HotelApp.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Adapters;

// Adaptador de salida: implementa el puerto IReservationStore con Entity Framework
public sealed class EfReservationStore : IReservationStore
{
    private readonly HotelDbContext _context;

    public EfReservationStore(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StayRecord>> GetStaysByRoomAsync(Guid roomId)
    {
        try
        {
            var rows = await _context.Reservations
                .AsNoTracking()
                .Where(r => r.RoomId == roomId)
                .Select(r => new { r.Id, r.CheckIn, r.CheckOut, r.Status })
                .ToListAsync();

            return rows.Select(r => new StayRecord(r.Id, r.CheckIn, r.CheckOut, r.Status)).ToList();
        }
        catch (Exception ex)
        {
            throw new DataAccessException("No se pudo consultar las reservas de la habitación. Inténtalo de nuevo más tarde.", ex);
        }
    }
}