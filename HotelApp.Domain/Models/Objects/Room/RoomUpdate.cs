using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Room;

public sealed class RoomUpdate : RoomBase
{
    public Guid Id { get; set; }
}