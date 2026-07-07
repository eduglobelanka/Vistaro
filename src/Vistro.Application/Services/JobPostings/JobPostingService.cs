using AutoMapper;
using FluentValidation;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Interfaces.AuditLogs;
using Vistro.Application.Interfaces.JobPostings;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Domain.Entities;
using Vistro.Domain.Enums;

namespace Vistro.Application.Services.JobPostings;

public sealed class JobPostingService(
    IJobPostingRepository jobPostingRepository,
    IShopOwnerProfileRepository shopOwnerProfileRepository,
    IMapper mapper,
    IValidator<CreateJobPostingDto> createValidator,
    IValidator<UpdateJobPostingDto> updateValidator,
    IAuditLogService auditLogService)
    : IJobPostingService
{
    public async Task<JobPostingResponseDto> CreateAsync(
        string userId,
        CreateJobPostingDto request,
        CancellationToken cancellationToken)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        EnsureVerifiedProfile(profile);

        var jobPosting = new JobPosting
        {
            Id = Guid.NewGuid(),
            ShopOwnerProfileId = profile.Id,
            JobTitle = request.JobTitle.Trim(),
            Description = request.Description.Trim(),
            JobCategory = request.JobCategory.Trim(),
            EmploymentType = request.EmploymentType,
            ContractType = request.ContractType,
            SalaryType = request.SalaryType,
            SalaryAmount = request.SalaryAmount,
            HoursPerWeek = request.HoursPerWeek,
            Location = request.Location.Trim(),
            City = request.City.Trim(),
            Postcode = request.Postcode.Trim().ToUpperInvariant(),
            StartDate = request.StartDate,
            ExpiryDate = request.ExpiryDate,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await jobPostingRepository.AddAsync(jobPosting, cancellationToken);
        await auditLogService.LogAsync(
            userId,
            "JobCreated",
            nameof(JobPosting),
            jobPosting.Id.ToString(),
            $"Job '{jobPosting.JobTitle}' was created.",
            null,
            cancellationToken);
        await jobPostingRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<JobPostingResponseDto>(jobPosting);
    }

    public async Task<IReadOnlyCollection<JobPostingResponseDto>> GetMyAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var jobPostings = await jobPostingRepository.GetByShopOwnerProfileIdAsync(profile.Id, cancellationToken);

        return mapper.Map<IReadOnlyCollection<JobPostingResponseDto>>(jobPostings);
    }

    public async Task<JobPostingResponseDto?> GetByIdAsync(
        string userId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var jobPosting = await jobPostingRepository.GetActiveByIdAsync(id, profile.Id, cancellationToken);

        return jobPosting is null ? null : mapper.Map<JobPostingResponseDto>(jobPosting);
    }

    public async Task<JobPostingResponseDto> UpdateAsync(
        string userId,
        Guid id,
        UpdateJobPostingDto request,
        CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var jobPosting = await jobPostingRepository.GetActiveByIdAsync(id, profile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Job posting was not found.");

        if (request.Status == JobPostingStatus.Published)
        {
            EnsureVerifiedProfile(profile);
        }

        jobPosting.JobTitle = request.JobTitle.Trim();
        jobPosting.Description = request.Description.Trim();
        jobPosting.JobCategory = request.JobCategory.Trim();
        jobPosting.EmploymentType = request.EmploymentType;
        jobPosting.ContractType = request.ContractType;
        jobPosting.SalaryType = request.SalaryType;
        jobPosting.SalaryAmount = request.SalaryAmount;
        jobPosting.HoursPerWeek = request.HoursPerWeek;
        jobPosting.Location = request.Location.Trim();
        jobPosting.City = request.City.Trim();
        jobPosting.Postcode = request.Postcode.Trim().ToUpperInvariant();
        jobPosting.StartDate = request.StartDate;
        jobPosting.ExpiryDate = request.ExpiryDate;
        jobPosting.Status = request.Status;
        jobPosting.UpdatedAt = DateTime.UtcNow;

        await auditLogService.LogAsync(
            userId,
            "JobUpdated",
            nameof(JobPosting),
            jobPosting.Id.ToString(),
            $"Job '{jobPosting.JobTitle}' was updated.",
            null,
            cancellationToken);
        await jobPostingRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<JobPostingResponseDto>(jobPosting);
    }

    public async Task DeleteAsync(string userId, Guid id, CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        var jobPosting = await jobPostingRepository.GetActiveByIdAsync(id, profile.Id, cancellationToken)
            ?? throw new InvalidOperationException("Job posting was not found.");

        jobPosting.IsActive = false;
        jobPosting.UpdatedAt = DateTime.UtcNow;

        await auditLogService.LogAsync(
            userId,
            "JobDeleted",
            nameof(JobPosting),
            jobPosting.Id.ToString(),
            $"Job '{jobPosting.JobTitle}' was deactivated.",
            null,
            cancellationToken);
        await jobPostingRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<ShopOwnerProfile> GetRequiredProfileAsync(string userId, CancellationToken cancellationToken)
    {
        return await shopOwnerProfileRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Shop owner profile was not found.");
    }

    private static void EnsureVerifiedProfile(ShopOwnerProfile profile)
    {
        if (profile.BusinessVerificationStatus != BusinessVerificationStatus.Approved)
        {
            throw new InvalidOperationException("Only verified shop owners can create or publish job postings.");
        }
    }
}
