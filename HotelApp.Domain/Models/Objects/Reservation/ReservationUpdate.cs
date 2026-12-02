using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Reservation;

public sealed class ReservationUpdate : ReservationBase
{
    public Guid Id { get; set; }
}