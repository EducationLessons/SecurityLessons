using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 2- The API knows nothing about cookies or browsers. It accepts only access tokens.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "http://localhost:8607/realms/shop";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.Audience = "orders-api";
        options.MapInboundClaims = false;
        options.TokenValidationParameters.ClockSkew = TimeSpan.FromSeconds(5);
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ReadOrders", policy => policy.RequireAssertion(context =>
        context.User.FindFirstValue("scope")?.Split(' ').Contains("orders.read") == true));

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapGet("/orders", (ClaimsPrincipal user) => new { For = user.FindFirstValue("preferred_username"), Orders = new[] { 1, 2 } })
    .RequireAuthorization("ReadOrders");

app.Run();
