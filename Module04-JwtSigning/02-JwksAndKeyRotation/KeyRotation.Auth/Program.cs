using System.Security.Claims;
using KeyRotation.Auth;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

const string Issuer = "http://localhost:5402";

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddSingleton<KeyRing>();
var app = builder.Build();
app.MapDefaultEndpoints();

// 4- The discovery document: the API starts here and finds the address of the keys.
app.MapGet("/.well-known/openid-configuration", () => new Dictionary<string, string>
{
    ["issuer"] = Issuer,
    ["jwks_uri"] = $"{Issuer}/.well-known/jwks.json"
});

// 5- JWKS, the JSON Web Key Set: the public part of every key, each with its kid.
app.MapGet("/.well-known/jwks.json", (KeyRing ring) => new
{
    keys = ring.All.Select(key =>
    {
        var point = key.ECDsa.ExportParameters(includePrivateParameters: false).Q;
        return new
        {
            kty = "EC", use = "sig", alg = "ES256", crv = "P-256", kid = key.KeyId,
            x = Base64UrlEncoder.Encode(point.X), y = Base64UrlEncoder.Encode(point.Y)
        };
    })
});

// 6- Sign with the current key. Its kid goes into the token header by itself.
app.MapPost("/token", (KeyRing ring) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
{
    Issuer = Issuer,
    Audience = "orders-api",
    Expires = DateTime.UtcNow.AddMinutes(10),
    Subject = new ClaimsIdentity([new Claim("name", "Ali")]),
    SigningCredentials = new SigningCredentials(ring.Current, SecurityAlgorithms.EcdsaSha256)
}));

// 7- For the demo anybody can call these. In real life a timer or an administrator does it.
app.MapPost("/add-key", (KeyRing ring) => { ring.AddKey(); return Describe(ring); });
app.MapPost("/use-new-key", (KeyRing ring) => { ring.UseNewKey(); return Describe(ring); });
app.MapPost("/remove-old-keys", (KeyRing ring) => { ring.RemoveOldKeys(); return Describe(ring); });

app.Run();

static object Describe(KeyRing ring) => new { SigningWith = ring.Current.KeyId, Published = ring.All.Select(k => k.KeyId) };
