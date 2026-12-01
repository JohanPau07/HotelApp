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

    // Nombre que ve el usuario. Si se agrega un estado nuevo, solo se cambia aquí.
    public static string NameOf(byte status)
    {
        switch (status)
        {
            case Pending:
                return "Pendiente";
            case Confirmed:
                return "Confirmada";
            case InProgress:
                return "En curso";
            case Completed:
                return "Completada";
            case Cancelled:
                return "Cancelada";
            default:
                return "-";
        }
    }
}