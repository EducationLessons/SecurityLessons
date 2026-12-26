using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace ApiKeys.Api;

// 4- Turns a valid X-Api-Key header into a user, so the rest of the app works as with any other login.
public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ApiKeyStore store)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Api-Key", out var key))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var record = store.FindValid(key.ToString());
        if (record is null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Unknown, expired or revoked API key."));
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, record.Client), new Claim("key_id", record.Id)], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
