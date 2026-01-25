# Manual RSA Key Setup
# This script provides step-by-step instructions

Write-Host ""
Write-Host "?? Manual RSA Key Setup Guide" -ForegroundColor Cyan
Write-Host "????????????????????????????????" -ForegroundColor Cyan
Write-Host ""

Write-Host "Step 1: Generate Keys" -ForegroundColor Yellow
Write-Host "??????????????????????????????" -ForegroundColor Gray
Write-Host ""
Write-Host "Option A: Run the app (it will auto-generate keys)" -ForegroundColor White
Write-Host "  cd SecurityApp.API" -ForegroundColor Gray
Write-Host "  dotnet run" -ForegroundColor Gray
Write-Host "  (Copy the keys from console output)" -ForegroundColor DarkGray
Write-Host ""
Write-Host "Option B: Call the API endpoint" -ForegroundColor White
Write-Host "  1. Start: dotnet run" -ForegroundColor Gray
Write-Host "  2. Call:  POST http://localhost:5292/api/keys/generate" -ForegroundColor Gray
Write-Host "  3. Copy the returned keys" -ForegroundColor DarkGray
Write-Host ""

Write-Host "Step 2: Initialize User Secrets" -ForegroundColor Yellow
Write-Host "??????????????????????????????" -ForegroundColor Gray
Write-Host ""
Write-Host "  cd SecurityApp.API" -ForegroundColor Gray
Write-Host "  dotnet user-secrets init" -ForegroundColor Gray
Write-Host ""

Write-Host "Step 3: Set Private Key" -ForegroundColor Yellow
Write-Host "??????????????????????????????" -ForegroundColor Gray
Write-Host ""
Write-Host '  dotnet user-secrets set "Jwt:PrivateKey" "-----BEGIN RSA PRIVATE KEY-----\nYOUR_KEY_HERE\n-----END RSA PRIVATE KEY-----"' -ForegroundColor Gray
Write-Host ""
Write-Host "  ??  Important: Replace YOUR_KEY_HERE with actual key" -ForegroundColor DarkYellow
Write-Host "  ??  Keep \n for line breaks in the string" -ForegroundColor DarkYellow
Write-Host ""

Write-Host "Step 4: Set Public Key" -ForegroundColor Yellow
Write-Host "??????????????????????????????" -ForegroundColor Gray
Write-Host ""
Write-Host '  dotnet user-secrets set "Jwt:PublicKey" "-----BEGIN PUBLIC KEY-----\nYOUR_KEY_HERE\n-----END PUBLIC KEY-----"' -ForegroundColor Gray
Write-Host ""

Write-Host "Step 5: Verify" -ForegroundColor Yellow
Write-Host "??????????????????????????????" -ForegroundColor Gray
Write-Host ""
Write-Host "  dotnet user-secrets list" -ForegroundColor Gray
Write-Host ""
Write-Host "  You should see:" -ForegroundColor DarkGray
Write-Host "    Jwt:PrivateKey = -----BEGIN RSA PRIVATE KEY-----..." -ForegroundColor DarkGray
Write-Host "    Jwt:PublicKey = -----BEGIN PUBLIC KEY-----..." -ForegroundColor DarkGray
Write-Host ""

Write-Host "Step 6: Test" -ForegroundColor Yellow
Write-Host "??????????????????????????????" -ForegroundColor Gray
Write-Host ""
Write-Host "  dotnet run" -ForegroundColor Gray
Write-Host ""
Write-Host "  You should see:" -ForegroundColor DarkGray
Write-Host "    ? Configuration loaded: Issuer=http://localhost:5292, ..." -ForegroundColor Green
Write-Host "    ? RSA keys loaded successfully" -ForegroundColor Green
Write-Host ""

Write-Host "????????????????????????????????" -ForegroundColor Cyan
Write-Host "Quick Commands Reference" -ForegroundColor Cyan
Write-Host "????????????????????????????????" -ForegroundColor Cyan
Write-Host ""
Write-Host "View secrets:  " -NoNewline -ForegroundColor White
Write-Host "dotnet user-secrets list" -ForegroundColor Gray
Write-Host ""
Write-Host "Remove key:    " -NoNewline -ForegroundColor White
Write-Host 'dotnet user-secrets remove "Jwt:PrivateKey"' -ForegroundColor Gray
Write-Host ""
Write-Host "Clear all:     " -NoNewline -ForegroundColor White
Write-Host "dotnet user-secrets clear" -ForegroundColor Gray
Write-Host ""
Write-Host "Generate new:  " -NoNewline -ForegroundColor White
Write-Host "POST http://localhost:5292/api/keys/generate" -ForegroundColor Gray
Write-Host ""

Write-Host ""
Write-Host "Need help? Check CONFIGURATION_FIX.md" -ForegroundColor Yellow
Write-Host ""
