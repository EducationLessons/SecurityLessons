using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 2- The API checks the token as always. It asks for the scope, because there is no user and so no user role.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "http://localhost:8606/realms/shop";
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
// 3- "azp" (authorized party) is the client that asked for the token.
app.MapGet("/orders/count", (ClaimsPrincipal caller) => new { Count = 42, Caller = caller.FindFirstValue("azp") })
    .RequireAuthorization("ReadOrders");

app.Run();
