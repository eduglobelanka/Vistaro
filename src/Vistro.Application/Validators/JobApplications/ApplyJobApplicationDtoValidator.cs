using FluentValidation;
using Vistro.Application.DTOs.JobApplications;

namespace Vistro.Application.Validators.JobApplications;

public sealed class ApplyJobApplicationDtoValidator : AbstractValidator<ApplyJobApplicationDto>
{
    public ApplyJobApplicationDtoValidator()
    {
        RuleFor(request => request.CoverMessage).MaximumLength(1000);
    }
}
