using FluentValidation;
using Vistro.Application.DTOs.Messages;
using Vistro.Domain.Enums;

namespace Vistro.Application.Validators.Messages;

public sealed class SendMessageDtoValidator : AbstractValidator<SendMessageDto>
{
    public SendMessageDtoValidator()
    {
        RuleFor(request => request.JobApplicationId).NotEmpty();
        RuleFor(request => request.StudentProfileId).NotEmpty();
        RuleFor(request => request.ShopOwnerProfileId).NotEmpty().When(request => request.ShopOwnerProfileId.HasValue);
        RuleFor(request => request.RelatedJobPostingId).NotEmpty().When(request => request.RelatedJobPostingId.HasValue);
        RuleFor(request => request.MessageText).NotEmpty().MaximumLength(2000);
        RuleFor(request => request.MessageType).IsInEnum();
        RuleFor(request => request.RelatedJobPostingId)
            .NotNull()
            .When(request => request.MessageType == MessageType.JobInvitation)
            .WithMessage("RelatedJobPostingId is required for job invitations.");
    }
}
