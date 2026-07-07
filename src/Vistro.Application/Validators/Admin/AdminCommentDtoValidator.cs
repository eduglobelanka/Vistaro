using FluentValidation;
using Vistro.Application.DTOs.Admin;

namespace Vistro.Application.Validators.Admin;

public sealed class AdminCommentDtoValidator : AbstractValidator<AdminCommentDto>
{
    public AdminCommentDtoValidator()
    {
        RuleFor(request => request.AdminComment).MaximumLength(1000);
    }
}
