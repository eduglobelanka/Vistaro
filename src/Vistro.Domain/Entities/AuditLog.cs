namespace Vistro.Domain.Entities;

public sealed class AuditLog
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Entity { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? IPAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}
