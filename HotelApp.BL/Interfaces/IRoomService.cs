using HotelApp.BL.Dtos.Room;
using HotelApp.DAL.Models;

namespace HotelApp.BL.Interfaces;

public interface IRoomService : IBaseService<SaveRoomDto, UpdateRoomDto>
{
    // Habitaciones activas y que se pueden reservar
    Task<List<Room>> GetBookableRoomsAsync();
}