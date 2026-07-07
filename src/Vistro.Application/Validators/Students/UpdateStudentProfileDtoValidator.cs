using FluentValidation;
using Vistro.Application.DTOs.Students;

namespace Vistro.Application.Validators.Students;

public sealed class UpdateStudentProfileDtoValidator : AbstractValidator<UpdateStudentProfileDto>
{
    public UpdateStudentProfileDtoValidator()
    {
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(request => request.PhoneNumber).NotEmpty().Matches(@"^\+?[0-9\s\-()]{10,20}$");
        RuleFor(request => request.UniversityName).NotEmpty().MaximumLength(200);
        RuleFor(request => request.City).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Postcode).UkPostcode();
        RuleFor(request => request.VisaType).IsInEnum();
        RuleFor(request => request.EmploymentPreference).IsInEnum();
        RuleFor(request => request.RightToWorkShareCode).RightToWorkShareCode();
        RuleFor(request => request.DateOfBirth).ValidDateOfBirth();
        RuleFor(request => request.MaxHoursPerWeek).InclusiveBetween(1, 48);
        RuleFor(request => request.ConsentToShareProfile).Equal(true);
        RuleFor(request => request.PreferredJobCategories).MaximumLength(500);
        RuleFor(request => request.PreferredSearchRadius).InclusiveBetween(1, 100).When(request => request.PreferredSearchRadius.HasValue);
        RuleFor(request => request.ExpectedHourlyRate).InclusiveBetween(0m, 200m).When(request => request.ExpectedHourlyRate.HasValue);
    }
}
