using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecurityApp.API.Models;
using SecurityApp.API.Options;
using SecurityApp.API.Services;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<OAuthOptions>(builder.Configuration.GetSection("OAuth"));

builder.Services.AddScoped<ITokenService, TokenService>();


var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();

ArgumentNullException.ThrowIfNull(jwtOptions, "JWT configuration is missing");

// Load RSA keys for token signing and validation
RsaSecurityKey securityKey;

if (string.IsNullOrWhiteSpace(jwtOptions.PublicKey) || string.IsNullOrWhiteSpace(jwtOptions.PrivateKey))
{
    Console.WriteLine("\n??  WARNING: RSA keys are not configured!");
    Console.WriteLine("???????????????????????????????????????????????????????????");
    Console.WriteLine("\n?? To generate and configure keys:");
    Console.WriteLine("   1. Ensure app is running");
    Console.WriteLine("   2. POST http://localhost:5292/api/keys/generate");
    Console.WriteLine("   3. Copy keys to User Secrets:");
    Console.WriteLine("      dotnet user-secrets init");
    Console.WriteLine("      dotnet user-secrets set \"Jwt:PrivateKey\" \"<key>\"");
    Console.WriteLine("      dotnet user-secrets set \"Jwt:PublicKey\" \"<key>\"");
    Console.WriteLine("   4. Restart the application");
    Console.WriteLine("\n??  Token generation will NOT work without valid keys!");
    Console.WriteLine("???????????????????????????????????????????????????????????\n");
    
    // Create a dummy key to allow app startup (endpoints will fail gracefully)
    var rsa = RSA.Create(2048);
    securityKey = new RsaSecurityKey(rsa);
}
else
{
    var rsa = RSA.Create();
    rsa.ImportFromPem(jwtOptions.PublicKey);
    securityKey = new RsaSecurityKey(rsa);
    
    // Validate private key exists and is loadable
    var rsaPrivate = RSA.Create();
    rsaPrivate.ImportFromPem(jwtOptions.PrivateKey);
    
    Console.WriteLine("? RSA keys loaded successfully");
}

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
            IssuerSigningKey = securityKey,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("=== JWT Token Received ===");

                var authHeader = context.Request.Headers.Authorization.ToString();
                logger.LogInformation("Authorization Header: '{AuthHeader}'", authHeader);
                logger.LogInformation("Header Length: {Length}", authHeader.Length);
                logger.LogInformation("Header IsEmpty: {IsEmpty}", string.IsNullOrEmpty(authHeader));

                if (!string.IsNullOrEmpty(authHeader))
                {
                    var parts = authHeader.Split(' ');
                    logger.LogInformation("Header Parts Count: {Count}", parts.Length);

                    if (parts.Length == 2)
                    {
                        logger.LogInformation("Scheme: '{Scheme}'", parts[0]);
                        logger.LogInformation("Token Length: {TokenLength}", parts[1].Length);
                        logger.LogInformation("Token First 50 chars: {TokenStart}",
                            parts[1].Length > 50 ? parts[1][..50] : parts[1]);

                        try
                        {
                            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                            var canRead = handler.CanReadToken(parts[1]);
                            logger.LogInformation("Can Read Token: {CanRead}", canRead);

                            if (canRead)
                            {
                                var jwtToken = handler.ReadJwtToken(parts[1]);
                                logger.LogInformation("Token successfully parsed!");
                                logger.LogInformation("Token Issuer: {Issuer}", jwtToken.Issuer);
                                logger.LogInformation("Token Audiences: {Audiences}",
                                    string.Join(", ", jwtToken.Audiences));
                                logger.LogInformation("Token Expires: {Expires}", jwtToken.ValidTo);
                                logger.LogInformation("Current UTC: {Now}", DateTime.UtcNow);
                                logger.LogInformation("Is Expired: {IsExpired}", jwtToken.ValidTo < DateTime.UtcNow);
                                logger.LogInformation("Signature Algorithm: {Algorithm}", jwtToken.SignatureAlgorithm);
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.LogError("Failed to parse token: {Error}", ex.Message);
                            logger.LogError("Exception Type: {Type}", ex.GetType().Name);
                        }
                    }
                }
                else
                {
                    logger.LogWarning("No Authorization header found!");
                }

                return Task.CompletedTask;
            },

            OnTokenValidated = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogInformation("=== JWT Token Validated Successfully (RSA) ===");

                if (context.Principal?.Identity is not null)
                {
                    logger.LogInformation("User authenticated: {UserName}", context.Principal.Identity.Name);
                    logger.LogInformation("Claims:");
                    foreach (var claim in context.Principal.Claims)
                    {
                        logger.LogInformation("  - {ClaimType}: {ClaimValue}", claim.Type, claim.Value);
                    }
                }

                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogError("=== JWT Authentication Failed ===");
                logger.LogError("Exception: {ExceptionMessage}", context.Exception.Message);
                logger.LogError("Exception Type: {ExceptionType}", context.Exception.GetType().Name);
                logger.LogError("Stack Trace: {StackTrace}", context.Exception.StackTrace);

                if (context.Exception.InnerException is not null)
                {
                    logger.LogError("Inner Exception: {InnerException}", context.Exception.InnerException.Message);
                }

                var token = context.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                        var jwtToken = handler.ReadJwtToken(token);

                        logger.LogError("Token Details:");
                        logger.LogError("  - Issuer: {Issuer}", jwtToken.Issuer);
                        logger.LogError("  - Audiences: {Audiences}", string.Join(", ", jwtToken.Audiences));
                        logger.LogError("  - Valid From: {ValidFrom}", jwtToken.ValidFrom);
                        logger.LogError("  - Valid To: {ValidTo}", jwtToken.ValidTo);
                        logger.LogError("  - Is Expired: {IsExpired}", jwtToken.ValidTo < DateTime.UtcNow);
                        logger.LogError("  - Signature Algorithm: {Algorithm}", jwtToken.SignatureAlgorithm);

                        logger.LogError("Expected Configuration:");
                        logger.LogError("  - Expected Issuer: {ExpectedIssuer}",
                            options.TokenValidationParameters.ValidIssuer);
                        logger.LogError("  - Expected Audience: {ExpectedAudience}",
                            options.TokenValidationParameters.ValidAudience);
                        logger.LogError("  - Expected Algorithm: RS256");
                    }
                    catch (Exception ex)
                    {
                        logger.LogError("Failed to read token details: {Error}", ex.Message);
                    }
                }

                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("=== JWT Challenge ===");
                logger.LogWarning("Error: {Error}", context.Error ?? "(null)");
                logger.LogWarning("Error Description: {ErrorDescription}", context.ErrorDescription ?? "(null)");
                logger.LogWarning("Error Uri: {ErrorUri}", context.ErrorUri ?? "(null)");
                logger.LogWarning("AuthenticateFailure: {Failure}", context.AuthenticateFailure?.Message ?? "(null)");

                if (context.AuthenticateFailure is not null)
                {
                    logger.LogWarning("AuthenticateFailure Type: {Type}", context.AuthenticateFailure.GetType().Name);
                    logger.LogWarning("AuthenticateFailure Details: {Details}", context.AuthenticateFailure.ToString());
                }


                return Task.CompletedTask;
            }
        };
    });

