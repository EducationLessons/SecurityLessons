using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 5- This API is the resource server. It accepts only access tokens for "orders-api" with the scope "orders.read".
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "http://localhost:8601/realms/shop";
        options.RequireHttpsMetadata = false; // only for local HTTP
        options.Audience = "orders-api";
        options.MapInboundClaims = false;
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ReadOrders", policy => policy.RequireAssertion(context =>
        context.User.FindFirstValue("scope")?.Split(' ').Contains("orders.read") == true));

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapGet("/orders", () => new[] { "Order 1", "Order 2" }).RequireAuthorization("ReadOrders");

app.Run();
