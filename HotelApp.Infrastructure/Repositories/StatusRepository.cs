using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Repositories;

public class StatusRepository : IStatusRepository
{
    private readonly HotelDbContext _context;

    public StatusRepository(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReservationStatusType>> GetReservationStatusesAsync()
    {
        return await _context.ReservationStatuses
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<List<RoomStatusType>> GetRoomStatusesAsync()
    {
        return await _context.RoomStatuses
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
    }
}