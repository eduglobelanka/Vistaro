using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.JobPostings;

public sealed class JobSearchResultDto
{
    public Guid Id { get; init; }
    public string JobTitle { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string JobCategory { get; init; } = string.Empty;
    public EmploymentType EmploymentType { get; init; }
    public ContractType ContractType { get; init; }
    public SalaryType SalaryType { get; init; }
    public decimal SalaryAmount { get; init; }
    public decimal HoursPerWeek { get; init; }
    public string Location { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Postcode { get; init; } = string.Empty;
    public DateOnly StartDate { get; init; }
    public DateOnly ExpiryDate { get; init; }
    public DateTime CreatedAt { get; init; }
    public string ShopName { get; init; } = string.Empty;
    public string BusinessType { get; init; } = string.Empty;
    public string ShopCity { get; init; } = string.Empty;
    public string ShopPostcode { get; init; } = string.Empty;
}
