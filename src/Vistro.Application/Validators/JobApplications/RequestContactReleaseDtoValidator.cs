using FluentValidation;
using Vistro.Application.DTOs.JobApplications;

namespace Vistro.Application.Validators.JobApplications;

public sealed class RequestContactReleaseDtoValidator : AbstractValidator<RequestContactReleaseDto>
{
    public RequestContactReleaseDtoValidator()
    {
        RuleFor(request => request.Reason).NotEmpty().MaximumLength(1000);
    }
}
