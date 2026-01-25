# RSA Key Endpoints - Quick Reference

## ?? Production-Safe Endpoints

### Public Key (Simple Format)
```http
GET /api/keys/public
```

**Response:**
```json
{
  "publicKey": "-----BEGIN PUBLIC KEY-----\n...",
  "algorithm": "RS256",
  "keySize": 2048
}
```

**Use Case:** Token verification by clients

---

### JWKS (OAuth 2.0 Standard)
```http
GET /.well-known/jwks
```

**Response:**
```json
{
  "keys": [{
    "kty": "RSA",
    "use": "sig",
    "alg": "RS256",
    "kid": "default",
    "pem": "-----BEGIN PUBLIC KEY-----\n..."
  }]
}
```

**Use Case:** Standard OAuth 2.0 discovery

---

## ?? Development-Only Endpoints

### Generate Key Pair
```http
POST /api/keys/generate
```

**Response:**
```json
{
  "warning": "?? NEVER expose private key in production!",
  "privateKey": "-----BEGIN RSA PRIVATE KEY-----\n...",
  "publicKey": "-----BEGIN PUBLIC KEY-----\n...",
  "instructions": { ... }
}
```

**?? Warning:** Only available in DEBUG mode!

---

### Validate Key Pair
```http
GET /api/keys/validate
```

**Response:**
```json
{
  "isValidKeyPair": true,
  "message": "? Keys are valid and matching"
}
```

---

## Quick Commands

### cURL

```bash
# Get public key
curl http://localhost:5292/api/keys/public | jq

# Get JWKS
curl http://localhost:5292/.well-known/jwks | jq

# Generate keys (dev only)
curl -X POST http://localhost:5292/api/keys/generate | jq

# Validate keys (dev only)
curl http://localhost:5292/api/keys/validate | jq
```

### PowerShell

```powershell
# Get public key
Invoke-RestMethod -Uri "http://localhost:5292/api/keys/public"

# Generate and configure keys
$keys = Invoke-RestMethod -Method Post -Uri "http://localhost:5292/api/keys/generate"
dotnet user-secrets set "Jwt:PrivateKey" $keys.privateKey
dotnet user-secrets set "Jwt:PublicKey" $keys.publicKey
```

---

## Security Matrix

| Endpoint | Private Key | Public Key | Production Safe |
|----------|-------------|------------|-----------------|
| `/api/keys/public` | ? | ? | ? |
| `/.well-known/jwks` | ? | ? | ? |
| `/api/keys/generate` | ?? | ?? | ? |
| `/api/keys/validate` | ? | ? | ? |

---

## Implementation Details

### Compilation Flags

```csharp
#if DEBUG
// Development endpoints here
app.MapPost("/api/keys/generate", ...);
app.MapGet("/api/keys/validate", ...);
#endif

// Production endpoints (always available)
app.MapGet("/api/keys/public", ...);
app.MapGet("/.well-known/jwks", ...);
```

### Key Loading

```csharp
// From appsettings
var rsa = RSA.Create();
rsa.ImportFromPem(jwtOptions.PublicKey);

// From User Secrets (recommended for dev)
dotnet user-secrets set "Jwt:PrivateKey" "..."

// From Azure Key Vault (recommended for prod)
builder.Configuration.AddAzureKeyVault(...);
```

---

Created: January 2025  
Mode: DEBUG endpoints auto-disabled in Release
