using FluentValidation;
using Vistro.Application.DTOs.JobPostings;
using Vistro.Application.Validators.ShopOwners;

namespace Vistro.Application.Validators.JobPostings;

public sealed class UpdateJobPostingDtoValidator : AbstractValidator<UpdateJobPostingDto>
{
    public UpdateJobPostingDtoValidator()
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
        RuleFor(request => request.StartDate).NotEmpty();
        RuleFor(request => request.ExpiryDate)
            .NotEmpty()
            .GreaterThan(request => request.StartDate);
        RuleFor(request => request.Status).IsInEnum();
    }
}
