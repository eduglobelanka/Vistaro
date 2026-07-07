using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Students;

public sealed class UpdateStudentProfileDto
{
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string UniversityName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public VisaType VisaType { get; init; }
    public EmploymentPreference EmploymentPreference { get; init; }
    public string? RightToWorkShareCode { get; init; }
    public DateOnly DateOfBirth { get; init; }
    public int MaxHoursPerWeek { get; init; }
    public bool ConsentToShareProfile { get; init; }
    public bool IsAvailableForWork { get; init; }
    public string? PreferredJobCategories { get; init; }
    public int? PreferredSearchRadius { get; init; }
    public decimal? ExpectedHourlyRate { get; init; }
}
