using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace OpenIdConnectClient.Web;

public static class TokenRefresher
{
    // 9- Runs for every request with a cookie. If the access token is about to end, get a new one.
    public static async Task RefreshIfNeededAsync(CookieValidatePrincipalContext context)
    {
        var expiresAt = DateTimeOffset.Parse(context.Properties.GetTokenValue("expires_at")!, CultureInfo.InvariantCulture);
        if (expiresAt > DateTimeOffset.UtcNow.AddSeconds(10))
        {
            return;
        }

        var services = context.HttpContext.RequestServices;
        var options = services.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(OpenIdConnectDefaults.AuthenticationScheme);
        var configuration = await options.ConfigurationManager!.GetConfigurationAsync(context.HttpContext.RequestAborted);

        var response = await services.GetRequiredService<HttpClient>().PostAsync(configuration.TokenEndpoint,
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = context.Properties.GetTokenValue("refresh_token")!,
                ["client_id"] = options.ClientId!,
                ["client_secret"] = options.ClientSecret!
            }));

        if (!response.IsSuccessStatusCode)
        {
            context.RejectPrincipal(); // the session at Keycloak is over: the user logs in again
            return;
        }

        // 10- Put the new tokens into the cookie and send the cookie again.
        var tokens = new OpenIdConnectMessage(await response.Content.ReadAsStringAsync());
        context.Properties.UpdateTokenValue("access_token", tokens.AccessToken);
        context.Properties.UpdateTokenValue("refresh_token", tokens.RefreshToken);
        context.Properties.UpdateTokenValue("expires_at",
            DateTimeOffset.UtcNow.AddSeconds(int.Parse(tokens.ExpiresIn)).ToString("o", CultureInfo.InvariantCulture));
        context.ShouldRenew = true;
    }
}
