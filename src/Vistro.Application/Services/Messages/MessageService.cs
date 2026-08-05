using AutoMapper;
using FluentValidation;
using Vistro.Application.DTOs.Messages;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Application.Interfaces.Messages;
using Vistro.Application.Interfaces.Notifications;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;

namespace Vistro.Application.Services.Messages;

public sealed class MessageService(
    IMessageRepository messageRepository,
    IJobApplicationRepository jobApplicationRepository,
    IStudentProfileRepository studentProfileRepository,
    IShopOwnerProfileRepository shopOwnerProfileRepository,
    IJobPostingRepository jobPostingRepository,
    IMapper mapper,
    IValidator<SendMessageDto> sendValidator,
    IValidator<SendJobInvitationDto> jobInvitationValidator,
    IValidator<UpdateInvitationStatusDto> invitationStatusValidator,
    INotificationService notificationService,
    IAuditLogService auditLogService)
    : IMessageService
{
    public async Task<MessageResponseDto> SendAsync(
        string senderUserId,
        SendMessageDto request,
        CancellationToken cancellationToken)
    {
        await sendValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (request.JobApplicationId == Guid.Empty)
        {
            throw new InvalidOperationException("JobApplicationId is required. All messages must go through Vistaro Admin moderation.");
        }

        var application = await jobApplicationRepository.GetActiveByIdAsync(request.JobApplicationId, cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");
        var senderIsStudent = application.StudentProfile.UserId == senderUserId;
        var senderIsEmployer = application.JobPosting.ShopOwnerProfile.UserId == senderUserId;
        if (!senderIsStudent && !senderIsEmployer)
        {
            throw new UnauthorizedAccessException("User is not allowed to send messages for this application.");
        }

        if (application.AdminReviewStatus != AdminReviewStatus.ApprovedForEmployer)
        {
            throw new InvalidOperationException("Messages are only allowed after Admin approves the application for employer review.");
        }

        var moderatedMessage = new ModeratedMessage
        {
            Id = Guid.NewGuid(),
            JobApplicationId = application.Id,
            SenderUserId = senderUserId,
            ReceiverUserId = senderIsStudent ? application.JobPosting.ShopOwnerProfile.UserId : application.StudentProfile.UserId,
            MessageText = request.MessageText.Trim(),
            ModerationStatus = ModerationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await jobApplicationRepository.AddModeratedMessageAsync(moderatedMessage, cancellationToken);
        await auditLogService.LogAsync(senderUserId, "ModeratedMessageSubmitted", nameof(ModeratedMessage), moderatedMessage.Id.ToString(), "Message submitted for Admin moderation.", null, cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);

        return new MessageResponseDto
        {
            Id = moderatedMessage.Id,
            SenderUserId = moderatedMessage.SenderUserId,
            ReceiverUserId = moderatedMessage.ReceiverUserId,
            StudentProfileId = application.StudentProfileId,
            ShopOwnerProfileId = application.JobPosting.ShopOwnerProfileId,
            RelatedJobPostingId = application.JobPostingId,
            MessageText = moderatedMessage.MessageText,
            MessageType = MessageType.GeneralMessage,
            InvitationStatus = InvitationStatus.None,
            IsRead = false,
            CreatedAt = moderatedMessage.CreatedAt,
            StudentFullName = $"Candidate {application.StudentProfileId.ToString()[..8].ToUpperInvariant()}",
            ShopName = application.JobPosting.ShopOwnerProfile.ShopName,
            RelatedJobTitle = application.JobPosting.JobTitle,
            JobApplicationId = application.Id,
            ModerationStatus = moderatedMessage.ModerationStatus
        };
    }

    public async Task<IReadOnlyCollection<MessageResponseDto>> GetInboxAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var messages = await jobApplicationRepository.GetApprovedMessagesForUserAsync(userId, cancellationToken);
        return messages.Select(ToMessageResponse).ToArray();
    }

    public async Task<IReadOnlyCollection<MessageResponseDto>> GetConversationAsync(
        string currentUserId,
        string otherUserId,
        CancellationToken cancellationToken)
    {
        var messages = await jobApplicationRepository.GetApprovedMessagesForUserAsync(currentUserId, cancellationToken);
        var conversationMessages = messages
            .Where(message => 
                (message.SenderUserId == currentUserId && message.ReceiverUserId == otherUserId)
                || (message.SenderUserId == otherUserId && message.ReceiverUserId == currentUserId))
            .OrderBy(message => message.CreatedAt)
            .ToList();

        return conversationMessages.Select(ToMessageResponse).ToArray();
    }

    public async Task<IReadOnlyCollection<MessageResponseDto>> GetConversationByIdAsync(
        string currentUserId,
        Guid conversationId,
        CancellationToken cancellationToken)
    {
        _ = await messageRepository.GetConversationByIdForUserAsync(conversationId, currentUserId, cancellationToken)
            ?? throw new InvalidOperationException("Conversation was not found.");

        var messages = await messageRepository.GetConversationByIdAsync(conversationId, cancellationToken);
        return mapper.Map<IReadOnlyCollection<MessageResponseDto>>(messages);
    }

    public async Task<MessageResponseDto> MarkReadAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        var message = await messageRepository.GetActiveByIdForUserAsync(id, userId, cancellationToken);
        if (message == null)
        {
            var moderatedMessage = await jobApplicationRepository.GetModeratedMessageByIdAsync(id, cancellationToken);
            if (moderatedMessage == null || (moderatedMessage.SenderUserId != userId && moderatedMessage.ReceiverUserId != userId))
            {
                throw new InvalidOperationException("Message was not found.");
            }

            if (moderatedMessage.ReceiverUserId != userId)
            {
                throw new InvalidOperationException("Only the receiver can mark a message as read.");
            }

            moderatedMessage.IsRead = true;

            await jobApplicationRepository.SaveChangesAsync(cancellationToken);

            return ToMessageResponse(moderatedMessage);
        }

        if (message.ReceiverUserId != userId)
        {
            throw new InvalidOperationException("Only the receiver can mark a message as read.");
        }

        message.IsRead = true;
        message.UpdatedAt = DateTime.UtcNow;

        await messageRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<MessageResponseDto>(message);
    }

    public Task<MessageResponseDto> MarkReadByRouteAsync(string userId, Guid messageId, CancellationToken cancellationToken)
    {
        return MarkReadAsync(userId, messageId, cancellationToken);
    }

    public async Task<MessageResponseDto> UpdateInvitationStatusAsync(
        string userId,
        Guid id,
        UpdateInvitationStatusDto request,
        CancellationToken cancellationToken)
    {
        await invitationStatusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var message = await messageRepository.GetActiveByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new InvalidOperationException("Message was not found.");

        if (message.MessageType != MessageType.JobInvitation)
        {
            throw new InvalidOperationException("Only job invitations can be accepted or declined.");
        }

        if (message.ReceiverUserId != userId)
        {
            throw new InvalidOperationException("Only the invited student can update invitation status.");
        }

        var studentProfile = await studentProfileRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Student profile was not found.");

        if (studentProfile.Id != message.StudentProfileId)
        {
            throw new InvalidOperationException("Only the invited student can update invitation status.");
        }

        message.InvitationStatus = request.InvitationStatus;
        message.IsRead = true;
        message.UpdatedAt = DateTime.UtcNow;

        await messageRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<MessageResponseDto>(message);
    }

    public async Task<JobInvitationResponseDto> SendJobInvitationAsync(
        string shopOwnerUserId,
        SendJobInvitationDto request,
        CancellationToken cancellationToken)
    {
        await jobInvitationValidator.ValidateAndThrowAsync(request, cancellationToken);
        throw new InvalidOperationException("Direct job invitations are disabled. Use the Admin-mediated application and interview workflow.");
    }

    public Task<JobInvitationResponseDto> AcceptInvitationAsync(string studentUserId, Guid id, CancellationToken cancellationToken)
    {
        return UpdateJobInvitationStatusAsync(studentUserId, id, InvitationStatus.Accepted, cancellationToken);
    }

    public Task<JobInvitationResponseDto> DeclineInvitationAsync(string studentUserId, Guid id, CancellationToken cancellationToken)
    {
        return UpdateJobInvitationStatusAsync(studentUserId, id, InvitationStatus.Declined, cancellationToken);
    }

    private async Task<MessageResponseDto> SendFromShopOwnerAsync(
        string senderUserId,
        SendMessageDto request,
        CancellationToken cancellationToken)
    {
        var shopOwnerProfile = await shopOwnerProfileRepository.GetByUserIdAsync(senderUserId, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");
        EnsureVerifiedShopOwner(shopOwnerProfile);

        var studentProfile = await studentProfileRepository.GetByIdAsync(request.StudentProfileId, cancellationToken)
            ?? throw new InvalidOperationException("Student profile was not found.");
        EnsureStudentCanReceiveMessages(studentProfile);

        Guid? relatedJobPostingId = null;
        if (request.MessageType == MessageType.JobInvitation)
        {
            var jobPostingId = request.RelatedJobPostingId
                ?? throw new InvalidOperationException("Related job posting is required for job invitations.");

            var jobPosting = await jobPostingRepository.GetPublishedActiveByIdForShopOwnerAsync(
                    jobPostingId,
                    shopOwnerProfile.Id,
                    cancellationToken)
                ?? throw new InvalidOperationException("Published active job posting was not found for this shop owner.");

            relatedJobPostingId = jobPosting.Id;
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = (await GetOrCreateConversationAsync(studentProfile.Id, shopOwnerProfile.Id, cancellationToken)).Id,
            SenderUserId = senderUserId,
            ReceiverUserId = studentProfile.UserId,
            StudentProfileId = studentProfile.Id,
            ShopOwnerProfileId = shopOwnerProfile.Id,
            RelatedJobPostingId = relatedJobPostingId,
            MessageText = request.MessageText.Trim(),
            MessageType = request.MessageType,
            InvitationStatus = request.MessageType == MessageType.JobInvitation
                ? InvitationStatus.Pending
                : InvitationStatus.None,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await messageRepository.AddAsync(message, cancellationToken);
        await notificationService.CreateAsync(
            studentProfile.UserId,
            "New employer message",
            $"You received a new message from {shopOwnerProfile.ShopName}.",
            "NewEmployerMessage",
            cancellationToken);
        await messageRepository.SaveChangesAsync(cancellationToken);

        var created = await messageRepository.GetActiveByIdAsync(message.Id, cancellationToken) ?? message;
        return mapper.Map<MessageResponseDto>(created);
    }

    private async Task<MessageResponseDto> SendFromStudentAsync(
        string senderUserId,
        SendMessageDto request,
        CancellationToken cancellationToken)
    {
        if (request.MessageType != MessageType.GeneralMessage)
        {
            throw new InvalidOperationException("Students can only send general message replies.");
        }

        var studentProfile = await studentProfileRepository.GetByUserIdAsync(senderUserId, cancellationToken)
            ?? throw new InvalidOperationException("Student profile was not found.");

        if (studentProfile.Id != request.StudentProfileId)
        {
            throw new InvalidOperationException("Students can only send messages from their own profile.");
        }

        var shopOwnerProfileId = request.ShopOwnerProfileId
            ?? throw new InvalidOperationException("Shop owner profile id is required for student replies.");
        var shopOwnerProfile = await shopOwnerProfileRepository.GetByIdAsync(shopOwnerProfileId, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");

        if (!await messageRepository.ConversationExistsAsync(senderUserId, shopOwnerProfile.UserId, cancellationToken))
        {
            throw new InvalidOperationException("Students can only reply to existing conversations.");
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = (await GetOrCreateConversationAsync(studentProfile.Id, shopOwnerProfile.Id, cancellationToken)).Id,
            SenderUserId = senderUserId,
            ReceiverUserId = shopOwnerProfile.UserId,
            StudentProfileId = studentProfile.Id,
            ShopOwnerProfileId = shopOwnerProfile.Id,
            RelatedJobPostingId = request.RelatedJobPostingId,
            MessageText = request.MessageText.Trim(),
            MessageType = MessageType.GeneralMessage,
            InvitationStatus = InvitationStatus.None,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await messageRepository.AddAsync(message, cancellationToken);
        await notificationService.CreateAsync(
            shopOwnerProfile.UserId,
            "New student message",
            $"You received a new message from {studentProfile.FullName}.",
            "NewStudentMessage",
            cancellationToken);
        await messageRepository.SaveChangesAsync(cancellationToken);

        var created = await messageRepository.GetActiveByIdAsync(message.Id, cancellationToken) ?? message;
        return mapper.Map<MessageResponseDto>(created);
    }

    private static void EnsureVerifiedShopOwner(ShopOwnerProfile shopOwnerProfile)
    {
        if (shopOwnerProfile.BusinessVerificationStatus != BusinessVerificationStatus.Approved)
        {
            throw new InvalidOperationException("Only verified shop owners can send messages or job invitations.");
        }
    }

    private static void EnsureStudentCanReceiveMessages(StudentProfile studentProfile)
    {
        if (!studentProfile.ConsentToShareProfile || !studentProfile.IsAvailableForWork)
        {
            throw new InvalidOperationException("Student is not available to receive employer messages.");
        }
    }

    private async Task<Conversation> GetOrCreateConversationAsync(
        Guid studentProfileId,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        var conversation = await messageRepository.GetConversationByProfilesAsync(studentProfileId, shopOwnerProfileId, cancellationToken);
        if (conversation is not null)
        {
            conversation.UpdatedAt = DateTime.UtcNow;
            return conversation;
        }

        conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            StudentProfileId = studentProfileId,
            ShopOwnerProfileId = shopOwnerProfileId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await messageRepository.AddConversationAsync(conversation, cancellationToken);
        return conversation;
    }

    private async Task<JobInvitationResponseDto> UpdateJobInvitationStatusAsync(
        string studentUserId,
        Guid id,
        InvitationStatus status,
        CancellationToken cancellationToken)
    {
        var invitation = await messageRepository.GetJobInvitationForStudentAsync(id, studentUserId, cancellationToken)
            ?? throw new InvalidOperationException("Job invitation was not found.");

        invitation.Status = status;
        invitation.RespondedAt = DateTime.UtcNow;

        await notificationService.CreateAsync(
            invitation.Conversation.ShopOwnerProfile.UserId,
            $"Invitation {status}",
            $"{invitation.Conversation.StudentProfile.FullName} {status.ToString().ToLowerInvariant()} your invitation for {invitation.JobPosting.JobTitle}.",
            status == InvitationStatus.Accepted ? "JobInvitationAccepted" : "JobInvitationDeclined",
            cancellationToken);
        await auditLogService.LogAsync(
            studentUserId,
            $"Invitation{status}",
            nameof(JobInvitation),
            invitation.Id.ToString(),
            $"Invitation {status.ToString().ToLowerInvariant()} for job {invitation.JobPostingId}.",
            null,
            cancellationToken);
        await messageRepository.SaveChangesAsync(cancellationToken);

        return new JobInvitationResponseDto
        {
            Id = invitation.Id,
            ConversationId = invitation.ConversationId,
            JobPostingId = invitation.JobPostingId,
            JobTitle = invitation.JobPosting.JobTitle,
            Status = invitation.Status,
            SentAt = invitation.SentAt,
            RespondedAt = invitation.RespondedAt
        };
    }

    private static MessageResponseDto ToMessageResponse(ModeratedMessage message)
    {
        var application = message.JobApplication;
        return new MessageResponseDto
        {
            Id = message.Id,
            SenderUserId = message.SenderUserId,
            ReceiverUserId = message.ReceiverUserId,
            StudentProfileId = application.StudentProfileId,
            ShopOwnerProfileId = application.JobPosting.ShopOwnerProfileId,
            RelatedJobPostingId = application.JobPostingId,
            MessageText = message.MessageText,
            MessageType = MessageType.GeneralMessage,
            InvitationStatus = InvitationStatus.None,
            IsRead = message.IsRead,
            CreatedAt = message.CreatedAt,
            StudentFullName = $"Candidate {application.StudentProfileId.ToString()[..8].ToUpperInvariant()}",
            ShopName = application.JobPosting.ShopOwnerProfile.ShopName,
            RelatedJobTitle = application.JobPosting.JobTitle,
            JobApplicationId = application.Id,
            ModerationStatus = message.ModerationStatus
        };
    }
}
