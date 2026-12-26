using System.Security.Claims;
using JwtBearerValidation.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // 1- Keep the claim names as they are in the token: "name", "role", "sub".
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            // 2- Four questions for every token.
            ValidIssuer = TokenFactory.Issuer,            // Did the right server create it?
            ValidAudience = TokenFactory.Audience,        // Is it meant for this API?
            IssuerSigningKey = TokenFactory.SigningKey,   // Is it unchanged?
            ClockSkew = TimeSpan.FromSeconds(30),         // Is it still valid? Default tolerance: 5 minutes

            // 3- Accept only the algorithm you use, and say where name and role are.
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

// 5- A test token: valid, or with exactly one mistake.
app.MapPost("/token/{kind}", (string kind) => TokenFactory.Create(kind));

// 6- The handler has checked the token before this code runs.
app.MapGet("/me", (ClaimsPrincipal user) => new
{
    user.Identity!.Name,
    Id = user.FindFirstValue("sub"),
    IsCustomer = user.IsInRole("customer")
}).RequireAuthorization();

app.Run();
