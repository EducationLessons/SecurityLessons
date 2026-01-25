using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecurityApp.API.Models;
using SecurityApp.API.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace SecurityApp.API.Services;

public interface ITokenService
{
    TokenResponse? GenerateToken(string clientId);
    bool ValidateClient(string clientId, string clientSecret);
}

public class TokenService : ITokenService
{
    private readonly JwtOptions _jwtOptions;
    private readonly OAuthOptions _oauthOptions;

    public TokenService(IOptions<JwtOptions> jwtOptions, IOptions<OAuthOptions> oauthOptions)
    {
        _jwtOptions = jwtOptions.Value;
        _oauthOptions = oauthOptions.Value;
    }

    public bool ValidateClient(string clientId, string clientSecret)
    {
        var client = _oauthOptions.Clients
            .FirstOrDefault(c => c.ClientId == clientId && c.ClientSecret == clientSecret);
        
        return client is not null;
    }

    public TokenResponse? GenerateToken(string clientId)
    {
        var client = _oauthOptions.Clients.FirstOrDefault(c => c.ClientId == clientId);
        if (client is null)
        {
            return null;
        }

        // Load RSA private key for signing
        var rsa = RSA.Create();
        rsa.ImportFromPem(_jwtOptions.PrivateKey);
        
        var securityKey = new RsaSecurityKey(rsa);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.RsaSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, clientId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("client_id", clientId)
        };

        foreach (var scope in client.Scopes)
        {
            claims.Add(new Claim("scope", scope));
        }

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes),
            signingCredentials: credentials
        );

        var tokenHandler = new JwtSecurityTokenHandler();
        var accessToken = tokenHandler.WriteToken(token);

        return new TokenResponse
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresIn = _jwtOptions.ExpirationMinutes * 60
        };
    }
}
