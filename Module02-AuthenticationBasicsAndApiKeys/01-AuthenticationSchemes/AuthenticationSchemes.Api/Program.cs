using System.Security.Claims;
using AuthenticationSchemes.Api;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 1- A scheme is a name plus a handler. "Smart" is the default scheme: it only chooses one of the others.
builder.Services.AddAuthentication("Smart")
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", options => { })
    .AddPolicyScheme("Smart", displayName: null, options =>
    {
        // 2- Look at the request and forward it to the right scheme.
        options.ForwardDefaultSelector = context =>
            context.Request.Headers.Authorization.ToString().StartsWith("Basic ")
                ? "Basic"
                : CookieAuthenticationDefaults.AuthenticationScheme;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 4- People log in with a form and get a cookie.
app.MapPost("/login", (string name) =>
{
    var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: CookieAuthenticationDefaults.AuthenticationScheme);
});

// 5- Both schemes work here, because "Smart" picks one per request.
app.MapGet("/me", (ClaimsPrincipal user) => Describe(user)).RequireAuthorization();

// 6- Only Basic works here. A cookie is not even read.
app.MapGet("/partner-report", (ClaimsPrincipal user) => Describe(user))
    .RequireAuthorization(policy => policy.AddAuthenticationSchemes("Basic").RequireAuthenticatedUser());

app.Run();

static object Describe(ClaimsPrincipal user) => new { user.Identity!.Name, Scheme = user.Identity.AuthenticationType };
