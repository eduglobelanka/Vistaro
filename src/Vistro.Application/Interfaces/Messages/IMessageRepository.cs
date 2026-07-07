using Vistro.Domain.Entities;

namespace Vistro.Application.Interfaces.Messages;

public interface IMessageRepository
{
    Task AddAsync(Message message, CancellationToken cancellationToken);
    Task<Message?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Message?> GetActiveByIdForUserAsync(Guid id, string userId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Message>> GetInboxAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Message>> GetConversationAsync(string currentUserId, string otherUserId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Message>> GetConversationByIdAsync(Guid conversationId, CancellationToken cancellationToken);
    Task<Conversation?> GetConversationByIdForUserAsync(Guid conversationId, string userId, CancellationToken cancellationToken);
    Task<Conversation?> GetConversationByProfilesAsync(Guid studentProfileId, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task AddConversationAsync(Conversation conversation, CancellationToken cancellationToken);
    Task AddJobInvitationAsync(JobInvitation invitation, CancellationToken cancellationToken);
    Task<JobInvitation?> GetJobInvitationForStudentAsync(Guid id, string studentUserId, CancellationToken cancellationToken);
    Task<bool> PendingInvitationExistsAsync(Guid conversationId, Guid jobPostingId, CancellationToken cancellationToken);
    Task<bool> ConversationExistsAsync(string currentUserId, string otherUserId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
