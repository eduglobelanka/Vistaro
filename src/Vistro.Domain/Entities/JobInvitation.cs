using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class JobInvitation
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public Guid JobPostingId { get; set; }
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public DateTime SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public Conversation Conversation { get; set; } = null!;
    public JobPosting JobPosting { get; set; } = null!;
}
