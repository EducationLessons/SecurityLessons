using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AuthenticationSchemes.Api;

// 3- A handler answers one question: who sent this request? It has three possible answers.
public class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Basic "))
        {
            return Task.FromResult(AuthenticateResult.NoResult()); // nothing here for this scheme
        }

        // The header is "Basic " + Base64("name:password").
        var bytes = new byte[header.Length];
        if (!Convert.TryFromBase64String(header["Basic ".Length..], bytes, out var length)
            || Encoding.UTF8.GetString(bytes, 0, length) != "partner:demo-password")
        {
            return Task.FromResult(AuthenticateResult.Fail("Wrong name or password."));
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "partner")], Scheme.Name);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
