using FluentValidation;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Validators.ShopOwners;

namespace Vistro.Application.Validators.JobPostings;

public sealed class JobSearchRequestDtoValidator : AbstractValidator<JobSearchRequestDto>
{
    private static readonly string[] AllowedSortOptions =
    [
        "newest",
        "salaryHighToLow",
        "salaryLowToHigh"
    ];

    public JobSearchRequestDtoValidator()
    {
        RuleFor(request => request.Keyword).MaximumLength(200);
        RuleFor(request => request.JobCategory).MaximumLength(100);
        RuleFor(request => request.EmploymentType).IsInEnum();
        RuleFor(request => request.ContractType).IsInEnum();
        RuleFor(request => request.City).MaximumLength(100);
        RuleFor(request => request.Postcode!)
            .UkPostcode()
            .When(request => !string.IsNullOrWhiteSpace(request.Postcode));
        RuleFor(request => request.MinSalary).GreaterThanOrEqualTo(0).When(request => request.MinSalary.HasValue);
        RuleFor(request => request.MaxSalary).GreaterThanOrEqualTo(0).When(request => request.MaxSalary.HasValue);
        RuleFor(request => request)
            .Must(request => !request.MinSalary.HasValue || !request.MaxSalary.HasValue || request.MinSalary <= request.MaxSalary)
            .WithMessage("MinSalary must be less than or equal to MaxSalary.");
        RuleFor(request => request.HoursPerWeek)
            .GreaterThan(0)
            .LessThanOrEqualTo(168)
            .When(request => request.HoursPerWeek.HasValue);
        RuleFor(request => request.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).InclusiveBetween(1, 100);
        RuleFor(request => request.SortBy)
            .NotEmpty()
            .Must(sortBy => AllowedSortOptions.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy must be newest, salaryHighToLow, or salaryLowToHigh.");
    }
}
