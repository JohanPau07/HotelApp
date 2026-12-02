using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Notification;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Domain.Interfaces;

public interface INotificationRepository : IBaseRepository<Notification>
{
    Task<OperationResult> AddAsync(NotificationAdd model);
    Task<OperationResult> UpdateAsync(NotificationUpdate model);
}