using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Admin;

public sealed class AdminMessageResponseDto
{
    public Guid Id { get; init; }
    public string SenderUserId { get; init; } = string.Empty;
    public string ReceiverUserId { get; init; } = string.Empty;
    public string MessageText { get; init; } = string.Empty;
    public MessageType MessageType { get; init; }
    public InvitationStatus InvitationStatus { get; init; }
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}
