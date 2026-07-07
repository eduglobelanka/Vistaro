using System.Text.RegularExpressions;
using FluentValidation;

namespace Vistro.Application.Validators.Students;

internal static partial class StudentValidationRules
{
    public static IRuleBuilderOptions<T, string> UkPostcode<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .MaximumLength(12)
            .Must(postcode => UkPostcodeRegex().IsMatch(postcode.Trim()))
            .WithMessage("Postcode must be a valid UK postcode.");
    }

    public static IRuleBuilderOptions<T, string?> RightToWorkShareCode<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .MaximumLength(32)
            .Matches("^[A-Za-z0-9]{9,32}$")
            .When(value => !string.IsNullOrWhiteSpace(value?.ToString()))
            .WithMessage("Right-to-work share code must contain 9 to 32 letters or numbers.");
    }

    public static IRuleBuilderOptions<T, DateOnly> ValidDateOfBirth<T>(this IRuleBuilder<T, DateOnly> ruleBuilder)
    {
        return ruleBuilder
            .Must(dateOfBirth => dateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16)))
            .WithMessage("Student must be at least 16 years old.")
            .Must(dateOfBirth => dateOfBirth >= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-100)))
            .WithMessage("Date of birth is not valid.");
    }

    [GeneratedRegex(@"^([A-Z]{1,2}\d[A-Z\d]?\s*\d[A-Z]{2}|GIR\s*0AA)$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex UkPostcodeRegex();
}
