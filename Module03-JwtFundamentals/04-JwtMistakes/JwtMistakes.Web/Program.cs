using System.Security.Claims;
using JwtMistakes.Web;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        // 3- Fix for mistake 1: check the signature and allow only one algorithm.
        options.TokenValidationParameters = Tokens.ValidationParameters;

        // 6- Fix for mistake 2: the token comes from a cookie that JavaScript cannot read.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token ??= context.Request.Cookies["__Host-token"];
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapVulnerableEndpoints();

// 5- The secure login: a short token in an HttpOnly cookie. The JavaScript code never sees it.
app.MapPost("/secure/login", (HttpContext context) =>
{
    var lifetime = TimeSpan.FromMinutes(10);
    context.Response.Cookies.Append("__Host-token", Tokens.Create("Ali", "customer", lifetime), new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        MaxAge = lifetime
    });
    return Results.NoContent();
});

app.MapGet("/secure/me", (ClaimsPrincipal user) => new { user.Identity!.Name, Role = user.FindFirstValue("role") })
    .RequireAuthorization();

app.Run();
