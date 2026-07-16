using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.JobApplications;

public sealed class ModeratedMessageResponseDto
{
    public Guid Id { get; init; }
    public Guid JobApplicationId { get; init; }
    public string SenderUserId { get; init; } = string.Empty;
    public string ReceiverUserId { get; init; } = string.Empty;
    public string MessageText { get; init; } = string.Empty;
    public ModerationStatus ModerationStatus { get; init; }
    public string? ReviewedByAdminId { get; init; }
    public DateTime? ReviewedAt { get; init; }
    public string? RejectionReason { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool IsRead { get; init; }
}
