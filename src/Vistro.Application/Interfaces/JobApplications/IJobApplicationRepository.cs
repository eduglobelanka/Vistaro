using Vistro.Domain.Entities;

namespace Vistro.Application.Interfaces.JobApplications;

public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication application, CancellationToken cancellationToken);
    Task<JobApplication?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<JobApplication?> GetActiveByIdForStudentAsync(Guid id, Guid studentProfileId, CancellationToken cancellationToken);
    Task<JobApplication?> GetActiveByIdForShopOwnerAsync(Guid id, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<JobApplication?> GetApprovedByIdForShopOwnerAsync(Guid id, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<bool> ExistsForJobAndStudentAsync(Guid jobPostingId, Guid studentProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetByStudentProfileIdAsync(Guid studentProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetByShopOwnerProfileIdAsync(Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetApprovedByShopOwnerProfileIdAsync(Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetPendingAdminReviewAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetPendingInterviewApprovalAsync(CancellationToken cancellationToken);
    Task AddContactReleaseAsync(ContactRelease contactRelease, CancellationToken cancellationToken);
    Task<ContactRelease?> GetContactReleaseAsync(Guid jobApplicationId, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task AddModeratedMessageAsync(ModeratedMessage message, CancellationToken cancellationToken);
    Task<ModeratedMessage?> GetModeratedMessageByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ModeratedMessage>> GetApprovedMessagesForUserAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ModeratedMessage>> GetPendingModeratedMessagesAsync(CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
