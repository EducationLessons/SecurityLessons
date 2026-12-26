using System.Security.Claims;
using JwtBearerWithKeycloak.Api;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // 2- The realm address is all the API needs: keys and issuer come from the discovery document.
        options.Authority = "http://localhost:8604/realms/shop";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.Audience = "orders-api";

        // 3- Keep the claim names of Keycloak and show the user name as Identity.Name.
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = "preferred_username";
        options.TokenValidationParameters.RoleClaimType = "role";
    });

// 5- Runs after the token was checked and before authorization.
builder.Services.AddSingleton<IClaimsTransformation, KeycloakRolesTransformation>();
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 6- Shows the original claim and the new ones.
app.MapGet("/me", (ClaimsPrincipal user) => new
{
    user.Identity!.Name,
    RealmAccess = user.FindFirstValue("realm_access"),
    Roles = user.FindAll("role").Select(c => c.Value)
}).RequireAuthorization();

app.MapGet("/admin", () => new { Message = "Welcome, admin" }).RequireAuthorization(policy => policy.RequireRole("admin"));

app.Run();
