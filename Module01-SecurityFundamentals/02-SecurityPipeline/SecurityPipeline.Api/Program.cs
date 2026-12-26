using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using SecurityPipeline.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();

// 1- Register the services. A cookie remembers who the user is.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorization();

var app = builder.Build();

// 2- The order of these lines is the order in which a request passes through them.
app.UseExceptionHandler();
app.UseMembersOnly("/too-early"); // wrong place: nobody has set HttpContext.User yet
app.UseAuthentication();          // reads the cookie and sets HttpContext.User
app.UseMembersOnly("/in-time");   // right place: HttpContext.User is ready
app.UseAuthorization();           // checks the rules of the endpoint, such as RequireRole

app.MapDefaultEndpoints();

// 4- Login builds a ClaimsPrincipal: claims go into an identity, the identity goes into a principal.
app.MapPost("/login", (string name, string role) =>
{
    var claims = new[] { new Claim(ClaimTypes.Name, name), new Claim(ClaimTypes.Role, role) };
    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.SignIn(new ClaimsPrincipal(identity));
});

// 5- HttpContext.User is never null. Without a login it is an empty, anonymous user.
app.MapGet("/whoami", (HttpContext context) => new
{
    IsAuthenticated = context.User.Identity?.IsAuthenticated ?? false,
    Name = context.User.Identity?.Name,
    IsAdmin = context.User.IsInRole("admin"),
    Claims = context.User.Claims.Select(c => $"{c.Type.Split('/').Last()}={c.Value}")
});

// 6- The same check in two places of the pipeline.
app.MapGet("/too-early", () => new { Message = "Welcome, member" });
app.MapGet("/in-time", () => new { Message = "Welcome, member" });

// 7- UseAuthorization answers 401 (who are you?) or 403 (I know you, but no).
app.MapGet("/admin", () => new { Message = "Welcome, admin" }).RequireAuthorization(p => p.RequireRole("admin"));

app.Run();
