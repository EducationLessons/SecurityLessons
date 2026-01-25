using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SecurityApp.API.Data;
using SecurityApp.API.Models;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace SecurityApp.API.Authentication;

public class ReferenceTokenAuthenticationOptions : AuthenticationSchemeOptions
{
}

public class ReferenceTokenAuthenticationHandler : AuthenticationHandler<ReferenceTokenAuthenticationOptions>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReferenceTokenAuthenticationHandler(
        IOptionsMonitor<ReferenceTokenAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager) 
        : base(options, logger, encoder)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
        {
            return AuthenticateResult.NoResult();
        }

        var authorizationHeader = Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var token = authorizationHeader["Bearer ".Length..].Trim();

        if (string.IsNullOrEmpty(token))
        {
            return AuthenticateResult.Fail("Invalid token");
        }

        var accessToken = await _dbContext.AccessTokens
            .Include(at => at.User)
            .FirstOrDefaultAsync(at => at.Token == token);

        if (accessToken is null)
        {
            return AuthenticateResult.Fail("Token not found");
        }

        if (accessToken.IsRevoked)
        {
            return AuthenticateResult.Fail("Token has been revoked");
        }

        if (accessToken.ExpiresAt < DateTime.UtcNow)
        {
            return AuthenticateResult.Fail("Token has expired");
        }

        var user = accessToken.User;
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.Email, user.Email!)
        };

        if (!string.IsNullOrWhiteSpace(user.FirstName))
        {
            claims.Add(new Claim(ClaimTypes.GivenName, user.FirstName));
        }

        if (!string.IsNullOrWhiteSpace(user.LastName))
        {
            claims.Add(new Claim(ClaimTypes.Surname, user.LastName));
        }

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
