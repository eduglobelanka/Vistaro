using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class ModeratedMessage
{
    public Guid Id { get; set; }
    public string SenderUserId { get; set; } = string.Empty;
    public string ReceiverUserId { get; set; } = string.Empty;
    public Guid JobApplicationId { get; set; }
    public string MessageText { get; set; } = string.Empty;
    public ModerationStatus ModerationStatus { get; set; } = ModerationStatus.Pending;
    public string? ReviewedByAdminId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
    public bool IsActive { get; set; } = true;

    public JobApplication JobApplication { get; set; } = null!;
}
