using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin", policy => policy.RequireRole("admin"))
    .AddPolicy("CanDelete", policy => policy.RequireClaim("permission", "delete"))
    // 1- The safety net: an endpoint without any rule needs at least a login.
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 2- Public endpoints must say so.
app.MapGet("/", () => new { Message = "Public start page" }).AllowAnonymous();
app.MapPost("/login", (string name, string role, string? permission) => Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
[
    new Claim(ClaimTypes.Name, name),
    new Claim(ClaimTypes.Role, role),
    new Claim("permission", permission ?? "none")
], CookieAuthenticationDefaults.AuthenticationScheme)))).AllowAnonymous();

// 3- Somebody forgot the authorization here. The fallback policy protects the endpoint anyway.
app.MapGet("/forgotten", () => new { Message = "Internal numbers" });

// 4- One rule for the whole group.
var admin = app.MapGroup("/admin").RequireAuthorization("Admin");
admin.MapGet("/users", () => new { Message = "List of users" });

// 5- Rules add up: this endpoint needs "Admin" from the group AND "CanDelete".
admin.MapDelete("/users/{id:int}", (int id) => new { Message = $"User {id} deleted" }).RequireAuthorization("CanDelete");

// 6- Be careful: AllowAnonymous wins against every rule of the group.
admin.MapGet("/version", () => new { Message = "1.0" }).AllowAnonymous();

app.Run();
