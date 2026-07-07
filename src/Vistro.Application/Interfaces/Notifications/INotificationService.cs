using Vistro.Application.DTOs.Notifications;

namespace Vistro.Application.Interfaces.Notifications;

public interface INotificationService
{
    Task CreateAsync(string userId, string title, string message, string notificationType, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<NotificationResponseDto>> GetMyAsync(string userId, CancellationToken cancellationToken);
    Task<NotificationResponseDto> MarkReadAsync(string userId, Guid id, CancellationToken cancellationToken);
}
