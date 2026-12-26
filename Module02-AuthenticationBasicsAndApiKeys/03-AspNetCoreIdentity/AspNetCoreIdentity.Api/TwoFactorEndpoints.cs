using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace AspNetCoreIdentity.Api;

public static class TwoFactorEndpoints
{
    public static void MapTwoFactorEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/2fa").RequireAuthorization();

        // 5- Create a secret key. The user adds it to an authenticator app on the phone.
        group.MapPost("/setup", async (ClaimsPrincipal principal, UserManager<IdentityUser> users) =>
        {
            var user = await users.GetUserAsync(principal);
            await users.ResetAuthenticatorKeyAsync(user!);
            return new { Key = await users.GetAuthenticatorKeyAsync(user!) };
        });

        // 6- Turn 2FA on only after one correct code, so nobody locks themselves out.
        group.MapPost("/enable", async (string code, ClaimsPrincipal principal, UserManager<IdentityUser> users) =>
        {
            var user = await users.GetUserAsync(principal);
            if (!await users.VerifyTwoFactorTokenAsync(user!, TokenOptions.DefaultAuthenticatorProvider, code))
            {
                return Results.BadRequest(new { Message = "Wrong code" });
            }

            await users.SetTwoFactorEnabledAsync(user!, true);
            return Results.Ok(new { Message = "2FA is on" });
        });
    }
}
