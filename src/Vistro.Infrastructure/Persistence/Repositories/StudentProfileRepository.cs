using Microsoft.EntityFrameworkCore;
using Vistro.Application.DTOs.Students;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Entities;

namespace Vistro.Infrastructure.Persistence.Repositories;

internal sealed class StudentProfileRepository(VistroDbContext dbContext) : IStudentProfileRepository
{
    public async Task<StudentProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken)
    {
        return await dbContext.StudentProfiles
            .FirstOrDefaultAsync(profile => profile.UserId == userId && profile.IsActive, cancellationToken);
    }

    public async Task<StudentProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.StudentProfiles
            .FirstOrDefaultAsync(profile => profile.Id == id && profile.IsActive, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<StudentProfile> Items, int TotalCount)> SearchAvailableAsync(
        AvailableStudentSearchRequestDto request,
        CancellationToken cancellationToken)
    {
        var query = dbContext.StudentProfiles
            .AsNoTracking()
            .Where(profile =>
                profile.IsActive
                && profile.ConsentToShareProfile
                && profile.IsAvailableForWork);

        if (!string.IsNullOrWhiteSpace(request.City))
        {
            var city = request.City.Trim();
            query = query.Where(profile => profile.City == city);
        }

        if (!string.IsNullOrWhiteSpace(request.Postcode))
        {
            var postcode = request.Postcode.Trim().ToUpperInvariant();
            query = query.Where(profile => profile.Postcode == postcode);
        }

        if (!string.IsNullOrWhiteSpace(request.PreferredJobCategory))
        {
            var preferredJobCategory = request.PreferredJobCategory.Trim();
            query = query.Where(profile =>
                profile.PreferredJobCategories != null
                && profile.PreferredJobCategories.Contains(preferredJobCategory));
        }

        if (request.EmploymentPreference.HasValue)
        {
            query = query.Where(profile => profile.EmploymentPreference == request.EmploymentPreference.Value);
        }

        if (request.MaxHoursPerWeek.HasValue)
        {
            query = query.Where(profile => profile.MaxHoursPerWeek <= request.MaxHoursPerWeek.Value);
        }

        if (request.PreferredSearchRadius.HasValue)
        {
            query = query.Where(profile =>
                profile.PreferredSearchRadius.HasValue
                && profile.PreferredSearchRadius <= request.PreferredSearchRadius.Value);
        }

        if (request.VisaType.HasValue)
        {
            query = query.Where(profile => profile.VisaType == request.VisaType.Value);
        }

        query = request.SortBy.Trim().ToLowerInvariant() switch
        {
            "hourshightolow" => query.OrderByDescending(profile => profile.MaxHoursPerWeek)
                .ThenByDescending(profile => profile.CreatedAt),
            "hourslowtohigh" => query.OrderBy(profile => profile.MaxHoursPerWeek)
                .ThenByDescending(profile => profile.CreatedAt),
            "ratelowtohigh" => query.OrderBy(profile => profile.ExpectedHourlyRate ?? decimal.MaxValue)
                .ThenByDescending(profile => profile.CreatedAt),
            "ratehightolow" => query.OrderByDescending(profile => profile.ExpectedHourlyRate ?? decimal.MinValue)
                .ThenByDescending(profile => profile.CreatedAt),
            _ => query.OrderByDescending(profile => profile.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsForUserAsync(string userId, CancellationToken cancellationToken)
    {
        return await dbContext.StudentProfiles
            .AnyAsync(profile => profile.UserId == userId && profile.IsActive, cancellationToken);
    }

    public async Task AddAsync(StudentProfile profile, CancellationToken cancellationToken)
    {
        await dbContext.StudentProfiles.AddAsync(profile, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
