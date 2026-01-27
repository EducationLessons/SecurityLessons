using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using SecurityApp.API.Data;
using SecurityApp.API.Endpoints;
using SecurityApp.API.Middleware;
using SecurityApp.API.Models;
using SecurityApp.API.Options;
using SecurityApp.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure JWT Options
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()!;

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity (WITHOUT AddApiEndpoints)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Password settings
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;

        // Lockout settings
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        // User settings
        options.User.RequireUniqueEmail = true;

        // Sign in settings
        options.SignIn.RequireConfirmedEmail = false;
        options.SignIn.RequireConfirmedPhoneNumber = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Add JWT Bearer Authentication
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();

                if (context.Exception is SecurityTokenExpiredException)
                {
                    logger.LogWarning("Token expired at {ExpiredTime}",
                        ((SecurityTokenExpiredException)context.Exception).Expires);
                    context.Response.Headers.Append("Token-Expired", "true");
                }
                else if (context.Exception is SecurityTokenInvalidIssuerException)
                {
                    logger.LogWarning("Invalid Issuer: {Message}", context.Exception.Message);
                    context.Response.Headers.Append("Token-Error", "Invalid Issuer");
                }
                else if (context.Exception is SecurityTokenInvalidAudienceException)
                {
                    logger.LogWarning("Invalid Audience: {Message}", context.Exception.Message);
                    context.Response.Headers.Append("Token-Error", "Invalid Audience");
                }
                else if (context.Exception is SecurityTokenInvalidSignatureException)
                {
                    logger.LogWarning("Invalid Signature: {Message}", context.Exception.Message);
                    context.Response.Headers.Append("Token-Error", "Invalid Signature");
                }
                else
                {
                    logger.LogError(context.Exception, "Authentication failed: {Message}", context.Exception.Message);
                    context.Response.Headers.Append("Token-Error", context.Exception.GetType().Name);
                }

                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                var userEmail = context.Principal?.Identity?.Name;
                logger.LogInformation("Token validated successfully for user: {UserEmail}", userEmail);
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("Authentication challenge. Error: {Error}, ErrorDescription: {ErrorDescription}",
                    context.Error, context.ErrorDescription);
                return Task.CompletedTask;
            }
        };
    });

// Add Authorization
builder.Services.AddAuthorization(option =>
{
    //role based authorization

    option.AddPolicy("adminRolePolicy", x => { x.RequireRole("admin"); });

    // claim based authorization
    option.AddPolicy("cityIstanbul", x => { x.RequireClaim("city", "istanbul"); });


    // policy based authorization
});

// Register JWT Token Service
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Add JWT Validation Details Middleware (before authentication to see token details)
app.UseMiddleware<JwtValidationDetailsMiddleware>();

// Add Authentication & Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Add IP Validation Middleware (after authentication)
app.UseMiddleware<IpValidationMiddleware>();

// Add User-Agent Validation Middleware (after authentication)
app.UseMiddleware<UserAgentValidationMiddleware>();

// Map Custom Auth Endpoints
app.MapAuthEndpoints();

// Test endpoint
app.MapGet("/api/test-auth", () => "You are authenticated!")
    .RequireAuthorization(policyNames: "adminRolePolicy")
    .WithTags("Test");

app.Run();


