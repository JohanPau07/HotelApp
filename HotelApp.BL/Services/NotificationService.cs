using HotelApp.BL.Base;
using HotelApp.BL.Dtos.Notification;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Notification;
using HotelApp.Domain.Models.Result;
using HotelApp.Domain.Notifications;

namespace HotelApp.BL.Services;

public class NotificationService : BaseService<Notification, SaveNotificationDto, UpdateNotificationDto>, INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository repository) : base(repository)
    {
        _notificationRepository = repository;
    }

    public override Task<OperationResult> SaveAsync(SaveNotificationDto dto)
    {
        var error = NotificationRules.Validate(dto);
        if (error != null) return Task.FromResult(OperationResult.Fail(error));

        return _notificationRepository.AddAsync(new NotificationAdd
        {
            ReservationId = dto.ReservationId,
            Type = dto.Type,
            Message = dto.Message.Trim(),
            Status = dto.Status,
            SentAt = dto.SentAt,
            FailureReason = dto.FailureReason?.Trim()
        });
    }

    public override Task<OperationResult> UpdateAsync(UpdateNotificationDto dto)
    {
        var error = NotificationRules.Validate(dto);
        if (error != null) return Task.FromResult(OperationResult.Fail(error));

        return _notificationRepository.UpdateAsync(new NotificationUpdate
        {
            Id = dto.Id,
            ReservationId = dto.ReservationId,
            Type = dto.Type,
            Message = dto.Message.Trim(),
            Status = dto.Status,
            SentAt = dto.SentAt,
            FailureReason = dto.FailureReason?.Trim()
        });
    }
}