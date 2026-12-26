using System.Security.Claims;
using ApiKeys.Api;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ApiKeyStore>();

// 5- Register the handler like any other scheme.
builder.Services.AddAuthentication("ApiKey")
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>("ApiKey", options => { });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapKeyManagementEndpoints();

// 6- The protected endpoint knows which client is calling.
app.MapGet("/orders", (ClaimsPrincipal user) => new { Client = user.Identity!.Name, Orders = new[] { 1, 2, 3 } })
    .RequireAuthorization();

app.Run();
