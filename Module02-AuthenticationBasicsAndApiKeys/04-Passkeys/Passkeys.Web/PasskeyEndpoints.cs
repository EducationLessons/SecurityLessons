using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace Passkeys.Web;

public static class PasskeyEndpoints
{
    public static void MapPasskeyEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/passkeys");

        // 3- Register, part 1: the server sends a random challenge and the user's name to the browser.
        group.MapPost("/register/options", async (
            string email, UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) =>
        {
            if (await users.FindByNameAsync(email) is not null)
            {
                return Results.Conflict(); // never add a passkey to somebody else's account
            }

            var entity = new PasskeyUserEntity { Id = Guid.NewGuid().ToString(), Name = email, DisplayName = email };
            return Results.Content(await signIn.MakePasskeyCreationOptionsAsync(entity), "application/json");
        });

        // 5- Register, part 2: check the signed answer and store the public key.
        group.MapPost("/register", async (
            JsonElement credential, UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) =>
        {
            var result = await signIn.PerformPasskeyAttestationAsync(credential.GetRawText());
            if (!result.Succeeded)
            {
                return Results.BadRequest(result.Failure.Message);
            }

            var user = new IdentityUser { Id = result.UserEntity.Id, UserName = result.UserEntity.Name };
            var created = await users.CreateAsync(user);
            if (!created.Succeeded)
            {
                return Results.BadRequest(created.Errors.Select(e => e.Description));
            }

            await users.AddOrUpdatePasskeyAsync(user, result.Passkey);
            return Results.Ok(new { user.UserName, PublicKeyBytes = result.Passkey.PublicKey.Length });
        });

        // 6- Login, part 1: a new challenge. No user name is needed: the device knows which passkeys it has.
        group.MapPost("/login/options", async (SignInManager<IdentityUser> signIn) =>
            Results.Content(await signIn.MakePasskeyRequestOptionsAsync(user: null), "application/json"));

        // 8- Login, part 2: check the signature with the stored public key and write the login cookie.
        group.MapPost("/login", async (JsonElement credential, SignInManager<IdentityUser> signIn) =>
        {
            var result = await signIn.PasskeySignInAsync(credential.GetRawText());
            return result.Succeeded ? Results.Ok() : Results.Unauthorized();
        });
    }
}
