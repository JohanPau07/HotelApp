using HotelApp.Domain.Reservations;

namespace HotelApp.Domain.Ports;



public interface IRoomCatalog
{
    Task<RoomInfo?> FindAsync(Guid roomId);
}

public interface IReservationStore
{
  
    Task<IReadOnlyList<StayRecord>> GetStaysByRoomAsync(Guid roomId);
}

public interface IClock
{
    DateOnly Today { get; }
}