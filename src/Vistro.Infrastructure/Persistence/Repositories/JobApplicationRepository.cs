using Microsoft.EntityFrameworkCore;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;

namespace Vistro.Infrastructure.Persistence.Repositories;

internal sealed class JobApplicationRepository(VistroDbContext dbContext) : IJobApplicationRepository
{
    public async Task AddAsync(JobApplication application, CancellationToken cancellationToken)
    {
        await dbContext.JobApplications.AddAsync(application, cancellationToken);
    }

    public async Task<JobApplication?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .FirstOrDefaultAsync(application => application.Id == id && application.IsActive, cancellationToken);
    }

    public async Task<JobApplication?> GetActiveByIdForStudentAsync(
        Guid id,
        Guid studentProfileId,
        CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .FirstOrDefaultAsync(
                application =>
                    application.Id == id
                    && application.StudentProfileId == studentProfileId
                    && application.IsActive,
                cancellationToken);
    }

    public async Task<JobApplication?> GetActiveByIdForShopOwnerAsync(
        Guid id,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .FirstOrDefaultAsync(
                application =>
                    application.Id == id
                    && application.JobPosting.ShopOwnerProfileId == shopOwnerProfileId
                    && application.IsActive,
                cancellationToken);
    }

    public async Task<JobApplication?> GetApprovedByIdForShopOwnerAsync(
        Guid id,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .FirstOrDefaultAsync(
                application =>
                    application.Id == id
                    && application.JobPosting.ShopOwnerProfileId == shopOwnerProfileId
                    && application.IsActive
                    && application.AdminReviewStatus == AdminReviewStatus.ApprovedForEmployer,
                cancellationToken);
    }

    public async Task<bool> ExistsForJobAndStudentAsync(
        Guid jobPostingId,
        Guid studentProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.JobApplications
            .AnyAsync(
                application =>
                    application.JobPostingId == jobPostingId
                    && application.StudentProfileId == studentProfileId
                    && application.IsActive,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobApplication>> GetByStudentProfileIdAsync(
        Guid studentProfileId,
        CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .Where(application => application.StudentProfileId == studentProfileId && application.IsActive)
            .OrderByDescending(application => application.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobApplication>> GetByShopOwnerProfileIdAsync(
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .Where(application => application.JobPosting.ShopOwnerProfileId == shopOwnerProfileId && application.IsActive)
            .OrderByDescending(application => application.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobApplication>> GetApprovedByShopOwnerProfileIdAsync(
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .Where(application =>
                application.JobPosting.ShopOwnerProfileId == shopOwnerProfileId
                && application.IsActive
                && application.AdminReviewStatus == AdminReviewStatus.ApprovedForEmployer)
            .OrderByDescending(application => application.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobApplication>> GetPendingAdminReviewAsync(CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .Where(application =>
                application.IsActive
                && (application.Status == JobApplicationStatus.SubmittedToAdmin
                    || application.Status == JobApplicationStatus.AdminReview
                    || application.AdminReviewStatus == AdminReviewStatus.NotReviewed
                    || application.AdminReviewStatus == AdminReviewStatus.InReview))
            .OrderBy(application => application.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobApplication>> GetPendingInterviewApprovalAsync(CancellationToken cancellationToken)
    {
        return await ApplicationGraph()
            .Where(application =>
                application.IsActive
                && application.Status == JobApplicationStatus.InterviewRequested
                && application.EmployerStatus == EmployerApplicationStatus.InterviewRequested)
            .OrderBy(application => application.InterviewRequestedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddContactReleaseAsync(ContactRelease contactRelease, CancellationToken cancellationToken)
    {
        await dbContext.ContactReleases.AddAsync(contactRelease, cancellationToken);
    }

    public async Task<ContactRelease?> GetContactReleaseAsync(
        Guid jobApplicationId,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ContactReleases
            .AsNoTracking()
            .FirstOrDefaultAsync(
                contactRelease =>
                    contactRelease.JobApplicationId == jobApplicationId
                    && contactRelease.ShopOwnerProfileId == shopOwnerProfileId,
                cancellationToken);
    }

    public async Task AddModeratedMessageAsync(ModeratedMessage message, CancellationToken cancellationToken)
    {
        await dbContext.ModeratedMessages.AddAsync(message, cancellationToken);
    }

    public async Task<ModeratedMessage?> GetModeratedMessageByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.ModeratedMessages
            .Include(message => message.JobApplication)
            .ThenInclude(application => application.StudentProfile)
            .Include(message => message.JobApplication)
            .ThenInclude(application => application.JobPosting)
            .ThenInclude(jobPosting => jobPosting.ShopOwnerProfile)
            .FirstOrDefaultAsync(message => message.Id == id && message.IsActive, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ModeratedMessage>> GetApprovedMessagesForUserAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        return await ModeratedMessageGraph()
            .Where(message =>
                message.IsActive
                && (message.ModerationStatus == ModerationStatus.Approved || message.SenderUserId == userId)
                && (message.SenderUserId == userId || message.ReceiverUserId == userId))
            .OrderByDescending(message => message.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<ModeratedMessage>> GetPendingModeratedMessagesAsync(CancellationToken cancellationToken)
    {
        return await ModeratedMessageGraph()
            .Where(message => message.IsActive && message.ModerationStatus == ModerationStatus.Pending)
            .OrderBy(message => message.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<JobApplication> ApplicationGraph()
    {
        return dbContext.JobApplications
            .Include(application => application.StudentProfile)
            .Include(application => application.JobPosting)
            .ThenInclude(jobPosting => jobPosting.ShopOwnerProfile)
            .Include(application => application.ContactReleases);
    }

    private IQueryable<ModeratedMessage> ModeratedMessageGraph()
    {
        return dbContext.ModeratedMessages
            .Include(message => message.JobApplication)
            .ThenInclude(application => application.StudentProfile)
            .Include(message => message.JobApplication)
            .ThenInclude(application => application.JobPosting)
            .ThenInclude(jobPosting => jobPosting.ShopOwnerProfile);
    }
}
