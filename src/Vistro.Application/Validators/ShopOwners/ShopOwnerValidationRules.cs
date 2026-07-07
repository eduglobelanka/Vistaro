using System.Text.RegularExpressions;
using FluentValidation;

namespace Vistro.Application.Validators.ShopOwners;

internal static partial class ShopOwnerValidationRules
{
    public static IRuleBuilderOptions<T, string> UkPostcode<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .MaximumLength(12)
            .Must(postcode => UkPostcodeRegex().IsMatch(postcode.Trim()))
            .WithMessage("Postcode must be a valid UK postcode.");
    }

    [GeneratedRegex(@"^([A-Z]{1,2}\d[A-Z\d]?\s*\d[A-Z]{2}|GIR\s*0AA)$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex UkPostcodeRegex();
}
