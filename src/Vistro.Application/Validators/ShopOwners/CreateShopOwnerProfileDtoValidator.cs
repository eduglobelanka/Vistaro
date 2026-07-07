using FluentValidation;
using Vistro.Application.DTOs.ShopOwners;

namespace Vistro.Application.Validators.ShopOwners;

public sealed class CreateShopOwnerProfileDtoValidator : AbstractValidator<CreateShopOwnerProfileDto>
{
    public CreateShopOwnerProfileDtoValidator()
    {
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(request => request.PhoneNumber).NotEmpty().Matches(@"^\+?[0-9\s\-()]{10,20}$");
        RuleFor(request => request.ShopName).NotEmpty().MaximumLength(200);
        RuleFor(request => request.BusinessType).NotEmpty().MaximumLength(100);
        RuleFor(request => request.ShopAddress).NotEmpty().MaximumLength(300);
        RuleFor(request => request.City).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Postcode).UkPostcode();
        RuleFor(request => request.PremisesLicenceNumber).MaximumLength(100);
        RuleFor(request => request.ConsentToFollowUkEmploymentLaw).Equal(true);
    }
}
