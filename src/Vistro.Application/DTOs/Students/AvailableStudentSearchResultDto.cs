using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Students;

public sealed class AvailableStudentSearchResultDto
{
    public Guid StudentProfileId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string UniversityName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public EmploymentPreference EmploymentPreference { get; init; }
    public int MaxHoursPerWeek { get; init; }
    public string? PreferredJobCategories { get; init; }
    public decimal? ExpectedHourlyRate { get; init; }
    public bool IsAvailableForWork { get; init; }
}
