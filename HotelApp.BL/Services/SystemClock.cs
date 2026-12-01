using HotelApp.Domain.Ports;

namespace HotelApp.BL.Services;

// Reloj real del sistema. En las pruebas se reemplaza por un reloj fijo.
public sealed class SystemClock : IClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
}