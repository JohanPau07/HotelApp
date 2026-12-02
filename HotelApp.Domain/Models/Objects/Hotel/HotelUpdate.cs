using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Hotel;

public sealed class HotelUpdate : HotelBase
{
    public Guid Id { get; set; }
}