// ========================================================================
// APPROACH 2: Policy-Based Authorization with Lambda (Currently Used)
// ========================================================================
// This approach uses built-in RequireClaim directly in policies.
// More concise and doesn't require a custom handler.
// ========================================================================

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ProductsRead", policy =>
        policy.RequireClaim("scope", "products.read"));

    options.AddPolicy("OrdersRead", policy =>
        policy.RequireClaim("scope", "orders.read"));
});

// ========================================================================
// APPROACH 1: Custom Handler Registration (Alternative - Commented Out)
// ========================================================================
// Uncomment these lines to use the custom ScopeAuthorizationHandler approach:
//
// builder.Services.AddAuthorization(options =>
// {
//     options.AddPolicy("ProductsRead", policy =>
//         policy.Requirements.Add(new ScopeRequirement("products.read")));
//
//     options.AddPolicy("OrdersRead", policy =>
//         policy.Requirements.Add(new ScopeRequirement("orders.read")));
// });
//
// builder.Services.AddSingleton<IAuthorizationHandler, ScopeAuthorizationHandler>();
// ========================================================================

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
            return Results.BadRequest(new
            {
                error = "unsupported_grant_type", error_description = "Only client_credentials grant type is supported"
            });
        }

        if (string.IsNullOrWhiteSpace(request.ClientId) || string.IsNullOrWhiteSpace(request.ClientSecret))
        {
            return Results.BadRequest(new
                { error = "invalid_request", error_description = "ClientId and ClientSecret are required" });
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

// ========================================================================
// PUBLIC KEY ENDPOINT (Safe - Production)
// ========================================================================
// This endpoint exposes the public key for token verification.
// Similar to JWKS (JSON Web Key Set) endpoint used by OAuth providers.
// Safe to expose publicly - only contains the public key.
// ========================================================================

app.MapGet("/.well-known/jwks", (IOptions<JwtOptions> jwtOptions) =>
    {
        var options = jwtOptions.Value;

        return Results.Ok(new
        {
            keys = new[]
            {
                new
                {
                    kty = "RSA",
                    use = "sig",
                    alg = "RS256",
                    kid = "default",
                    pem = options.PublicKey
                }
            }
        });
    })
    .WithName("GetJWKS")
    .WithOpenApi()
    .WithSummary("Get public key for JWT verification (JWKS endpoint)")
    .WithDescription("Returns the public key in JWK format. Safe to expose publicly.");

app.MapGet("/api/keys/public", (IOptions<JwtOptions> jwtOptions) =>
    {
        var options = jwtOptions.Value;

        return Results.Ok(new
        {
            publicKey = options.PublicKey,
            algorithm = "RS256",
            keySize = 2048,
            usage = "This public key can be used to verify JWT tokens issued by this server"
        });
    })
    .WithName("GetPublicKey")
    .WithOpenApi()
    .WithSummary("Get public key for JWT verification")
    .WithDescription("Returns the RSA public key in PEM format. Safe to expose publicly.");

// ========================================================================
// KEY GENERATION ENDPOINT (Development Only - DANGEROUS in Production!)
// ========================================================================
// ?? WARNING: This endpoint should ONLY be enabled in development!
// It exposes the private key which should NEVER be shared.
// In production, use Azure Key Vault or environment variables.
// ========================================================================

#if DEBUG
app.MapPost("/api/keys/generate", () =>
    {
        var (privateKey, publicKey) = SecurityApp.API.Helpers.RsaKeyGenerator.GenerateKeyPair();

        return Results.Ok(new
        {
            warning = "?? NEVER expose private key in production! Use User Secrets or Key Vault.",
            privateKey = privateKey,
            publicKey = publicKey,
            algorithm = "RS256",
            keySize = 2048,
            instructions = new
            {
                userSecrets = new[]
                {
                    "dotnet user-secrets init",
                    $"dotnet user-secrets set \"Jwt:PrivateKey\" \"{privateKey.Replace("\n", "\\n")}\"",
                    $"dotnet user-secrets set \"Jwt:PublicKey\" \"{publicKey.Replace("\n", "\\n")}\""
                },
                appsettings = "Copy the keys above to appsettings.Development.json (NOT appsettings.json)",
                production = "Use Azure Key Vault, AWS Secrets Manager, or environment variables"
            }
        });
    })
    .WithName("GenerateKeyPair")
    .WithOpenApi()
    .WithSummary("?? DEVELOPMENT ONLY: Generate new RSA key pair")
    .WithDescription("?? WARNING: This endpoint is only available in DEBUG mode. Never use in production!");

app.MapGet("/api/keys/validate", (IOptions<JwtOptions> jwtOptions) =>
    {
        var options = jwtOptions.Value;

        var isValid = SecurityApp.API.Helpers.RsaKeyGenerator.ValidateKeyPair(
            options.PrivateKey,
            options.PublicKey);

        return Results.Ok(new
        {
            isValidKeyPair = isValid,
            publicKey = options.PublicKey,
            message = isValid
                ? "? Keys are valid and matching"
                : "? Keys are invalid or do not match"
        });
    })
    .WithName("ValidateKeyPair")
    .WithOpenApi()
    .WithSummary("?? DEVELOPMENT ONLY: Validate RSA key pair")
    .WithDescription("Checks if the configured private and public keys are a valid matching pair.");
#endif

app.MapGet("/api/products", [Authorize(Policy = "ProductsRead")]() =>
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

app.MapGet("/api/orders", [Authorize(Policy = "OrdersRead")](HttpContext context) =>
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

