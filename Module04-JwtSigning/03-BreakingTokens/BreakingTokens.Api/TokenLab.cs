using System.Buffers.Text;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BreakingTokens.Api;

public static class TokenLab
{
    private static readonly JsonWebTokenHandler Handler = new();
    private static readonly SymmetricSecurityKey Secret = new(RandomNumberGenerator.GetBytes(32));
    private static readonly RSA KeyPair = RSA.Create(2048);

    public static async Task<object> RunAsync(string algorithm)
    {
        // 4- HS256 signs and checks with one secret. RS256 signs with the private key and checks with the public one.
        var isHmac = algorithm == "HS256";
        SecurityKey signingKey = isHmac ? Secret : new RsaSecurityKey(KeyPair);
        SecurityKey checkingKey = isHmac ? Secret : new RsaSecurityKey(KeyPair.ExportParameters(includePrivateParameters: false));

        // 5- The good token and its broken copies.
        var good = Issue(signingKey, algorithm);
        var parts = good.Split('.');
        var tokens = new Dictionary<string, string>
        {
            ["good token"] = good,
            ["role changed to admin"] = $"{parts[0]}.{Encode(Decode(parts[1]).Replace("customer", "admin"))}.{parts[2]}",
            ["signature removed"] = $"{parts[0]}.{parts[1]}.",
            ["alg set to none"] = $"{Encode("""{"alg":"none","typ":"JWT"}""")}.{parts[1]}.",
            ["signed with another key"] = Issue(isHmac
                ? new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32))
                : new RsaSecurityKey(RSA.Create(2048)), algorithm),
            ["expired an hour ago"] = Issue(signingKey, algorithm, DateTime.UtcNow.AddHours(-1)),
            // The public key is known to everybody. Here the attacker uses it as if it were an HS256 secret.
            ["public key used as HS256 secret"] = Issue(
                new SymmetricSecurityKey(KeyPair.ExportSubjectPublicKeyInfo()), "HS256")
        };

        // 6- Check every token with the same rules.
        var results = new Dictionary<string, string>();
        foreach (var (name, token) in tokens)
        {
            var result = await Handler.ValidateTokenAsync(token, new TokenValidationParameters
            {
                ValidIssuer = "lab",
                ValidAudience = "lab",
                IssuerSigningKey = checkingKey,
                ValidAlgorithms = [algorithm]
            });
            results[name] = result.IsValid ? "accepted" : $"rejected: {result.Exception.GetType().Name}";
        }

        return results;
    }

    private static string Issue(SecurityKey key, string algorithm, DateTime? expires = null)
    {
        var end = expires ?? DateTime.UtcNow.AddMinutes(10);
        return Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "lab",
            Audience = "lab",
            NotBefore = end.AddMinutes(-10),
            Expires = end,
            Subject = new ClaimsIdentity([new Claim("name", "Ali"), new Claim("role", "customer")]),
            SigningCredentials = new SigningCredentials(key, algorithm)
        });
    }

    private static string Decode(string part) => Encoding.UTF8.GetString(Base64Url.DecodeFromChars(part));
    private static string Encode(string json) => Base64Url.EncodeToString(Encoding.UTF8.GetBytes(json));
}
