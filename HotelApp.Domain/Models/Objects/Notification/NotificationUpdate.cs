using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Notification;

public sealed class NotificationUpdate : NotificationBase
{
    public Guid Id { get; set; }
}