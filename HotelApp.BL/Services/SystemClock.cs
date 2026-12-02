using HotelApp.Domain.Ports;

namespace HotelApp.BL.Services;

public sealed class SystemClock : IClock
{
    public DateOnly Today
    {
        get { return DateOnly.FromDateTime(DateTime.Today); }
    }
}