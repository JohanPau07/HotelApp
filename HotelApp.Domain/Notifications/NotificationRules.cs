using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Notifications;

public static class NotificationRules
{
    // Valores máximos permitidos en la base de datos (0, 1 y 2)
    private const byte MaxType = 2;
    private const byte MaxStatus = 2;

    public static string? Validate(NotificationBase notification)
    {
        if (notification.ReservationId == Guid.Empty)
            return "La reserva de la notificación es obligatoria.";
        if (notification.Type > MaxType)
            return "El tipo de notificación no es válido.";
        if (string.IsNullOrWhiteSpace(notification.Message))
            return "El mensaje de la notificación es obligatorio.";
        if (notification.Status > MaxStatus)
            return "El estado de la notificación no es válido.";

        return null;
    }
}