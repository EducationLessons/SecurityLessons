using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SigningAlgorithms.Api;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddSingleton<KeyStore>();
var app = builder.Build();
app.MapDefaultEndpoints();

// 5- The login server signs. It uses the secret (HS256) or the private key (RS256, ES256).
app.MapPost("/login-server/{algorithm}", (string algorithm, KeyStore keys) =>
{
    var token = CreateToken(algorithm, algorithm switch
    {
        SecurityAlgorithms.HmacSha256 => keys.Hmac(),
        SecurityAlgorithms.RsaSha256 => new RsaSecurityKey(keys.RsaPrivate()),
        _ => new ECDsaSecurityKey(keys.EcPrivate())
    }, name: "Ali");

    return new { Token = token, SignatureCharacters = token.Split('.')[2].Length };
});

// 6- The orders API verifies. It has the same secret (HS256) or only the public key (RS256, ES256).
app.MapPost("/orders-api/{algorithm}", async (string algorithm, TokenRequest request, KeyStore keys) =>
{
    SecurityKey key = algorithm == SecurityAlgorithms.HmacSha256 ? keys.Hmac() : keys.PublicOnly(algorithm);

    var result = await new JsonWebTokenHandler().ValidateTokenAsync(request.Token, new TokenValidationParameters
    {
        ValidIssuer = "login-server",
        ValidAudience = "orders-api",
        IssuerSigningKey = key,
        ValidAlgorithms = [algorithm]
    });

    return new { TokenIsValid = result.IsValid, CanCreateTokens = CanSign(algorithm, key) };
});

app.Run();

// 7- Somebody has broken into the orders API. Can they create tokens with the key they find there?
static bool CanSign(string algorithm, SecurityKey key)
{
    try
    {
        CreateToken(algorithm, key, name: "Mallory");
        return true;
    }
    catch (Exception ex) when (ex is InvalidOperationException or CryptographicException) // there is no private key
    {
        return false;
    }
}

static string CreateToken(string algorithm, SecurityKey key, string name) =>
    new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "login-server",
        Audience = "orders-api",
        Expires = DateTime.UtcNow.AddMinutes(10),
        Subject = new ClaimsIdentity([new Claim("name", name)]),
        SigningCredentials = new SigningCredentials(key, algorithm)
        {
            // Both roles run in one process here. Without this line they would share a cached private key.
            CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false }
        }
    });

record TokenRequest(string Token);
