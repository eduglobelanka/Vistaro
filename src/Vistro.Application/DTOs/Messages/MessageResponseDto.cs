using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Messages;

public sealed class MessageResponseDto
{
    public Guid Id { get; init; }
    public string SenderUserId { get; init; } = string.Empty;
    public string ReceiverUserId { get; init; } = string.Empty;
    public Guid StudentProfileId { get; init; }
    public Guid ShopOwnerProfileId { get; init; }
    public Guid? RelatedJobPostingId { get; init; }
    public string MessageText { get; init; } = string.Empty;
    public MessageType MessageType { get; init; }
    public InvitationStatus InvitationStatus { get; init; }
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string StudentFullName { get; init; } = string.Empty;
    public string ShopName { get; init; } = string.Empty;
    public string? RelatedJobTitle { get; init; }
    public Guid? JobApplicationId { get; init; }
    public ModerationStatus? ModerationStatus { get; init; }
}
