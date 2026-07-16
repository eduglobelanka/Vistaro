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
            .Must(status => status is JobApplicationStatus.Shortlisted
                or JobApplicationStatus.InterviewRequested
                or JobApplicationStatus.OfferPending
                or JobApplicationStatus.RejectedByEmployer)
            .WithMessage("Application status must be Shortlisted, InterviewRequested, OfferPending, or RejectedByEmployer.");
        RuleFor(request => request.Comment).MaximumLength(1000);
    }
}
