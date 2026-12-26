using System.Security.Claims;
using Csrf.Shop;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddRazorPages();
builder.Services.AddSingleton<Bank>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/login");
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapRazorPages();

// 1- The login writes a cookie. From now on the browser sends it with every request to this site.
app.MapGet("/login", () => Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
    [new Claim(ClaimTypes.Name, "ali")], CookieAuthenticationDefaults.AuthenticationScheme)), new() { RedirectUri = "/" }));

// 3- Protected by .NET 11 without any code: an endpoint that reads a form refuses requests from other origins.
app.MapPost("/transfer", ([FromForm] string to, [FromForm] int amount, Bank bank) => bank.Transfer(to, amount))
    .RequireAuthorization();

// 4- The same endpoint with the protection switched off. This is how it was without antiforgery.
app.MapPost("/vulnerable/transfer", ([FromForm] string to, [FromForm] int amount, Bank bank) => bank.Transfer(to, amount))
    .RequireAuthorization().DisableAntiforgery();

// 5- A trap: this endpoint reads no form, so nobody asks for the result of the check.
app.MapPost("/vulnerable/close-account", (Bank bank) => bank.Close()).RequireAuthorization();

// 6- The fix: ask for the check, and look at its result.
app.MapPost("/close-account", (Bank bank) => bank.Close()).RequireAuthorization().RequireSameOrigin();

app.Run();
