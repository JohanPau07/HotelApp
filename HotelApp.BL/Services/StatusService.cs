using HotelApp.BL.Interfaces;
using HotelApp.Domain.Interfaces;

namespace HotelApp.BL.Services;

public class StatusService : IStatusService
{
    private readonly IStatusRepository _statusRepository;

    public StatusService(IStatusRepository statusRepository)
    {
        _statusRepository = statusRepository;
    }

    public async Task<Dictionary<byte, string>> GetReservationStatusNamesAsync()
    {
        var statuses = await _statusRepository.GetReservationStatusesAsync();
        return statuses.ToDictionary(s => s.Id, s => s.Name);
    }

    public async Task<Dictionary<byte, string>> GetRoomStatusNamesAsync()
    {
        var statuses = await _statusRepository.GetRoomStatusesAsync();
        return statuses.ToDictionary(s => s.Id, s => s.Name);
    }
}