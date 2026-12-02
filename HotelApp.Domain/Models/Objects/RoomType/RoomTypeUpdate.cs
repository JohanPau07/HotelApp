using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.RoomType;

public sealed class RoomTypeUpdate : RoomTypeBase
{
    public Guid Id { get; set; }
}