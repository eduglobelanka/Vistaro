using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.JobPostings;

public sealed class JobSearchRequestDto
{
    public string? Keyword { get; init; }
    public string? JobCategory { get; init; }
    public EmploymentType? EmploymentType { get; init; }
    public ContractType? ContractType { get; init; }
    public string? City { get; init; }
    public string? Postcode { get; init; }
    public decimal? MinSalary { get; init; }
    public decimal? MaxSalary { get; init; }
    public decimal? HoursPerWeek { get; init; }
    public DateOnly? StartDate { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string SortBy { get; init; } = "newest";
}
