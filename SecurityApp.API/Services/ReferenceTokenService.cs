using SecurityApp.API.Models;
using System.Security.Cryptography;

namespace SecurityApp.API.Services;

public interface IReferenceTokenService
{
    string GenerateAccessToken();
    string GenerateRefreshToken();
}

public class ReferenceTokenService : IReferenceTokenService
{
    public string GenerateAccessToken()
    {
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes).Replace("+", "-").Replace("/", "_").Replace("=", "");
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
