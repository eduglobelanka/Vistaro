using FluentValidation;
using Vistro.Application.DTOs.Students;

namespace Vistro.Application.Validators.Students;

public sealed class AvailableStudentSearchRequestDtoValidator : AbstractValidator<AvailableStudentSearchRequestDto>
{
    private static readonly string[] AllowedSortOptions =
    [
        "newest",
        "hoursHighToLow",
        "hoursLowToHigh",
        "rateLowToHigh",
        "rateHighToLow"
    ];

    public AvailableStudentSearchRequestDtoValidator()
    {
        RuleFor(request => request.City).MaximumLength(100);
        RuleFor(request => request.Postcode!)
            .UkPostcode()
            .When(request => !string.IsNullOrWhiteSpace(request.Postcode));
        RuleFor(request => request.PreferredJobCategory).MaximumLength(100);
        RuleFor(request => request.EmploymentPreference).IsInEnum();
        RuleFor(request => request.MaxHoursPerWeek).InclusiveBetween(1, 48).When(request => request.MaxHoursPerWeek.HasValue);
        RuleFor(request => request.PreferredSearchRadius).InclusiveBetween(1, 100).When(request => request.PreferredSearchRadius.HasValue);
        RuleFor(request => request.VisaType).IsInEnum();
        RuleFor(request => request.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).InclusiveBetween(1, 100);
        RuleFor(request => request.SortBy)
            .NotEmpty()
            .Must(sortBy => AllowedSortOptions.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy must be newest, hoursHighToLow, hoursLowToHigh, rateLowToHigh, or rateHighToLow.");
    }
}
