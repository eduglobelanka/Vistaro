using FluentValidation;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Validators.ShopOwners;
using Vistro.Domain.Enums;

namespace Vistro.Application.Validators.JobPostings;

public sealed class CreateJobPostingDtoValidator : AbstractValidator<CreateJobPostingDto>
{
    public CreateJobPostingDtoValidator()
    {
        RuleFor(request => request.JobTitle).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Description).NotEmpty().MaximumLength(4000);
        RuleFor(request => request.JobCategory).NotEmpty().MaximumLength(100);
        RuleFor(request => request.EmploymentType).IsInEnum();
        RuleFor(request => request.ContractType).IsInEnum();
        RuleFor(request => request.SalaryType).IsInEnum();
        RuleFor(request => request.SalaryAmount).GreaterThan(0);
        RuleFor(request => request.HoursPerWeek).GreaterThan(0).LessThanOrEqualTo(168);
        RuleFor(request => request.Location).NotEmpty().MaximumLength(300);
        RuleFor(request => request.City).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Postcode).UkPostcode();
        RuleFor(request => request.StartDate)
            .NotEmpty()
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.Date));
        RuleFor(request => request.ExpiryDate)
            .NotEmpty()
            .GreaterThan(request => request.StartDate);
        RuleFor(request => request.Status)
            .IsInEnum()
            .Must(status => status is JobPostingStatus.Draft or JobPostingStatus.Published)
            .WithMessage("Job posting status must be Draft or Published when creating a job posting.");
    }
}
