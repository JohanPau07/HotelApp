using HotelApp.Domain.Models.Objects.Notification;
using HotelApp.Domain.Notifications;

namespace HotelApp.Tests;

public class NotificationRulesTests
{
    private static NotificationAdd ValidNotification()
    {
        return new NotificationAdd
        {
            ReservationId = Guid.NewGuid(),
            Type = 1,
            Message = "Su reserva fue confirmada.",
            Status = 0
        };
    }

    [Fact]
    public void Una_notificacion_valida_no_tiene_errores()
    {
        Assert.Null(NotificationRules.Validate(ValidNotification()));
    }

    [Fact]
    public void La_reserva_es_obligatoria()
    {
        var notification = ValidNotification();
        notification.ReservationId = Guid.Empty;

        Assert.Contains("reserva", NotificationRules.Validate(notification));
    }

    [Fact]
    public void El_tipo_no_puede_ser_mayor_que_2()
    {
        var notification = ValidNotification();
        notification.Type = 3;

        Assert.Contains("tipo", NotificationRules.Validate(notification));
    }

    [Fact]
    public void El_mensaje_es_obligatorio()
    {
        var notification = ValidNotification();
        notification.Message = " ";

        Assert.Contains("mensaje", NotificationRules.Validate(notification));
    }

    [Fact]
    public void El_estado_no_puede_ser_mayor_que_2()
    {
        var notification = ValidNotification();
        notification.Status = 3;

        Assert.Contains("estado", NotificationRules.Validate(notification));
    }
}