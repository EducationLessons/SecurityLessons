using Microsoft.AspNetCore.Identity;

namespace AspNetCoreIdentity.Api;

public record RegisterRequest(string Email, string Password);

public record LoginRequest(string Email, string Password);

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        // 3- CreateAsync checks the rules and stores a hash, never the password.
        app.MapPost("/register", async (RegisterRequest request, UserManager<IdentityUser> users) =>
        {
            var user = new IdentityUser { UserName = request.Email, Email = request.Email };
            var result = await users.CreateAsync(user, request.Password);
            return result.Succeeded
                ? Results.Ok(new { user.Email, user.PasswordHash }) // only for this lesson: never return the hash
                : Results.BadRequest(result.Errors.Select(e => e.Description));
        });

        // 4- PasswordSignInAsync compares the hash, counts wrong attempts and knows about 2FA.
        app.MapPost("/login", async (LoginRequest request, SignInManager<IdentityUser> signIn) =>
        {
            var result = await signIn.PasswordSignInAsync(
                request.Email, request.Password, isPersistent: false, lockoutOnFailure: true);

            return ToResponse(result);
        });

        // 7- Second step: the code from the phone. Wrong codes count for the lockout, too.
        app.MapPost("/login/2fa", async (string code, SignInManager<IdentityUser> signIn) =>
            ToResponse(await signIn.TwoFactorAuthenticatorSignInAsync(code, isPersistent: false, rememberClient: false)));
    }

    private static IResult ToResponse(SignInResult result) => result switch
    {
        { Succeeded: true } => Results.Ok(new { Message = "Logged in" }),
        { RequiresTwoFactor: true } => Results.Json(new { Message = "Code required" }, statusCode: 401),
        { IsLockedOut: true } => Results.Json(new { Message = "Account locked, try again later" }, statusCode: 423),
        _ => Results.Json(new { Message = "Wrong email, password or code" }, statusCode: 401)
    };
}
