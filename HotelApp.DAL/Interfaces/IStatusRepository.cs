using HotelApp.Domain.Models;

namespace HotelApp.DAL.Interfaces;

public interface IStatusRepository
{
    Task<List<ReservationStatusType>> GetReservationStatusesAsync();

    Task<List<RoomStatusType>> GetRoomStatusesAsync();
}