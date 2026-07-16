using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Messages;

public sealed class SendMessageDto
{
    public Guid JobApplicationId { get; init; }
    public Guid StudentProfileId { get; init; }
    public Guid? ShopOwnerProfileId { get; init; }
    public Guid? RelatedJobPostingId { get; init; }
    public string MessageText { get; init; } = string.Empty;
    public MessageType MessageType { get; init; } = MessageType.GeneralMessage;
}
