namespace Vistro.Application.Interfaces.Security;

public interface ISensitiveDataProtector
{
    string? Protect(string? value);
}
