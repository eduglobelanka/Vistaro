using System.Security.Cryptography;
using System.Text;

namespace Vistro.Infrastructure.Identity;

internal static class RefreshTokenHasher
{
    public static string Hash(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
