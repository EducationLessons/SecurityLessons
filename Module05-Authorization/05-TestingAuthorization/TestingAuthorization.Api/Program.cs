using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin", policy => policy.RequireRole("admin"))
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 1- The API under test: one public endpoint, one for every user, one for admins.
app.MapGet("/products", () => new { Message = "Public price list" }).AllowAnonymous();
app.MapGet("/orders", () => new { Message = "Your orders" });
app.MapDelete("/orders/{id:int}", (int id) => new { Message = $"Order {id} deleted" }).RequireAuthorization("Admin");

app.Run();
