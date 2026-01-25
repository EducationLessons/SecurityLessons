# Testing RSA Key Endpoints

This document shows how to test the RSA key endpoints.

## Available Endpoints

### 1. Public Key Endpoint (? Safe for Production)

**JWKS Format (Standard OAuth 2.0):**
```bash
GET http://localhost:5292/.well-known/jwks
```

**Simple Format:**
```bash
GET http://localhost:5292/api/keys/public
```

**Response:**
```json
{
  "publicKey": "-----BEGIN PUBLIC KEY-----\n...\n-----END PUBLIC KEY-----",
  "algorithm": "RS256",
  "keySize": 2048,
  "usage": "This public key can be used to verify JWT tokens issued by this server"
}
```

### 2. Generate New Keys (?? Development Only)

**Generate new RSA key pair:**
```bash
POST http://localhost:5292/api/keys/generate
```

**Response:**
```json
{
  "warning": "?? NEVER expose private key in production! Use User Secrets or Key Vault.",
  "privateKey": "-----BEGIN RSA PRIVATE KEY-----\n...\n-----END RSA PRIVATE KEY-----",
  "publicKey": "-----BEGIN PUBLIC KEY-----\n...\n-----END PUBLIC KEY-----",
  "algorithm": "RS256",
  "keySize": 2048,
  "instructions": {
    "userSecrets": [
      "dotnet user-secrets init",
      "dotnet user-secrets set \"Jwt:PrivateKey\" \"...\"",
      "dotnet user-secrets set \"Jwt:PublicKey\" \"...\""
    ],
    "appsettings": "Copy the keys above to appsettings.Development.json (NOT appsettings.json)",
    "production": "Use Azure Key Vault, AWS Secrets Manager, or environment variables"
  }
}
```

### 3. Validate Key Pair (?? Development Only)

**Check if current keys are valid:**
```bash
GET http://localhost:5292/api/keys/validate
```

**Response:**
```json
{
  "isValidKeyPair": true,
  "publicKey": "-----BEGIN PUBLIC KEY-----\n...\n-----END PUBLIC KEY-----",
  "message": "? Keys are valid and matching"
}
```

## Testing with cURL

### Get Public Key

```bash
curl -X GET http://localhost:5292/api/keys/public | jq
```

### Get JWKS

```bash
curl -X GET http://localhost:5292/.well-known/jwks | jq
```

### Generate New Keys (Development Only)

```bash
curl -X POST http://localhost:5292/api/keys/generate | jq
```

### Validate Keys (Development Only)

```bash
curl -X GET http://localhost:5292/api/keys/validate | jq
```

## Testing with REST Client (VS Code)

Create a file `test-keys.http`:

```http
### Get Public Key
GET http://localhost:5292/api/keys/public

### Get JWKS
GET http://localhost:5292/.well-known/jwks

### Generate New Keys (Development Only)
POST http://localhost:5292/api/keys/generate

### Validate Keys (Development Only)
GET http://localhost:5292/api/keys/validate
```

## Complete Workflow

### 1. Generate New Keys

```bash
# Call the endpoint
curl -X POST http://localhost:5292/api/keys/generate > keys.json

# View generated keys
cat keys.json | jq
```

### 2. Configure User Secrets

```bash
# Initialize user secrets
dotnet user-secrets init

# Set private key (from keys.json)
dotnet user-secrets set "Jwt:PrivateKey" "$(cat keys.json | jq -r '.privateKey')"

# Set public key (from keys.json)
dotnet user-secrets set "Jwt:PublicKey" "$(cat keys.json | jq -r '.publicKey')"

# Verify
dotnet user-secrets list
```

### 3. Validate Configuration

```bash
# Restart the app
dotnet run

# Validate keys
curl -X GET http://localhost:5292/api/keys/validate | jq
```

### 4. Get Token and Test

