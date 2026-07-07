using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.Notifications;
using Vistro.Application.Interfaces.Notifications;
using Vistro.Infrastructure.Persistence;

namespace Vistro.Infrastructure.Notifications;

internal sealed class NotificationService(VistroDbContext dbContext) : INotificationService
{
    public async Task CreateAsync(
        string userId,
        string title,
        string message,
        string notificationType,
        CancellationToken cancellationToken)
    {
        await dbContext.Notifications.AddAsync(new Domain.Entities.Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title.Trim(),
            Message = message.Trim(),
            NotificationType = notificationType.Trim(),
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        }, cancellationToken);
    }

    public async Task<IReadOnlyCollection<NotificationResponseDto>> GetMyAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == userId && notification.IsActive)
            .OrderByDescending(notification => notification.CreatedAt)
            .Select(notification => new NotificationResponseDto
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                NotificationType = notification.NotificationType,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                ReadAt = notification.ReadAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<NotificationResponseDto> MarkReadAsync(
        string userId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var notification = await dbContext.Notifications
            .FirstOrDefaultAsync(
                item => item.Id == id && item.UserId == userId && item.IsActive,
                cancellationToken)
            ?? throw new InvalidOperationException("Notification was not found.");

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return new NotificationResponseDto
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            NotificationType = notification.NotificationType,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            ReadAt = notification.ReadAt
        };
    }
}
