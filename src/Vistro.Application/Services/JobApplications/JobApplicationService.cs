using AutoMapper;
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
    IMapper mapper,
    IValidator<ApplyJobApplicationDto> applyValidator,
    IValidator<UpdateJobApplicationStatusDto> updateStatusValidator,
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
            Status = JobApplicationStatus.Pending,
            AppliedAt = DateTime.UtcNow,
            IsActive = true
        };

        await jobApplicationRepository.AddAsync(application, cancellationToken);
        await notificationService.CreateAsync(
            userId,
            "Application submitted",
            $"Your application for {jobPosting.JobTitle} was submitted.",
            "JobApplicationSubmitted",
            cancellationToken);
        await notificationService.CreateAsync(
            jobPosting.ShopOwnerProfile.UserId,
            "New job application",
            $"{studentProfile.FullName} applied for {jobPosting.JobTitle}.",
            "EmployerReceivedApplication",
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

        return mapper.Map<JobApplicationResponseDto>(created);
    }

    public async Task<IReadOnlyCollection<JobApplicationResponseDto>> GetMyAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var studentProfile = await GetRequiredStudentProfileAsync(userId, cancellationToken);
        var applications = await jobApplicationRepository.GetByStudentProfileIdAsync(studentProfile.Id, cancellationToken);

        return mapper.Map<IReadOnlyCollection<JobApplicationResponseDto>>(applications);
    }

    public async Task<IReadOnlyCollection<JobApplicationResponseDto>> GetEmployerApplicationsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var shopOwnerProfile = await GetRequiredShopOwnerProfileAsync(userId, cancellationToken);
        var applications = await jobApplicationRepository.GetByShopOwnerProfileIdAsync(shopOwnerProfile.Id, cancellationToken);

        return mapper.Map<IReadOnlyCollection<JobApplicationResponseDto>>(applications);
    }

    public async Task<JobApplicationResponseDto> UpdateStatusAsync(
        string userId,
        Guid id,
        UpdateJobApplicationStatusDto request,
        CancellationToken cancellationToken)
    {
        await updateStatusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var shopOwnerProfile = await GetRequiredShopOwnerProfileAsync(userId, cancellationToken);
        var application = await jobApplicationRepository.GetActiveByIdForShopOwnerAsync(
                id,
                shopOwnerProfile.Id,
                cancellationToken)
            ?? throw new InvalidOperationException("Job application was not found.");

        if (application.Status == JobApplicationStatus.Withdrawn)
        {
            throw new InvalidOperationException("Withdrawn applications cannot be updated by the employer.");
        }

        application.Status = request.Status;
        application.UpdatedAt = DateTime.UtcNow;

        await notificationService.CreateAsync(
            application.StudentProfile.UserId,
            request.Status == JobApplicationStatus.Accepted ? "Application accepted" : "Application updated",
            $"Your application for {application.JobPosting.JobTitle} was {request.Status.ToString().ToLowerInvariant()}.",
            request.Status == JobApplicationStatus.Accepted ? "ApplicationAccepted" : "ApplicationRejected",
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

        return mapper.Map<JobApplicationResponseDto>(application);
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

        await jobApplicationRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<JobApplicationResponseDto>(application);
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
}
