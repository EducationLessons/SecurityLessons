# RSA Key Setup - Quick Guide

## ?? Simple 3-Step Setup

### Step 1: Start the Application

```bash
dotnet run
```

You'll see a warning about temporary keys (that's OK for now).

### Step 2: Generate Real Keys

Open another terminal and call the endpoint:

```bash
curl -X POST http://localhost:5292/api/keys/generate
```

Or use the `.http` file:
- Open `SecurityApp.API.http`
- Find `### Generate New RSA Key Pair`
- Click "Send Request"

### Step 3: Save Keys to User Secrets

Copy the keys from the response and run:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:PrivateKey" "-----BEGIN RSA PRIVATE KEY-----\nYOUR_KEY\n-----END RSA PRIVATE KEY-----"
dotnet user-secrets set "Jwt:PublicKey" "-----BEGIN PUBLIC KEY-----\nYOUR_KEY\n-----END PUBLIC KEY-----"
```

**Important:** Keep the `\n` characters in the string!

### Step 4: Restart

```bash
dotnet run
```

You should now see:
```
? RSA keys loaded successfully
```

---

## ?? What Changed

### Before:
- Keys were auto-generated at startup
- Printed to console (insecure)
- Changed on every restart

### After:
- **No auto-generation** at startup
- **Temporary keys** only (with big warning)
- **Must use endpoint** to generate real keys
- **Restart required** after saving keys

### Why This Is Better:
- ? More secure (explicit action required)
- ? Keys don't change accidentally
- ? Clear workflow
- ? Production-safe (fails fast without keys)

---

## ?? Behavior Overview

### Development Mode (No Keys)
```
? ERROR: Invalid or missing RSA keys in configuration!
???????????????????????????????????????????????????????????

??  Starting with TEMPORARY keys for development...
    These keys are NOT SECURE and will change on restart!

?? TO FIX:
   1. Call: POST http://localhost:5292/api/keys/generate
   2. Copy the returned keys
   3. Save to User Secrets...
   4. Restart the application

???????????????????????????????????????????????????????????

??  Using temporary keys. Tokens issued now will be INVALID after restart!
```

### Development Mode (With Keys)
```
? RSA keys loaded successfully
```

### Production Mode (No Keys)
```
? ERROR: Invalid or missing RSA keys in configuration!
???????????????????????????????????????????????????????????

? PRODUCTION ERROR: Invalid RSA keys!
   Configure valid keys in Azure Key Vault or environment variables.
   Application cannot start without valid keys in production.

???????????????????????????????????????????????????????????

Application exits with error ?
```

---

## ?? Commands Reference

### Generate Keys via API
```bash
# Using curl
curl -X POST http://localhost:5292/api/keys/generate

# Using PowerShell
Invoke-RestMethod -Method Post -Uri http://localhost:5292/api/keys/generate
```

### Save to User Secrets
```bash
# Initialize (one time)
dotnet user-secrets init

# Set private key
dotnet user-secrets set "Jwt:PrivateKey" "-----BEGIN RSA PRIVATE KEY-----\n...\n-----END RSA PRIVATE KEY-----"

# Set public key
dotnet user-secrets set "Jwt:PublicKey" "-----BEGIN PUBLIC KEY-----\n...\n-----END PUBLIC KEY-----"
```

### Verify Secrets
```bash
dotnet user-secrets list
```

### Test Keys
```bash
# Get token
curl -X POST http://localhost:5292/oauth/token \
  -H "Content-Type: application/json" \
  -d '{"grant_type":"client_credentials","client_id":"client_app_1","client_secret":"secret_12345"}'

# Validate keys via endpoint
curl http://localhost:5292/api/keys/validate
```

---

## ?? Important Notes

### ?? Temporary Keys Warning
- Temporary keys are generated ONLY if real keys are missing
- They are different on every restart
- Tokens issued with temporary keys become invalid after restart
- This is **intentional** to encourage proper key setup

### ? When You're Done Right
You should:
1. ? Have keys in User Secrets
2. ? See "RSA keys loaded successfully" at startup
3. ? Be able to restart without keys changing
4. ? Have tokens that remain valid across restarts

### ?? Production Deployment
For production:
1. **Never use temporary keys** (app will fail to start)
2. **Use Azure Key Vault** or AWS Secrets Manager
3. **Configure as environment variables** or secure vault
4. **Rotate keys regularly** (every 6-12 months)

---

## ?? Troubleshooting

### Problem: "Keys are invalid or do not match"
**Solution:** Delete and regenerate
```bash
dotnet user-secrets remove "Jwt:PrivateKey"
dotnet user-secrets remove "Jwt:PublicKey"
# Then generate new keys via endpoint
```

### Problem: Endpoint not available
**Solution:** App must be running (even with temporary keys)
```bash
# Terminal 1
dotnet run

# Terminal 2
curl -X POST http://localhost:5292/api/keys/generate
```

### Problem: Keys not loading from User Secrets
**Solution:** Verify secrets are set
```bash
dotnet user-secrets list
# Should show both PrivateKey and PublicKey
```

### Problem: Can't copy keys (too long)
**Solution:** Save response to file
```bash
curl -X POST http://localhost:5292/api/keys/generate > keys.json
# Then copy from keys.json
```

---

## ?? Additional Resources

- **Full Documentation:** `RSA_JWT_SETUP.md`
- **Configuration Fix:** `CONFIGURATION_FIX.md`
- **Test File:** `SecurityApp.API.http`

---

**Last Updated:** January 2025  
**Quick Setup Time:** ~2 minutes  
**Security Level:** ?? High (when properly configured)
