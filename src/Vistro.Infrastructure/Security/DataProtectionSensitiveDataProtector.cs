using Microsoft.AspNetCore.DataProtection;
using Vistro.Application.Interfaces.Security;

namespace Vistro.Infrastructure.Security;

internal sealed class DataProtectionSensitiveDataProtector(IDataProtectionProvider dataProtectionProvider)
    : ISensitiveDataProtector
{
    private readonly IDataProtector _protector = dataProtectionProvider.CreateProtector("Vistro.Sensitive.Student");

    public string? Protect(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : _protector.Protect(value.Trim());
    }
}
