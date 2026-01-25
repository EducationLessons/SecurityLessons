using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityApp.API.Data;
using SecurityApp.API.DTOs;
using SecurityApp.API.Models;
using SecurityApp.API.Services;

namespace SecurityApp.API.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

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

        group.MapPost("/revoke-access-token", RevokeAccessToken)
            .WithName("RevokeAccessToken")
            .WithOpenApi();

        group.MapPost("/forgot-password", ForgotPassword)
            .WithName("ForgotPassword")
            .WithOpenApi();

        group.MapPost("/reset-password", ResetPassword)
            .WithName("ResetPassword")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> Register(
        [FromBody] RegisterRequest request,
        UserManager<ApplicationUser> userManager,
        IReferenceTokenService tokenService,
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
            EmailConfirmed = true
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

        var accessTokenValue = tokenService.GenerateAccessToken();
        var refreshTokenValue = tokenService.GenerateRefreshToken();

        await dbContext.AccessTokens.AddAsync(new AccessToken
        {
            Token = accessTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60)
        });

        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = refreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse
        {
            AccessToken = accessTokenValue,
            RefreshToken = refreshTokenValue,
            ExpiresIn = 3600
        });
    }

    private static async Task<IResult> Login(
        [FromBody] LoginRequest request,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IReferenceTokenService tokenService,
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

        var accessTokenValue = tokenService.GenerateAccessToken();
        var refreshTokenValue = tokenService.GenerateRefreshToken();

        await dbContext.AccessTokens.AddAsync(new AccessToken
        {
            Token = accessTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60)
        });

        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = refreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse
        {
            AccessToken = accessTokenValue,
            RefreshToken = refreshTokenValue,
            ExpiresIn = 3600
        });
    }

    private static async Task<IResult> RefreshToken(
        [FromBody] RefreshTokenRequest request,
        IReferenceTokenService tokenService,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext)
    {
        var storedAccessToken = await dbContext.AccessTokens
            .FirstOrDefaultAsync(at => at.Token == request.AccessToken);

        if (storedAccessToken is null)
        {
            return Results.BadRequest(new { Message = "Invalid access token" });
        }

        var userId = storedAccessToken.UserId;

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

        var newAccessTokenValue = tokenService.GenerateAccessToken();
        var newRefreshTokenValue = tokenService.GenerateRefreshToken();

        storedAccessToken.IsRevoked = true;
        storedRefreshToken.IsRevoked = true;

        await dbContext.AccessTokens.AddAsync(new AccessToken
        {
            Token = newAccessTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60)
        });

        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = newRefreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await dbContext.SaveChangesAsync();

        return Results.Ok(new AuthResponse
        {
            AccessToken = newAccessTokenValue,
            RefreshToken = newRefreshTokenValue,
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

        return Results.Ok(new { Message = "Refresh token revoked successfully" });
    }

    private static async Task<IResult> RevokeAccessToken(
        [FromBody] RevokeAccessTokenRequest request,
        ApplicationDbContext dbContext)
    {
        var accessToken = await dbContext.AccessTokens
            .FirstOrDefaultAsync(at => at.Token == request.AccessToken);

        if (accessToken is null)
        {
            return Results.NotFound(new { Message = "Access token not found" });
        }

        accessToken.IsRevoked = true;
        await dbContext.SaveChangesAsync();

        return Results.Ok(new { Message = "Access token revoked successfully" });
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
}
