using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Messages;

public sealed class JobInvitationResponseDto
{
    public Guid Id { get; init; }
    public Guid ConversationId { get; init; }
    public Guid JobPostingId { get; init; }
    public string JobTitle { get; init; } = string.Empty;
    public InvitationStatus Status { get; init; }
    public DateTime SentAt { get; init; }
    public DateTime? RespondedAt { get; init; }
}
