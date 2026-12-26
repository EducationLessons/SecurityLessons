using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace RefreshTokens.Api;

public static class AccessTokens
{
    private static readonly SymmetricSecurityKey Key = new(RandomNumberGenerator.GetBytes(32));

    public static readonly TokenValidationParameters ValidationParameters = new()
    {
        ValidIssuer = "shop",
        ValidAudience = "orders-api",
        IssuerSigningKey = Key,
        NameClaimType = "name",
        ClockSkew = TimeSpan.Zero // so that you can see the exact end; keep a few seconds in a real app
    };

    // 1- The access token lives only 20 seconds here, so that you can watch it expire. 5 to 15 minutes is usual.
    public static string Create(string user) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "shop",
        Audience = "orders-api",
        Expires = DateTime.UtcNow.AddSeconds(20),
        Subject = new ClaimsIdentity([new Claim("name", user), new Claim("jti", Guid.NewGuid().ToString("N"))]),
        SigningCredentials = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256)
    });
}

// The ids of access tokens that must not work any more. Entries can go when the token has expired.
public class RevokedAccessTokens
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> _ids = new();

    public void Add(string id) => _ids[id] = true;
    public bool Contains(string id) => _ids.ContainsKey(id);
}
