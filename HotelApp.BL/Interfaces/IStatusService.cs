namespace HotelApp.BL.Interfaces;

public interface IStatusService
{
    // Id del estado y su nombre, leídos de la tabla ReservationStatuses
    Task<Dictionary<byte, string>> GetReservationStatusNamesAsync();

    // Id del estado y su nombre, leídos de la tabla RoomStatuses
    Task<Dictionary<byte, string>> GetRoomStatusNamesAsync();
}