using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using SecurityApp.API.Models;
using SecurityApp.API.Options;
using SecurityApp.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<OAuthOptions>(builder.Configuration.GetSection("OAuth"));

builder.Services.AddScoped<ITokenService, TokenService>();

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
ArgumentNullException.ThrowIfNull(jwtOptions);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/oauth/token", (TokenRequest request, ITokenService tokenService) =>
{
    if (request.GrantType != "client_credentials")
    {
        return Results.BadRequest(new { error = "unsupported_grant_type", error_description = "Only client_credentials grant type is supported" });
    }

    if (string.IsNullOrWhiteSpace(request.ClientId) || string.IsNullOrWhiteSpace(request.ClientSecret))
    {
        return Results.BadRequest(new { error = "invalid_request", error_description = "ClientId and ClientSecret are required" });
    }

    if (!tokenService.ValidateClient(request.ClientId, request.ClientSecret))
    {
        return Results.Unauthorized();
    }

    var token = tokenService.GenerateToken(request.ClientId);
    return Results.Ok(token);
})
.WithName("GetToken")
.WithOpenApi();

app.MapGet("/api/products", [Authorize] () =>
{
    var products = new[]
    {
        new { Id = 1, Name = "Laptop", Price = 1200.00 },
        new { Id = 2, Name = "Mouse", Price = 25.50 },
        new { Id = 3, Name = "Keyboard", Price = 75.00 }
    };

    return Results.Ok(products);
})
.WithName("GetProducts")
.WithOpenApi();

app.MapGet("/api/orders", [Authorize] (HttpContext context) =>
{
    var clientId = context.User.FindFirst("client_id")?.Value;
    
    var orders = new[]
    {
        new { Id = 1, ClientId = clientId, Product = "Laptop", Quantity = 2, Total = 2400.00 },
        new { Id = 2, ClientId = clientId, Product = "Mouse", Quantity = 5, Total = 127.50 }
    };

    return Results.Ok(new { ClientId = clientId, Orders = orders });
})
.WithName("GetOrders")
.WithOpenApi();

app.Run();

