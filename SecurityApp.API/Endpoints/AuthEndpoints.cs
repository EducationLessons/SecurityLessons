using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SecurityApp.API.Data;
using SecurityApp.API.DTOs;
using SecurityApp.API.Extensions;
using SecurityApp.API.Models;
using SecurityApp.API.Services;

namespace SecurityApp.API.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/create-role", CreateRole)
            .WithName("create-role")
            .WithOpenApi();


        group.MapPost("/register", Register)
            .WithName("Register")
            .WithOpenApi();

        group.MapPost("/login", Login)
            .WithName("Login")
            .WithOpenApi();

        group.MapPost("/refresh", RefreshToken)
            .WithName("RefreshToken")
            .WithOpenApi();

        group.MapPost("/revoke", RevokeToken)
            .RequireAuthorization()
            .WithName("RevokeToken")
            .WithOpenApi();

        group.MapPost("/forgot-password", ForgotPassword)
            .WithName("ForgotPassword")
            .WithOpenApi();

        group.MapPost("/reset-password", ResetPassword)
            .WithName("ResetPassword")
            .WithOpenApi();

        group.MapGet("/validate-token", ValidateToken)
            .RequireAuthorization()
            .WithName("ValidateToken")
            .WithOpenApi();

        return app;
    }

    private static IResult ValidateToken(HttpContext httpContext)
    {
        var authHeader = httpContext.Request.Headers.Authorization.FirstOrDefault();
        
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Results.BadRequest(new { Message = "No bearer token provided" });
        }

        var token = authHeader["Bearer ".Length..].Trim();
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        
        try
        {
            var jwtToken = handler.ReadJwtToken(token);
            var now = DateTime.UtcNow;
            
            return Results.Ok(new
            {
                Issuer = jwtToken.Issuer,
                Audiences = jwtToken.Audiences,
                ValidFrom = jwtToken.ValidFrom,
                ValidTo = jwtToken.ValidTo,
                CurrentTime = now,
                IsExpired = now > jwtToken.ValidTo,
                TimeUntilExpiry = jwtToken.ValidTo - now,
                Claims = jwtToken.Claims.Select(c => new { c.Type, c.Value })
            });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { Message = "Invalid token format", Error = ex.Message });
        }
    }

    private static async Task<IResult> Register(
        [FromBody] RegisterRequest request,
        HttpContext httpContext,
        UserManager<ApplicationUser> userManager,
        IJwtTokenService tokenService,
        ApplicationDbContext dbContext)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return Results.BadRequest(new { Message = "User with this email already exists" });
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true // Auto-confirm for simplicity
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return Results.BadRequest(new
            {
                Message = "Registration failed",
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        var roles = await userManager.GetRolesAsync(user);
        var clientIpHash = httpContext.GetClientIpAddressHash();
        var userAgentHash = httpContext.GetUserAgentHash();
        var accessToken = tokenService.GenerateAccessToken(user, roles, clientIpHash, userAgentHash);
        var refreshToken = tokenService.GenerateRefreshToken();

        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 3600
        });
    }

    private static async Task<IResult> Login(
        [FromBody] LoginRequest request,
        HttpContext httpContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService tokenService,
        ApplicationDbContext dbContext)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return Results.Unauthorized();
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return Results.BadRequest(new { Message = "Account is locked out" });
        }

        if (!result.Succeeded)
        {
            return Results.Unauthorized();
        }

        var claims = userManager.GetClaimsAsync(user);


        var roles = await userManager.GetRolesAsync(user);
        var clientIpHash = httpContext.GetClientIpAddressHash();
        var userAgentHash = httpContext.GetUserAgentHash();
        var accessToken = tokenService.GenerateAccessToken(user, roles, clientIpHash, userAgentHash);
        var refreshToken = tokenService.GenerateRefreshToken();

        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 3600
        });
    }

    private static async Task<IResult> RefreshToken(
        [FromBody] RefreshTokenRequest request,
        HttpContext httpContext,
        IJwtTokenService tokenService,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext)
    {
        var principal = tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        if (principal is null)
        {
            return Results.BadRequest(new { Message = "Invalid access token" });
        }

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Results.BadRequest(new { Message = "Invalid token claims" });
        }

        var storedRefreshToken = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && rt.UserId == userId);

        if (storedRefreshToken is null || storedRefreshToken.IsRevoked || storedRefreshToken.ExpiresAt < DateTime.UtcNow)
        {
            return Results.BadRequest(new { Message = "Invalid or expired refresh token" });
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Results.BadRequest(new { Message = "User not found" });
        }

        var roles = await userManager.GetRolesAsync(user);
        var clientIpHash = httpContext.GetClientIpAddressHash();
        var userAgentHash = httpContext.GetUserAgentHash();
        var newAccessToken = tokenService.GenerateAccessToken(user, roles, clientIpHash, userAgentHash);
        var newRefreshToken = tokenService.GenerateRefreshToken();

        storedRefreshToken.IsRevoked = true;
        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = newRefreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = 3600
        });
    }

    private static async Task<IResult> RevokeToken(
        [FromBody] RefreshTokenRequest request,
        ApplicationDbContext dbContext)
    {
        var refreshToken = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (refreshToken is null)
        {
            return Results.NotFound(new { Message = "Token not found" });
        }

        refreshToken.IsRevoked = true;
        await dbContext.SaveChangesAsync();

        return Results.Ok(new { Message = "Token revoked successfully" });
    }

    private static async Task<IResult> ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        UserManager<ApplicationUser> userManager)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            // Don't reveal that the user does not exist
            return Results.Ok(new ForgotPasswordResponse
            {
                Message = "If the email exists, a password reset link has been sent."
            });
        }

        var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);

        // TODO: Send email with reset token
        // For development, you can log the token or return it
        // In production, send it via email service
        // Example: await emailService.SendPasswordResetEmailAsync(user.Email, resetToken);

        // For development purposes only - remove in production
        Console.WriteLine($"Password Reset Token for {user.Email}: {resetToken}");

        return Results.Ok(new ForgotPasswordResponse
        {
            Message = "If the email exists, a password reset link has been sent."
        });
    }

    private static async Task<IResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        UserManager<ApplicationUser> userManager)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return Results.BadRequest(new { Message = "Invalid password reset request" });
        }

        var result = await userManager.ResetPasswordAsync(user, request.ResetToken, request.NewPassword);

        if (!result.Succeeded)
        {
            return Results.BadRequest(new
            {
                Message = "Password reset failed",
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return Results.Ok(new { Message = "Password has been reset successfully" });
    }


    private static async Task<IResult> CreateRole(
        HttpContext httpContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        var result = await roleManager.CreateAsync(new IdentityRole("admin"));

        if (!result.Succeeded)
        {
        }

        var user = await userManager.FindByEmailAsync("f-cakiroglu@outlook.com");
        var result2 = await userManager.AddToRoleAsync(user, "admin");

        return Results.Ok();
    }
}
