# ASP.NET Core Identity Setup

## Overview
This project includes ASP.NET Core Identity with EF Core and SQL Server integration, featuring built-in Identity API endpoints.

## Database Setup

### 1. Update Connection String
Update the connection string in `appsettings.json` if needed:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=SecurityAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Create Database Migration
Open Package Manager Console or Terminal and run:
```bash
dotnet ef migrations add InitialIdentity
```

### 3. Apply Migration to Database
```bash
dotnet ef database update
```

## Built-in Identity API Endpoints

After setup, the following endpoints are automatically available:

### Registration
```http
POST /register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}
```

### Login
```http
POST /login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}
```

Response includes access token and refresh token:
```json
{
  "tokenType": "Bearer",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600,
  "refreshToken": "refresh_token_here"
}
```

### Refresh Token
```http
POST /refresh
Content-Type: application/json

{
  "refreshToken": "your_refresh_token"
}
```

### Manage Account (2FA, Email, Password)
```http
POST /manage/2fa
POST /manage/info
GET /confirmEmail?userId={userId}&code={code}&changedEmail={email}
POST /resendConfirmationEmail
POST /forgotPassword
POST /resetPassword
```

### Using Access Token
Include the access token in Authorization header:
```http
GET /api/test-auth
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Password Requirements

The following password rules are configured:
- Minimum length: 8 characters
- Requires: digit, lowercase, uppercase, non-alphanumeric character

## Project Structure

```
SecurityApp.API/
??? Data/
?   ??? ApplicationDbContext.cs      # EF Core DbContext with Identity
??? Models/
?   ??? ApplicationUser.cs           # Custom Identity User model
??? Program.cs                        # Application configuration
??? appsettings.json                  # Configuration including connection string
```

## Features

? User Registration and Login  
? JWT Bearer Token Authentication  
? Refresh Token Support  
? Password Reset  
? Email Confirmation (can be enabled)  
? Two-Factor Authentication Support  
? Account Lockout  
? User Management Endpoints  

## Customization

### ApplicationUser Model
You can extend the `ApplicationUser` class with additional properties:
```csharp
public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // Add more custom properties
}
```

### Identity Options
Modify Identity settings in `Program.cs`:
```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 10;
    options.User.RequireUniqueEmail = true;
    // More options...
})
```

## Testing with cURL

### Register a new user
```bash
curl -X POST https://localhost:7000/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!@#"}'
```

### Login
```bash
curl -X POST https://localhost:7000/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!@#"}'
```

### Access protected endpoint
```bash
curl -X GET https://localhost:7000/api/test-auth \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Security Notes

?? Always use HTTPS in production  
?? Store connection strings securely (Azure Key Vault, User Secrets)  
?? Enable email confirmation in production  
?? Configure CORS appropriately  
?? Implement rate limiting  
?? Enable two-factor authentication  

## References

- [ASP.NET Core Identity Documentation](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [Identity API Endpoints](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization)
- [EF Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
