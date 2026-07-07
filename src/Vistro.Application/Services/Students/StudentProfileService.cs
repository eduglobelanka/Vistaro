using AutoMapper;
using FluentValidation;
using Vistro.Application.DTOs.Students;
using Vistro.Application.Interfaces.Security;
using Vistro.Application.Interfaces.Students;
using Vistro.Domain.Entities;

namespace Vistro.Application.Services.Students;

public sealed class StudentProfileService(
    IStudentProfileRepository studentProfileRepository,
    IMapper mapper,
    IValidator<RegisterStudentDto> registerValidator,
    IValidator<UpdateStudentProfileDto> updateProfileValidator,
    ISensitiveDataProtector sensitiveDataProtector)
    : IStudentProfileService
{
    public async Task<StudentProfileResponseDto> CreateProfileAsync(
        string userId,
        RegisterStudentDto request,
        CancellationToken cancellationToken)
    {
        await registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (await studentProfileRepository.ExistsForUserAsync(userId, cancellationToken))
        {
            throw new InvalidOperationException("Student profile already exists.");
        }

        var profile = new StudentProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            UniversityName = request.UniversityName.Trim(),
            City = request.City.Trim(),
            Postcode = request.Postcode.Trim().ToUpperInvariant(),
            VisaType = request.VisaType,
            EmploymentPreference = request.EmploymentPreference,
            RightToWorkShareCode = sensitiveDataProtector.Protect(request.RightToWorkShareCode),
            DateOfBirth = request.DateOfBirth,
            MaxHoursPerWeek = request.MaxHoursPerWeek,
            ConsentToShareProfile = request.ConsentToShareProfile,
            IsAvailableForWork = request.IsAvailableForWork,
            PreferredJobCategories = NormalizeOptional(request.PreferredJobCategories),
            PreferredSearchRadius = request.PreferredSearchRadius,
            ExpectedHourlyRate = request.ExpectedHourlyRate,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await studentProfileRepository.AddAsync(profile, cancellationToken);
        await studentProfileRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<StudentProfileResponseDto>(profile);
    }

    public async Task<StudentProfileResponseDto?> GetProfileForStudentAsync(string userId, CancellationToken cancellationToken)
    {
        var profile = await studentProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        return profile is null ? null : mapper.Map<StudentProfileResponseDto>(profile);
    }

    public async Task<StudentProfileResponseDto?> GetProfileByIdForAdminAsync(Guid profileId, CancellationToken cancellationToken)
    {
        var profile = await studentProfileRepository.GetByIdAsync(profileId, cancellationToken);
        return profile is null ? null : mapper.Map<StudentProfileResponseDto>(profile);
    }

    public async Task<StudentProfileResponseDto> UpdateProfileAsync(
        string userId,
        UpdateStudentProfileDto request,
        CancellationToken cancellationToken)
    {
        await updateProfileValidator.ValidateAndThrowAsync(request, cancellationToken);

        var profile = await GetRequiredProfileAsync(userId, cancellationToken);

        profile.FullName = request.FullName.Trim();
        profile.Email = request.Email.Trim();
        profile.PhoneNumber = request.PhoneNumber.Trim();
        profile.UniversityName = request.UniversityName.Trim();
        profile.City = request.City.Trim();
        profile.Postcode = request.Postcode.Trim().ToUpperInvariant();
        profile.VisaType = request.VisaType;
        profile.EmploymentPreference = request.EmploymentPreference;
        profile.RightToWorkShareCode = sensitiveDataProtector.Protect(request.RightToWorkShareCode);
        profile.DateOfBirth = request.DateOfBirth;
        profile.MaxHoursPerWeek = request.MaxHoursPerWeek;
        profile.ConsentToShareProfile = request.ConsentToShareProfile;
        profile.IsAvailableForWork = request.IsAvailableForWork;
        profile.PreferredJobCategories = NormalizeOptional(request.PreferredJobCategories);
        profile.PreferredSearchRadius = request.PreferredSearchRadius;
        profile.ExpectedHourlyRate = request.ExpectedHourlyRate;
        profile.UpdatedAt = DateTime.UtcNow;

        await studentProfileRepository.SaveChangesAsync(cancellationToken);
        return mapper.Map<StudentProfileResponseDto>(profile);
    }

    public async Task DeleteProfileAsync(string userId, CancellationToken cancellationToken)
    {
        var profile = await GetRequiredProfileAsync(userId, cancellationToken);
        profile.IsActive = false;
        profile.UpdatedAt = DateTime.UtcNow;

        await studentProfileRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<StudentProfile> GetRequiredProfileAsync(string userId, CancellationToken cancellationToken)
    {
        return await studentProfileRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("Student profile was not found.");
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
