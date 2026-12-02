using HotelApp.Domain.Models.Base;
namespace HotelApp.BL.Dtos.Notification;
public class UpdateNotificationDto : NotificationBase { public Guid Id { get; set; } }