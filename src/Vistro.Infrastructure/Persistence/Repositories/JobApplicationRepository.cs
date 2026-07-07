using Microsoft.EntityFrameworkCore;
using Vistro.Application.Interfaces.JobApplications;
using Vistro.Domain.Entities;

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

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<JobApplication> ApplicationGraph()
    {
        return dbContext.JobApplications
            .Include(application => application.StudentProfile)
            .Include(application => application.JobPosting)
            .ThenInclude(jobPosting => jobPosting.ShopOwnerProfile);
    }
}
