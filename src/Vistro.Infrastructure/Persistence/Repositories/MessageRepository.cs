using Microsoft.EntityFrameworkCore;
using Vistro.Application.Interfaces.Messages;
using Vistro.Domain.Entities;

namespace Vistro.Infrastructure.Persistence.Repositories;

internal sealed class MessageRepository(VistroDbContext dbContext) : IMessageRepository
{
    public async Task AddAsync(Message message, CancellationToken cancellationToken)
    {
        await dbContext.Messages.AddAsync(message, cancellationToken);
    }

    public async Task<Message?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await MessageGraph()
            .FirstOrDefaultAsync(message => message.Id == id && message.IsActive, cancellationToken);
    }

    public async Task<Message?> GetActiveByIdForUserAsync(Guid id, string userId, CancellationToken cancellationToken)
    {
        return await MessageGraph()
            .FirstOrDefaultAsync(
                message =>
                    message.Id == id
                    && message.IsActive
                    && (message.SenderUserId == userId || message.ReceiverUserId == userId),
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Message>> GetInboxAsync(string userId, CancellationToken cancellationToken)
    {
        return await MessageGraph()
            .Where(message => message.ReceiverUserId == userId && message.IsActive)
            .OrderByDescending(message => message.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Message>> GetConversationAsync(
        string currentUserId,
        string otherUserId,
        CancellationToken cancellationToken)
    {
        return await MessageGraph()
            .Where(message =>
                message.IsActive
                && ((message.SenderUserId == currentUserId && message.ReceiverUserId == otherUserId)
                    || (message.SenderUserId == otherUserId && message.ReceiverUserId == currentUserId)))
            .OrderBy(message => message.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Message>> GetConversationByIdAsync(
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        return await MessageGraph()
            .Where(message => message.ConversationId == conversationId && message.IsActive)
            .OrderBy(message => message.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Conversation?> GetConversationByIdForUserAsync(
        Guid conversationId,
        string userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Conversations
            .Include(conversation => conversation.StudentProfile)
            .Include(conversation => conversation.ShopOwnerProfile)
            .FirstOrDefaultAsync(
                conversation =>
                    conversation.Id == conversationId
                    && conversation.IsActive
                    && (conversation.StudentProfile.UserId == userId || conversation.ShopOwnerProfile.UserId == userId),
                cancellationToken);
    }

    public async Task<Conversation?> GetConversationByProfilesAsync(
        Guid studentProfileId,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Conversations
            .FirstOrDefaultAsync(
                conversation =>
                    conversation.StudentProfileId == studentProfileId
                    && conversation.ShopOwnerProfileId == shopOwnerProfileId
                    && conversation.IsActive,
                cancellationToken);
    }

    public async Task AddConversationAsync(Conversation conversation, CancellationToken cancellationToken)
    {
        await dbContext.Conversations.AddAsync(conversation, cancellationToken);
    }

    public async Task AddJobInvitationAsync(JobInvitation invitation, CancellationToken cancellationToken)
    {
        await dbContext.JobInvitations.AddAsync(invitation, cancellationToken);
    }

    public async Task<JobInvitation?> GetJobInvitationForStudentAsync(
        Guid id,
        string studentUserId,
        CancellationToken cancellationToken)
    {
        return await dbContext.JobInvitations
            .Include(invitation => invitation.JobPosting)
            .Include(invitation => invitation.Conversation)
            .ThenInclude(conversation => conversation.StudentProfile)
            .Include(invitation => invitation.Conversation)
            .ThenInclude(conversation => conversation.ShopOwnerProfile)
            .FirstOrDefaultAsync(
                invitation =>
                    invitation.Id == id
                    && invitation.IsActive
                    && invitation.Conversation.StudentProfile.UserId == studentUserId,
                cancellationToken);
    }

    public async Task<bool> PendingInvitationExistsAsync(
        Guid conversationId,
        Guid jobPostingId,
        CancellationToken cancellationToken)
    {
        return await dbContext.JobInvitations.AnyAsync(
            invitation =>
                invitation.ConversationId == conversationId
                && invitation.JobPostingId == jobPostingId
                && invitation.Status == Vistro.Domain.Enums.InvitationStatus.Pending
                && invitation.IsActive,
            cancellationToken);
    }

    public async Task<bool> ConversationExistsAsync(
        string currentUserId,
        string otherUserId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Messages
            .AnyAsync(
                message =>
                    message.IsActive
                    && ((message.SenderUserId == currentUserId && message.ReceiverUserId == otherUserId)
                        || (message.SenderUserId == otherUserId && message.ReceiverUserId == currentUserId)),
                cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<Message> MessageGraph()
    {
        return dbContext.Messages
            .Include(message => message.StudentProfile)
            .Include(message => message.ShopOwnerProfile)
            .Include(message => message.RelatedJobPosting);
    }
}
