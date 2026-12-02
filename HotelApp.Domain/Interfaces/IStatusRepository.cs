using HotelApp.Domain.Models;

namespace HotelApp.Domain.Interfaces;

public interface IStatusRepository
{
    Task<List<ReservationStatusType>> GetReservationStatusesAsync();

    Task<List<RoomStatusType>> GetRoomStatusesAsync();
}