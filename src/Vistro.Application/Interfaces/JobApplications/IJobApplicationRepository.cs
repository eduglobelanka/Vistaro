using Vistro.Domain.Entities;

namespace Vistro.Application.Interfaces.JobApplications;

public interface IJobApplicationRepository
{
    Task AddAsync(JobApplication application, CancellationToken cancellationToken);
    Task<JobApplication?> GetActiveByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<JobApplication?> GetActiveByIdForStudentAsync(Guid id, Guid studentProfileId, CancellationToken cancellationToken);
    Task<JobApplication?> GetActiveByIdForShopOwnerAsync(Guid id, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<bool> ExistsForJobAndStudentAsync(Guid jobPostingId, Guid studentProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetByStudentProfileIdAsync(Guid studentProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobApplication>> GetByShopOwnerProfileIdAsync(Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
