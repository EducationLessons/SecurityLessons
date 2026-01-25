# Generate RSA Keys for JWT Signing
# This script generates RSA 2048-bit private and public keys in PEM format

Write-Host "Generating RSA 2048-bit key pair..." -ForegroundColor Green

# Generate private key
openssl genpkey -algorithm RSA -out private_key.pem -pkeyopt rsa_keygen_bits:2048

# Extract public key from private key
openssl rsa -pubout -in private_key.pem -out public_key.pem

Write-Host "`nKeys generated successfully!" -ForegroundColor Green
Write-Host "Private Key: private_key.pem" -ForegroundColor Yellow
Write-Host "Public Key: public_key.pem" -ForegroundColor Yellow

Write-Host "`n--- Private Key Content ---" -ForegroundColor Cyan
Get-Content private_key.pem

Write-Host "`n--- Public Key Content ---" -ForegroundColor Cyan
Get-Content public_key.pem

Write-Host "`n??  IMPORTANT SECURITY NOTES:" -ForegroundColor Red
Write-Host "1. Keep private_key.pem SECRET - never commit to Git!" -ForegroundColor Yellow
Write-Host "2. Add private_key.pem to .gitignore" -ForegroundColor Yellow
Write-Host "3. Store private key in Azure Key Vault or AWS Secrets Manager in production" -ForegroundColor Yellow
Write-Host "4. Public key can be shared safely" -ForegroundColor Yellow
Write-Host "5. Copy these keys to appsettings.json (escape newlines as \n)" -ForegroundColor Yellow

Write-Host "`nTo use in appsettings.json:" -ForegroundColor Green
Write-Host '  "PrivateKey": "-----BEGIN RSA PRIVATE KEY-----\nYOUR_KEY_HERE\n-----END RSA PRIVATE KEY-----"' -ForegroundColor Gray
Write-Host '  "PublicKey": "-----BEGIN PUBLIC KEY-----\nYOUR_KEY_HERE\n-----END PUBLIC KEY-----"' -ForegroundColor Gray

Write-Host "`nAlternatively, use User Secrets for development:" -ForegroundColor Green
Write-Host "  dotnet user-secrets init" -ForegroundColor Gray
Write-Host '  dotnet user-secrets set "Jwt:PrivateKey" "$(Get-Content private_key.pem -Raw)"' -ForegroundColor Gray
Write-Host '  dotnet user-secrets set "Jwt:PublicKey" "$(Get-Content public_key.pem -Raw)"' -ForegroundColor Gray
