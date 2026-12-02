using HotelApp.Domain.Models.Base;
namespace HotelApp.BL.Dtos.Room;
public class UpdateRoomDto : RoomBase { public Guid Id { get; set; } }