using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Floor;

public sealed class FloorUpdate : FloorBase
{
    public Guid Id { get; set; }
}