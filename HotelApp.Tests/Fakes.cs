using HotelApp.Domain.Ports;
using HotelApp.Domain.Reservations;

namespace HotelApp.Tests;

// Adaptadores EN MEMORIA de los puertos del dominio. Hacen el papel de la base de datos.

internal sealed class InMemoryRoomCatalog : IRoomCatalog
{
    private readonly Dictionary<Guid, RoomInfo> _rooms = new();

    public InMemoryRoomCatalog Add(RoomInfo room)
    {
        _rooms[room.Id] = room;
        return this;
    }

    public Task<RoomInfo?> FindAsync(Guid roomId)
    {
        return Task.FromResult(_rooms.GetValueOrDefault(roomId));
    }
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
    {
        var stays = _stays.Where(s => s.RoomId == roomId).Select(s => s.Stay).ToList();
        return Task.FromResult<IReadOnlyList<StayRecord>>(stays);
    }
}

internal sealed class FixedClock : IClock
{
    public FixedClock(DateOnly today)
    {
        Today = today;
    }

    public DateOnly Today { get; }
}

// Adaptadores que simulan una base de datos caída
internal sealed class FailingRoomCatalog : IRoomCatalog
{
    public Task<RoomInfo?> FindAsync(Guid roomId)
    {
        throw new DataAccessException("No se pudo consultar la habitación. Inténtalo de nuevo más tarde.", new Exception("Base de datos caída"));
    }
}

internal sealed class FailingReservationStore : IReservationStore
{
    public Task<IReadOnlyList<StayRecord>> GetStaysByRoomAsync(Guid roomId)
    {
        throw new DataAccessException("No se pudo consultar las reservas de la habitación. Inténtalo de nuevo más tarde.", new Exception("Base de datos caída"));
    }
}