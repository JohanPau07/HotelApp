namespace HotelApp.Domain.Rooms;

public static class RoomStatus
{
    public const byte Available = 0;
    public const byte Reserved = 1;
    public const byte Occupied = 2;
    public const byte Cleaning = 3;
    public const byte Maintenance = 4;
    public const byte OutOfService = 5;

    public static bool IsValid(byte status)
    {
        return status <= OutOfService;
    }

    // Una habitación en mantenimiento o fuera de servicio no se puede reservar
    public static bool IsBookable(byte status)
    {
        return status != Maintenance && status != OutOfService;
    }
}