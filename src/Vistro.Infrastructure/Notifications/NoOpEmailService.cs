using Vistro.Application.Interfaces.Notifications;

namespace Vistro.Infrastructure.Notifications;

internal sealed class NoOpEmailService : IEmailService
{
    public Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
