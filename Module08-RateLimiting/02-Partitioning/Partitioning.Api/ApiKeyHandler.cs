using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Partitioning.Api;

// 1- Checks the API key and adds the plan of the partner. The keys are in the code only for this lesson.
public class ApiKeyHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    private static readonly Dictionary<string, (string Partner, string Plan)> Keys = new()
    {
        ["demo-key-acme"] = ("acme", "gold"),
        ["demo-key-tiny"] = ("tiny", "free")
    };

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Keys.TryGetValue(Request.Headers["X-Api-Key"].ToString(), out var partner))
        {
            return Task.FromResult(AuthenticateResult.Fail("Unknown API key."));
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, partner.Partner), new Claim("plan", partner.Plan)], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
