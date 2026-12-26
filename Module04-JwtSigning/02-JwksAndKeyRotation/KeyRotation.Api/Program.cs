using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // 8- No key in this project. The handler downloads the keys from the login server and remembers them.
        options.Authority = "http://localhost:5402";
        options.Audience = "orders-api";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "name";

        // 9- An unknown kid makes the handler download the keys again, at most once in this time (default: 5 minutes).
        options.RefreshInterval = TimeSpan.FromSeconds(1);
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapGet("/me", (ClaimsPrincipal user) => new { user.Identity!.Name }).RequireAuthorization();

app.Run();
