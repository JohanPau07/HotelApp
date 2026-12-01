namespace HotelApp.Domain.Reservations;

public static class ReservationStatus
{
    public const byte Pending = 0;
    public const byte Confirmed = 1;
    public const byte InProgress = 2;
    public const byte Completed = 3;
    public const byte Cancelled = 4;

    public static bool IsValid(byte status)
    {
        return status <= Cancelled;
    }

    // RN-020: una reserva completada o cancelada ya no puede modificarse
    public static bool IsFinal(byte status)
    {
        return status == Completed || status == Cancelled;
    }

    // Reserva vigente: confirmada o en curso
    public static bool IsOngoing(byte status)
    {
        return status == Confirmed || status == InProgress;
    }
}