using FluentValidation;
using Vistro.Application.DTOs.JobApplications;
using Vistro.Domain.Enums;

namespace Vistro.Application.Validators.JobApplications;

public sealed class UpdateJobApplicationStatusDtoValidator : AbstractValidator<UpdateJobApplicationStatusDto>
{
    public UpdateJobApplicationStatusDtoValidator()
    {
        RuleFor(request => request.Status)
            .IsInEnum()
            .Must(status => status is JobApplicationStatus.Pending
                or JobApplicationStatus.Shortlisted
                or JobApplicationStatus.Accepted
                or JobApplicationStatus.Rejected)
            .WithMessage("Application status must be Pending, Shortlisted, Accepted, or Rejected.");
    }
}
