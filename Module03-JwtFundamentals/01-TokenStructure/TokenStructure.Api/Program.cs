using System.Buffers.Text;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var app = builder.Build();
app.MapDefaultEndpoints();

// 1- The secret key of this lesson: random, and new on every start.
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

// 2- Create a token: standard claims, your own claims, and a signature.
app.MapPost("/token", (string name) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
{
    Issuer = "https://auth.shop.example",      // iss: who created the token
    Audience = "orders-api",                   // aud: which API it is for
    Expires = DateTime.UtcNow.AddMinutes(10),  // exp: when it stops working
    Subject = new ClaimsIdentity(
    [
        new Claim("sub", "42"),                          // sub: the id of the user, it never changes
        new Claim("jti", Guid.NewGuid().ToString("N")),  // jti: the id of this token
        new Claim("name", name),
        new Claim("role", "customer")
    ]),
    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
}));

// 3- Read a token without any key: the first two parts are only Base64Url text.
app.MapPost("/read", (TokenRequest request) =>
{
    var parts = request.Token.Split('.');
    return new { Header = Decode(parts[0]), Payload = Decode(parts[1]), Signature = parts[2] };
});

// 4- Check a token: only the key can tell whether somebody changed it.
app.MapPost("/check", async (TokenRequest request) =>
{
    var result = await new JsonWebTokenHandler().ValidateTokenAsync(request.Token, new TokenValidationParameters
    {
        ValidIssuer = "https://auth.shop.example",
        ValidAudience = "orders-api",
        IssuerSigningKey = key
    });
    return new { result.IsValid, Error = result.Exception?.GetType().Name };
});

// 5- An attacker changes the role and keeps the old signature.
app.MapPost("/tamper", (TokenRequest request) =>
{
    var parts = request.Token.Split('.');
    var payload = Decode(parts[1]).GetRawText().Replace("customer", "admin");
    return $"{parts[0]}.{Base64Url.EncodeToString(Encoding.UTF8.GetBytes(payload))}.{parts[2]}";
});

app.Run();

static JsonElement Decode(string part) => JsonElement.Parse(Base64Url.DecodeFromChars(part));

record TokenRequest(string Token);
