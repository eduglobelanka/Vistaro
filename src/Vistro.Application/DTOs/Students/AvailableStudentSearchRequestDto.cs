using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.Students;

public sealed class AvailableStudentSearchRequestDto
{
    public string? City { get; init; }
    public string? Postcode { get; init; }
    public string? PreferredJobCategory { get; init; }
    public EmploymentPreference? EmploymentPreference { get; init; }
    public int? MaxHoursPerWeek { get; init; }
    public int? PreferredSearchRadius { get; init; }
    public VisaType? VisaType { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string SortBy { get; init; } = "newest";
}
