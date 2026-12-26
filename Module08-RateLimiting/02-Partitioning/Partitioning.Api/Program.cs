using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Partitioning.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddAuthentication("Smart")
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyHandler>("ApiKey", options => { })
    .AddPolicyScheme("Smart", displayName: null, options => options.ForwardDefaultSelector = context =>
        context.Request.Headers.ContainsKey("X-Api-Key") ? "ApiKey" : CookieAuthenticationDefaults.AuthenticationScheme);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // 2- The partition key decides who shares a counter. The user is already known here.
    options.AddPolicy("per-caller", context =>
    {
        var user = context.User;

        // A partner with an API key: the limit comes from the contract.
        if (user.FindFirstValue("plan") is { } plan)
        {
            return Window($"key:{user.Identity!.Name}", limit: plan == "gold" ? 10 : 5);
        }

        // A logged-in user: one counter for each user, no matter from which device.
        if (user.Identity?.IsAuthenticated == true)
        {
            return Window($"user:{user.Identity.Name}", limit: 4);
        }

        // Everybody else: one counter for each IP address, with the smallest limit.
        return Window($"ip:{context.Connection.RemoteIpAddress}", limit: 2);
    });

    // 3- A typical mistake: the key comes from the request and nobody has checked it.
    options.AddPolicy("vulnerable", context =>
        Window($"header:{context.Request.Headers["X-Api-Key"]}", limit: 2));
});

var app = builder.Build();

// 4- The order matters: without the user, everybody would be counted by IP address.
app.UseAuthentication();
app.UseRateLimiter();

app.MapDefaultEndpoints();

app.MapPost("/login", (string name) => Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
    [new Claim(ClaimTypes.Name, name)], CookieAuthenticationDefaults.AuthenticationScheme)), authenticationScheme: CookieAuthenticationDefaults.AuthenticationScheme));

app.MapGet("/products", (ClaimsPrincipal user) => $"Hello {user.Identity?.Name ?? "stranger"}").RequireRateLimiting("per-caller");
app.MapGet("/vulnerable", () => "OK").RequireRateLimiting("vulnerable");

app.Run();

static RateLimitPartition<string> Window(string key, int limit) =>
    RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = limit,
        Window = TimeSpan.FromSeconds(30)
    });
