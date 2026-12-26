using System.Security.Claims;
using BreakingTokens.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 1- No options here: "dotnet user-jwts" writes issuer and audience into appsettings.Development.json
//    and the signing key into the user secrets of this project.
builder.Services.AddAuthentication("Bearer").AddJwtBearer(options => options.MapInboundClaims = false);
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 2- Call this endpoint with a token from "dotnet user-jwts create".
app.MapGet("/me", (ClaimsPrincipal user) => new
{
    Name = user.FindFirstValue("unique_name"),
    Claims = user.Claims.Select(c => $"{c.Type}={c.Value}")
}).RequireAuthorization();

app.MapGet("/admin", () => "Welcome, admin").RequireAuthorization(p => p.RequireClaim("role", "admin"));

// 3- The lab: create one good token, break it in six ways, and check each one.
app.MapGet("/lab/{algorithm}", (string algorithm) => TokenLab.RunAsync(algorithm));

app.Run();
