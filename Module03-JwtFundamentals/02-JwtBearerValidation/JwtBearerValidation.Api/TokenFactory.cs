using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JwtBearerValidation.Api;

// In a real system a separate login server creates the tokens. Here the API does it, so that you can break them.
public static class TokenFactory
{
    public const string Issuer = "https://auth.shop.example";
    public const string Audience = "orders-api";
    public static readonly SymmetricSecurityKey SigningKey = new(RandomNumberGenerator.GetBytes(32));

    // 4- Each kind breaks one rule.
    public static string Create(string kind)
    {
        var expires = kind == "expired" ? DateTime.UtcNow.AddMinutes(-2) : DateTime.UtcNow.AddMinutes(10);
        var key = kind == "wrong-key" ? new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)) : SigningKey;

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = kind == "wrong-issuer" ? "https://evil.example" : Issuer,
            Audience = kind == "wrong-audience" ? "payments-api" : Audience,
            NotBefore = expires.AddMinutes(-10),
            Expires = expires,
            Subject = new ClaimsIdentity([new Claim("sub", "42"), new Claim("name", "Ali"), new Claim("role", "customer")]),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
    }
}
