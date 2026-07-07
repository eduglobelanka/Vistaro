using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;

namespace Vistro.Infrastructure.Persistence.Repositories;

internal sealed class JobPostingRepository(VistroDbContext dbContext) : IJobPostingRepository
{
    public async Task AddAsync(JobPosting jobPosting, CancellationToken cancellationToken)
    {
        await dbContext.JobPostings.AddAsync(jobPosting, cancellationToken);
    }

    public async Task<JobPosting?> GetActiveByIdAsync(
        Guid id,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.JobPostings
            .FirstOrDefaultAsync(
                jobPosting =>
                    jobPosting.Id == id
                    && jobPosting.ShopOwnerProfileId == shopOwnerProfileId
                    && jobPosting.IsActive,
                cancellationToken);
    }

    public async Task<JobPosting?> GetPublishedActiveByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.JobPostings
            .Include(jobPosting => jobPosting.ShopOwnerProfile)
            .FirstOrDefaultAsync(
                jobPosting =>
                    jobPosting.Id == id
                    && jobPosting.IsActive
                    && jobPosting.Status == JobPostingStatus.Published,
                cancellationToken);
    }

    public async Task<JobPosting?> GetPublishedActiveByIdForShopOwnerAsync(
        Guid id,
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.JobPostings
            .Include(jobPosting => jobPosting.ShopOwnerProfile)
            .FirstOrDefaultAsync(
                jobPosting =>
                    jobPosting.Id == id
                    && jobPosting.ShopOwnerProfileId == shopOwnerProfileId
                    && jobPosting.IsActive
                    && jobPosting.Status == JobPostingStatus.Published,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobPosting>> GetByShopOwnerProfileIdAsync(
        Guid shopOwnerProfileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.JobPostings
            .Where(jobPosting => jobPosting.ShopOwnerProfileId == shopOwnerProfileId && jobPosting.IsActive)
            .OrderByDescending(jobPosting => jobPosting.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyCollection<JobPosting> Items, int TotalCount)> SearchPublishedAsync(
        JobSearchRequestDto request,
        CancellationToken cancellationToken)
    {
        var query = dbContext.JobPostings
            .AsNoTracking()
            .Include(jobPosting => jobPosting.ShopOwnerProfile)
            .Where(jobPosting => jobPosting.IsActive && jobPosting.Status == JobPostingStatus.Published);

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();
            query = query.Where(jobPosting =>
                jobPosting.JobTitle.Contains(keyword)
                || jobPosting.Description.Contains(keyword)
                || jobPosting.JobCategory.Contains(keyword)
                || jobPosting.ShopOwnerProfile.ShopName.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(request.JobCategory))
        {
            var jobCategory = request.JobCategory.Trim();
            query = query.Where(jobPosting => jobPosting.JobCategory == jobCategory);
        }

        if (request.EmploymentType.HasValue)
        {
            query = query.Where(jobPosting => jobPosting.EmploymentType == request.EmploymentType.Value);
        }

        if (request.ContractType.HasValue)
        {
            query = query.Where(jobPosting => jobPosting.ContractType == request.ContractType.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            var city = request.City.Trim();
            query = query.Where(jobPosting => jobPosting.City == city);
        }

        if (!string.IsNullOrWhiteSpace(request.Postcode))
        {
            var postcode = request.Postcode.Trim().ToUpperInvariant();
            query = query.Where(jobPosting => jobPosting.Postcode == postcode);
        }

        if (request.MinSalary.HasValue)
        {
            query = query.Where(jobPosting => jobPosting.SalaryAmount >= request.MinSalary.Value);
        }

        if (request.MaxSalary.HasValue)
        {
            query = query.Where(jobPosting => jobPosting.SalaryAmount <= request.MaxSalary.Value);
        }

        if (request.HoursPerWeek.HasValue)
        {
            query = query.Where(jobPosting => jobPosting.HoursPerWeek <= request.HoursPerWeek.Value);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(jobPosting => jobPosting.StartDate >= request.StartDate.Value);
        }

        query = request.SortBy.Trim().ToLowerInvariant() switch
        {
            "salaryhightolow" => query.OrderByDescending(jobPosting => jobPosting.SalaryAmount)
                .ThenByDescending(jobPosting => jobPosting.CreatedAt),
            "salarylowtohigh" => query.OrderBy(jobPosting => jobPosting.SalaryAmount)
                .ThenByDescending(jobPosting => jobPosting.CreatedAt),
            _ => query.OrderByDescending(jobPosting => jobPosting.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
