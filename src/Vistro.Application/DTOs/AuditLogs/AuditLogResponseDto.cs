namespace Vistro.Application.DTOs.AuditLogs;

public sealed class AuditLogResponseDto
{
    public Guid Id { get; init; }
    public string UserId { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string Entity { get; init; } = string.Empty;
    public string? EntityId { get; init; }
    public string Description { get; init; } = string.Empty;
    public string? IPAddress { get; init; }
    public DateTime CreatedAt { get; init; }
}
