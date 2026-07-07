namespace Vistro.Application.Interfaces.Notifications;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken);
}
