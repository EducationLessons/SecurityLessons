# RSA Key Configuration - Quick Start Guide

## Problem: Configuration Not Loading

If you're seeing issues with configuration not loading, here's the fix:

### ? What Was Changed

**Before (problematic):**
```csharp
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
ArgumentNullException.ThrowIfNull(jwtOptions);
```

**After (fixed):**
```csharp
var jwtOptions = new JwtOptions();
builder.Configuration.GetSection("Jwt").Bind(jwtOptions);

// Validate required fields
if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
    throw new InvalidOperationException("JWT Issuer not configured");
// ... more validation
```

### Why This Fixes It

1. **`Bind()` is more reliable** than `Get<T>()` for complex objects
2. **Creates instance first**, then binds values
3. **Explicit validation** shows exactly what's missing
4. **Better error messages** for debugging

## Quick Setup (3 Steps)

### Step 1: Run the Application

```bash
dotnet run
```

You'll see auto-generated keys in the console output.

### Step 2: Copy Keys to User Secrets

The console will show commands like:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:PrivateKey" "-----BEGIN RSA PRIVATE KEY-----..."
dotnet user-secrets set "Jwt:PublicKey" "-----BEGIN PUBLIC KEY-----..."
```

**Copy and run these commands!**

### Step 3: Verify

Restart the app:

```bash
dotnet run
```

You should see:
```
? Configuration loaded: Issuer=http://localhost:5292, ...
? RSA keys loaded successfully
```

## Alternative: Use API Endpoint

### Generate Keys via API

```bash
# Start the app
dotnet run

# In another terminal, call the endpoint
curl -X POST http://localhost:5292/api/keys/generate
```

Copy the returned keys and save to User Secrets.

## Troubleshooting

### ? "JWT Issuer is not configured"

**Problem:** appsettings.json missing Jwt section

**Fix:** Ensure appsettings.json has:
```json
{
  "Jwt": {
    "Issuer": "http://localhost:5292",
    "Audience": "http://localhost:5292",
    "ExpirationMinutes": 60,
    "PrivateKey": "",
    "PublicKey": ""
  }
}
```

### ? "Invalid RSA keys in configuration"

**Problem:** Keys are empty or invalid

**Fix:** Follow Step 2 above to set keys in User Secrets

### ? Configuration not loading at all

**Problem:** Wrong configuration source

**Fix:** Check that appsettings.json is in the same directory as the .csproj file

## Configuration Priority

ASP.NET Core loads configuration in this order (later overrides earlier):

1. `appsettings.json`
2. `appsettings.Development.json` (in Development)
3. **User Secrets** (in Development) ? Recommended for keys
4. Environment Variables
5. Command Line Arguments

### ? Recommended Setup

- **appsettings.json**: Issuer, Audience, ExpirationMinutes
- **User Secrets**: PrivateKey, PublicKey (Development)
- **Azure Key Vault**: PrivateKey, PublicKey (Production)

## Verify Your Setup

Run this to check User Secrets:

```bash
dotnet user-secrets list
```

Should show:
```
Jwt:PrivateKey = -----BEGIN RSA PRIVATE KEY-----...
Jwt:PublicKey = -----BEGIN PUBLIC KEY-----...
```

## Additional Commands

```bash
# Initialize User Secrets (one time)
dotnet user-secrets init

# Set a value
dotnet user-secrets set "Jwt:PrivateKey" "your-key-here"

# Remove a value
dotnet user-secrets remove "Jwt:PrivateKey"

# Clear all secrets
dotnet user-secrets clear

# List all secrets
dotnet user-secrets list
```

---

**Status:** ? Fixed  
**Method:** Changed from `Get<T>()` to `Bind()` with validation  
**Impact:** More reliable configuration loading
