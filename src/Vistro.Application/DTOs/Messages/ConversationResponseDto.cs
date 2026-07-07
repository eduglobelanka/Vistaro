namespace Vistro.Application.DTOs.Messages;

public sealed class ConversationResponseDto
{
    public Guid Id { get; init; }
    public Guid StudentProfileId { get; init; }
    public Guid ShopOwnerProfileId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
