using Vistro.Domain.Enums;

namespace Vistro.Domain.Entities;

public sealed class Message
{
    public Guid Id { get; set; }
    public Guid? ConversationId { get; set; }
    public string SenderUserId { get; set; } = string.Empty;
    public string ReceiverUserId { get; set; } = string.Empty;
    public Guid StudentProfileId { get; set; }
    public Guid ShopOwnerProfileId { get; set; }
    public Guid? RelatedJobPostingId { get; set; }
    public string MessageText { get; set; } = string.Empty;
    public MessageType MessageType { get; set; }
    public InvitationStatus InvitationStatus { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public Conversation? Conversation { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;
    public ShopOwnerProfile ShopOwnerProfile { get; set; } = null!;
    public JobPosting? RelatedJobPosting { get; set; }
}
