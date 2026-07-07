using Vistro.Application.DTOs.Messages;

namespace Vistro.Application.Interfaces.Messages;

public interface IMessageService
{
    Task<MessageResponseDto> SendAsync(string senderUserId, SendMessageDto request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<MessageResponseDto>> GetInboxAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<MessageResponseDto>> GetConversationAsync(
        string currentUserId,
        string otherUserId,
        CancellationToken cancellationToken);
    Task<IReadOnlyCollection<MessageResponseDto>> GetConversationByIdAsync(
        string currentUserId,
        Guid conversationId,
        CancellationToken cancellationToken);
    Task<MessageResponseDto> MarkReadAsync(string userId, Guid id, CancellationToken cancellationToken);
    Task<MessageResponseDto> MarkReadByRouteAsync(string userId, Guid messageId, CancellationToken cancellationToken);
    Task<MessageResponseDto> UpdateInvitationStatusAsync(
        string userId,
        Guid id,
        UpdateInvitationStatusDto request,
        CancellationToken cancellationToken);
    Task<JobInvitationResponseDto> SendJobInvitationAsync(
        string shopOwnerUserId,
        SendJobInvitationDto request,
        CancellationToken cancellationToken);
    Task<JobInvitationResponseDto> AcceptInvitationAsync(string studentUserId, Guid id, CancellationToken cancellationToken);
    Task<JobInvitationResponseDto> DeclineInvitationAsync(string studentUserId, Guid id, CancellationToken cancellationToken);
}
