# SecurityApp.API.http - Updated Endpoints

## ? What Was Added

Your `SecurityApp.API.http` file has been updated with **RSA Key Management endpoints**. Here's what's new:

### ?? New RSA Key Management Section

```http
### ============================================
### RSA KEY MANAGEMENT ENDPOINTS
### ============================================
```

#### 1. Get Public Key (?? Production Safe)
```http
GET {{SecurityApp.API_HostAddress}}/api/keys/public
```
- Returns RSA public key in PEM format
- ? Safe to use in production
- Use this to verify JWT tokens

#### 2. Get JWKS (?? Production Safe)
```http
GET {{SecurityApp.API_HostAddress}}/.well-known/jwks
```
- Returns public key in JSON Web Key Set format
- ? OAuth 2.0 standard endpoint
- Compatible with Auth0, Okta, Azure AD, etc.

#### 3. Generate Key Pair (?? Development Only)
```http
POST {{SecurityApp.API_HostAddress}}/api/keys/generate
```
- Generates new 2048-bit RSA key pair
- ?? Only available in DEBUG mode
- Returns both private and public keys

#### 4. Validate Key Pair (?? Development Only)
```http
GET {{SecurityApp.API_HostAddress}}/api/keys/validate
```
- Checks if configured keys are valid
- ?? Only available in DEBUG mode
- Useful for troubleshooting

### ?? New Complete Workflows

#### WORKFLOW 1: Generate and Configure Keys
```http
### Step 1: Generate new RSA key pair
POST {{SecurityApp.API_HostAddress}}/api/keys/generate

### Step 2: Validate the keys
GET {{SecurityApp.API_HostAddress}}/api/keys/validate

### Step 3: Copy to User Secrets
# Run in terminal:
# dotnet user-secrets set "Jwt:PrivateKey" "<private_key>"
# dotnet user-secrets set "Jwt:PublicKey" "<public_key>"
```

#### WORKFLOW 2: OAuth Flow with Public Key
```http
### Step 1: Get public key
GET {{SecurityApp.API_HostAddress}}/api/keys/public

### Step 2: Get access token
POST {{SecurityApp.API_HostAddress}}/oauth/token

### Step 3: Use token
GET {{SecurityApp.API_HostAddress}}/api/products
Authorization: Bearer {{tokenFlow.response.body.access_token}}
```

#### WORKFLOW 3: JWKS Discovery
```http
### Step 1: Discover JWKS
GET {{SecurityApp.API_HostAddress}}/.well-known/jwks

### Step 2: Get token
POST {{SecurityApp.API_HostAddress}}/oauth/token

### Step 3: Use token
GET {{SecurityApp.API_HostAddress}}/api/orders
Authorization: Bearer {{jwksToken.response.body.access_token}}
```

## ?? Quick Testing Guide

### Test in Visual Studio / VS Code

1. **Open file:** `SecurityApp.API.http`
2. **Start API:** `dotnet run`
3. **Click "Send Request"** on any endpoint

### Order of Testing

```
1. Generate Keys (Development)
   ??> POST /api/keys/generate
   
2. Validate Keys
   ??> GET /api/keys/validate
   
3. Get Public Key
   ??> GET /api/keys/public
   
4. Get Token
   ??> POST /oauth/token
   
5. Test Protected Endpoints
   ??> GET /api/products
   ??> GET /api/orders
```

## ?? File Structure

### Before:
```
SecurityApp.API.http
??? OAuth Token Flow
??? Protected Endpoints
??? Error Scenarios
```

### After:
```
SecurityApp.API.http
??? ?? RSA Key Management Endpoints (4 endpoints)
?   ??? Get Public Key
?   ??? Get JWKS
?   ??? Generate Key Pair
?   ??? Validate Key Pair
??? OAuth Token Flow
??? Protected Endpoints
??? Error Scenarios
??? ?? Complete Workflow Examples (3 workflows)
```

## ?? Security Notes

### ?? Safe to Use Anywhere
- `GET /api/keys/public`
- `GET /.well-known/jwks`

### ?? Development Only
- `POST /api/keys/generate` - Only in DEBUG
- `GET /api/keys/validate` - Only in DEBUG

### ?? Important
- **Development endpoints auto-disabled in Release build**
- **Never commit private keys to Git**
- **Use User Secrets for development**
- **Use Azure Key Vault for production**

## ?? Usage Examples

### Generate and Configure New Keys

1. **Run the generate endpoint:**
```http
POST http://localhost:5292/api/keys/generate
```

2. **Copy the response keys**

3. **Configure User Secrets:**
```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:PrivateKey" "-----BEGIN RSA PRIVATE KEY-----..."
dotnet user-secrets set "Jwt:PublicKey" "-----BEGIN PUBLIC KEY-----..."
```

4. **Restart and validate:**
```http
GET http://localhost:5292/api/keys/validate
```

### Get Token with New Keys

1. **Get token:**
```http
POST http://localhost:5292/oauth/token
Content-Type: application/json

{
  "grant_type": "client_credentials",
  "client_id": "client_app_1",
  "client_secret": "secret_12345"
}
```

2. **Use token:**
```http
GET http://localhost:5292/api/products
Authorization: Bearer <your_token>
```

## ?? Summary

? **4 new key management endpoints** added  
? **3 complete workflow examples** added  
? **Production-safe endpoints** (public key only)  
? **Development endpoints** (auto-disabled in production)  
? **Clear security warnings** on all endpoints  
? **OAuth 2.0 standard** JWKS endpoint included  

**Ready to test!** ??

---

**Last Updated:** January 2025  
**File:** `SecurityApp.API/SecurityApp.API.http`
