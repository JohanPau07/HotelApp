using HotelApp.Domain.Ports;
using HotelApp.Domain.Reservations;

namespace HotelApp.Tests;

internal sealed class InMemoryRoomCatalog : IRoomCatalog
{
    private readonly Dictionary<Guid, RoomInfo> _rooms = new();

    public InMemoryRoomCatalog Add(RoomInfo room)
    {
        _rooms[room.Id] = room;
        return this;
    }

    public Task<RoomInfo?> FindAsync(Guid roomId) => Task.FromResult(_rooms.GetValueOrDefault(roomId));
}

internal sealed class InMemoryReservationStore : IReservationStore
{
    private readonly List<(Guid RoomId, StayRecord Stay)> _stays = new();

    public InMemoryReservationStore Add(Guid roomId, StayRecord stay)
    {
        _stays.Add((roomId, stay));
        return this;
    }

    public Task<IReadOnlyList<StayRecord>> GetStaysByRoomAsync(Guid roomId)
        => Task.FromResult<IReadOnlyList<StayRecord>>(
            _stays.Where(s => s.RoomId == roomId).Select(s => s.Stay).ToList());
}

internal sealed class FixedClock : IClock
{
    public FixedClock(DateOnly today) => Today = today;
    public DateOnly Today { get; }
}