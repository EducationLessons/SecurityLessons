using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using RefreshTokens.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddSingleton<RefreshTokenStore>();
builder.Services.AddSingleton<RevokedAccessTokens>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = AccessTokens.ValidationParameters;

        // 7- Optional: refuse an access token before its time is over. This costs one lookup per request.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var revoked = context.HttpContext.RequestServices.GetRequiredService<RevokedAccessTokens>();
                if (revoked.Contains(context.Principal!.FindFirstValue("jti")!))
                {
                    context.Fail("This token was revoked.");
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 4- Login: a short access token for the API and a long refresh token for the next access token.
app.MapPost("/login", (LoginRequest request, RefreshTokenStore store) =>
    request is { UserName: "ali", Password: "demo-password" }
        ? Results.Ok(new TokenResponse(AccessTokens.Create("ali"), store.Create("ali")))
        : Results.Unauthorized());

// 5- Refresh: the old refresh token is used up, and the client gets a new pair.
app.MapPost("/refresh", (RefreshRequest request, RefreshTokenStore store) =>
    store.Exchange(request.RefreshToken) is { } next
        ? Results.Ok(new TokenResponse(AccessTokens.Create(next.User), next.Token))
        : Results.Unauthorized());

// 6- Logout: end the refresh tokens of this login, and also this access token.
app.MapPost("/logout", (RefreshRequest request, ClaimsPrincipal user, RefreshTokenStore store, RevokedAccessTokens revoked) =>
{
    store.RevokeLogin(request.RefreshToken);
    revoked.Add(user.FindFirstValue("jti")!);
    return Results.NoContent();
}).RequireAuthorization();

app.MapGet("/me", (ClaimsPrincipal user) => new { user.Identity!.Name }).RequireAuthorization();

app.Run();

record LoginRequest(string UserName, string Password);
record RefreshRequest(string RefreshToken);
record TokenResponse(string AccessToken, string RefreshToken);
