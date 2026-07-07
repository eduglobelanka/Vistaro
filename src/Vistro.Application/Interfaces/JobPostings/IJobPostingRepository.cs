using Vistro.Domain.Entities;
using Vistro.Application.DTOs.JobPostings;

namespace Vistro.Application.Interfaces.JobPostings;

public interface IJobPostingRepository
{
    Task AddAsync(JobPosting jobPosting, CancellationToken cancellationToken);
    Task<JobPosting?> GetActiveByIdAsync(Guid id, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<JobPosting?> GetPublishedActiveByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<JobPosting?> GetPublishedActiveByIdForShopOwnerAsync(Guid id, Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<JobPosting>> GetByShopOwnerProfileIdAsync(Guid shopOwnerProfileId, CancellationToken cancellationToken);
    Task<(IReadOnlyCollection<JobPosting> Items, int TotalCount)> SearchPublishedAsync(
        JobSearchRequestDto request,
        CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