```bash
# Get access token
curl -X POST http://localhost:5292/oauth/token \
  -H "Content-Type: application/json" \
  -d '{
    "grant_type": "client_credentials",
    "client_id": "client_app_1",
    "client_secret": "secret_12345"
  }' | jq -r '.access_token' > token.txt

# Call protected endpoint
curl -X GET http://localhost:5292/api/products \
  -H "Authorization: Bearer $(cat token.txt)" | jq
```

## PowerShell Examples

### Get Public Key
```powershell
$response = Invoke-RestMethod -Uri "http://localhost:5292/api/keys/public" -Method Get
$response | ConvertTo-Json -Depth 10
```

### Generate New Keys
```powershell
$keys = Invoke-RestMethod -Uri "http://localhost:5292/api/keys/generate" -Method Post

# Save to file
$keys | ConvertTo-Json -Depth 10 | Out-File "generated-keys.json"

# Show private key
Write-Host "Private Key:" -ForegroundColor Yellow
Write-Host $keys.privateKey

# Show public key
Write-Host "`nPublic Key:" -ForegroundColor Green
Write-Host $keys.publicKey
```

### Set User Secrets (PowerShell)
```powershell
# Generate keys
$keys = Invoke-RestMethod -Uri "http://localhost:5292/api/keys/generate" -Method Post

# Set user secrets
dotnet user-secrets init
dotnet user-secrets set "Jwt:PrivateKey" $keys.privateKey
dotnet user-secrets set "Jwt:PublicKey" $keys.publicKey

Write-Host "? Keys configured in User Secrets" -ForegroundColor Green
```

### Validate Keys
```powershell
$validation = Invoke-RestMethod -Uri "http://localhost:5292/api/keys/validate" -Method Get

if ($validation.isValidKeyPair) {
    Write-Host "? Keys are valid!" -ForegroundColor Green
} else {
    Write-Host "? Keys are invalid!" -ForegroundColor Red
}

$validation | ConvertTo-Json -Depth 10
```

## Security Notes

### ? Safe Endpoints (Production)

- `GET /.well-known/jwks` - Standard JWKS endpoint
- `GET /api/keys/public` - Public key only

These endpoints only expose the **public key**, which is safe to share.

### ?? Dangerous Endpoints (Development Only)

- `POST /api/keys/generate` - Exposes private key!
- `GET /api/keys/validate` - May expose key information

These endpoints are **ONLY available in DEBUG mode** and should **NEVER** be deployed to production.

### Production Deployment

When deploying to production:

1. **These endpoints are automatically disabled** (compiled out with `#if DEBUG`)
2. Use Azure Key Vault or AWS Secrets Manager for key storage
3. Only expose the JWKS endpoint for public key distribution

## Standard OAuth 2.0 JWKS

The `/.well-known/jwks` endpoint follows the **OAuth 2.0** and **OpenID Connect** standards:

```json
{
  "keys": [
    {
      "kty": "RSA",
      "use": "sig",
      "alg": "RS256",
      "kid": "default",
      "pem": "-----BEGIN PUBLIC KEY-----\n...\n-----END PUBLIC KEY-----"
    }
  ]
}
```

This format is compatible with:
- Auth0
- Okta
- Azure AD
- AWS Cognito
- Most OAuth 2.0 libraries

## Troubleshooting

### Endpoints Not Found

**Problem:** 404 when calling `/api/keys/generate`

**Solution:** Ensure you're running in DEBUG mode:
```bash
dotnet run --configuration Debug
```

### Invalid Keys

**Problem:** Validation returns false

**Solutions:**
1. Generate new keys: `POST /api/keys/generate`
2. Copy both keys correctly (including BEGIN/END markers)
3. Ensure no extra whitespace or line breaks

### Token Signature Validation Failed

**Problem:** Tokens fail validation

**Steps:**
1. Validate keys: `GET /api/keys/validate`
2. Check public key matches: `GET /api/keys/public`
3. Regenerate keys if needed: `POST /api/keys/generate`

---

**Created:** January 2025  
**Security Level:** ?? High (RSA-2048)  
**Production Safe:** ? Yes (public key endpoints only)
