using System.Buffers.Text;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;

namespace JwtMistakes.Web;

// Every endpoint here has a security bug on purpose. Do not copy this file.
public static class VulnerableEndpoints
{
    public static void MapVulnerableEndpoints(this WebApplication app)
    {
        // 1- Mistake 1: the token is read, but the signature is never checked.
        app.MapGet("/vulnerable/me", (HttpRequest request) =>
        {
            var token = request.Headers.Authorization.ToString().Replace("Bearer ", "");
            var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);
            return new { Name = jwt.GetClaim("name").Value, Role = jwt.GetClaim("role").Value };
        });

        // 2- The attack: anybody can write this token. "alg": "none" means "I have no signature".
        app.MapGet("/attack/token", () =>
        {
            var header = Encode("""{"alg":"none","typ":"JWT"}""");
            var payload = Encode("""{"iss":"shop","aud":"shop-web","exp":4102444800,"name":"Mallory","role":"admin"}""");
            return $"{header}.{payload}.";
        });

        // 4- Mistakes 2 and 3: JavaScript gets the token to keep in localStorage, and it works for a whole year.
        app.MapPost("/vulnerable/login", () => Tokens.Create("Ali", "customer", TimeSpan.FromDays(365)));
    }

    private static string Encode(string json) => Base64Url.EncodeToString(Encoding.UTF8.GetBytes(json));
}
