using FluentValidation;
using Vistro.Application.DTOs.Admin;

namespace Vistro.Application.Validators.Admin;

public sealed class AdminQueryDtoValidator : AbstractValidator<AdminQueryDto>
{
    public AdminQueryDtoValidator()
    {
        RuleFor(query => query.Search).MaximumLength(200);
        RuleFor(query => query.Status).MaximumLength(50);
        RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}
