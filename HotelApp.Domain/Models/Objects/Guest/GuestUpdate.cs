using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Guest;

public sealed class GuestUpdate : GuestBase
{
    public Guid Id { get; set; }
}