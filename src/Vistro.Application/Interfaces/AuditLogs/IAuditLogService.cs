using Vistro.Application.DTOs.AuditLogs;

namespace Vistro.Application.Interfaces.AuditLogs;

public interface IAuditLogService
{
    Task LogAsync(string userId, string action, string entity, string? entityId, string description, string? ipAddress, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<AuditLogResponseDto>> GetRecentAsync(int count, CancellationToken cancellationToken);
}
