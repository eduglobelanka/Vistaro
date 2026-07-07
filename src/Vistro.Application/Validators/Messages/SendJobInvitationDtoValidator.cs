using FluentValidation;
using Vistro.Application.DTOs.Messages;

namespace Vistro.Application.Validators.Messages;

public sealed class SendJobInvitationDtoValidator : AbstractValidator<SendJobInvitationDto>
{
    public SendJobInvitationDtoValidator()
    {
        RuleFor(request => request.StudentProfileId).NotEmpty();
        RuleFor(request => request.JobPostingId).NotEmpty();
        RuleFor(request => request.MessageText).NotEmpty().MaximumLength(2000);
    }
}
