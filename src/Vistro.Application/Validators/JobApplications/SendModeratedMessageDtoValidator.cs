using FluentValidation;
using Vistro.Application.DTOs.JobApplications;

namespace Vistro.Application.Validators.JobApplications;

public sealed class SendModeratedMessageDtoValidator : AbstractValidator<SendModeratedMessageDto>
{
    public SendModeratedMessageDtoValidator()
    {
        RuleFor(request => request.JobApplicationId).NotEmpty();
        RuleFor(request => request.MessageText).NotEmpty().MaximumLength(2000);
    }
}
