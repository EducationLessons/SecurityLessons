using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;

namespace OAuthFlows.Web;

public static class AuthorizationCodeFlow
{
    private const string RedirectUri = "http://localhost:5602/callback";

    public static void MapAuthorizationCodeFlow(this WebApplication app)
    {
        // 2- Send the browser to Keycloak. The password is typed there, never in our app.
        app.MapGet("/login", (HttpContext context) =>
        {
            var state = Random();     // comes back with the answer: proves that we started this login
            var verifier = Random();  // PKCE: a secret for this one login; Keycloak gets only its hash now
            var challenge = Base64Url.EncodeToString(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

            context.Response.Cookies.Append("login", $"{state}.{verifier}", new CookieOptions { HttpOnly = true, MaxAge = TimeSpan.FromMinutes(5) });

            return Results.Redirect(QueryHelpers.AddQueryString($"{Keycloak.BaseUrl}/auth", new Dictionary<string, string?>
            {
                ["response_type"] = "code",
                ["client_id"] = "shop-web",
                ["redirect_uri"] = RedirectUri,
                ["scope"] = "openid orders.read",
                ["state"] = state,
                ["code_challenge"] = challenge,
                ["code_challenge_method"] = "S256"
            }));
        });

        // 3- Keycloak sends the browser back with a short-lived code. Exchange it for tokens, server to server.
        app.MapGet("/callback", async (string code, string state, HttpContext context, Keycloak keycloak) =>
        {
            var saved = context.Request.Cookies["login"]?.Split('.');
            if (saved is not [var expectedState, var verifier] || state != expectedState)
            {
                return Results.BadRequest("This login was not started here.");
            }

            context.Response.Cookies.Delete("login");
            return Results.Ok(await keycloak.PostAsync("token", new()
            {
                ["grant_type"] = "authorization_code",
                ["code"] = code,
                ["redirect_uri"] = RedirectUri,
                ["code_verifier"] = verifier, // Keycloak hashes it and compares it with the challenge
                ["client_id"] = "shop-web",
                ["client_secret"] = "demo-secret-shop-web"
            }));
        });
    }

    private static string Random() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
}
