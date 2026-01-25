using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace SecurityApp.API.Middleware;

public class JwtValidationDetailsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtValidationDetailsMiddleware> _logger;

    public JwtValidationDetailsMiddleware(RequestDelegate next, ILogger<JwtValidationDetailsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader["Bearer ".Length..].Trim();
            
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                
                var now = DateTime.UtcNow;
                var validFrom = jwtToken.ValidFrom;
                var validTo = jwtToken.ValidTo;
                
                _logger.LogInformation(
                    "JWT Token Details - Issuer: {Issuer}, Audience: {Audience}, ValidFrom: {ValidFrom}, ValidTo: {ValidTo}, Now: {Now}, IsExpired: {IsExpired}",
                    jwtToken.Issuer,
                    string.Join(", ", jwtToken.Audiences),
                    validFrom,
                    validTo,
                    now,
                    now > validTo);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read JWT token details");
            }
        }
        
        await _next(context);
    }
}
