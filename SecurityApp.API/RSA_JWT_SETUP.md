# JWT Asymmetric Key Configuration (RSA)

This project uses **RSA asymmetric encryption** for JWT token signing and validation. This is more secure than symmetric keys because:

- ? Private key only needed for token generation (signing)
- ? Public key can be distributed safely for token validation
- ? Follows industry best practices (OAuth 2.0, OpenID Connect)
- ? Key rotation is easier

## Quick Start

### Option 1: Generate Keys with OpenSSL (Recommended)

```powershell
# Run the PowerShell script
.\generate-rsa-keys.ps1

# Or manually with OpenSSL:
openssl genpkey -algorithm RSA -out private_key.pem -pkeyopt rsa_keygen_bits:2048
openssl rsa -pubout -in private_key.pem -out public_key.pem
```

### Option 2: Generate Keys with C# (Development)

```csharp
using SecurityApp.API.Helpers;

// Generate and print keys
RsaKeyGenerator.GenerateAndPrintKeys();

// Or get keys programmatically
var (privateKey, publicKey) = RsaKeyGenerator.GenerateKeyPair();
```

## Configuration

### Development (User Secrets)

**Recommended for local development:**

```bash
# Initialize user secrets
dotnet user-secrets init

# Set private key
dotnet user-secrets set "Jwt:PrivateKey" "-----BEGIN RSA PRIVATE KEY-----
YOUR_PRIVATE_KEY_CONTENT_HERE
-----END RSA PRIVATE KEY-----"

# Set public key
dotnet user-secrets set "Jwt:PublicKey" "-----BEGIN PUBLIC KEY-----
YOUR_PUBLIC_KEY_CONTENT_HERE
-----END PUBLIC KEY-----"
```

### Production (Azure Key Vault)

**Recommended for production:**

```csharp
// Program.cs
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{builder.Configuration["KeyVaultName"]}.vault.azure.net/"),
    new DefaultAzureCredential());

// Store in Key Vault:
// - Secret: "Jwt--PrivateKey" (value: full PEM private key)
// - Secret: "Jwt--PublicKey" (value: full PEM public key)
```

### appsettings.json (Not Recommended for Production)

```json
{
  "Jwt": {
    "PrivateKey": "-----BEGIN RSA PRIVATE KEY-----\nMII...\n-----END RSA PRIVATE KEY-----",
    "PublicKey": "-----BEGIN PUBLIC KEY-----\nMII...\n-----END PUBLIC KEY-----",
    "Issuer": "http://localhost:5292",
    "Audience": "http://localhost:5292",
    "ExpirationMinutes": 60
  }
}
```

?? **Never commit private keys to Git!**

## How It Works

### Token Generation (Signing with Private Key)

```csharp
// TokenService.cs
var rsa = RSA.Create();
rsa.ImportFromPem(_jwtOptions.PrivateKey);

var securityKey = new RsaSecurityKey(rsa);
var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.RsaSha256);

var token = new JwtSecurityToken(
    issuer: _jwtOptions.Issuer,
    audience: _jwtOptions.Audience,
    claims: claims,
    expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes),
    signingCredentials: credentials  // Signs with private key
);
```

### Token Validation (Verifying with Public Key)

```csharp
// Program.cs
var rsa = RSA.Create();
rsa.ImportFromPem(jwtOptions.PublicKey);
var securityKey = new RsaSecurityKey(rsa);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,  // Validates with public key
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience
        };
    });
```

## Security Best Practices

### ? DO

- Use User Secrets for development
- Use Azure Key Vault/AWS Secrets Manager in production
- Use 2048-bit or 4096-bit RSA keys
- Rotate keys regularly (every 6-12 months)
- Keep private keys encrypted at rest
- Use separate keys per environment (dev, staging, prod)
- Monitor key usage and access logs

### ? DON'T

- Commit private keys to Git
- Share private keys via email/Slack
- Store private keys in appsettings.json in production
- Use the same keys across environments
- Ignore key rotation
- Use weak key sizes (< 2048 bits)

## Testing

### Get a Token

```bash
curl -X POST http://localhost:5292/oauth/token \
  -H "Content-Type: application/json" \
  -d '{
    "grant_type": "client_credentials",
    "client_id": "client_app_1",
    "client_secret": "secret_12345"
  }'
```

### Verify Token

```bash
# Install jwt-cli: cargo install jwt-cli

# Decode token (no verification)
jwt decode <your_token>

# Verify token with public key
jwt decode --secret @public_key.pem <your_token>
```

### Call Protected Endpoint

```bash
curl -X GET http://localhost:5292/api/products \
  -H "Authorization: Bearer <your_token>"
```

## Key Rotation

### Step 1: Generate New Keys

```powershell
.\generate-rsa-keys.ps1
# Save as private_key_v2.pem and public_key_v2.pem
```

### Step 2: Update Configuration

```csharp
// Support both old and new keys during transition
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuerSigningKey = true,
    IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
    {
        // Return both old and new public keys
        var keys = new List<SecurityKey>
        {
            GetPublicKey("v1"),  // Old key
            GetPublicKey("v2")   // New key
        };
        return keys;
    }
};
```

### Step 3: Update Token Generation

```csharp
// Start signing with new private key
rsa.ImportFromPem(_jwtOptions.PrivateKeyV2);
```

### Step 4: Remove Old Key

After all tokens expire (after `ExpirationMinutes`), remove old key support.

## Troubleshooting

### "IDX10500: Signature validation failed"

- Verify public key matches private key
- Check key format (should be PEM)
- Ensure no extra whitespace in keys

### "Cannot read PEM"

- Keys must be in PEM format
- Include BEGIN/END markers
- Use `\n` for newlines in JSON

### Validate Key Pair

```csharp
using SecurityApp.API.Helpers;

var isValid = RsaKeyGenerator.ValidateKeyPair(privateKey, publicKey);
Console.WriteLine($"Keys are valid: {isValid}");
```

## References

- [RFC 7517 - JSON Web Key (JWK)](https://datatracker.ietf.org/doc/html/rfc7517)
- [RFC 7518 - JSON Web Algorithms (JWA)](https://datatracker.ietf.org/doc/html/rfc7518)
- [Microsoft - Token signing](https://learn.microsoft.com/en-us/azure/active-directory/develop/active-directory-certificate-credentials)
- [OWASP - Key Management](https://cheatsheetseries.owasp.org/cheatsheets/Key_Management_Cheat_Sheet.html)

## Migration from Symmetric Keys

The old `SecretKey` property is marked as `[Obsolete]`. To migrate:

1. Generate RSA key pair
2. Add `PrivateKey` and `PublicKey` to configuration
3. Update token generation code (TokenService)
4. Update token validation code (Program.cs)
5. Remove `SecretKey` from appsettings after migration

---

**Security Level:** ?????? High (Asymmetric RSA-2048)  
**Industry Standard:** ? Yes (OAuth 2.0, OpenID Connect)  
**Production Ready:** ? Yes (with Key Vault)
