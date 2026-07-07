using FluentValidation;
using Vistro.Application.DTOs.Messages;
using Vistro.Domain.Enums;

namespace Vistro.Application.Validators.Messages;

public sealed class UpdateInvitationStatusDtoValidator : AbstractValidator<UpdateInvitationStatusDto>
{
    public UpdateInvitationStatusDtoValidator()
    {
        RuleFor(request => request.InvitationStatus)
            .IsInEnum()
            .Must(status => status is InvitationStatus.Accepted or InvitationStatus.Declined)
            .WithMessage("InvitationStatus must be Accepted or Declined.");
    }
}
