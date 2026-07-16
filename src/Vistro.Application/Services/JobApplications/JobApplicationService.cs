using FluentValidation;
using Vistro.Application.DTOs.JobApplications;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Application.Interfaces.Notifications;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;

namespace Vistro.Application.Services.JobApplications;

public sealed class JobApplicationService(
    IJobApplicationRepository jobApplicationRepository,
    IJobPostingRepository jobPostingRepository,
    IStudentProfileRepository studentProfileRepository,
    IShopOwnerProfileRepository shopOwnerProfileRepository,
    IValidator<ApplyJobApplicationDto> applyValidator,
    IValidator<UpdateJobApplicationStatusDto> updateStatusValidator,
    IValidator<SendModeratedMessageDto> sendModeratedMessageValidator,
    IValidator<RequestContactReleaseDto> requestContactReleaseValidator,
    INotificationService notificationService,
    IAuditLogService auditLogService)
    : IJobApplicationService
{
    public async Task<JobApplicationResponseDto> ApplyAsync(
        string userId,
        Guid jobPostingId,
        ApplyJobApplicationDto request,
        CancellationToken cancellationToken)
    {
        await applyValidator.ValidateAndThrowAsync(request, cancellationToken);

        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        EnsureCompletedStudentProfile(studentProfile);

        var jobPosting = await jobPostingRepository.GetPublishedActiveByIdAsync(jobPostingId, cancellationToken)
            ?? throw new InvalidOperationException("Published active job posting was not found.");

        if (await jobApplicationRepository.ExistsForJobAndStudentAsync(jobPosting.Id, studentProfile.Id, cancellationToken))
        {
            throw new InvalidOperationException("Student has already applied to this job.");
        }

        var application = new JobApplication
        {
            Id = Guid.NewGuid(),
            JobPostingId = jobPosting.Id,
            StudentProfileId = studentProfile.Id,
            CoverMessage = NormalizeOptional(request.CoverMessage),
            Status = JobApplicationStatus.SubmittedToAdmin,
            AdminReviewStatus = AdminReviewStatus.NotReviewed,
            EmployerStatus = EmployerApplicationStatus.NotVisible,
            AppliedAt = DateTime.UtcNow,
            IsActive = true
        };

        await jobApplicationRepository.AddAsync(application, cancellationToken);
        await notificationService.CreateAsync(
            userId,
            "Application submitted",
            $"Your application for {jobPosting.JobTitle} was submitted to Vistaro Admin for review.",
            "JobApplicationSubmitted",
            cancellationToken);
        await auditLogService.LogAsync(
            userId,
            "ApplicationSubmitted",
            nameof(JobApplication),
            application.Id.ToString(),
            $"Student {studentProfile.Id} applied for job {jobPosting.Id}.",
            null,
            cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);

        var created = await jobApplicationRepository.GetActiveByIdAsync(application.Id, cancellationToken)
            ?? application;

        return ToResponse(created, includeContactDetails: true);
    }

    public async Task<IReadOnlyCollection<JobApplicationResponseDto>> GetMyAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var applications = await jobApplicationRepository.GetByStudentProfileIdAsync(studentProfile.Id, cancellationToken);

        return applications.Select(application => ToResponse(application, includeContactDetails: true)).ToArray();
    }

    public async Task<IReadOnlyCollection<JobApplicationResponseDto>> GetEmployerApplicationsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var shopOwnerProfile = await GetRequiredShopOwnerProfileAsync(userId, cancellationToken);
        var applications = await jobApplicationRepository.GetApprovedByShopOwnerProfileIdAsync(shopOwnerProfile.Id, cancellationToken);

        return applications.Select(application => ToResponse(application, HasContactRelease(application, shopOwnerProfile.Id))).ToArray();
    }

    public async Task<JobApplicationResponseDto> UpdateStatusAsync(
        string userId,
        Guid id,
        UpdateJobApplicationStatusDto request,
        CancellationToken cancellationToken)
    {
        await updateStatusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var shopOwnerProfile = await GetRequiredShopOwnerProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetApprovedByIdForShopOwnerAsync(
                id,
                shopOwnerProfile.Id,
                cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status == JobApplicationStatus.Withdrawn)
        {
            throw new InvalidOperationException("Withdrawn applications cannot be updated by the employer.");
        }

        UpdateEmployerStatus(application, request.Status);
        application.EmployerReviewedAt = DateTime.UtcNow;
        application.UpdatedAt = DateTime.UtcNow;

        await notificationService.CreateAsync(
            application.StudentProfile.UserId,
            request.Status == JobApplicationStatus.OfferPending ? "Conditional offer received" : "Application updated",
            $"Your application for {application.JobPosting.JobTitle} was {request.Status.ToString().ToLowerInvariant()}.",
            request.Status == JobApplicationStatus.OfferPending ? "ConditionalOfferReceived" : "ApplicationUpdated",
            cancellationToken);
        await auditLogService.LogAsync(
            userId,
            $"Application{request.Status}",
            nameof(JobApplication),
            application.Id.ToString(),
            $"Application status updated to {request.Status}.",
            null,
            cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(application, HasContactRelease(application, shopOwnerProfile.Id));
    }

    public async Task<JobApplicationResponseDto> WithdrawAsync(
        string userId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetActiveByIdForStudentAsync(
                id,
                studentProfile.Id,
                cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status == JobApplicationStatus.Withdrawn)
        {
            throw new InvalidOperationException("Job application is already withdrawn.");
        }

        application.Status = JobApplicationStatus.Withdrawn;
        application.UpdatedAt = DateTime.UtcNow;
        await auditLogService.LogAsync(
            userId,
            "ApplicationWithdrawn",
            nameof(JobApplication),
            application.Id.ToString(),
            $"Student withdrew application {application.Id}.",
            null,
            cancellationToken);

        await jobApplicationRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(application, includeContactDetails: true);
    }

    public Task<JobApplicationResponseDto> RequestInterviewAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        return UpdateStatusAsync(userId, id, new UpdateJobApplicationStatusDto { Status = JobApplicationStatus.InterviewRequested }, cancellationToken);
    }

    public Task<JobApplicationResponseDto> MakeConditionalOfferAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        return UpdateStatusAsync(userId, id, new UpdateJobApplicationStatusDto { Status = JobApplicationStatus.OfferPending }, cancellationToken);
    }

    public async Task<JobApplicationResponseDto> AcceptOfferAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetActiveByIdForStudentAsync(id, studentProfile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status != JobApplicationStatus.OfferPending)
        {
            throw new InvalidOperationException("Only pending offers can be accepted.");
        }

        application.Status = JobApplicationStatus.OfferAccepted;
        application.EmployerStatus = EmployerApplicationStatus.OfferAccepted;
        application.UpdatedAt = DateTime.UtcNow;
        await auditLogService.LogAsync(userId, "OfferAccepted", nameof(JobApplication), id.ToString(), "Student accepted a conditional offer.", null, cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(application, includeContactDetails: true);
    }

    public async Task<JobApplicationResponseDto> DeclineOfferAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetActiveByIdForStudentAsync(id, studentProfile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status != JobApplicationStatus.OfferPending)
        {
            throw new InvalidOperationException("Only pending offers can be declined.");
        }

        application.Status = JobApplicationStatus.Withdrawn;
        application.UpdatedAt = DateTime.UtcNow;
        await auditLogService.LogAsync(userId, "OfferDeclined", nameof(JobApplication), id.ToString(), "Student declined a conditional offer.", null, cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(application, includeContactDetails: true);
    }

    public async Task<JobApplicationResponseDto> AcceptInterviewAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetActiveByIdForStudentAsync(id, studentProfile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status != JobApplicationStatus.InterviewApproved)
        {
            throw new InvalidOperationException("Only approved interview requests can be accepted.");
        }

        await auditLogService.LogAsync(userId, "InterviewAccepted", nameof(JobApplication), id.ToString(), "Student accepted an interview request.", null, cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(application, includeContactDetails: true);
    }

    public async Task<JobApplicationResponseDto> DeclineInterviewAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetActiveByIdForStudentAsync(id, studentProfile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status != JobApplicationStatus.InterviewApproved)
        {
            throw new InvalidOperationException("Only approved interview requests can be declined.");
        }

        application.Status = JobApplicationStatus.Withdrawn;
        application.UpdatedAt = DateTime.UtcNow;
        await auditLogService.LogAsync(userId, "InterviewDeclined", nameof(JobApplication), id.ToString(), "Student declined an interview request.", null, cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(application, includeContactDetails: true);
    }

    public async Task<ModeratedMessageResponseDto> SendModeratedMessageAsync(
        string userId,
        SendModeratedMessageDto request,
        CancellationToken cancellationToken)
    {
        await sendModeratedMessageValidator.ValidateAndThrowAsync(request, cancellationToken);

        var application = await jobApplicationRepository.GetActiveByIdAsync(request.JobApplicationId, cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        var senderIsStudent = application.StudentProfile.UserId == userId;
        var senderIsEmployer = application.JobPosting.ShopOwnerProfile.UserId == userId;
        if (!senderIsStudent && !senderIsEmployer)
        {
            throw new UnauthorizedAccessException("User is not allowed to message on this application.");
        }

        if (application.AdminReviewStatus != AdminReviewStatus.ApprovedForEmployer)
        {
            throw new InvalidOperationException("Messages are only allowed after Admin approves the application for employer review.");
        }

        var message = new ModeratedMessage
        {
            Id = Guid.NewGuid(),
            JobApplicationId = application.Id,
            SenderUserId = userId,
            ReceiverUserId = senderIsStudent ? application.JobPosting.ShopOwnerProfile.UserId : application.StudentProfile.UserId,
            MessageText = request.MessageText.Trim(),
            ModerationStatus = ModerationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            IsRead = false,
            IsActive = true
        };

        await jobApplicationRepository.AddModeratedMessageAsync(message, cancellationToken);
        await auditLogService.LogAsync(userId, "ModeratedMessageSubmitted", nameof(ModeratedMessage), message.Id.ToString(), "Message submitted for Admin moderation.", null, cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);
        return ToModeratedMessageResponse(message);
    }

    public async Task<IReadOnlyCollection<ModeratedMessageResponseDto>> GetApprovedMessagesAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var messages = await jobApplicationRepository.GetApprovedMessagesForUserAsync(userId, cancellationToken);
        return messages.Select(ToModeratedMessageResponse).ToArray();
    }

    public async Task RequestContactReleaseAsync(
        string userId,
        Guid id,
        RequestContactReleaseDto request,
        CancellationToken cancellationToken)
    {
        await requestContactReleaseValidator.ValidateAndThrowAsync(request, cancellationToken);

        var shopOwnerProfile = await GetRequiredShopOwnerProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetApprovedByIdForShopOwnerAsync(id, shopOwnerProfile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Approved job application was not found.");

        await auditLogService.LogAsync(
            userId,
            "ContactReleaseRequested",
            nameof(JobApplication),
            application.Id.ToString(),
            $"Employer requested contact release. Reason: {NormalizeOptional(request.Reason)}",
            null,
            cancellationToken);
        await jobApplicationRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<StudentProfile> GetRequiredStudentProfileAsync(string userId, CancellationToken cancellationToken)
    {
        return await studentProfileRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Student profile was not found.");
    }

    private async Task<ShopOwnerProfile> GetRequiredShopOwnerProfileAsync(string userId, CancellationToken cancellationToken)
    {
        return await shopOwnerProfileRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");
    }

    private static void EnsureCompletedStudentProfile(StudentProfile studentProfile)
    {
        if (string.IsNullOrWhiteSpace(studentProfile.FullName)
            || string.IsNullOrWhiteSpace(studentProfile.Email)
            || string.IsNullOrWhiteSpace(studentProfile.PhoneNumber)
            || string.IsNullOrWhiteSpace(studentProfile.UniversityName)
            || string.IsNullOrWhiteSpace(studentProfile.City)
            || string.IsNullOrWhiteSpace(studentProfile.Postcode)
            || !studentProfile.ConsentToShareProfile)
        {
            throw new InvalidOperationException("Student profile must be completed before applying to jobs.");
        }
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static void UpdateEmployerStatus(JobApplication application, JobApplicationStatus status)
    {
        application.Status = status switch
        {
            JobApplicationStatus.Shortlisted => JobApplicationStatus.Shortlisted,
            JobApplicationStatus.InterviewRequested => JobApplicationStatus.InterviewRequested,
            JobApplicationStatus.OfferPending => JobApplicationStatus.OfferPending,
            JobApplicationStatus.RejectedByEmployer => JobApplicationStatus.RejectedByEmployer,
            _ => throw new InvalidOperationException("Employer can only shortlist, reject, request interview, or make a conditional offer.")
        };

        application.EmployerStatus = status switch
        {
            JobApplicationStatus.Shortlisted => EmployerApplicationStatus.Shortlisted,
            JobApplicationStatus.InterviewRequested => EmployerApplicationStatus.InterviewRequested,
            JobApplicationStatus.OfferPending => EmployerApplicationStatus.OfferPending,
            JobApplicationStatus.RejectedByEmployer => EmployerApplicationStatus.Rejected,
            _ => application.EmployerStatus
        };

        if (status == JobApplicationStatus.InterviewRequested)
        {
            application.InterviewRequestedAt = DateTime.UtcNow;
        }
    }

    private static bool HasContactRelease(JobApplication application, Guid shopOwnerProfileId)
    {
        return application.ContactReleases.Any(contactRelease => contactRelease.ShopOwnerProfileId == shopOwnerProfileId);
    }

    private static JobApplicationResponseDto ToResponse(JobApplication application, bool includeContactDetails)
    {
        return new JobApplicationResponseDto
        {
            Id = application.Id,
            JobPostingId = application.JobPostingId,
            StudentProfileId = application.StudentProfileId,
            CoverMessage = application.CoverMessage,
            Status = application.Status,
            AdminReviewStatus = application.AdminReviewStatus,
            AdminComment = application.AdminComment,
            EmployerStatus = application.EmployerStatus,
            AppliedAt = application.AppliedAt,
            UpdatedAt = application.UpdatedAt,
            AdminReviewedAt = application.AdminReviewedAt,
            EmployerReviewedAt = application.EmployerReviewedAt,
            InterviewRequestedAt = application.InterviewRequestedAt,
            ContactReleasedAt = application.ContactReleasedAt,
            IsContactReleased = includeContactDetails && application.ContactReleasedAt is not null,
            IsActive = application.IsActive,
            JobTitle = application.JobPosting.JobTitle,
            JobCategory = application.JobPosting.JobCategory,
            JobCity = application.JobPosting.City,
            ShopName = application.JobPosting.ShopOwnerProfile.ShopName,
            StudentFullName = includeContactDetails ? application.StudentProfile.FullName : $"Candidate {application.StudentProfileId.ToString()[..8].ToUpperInvariant()}",
            CandidateCode = $"CAND-{application.StudentProfileId.ToString()[..8].ToUpperInvariant()}",
            StudentEmail = includeContactDetails ? application.StudentProfile.Email : null,
            StudentPhoneNumber = includeContactDetails ? application.StudentProfile.PhoneNumber : null,
            StudentCity = application.StudentProfile.City
        };
    }

    private static ModeratedMessageResponseDto ToModeratedMessageResponse(ModeratedMessage message)
    {
        return new ModeratedMessageResponseDto
        {
            Id = message.Id,
            JobApplicationId = message.JobApplicationId,
            SenderUserId = message.SenderUserId,
            ReceiverUserId = message.ReceiverUserId,
            MessageText = message.MessageText,
            ModerationStatus = message.ModerationStatus,
            ReviewedByAdminId = message.ReviewedByAdminId,
            ReviewedAt = message.ReviewedAt,
            RejectionReason = message.RejectionReason,
            CreatedAt = message.CreatedAt,
            IsRead = message.IsRead
        };
    }
}
