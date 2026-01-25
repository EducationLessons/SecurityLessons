# Setup RSA Keys in User Secrets
# This script generates RSA keys and saves them to User Secrets

Write-Host "?? RSA Key Setup for SecurityApp.API" -ForegroundColor Cyan
Write-Host "???????????????????????????????????????" -ForegroundColor Cyan
Write-Host ""

# Check if we're in the correct directory
if (-not (Test-Path "SecurityApp.API.csproj")) {
    Write-Host "? Error: Run this script from SecurityApp.API directory" -ForegroundColor Red
    Write-Host "   cd SecurityApp.API" -ForegroundColor Yellow
    exit 1
}

# Step 1: Initialize User Secrets
Write-Host "Step 1: Initializing User Secrets..." -ForegroundColor Yellow
dotnet user-secrets init

if ($LASTEXITCODE -ne 0) {
    Write-Host "? Failed to initialize User Secrets" -ForegroundColor Red
    exit 1
}

Write-Host "? User Secrets initialized" -ForegroundColor Green
Write-Host ""

# Step 2: Check if API is running
Write-Host "Step 2: Generating RSA Keys..." -ForegroundColor Yellow
Write-Host "??  Starting API temporarily to generate keys..." -ForegroundColor Yellow

# Start the API in background and capture output
$job = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    dotnet run --no-build 2>&1 | ForEach-Object { $_.ToString() }
}

# Wait for API to start (max 30 seconds)
$maxWait = 30
$waited = 0
$apiStarted = $false

Write-Host "Waiting for API to start..." -ForegroundColor Gray

while ($waited -lt $maxWait) {
    Start-Sleep -Seconds 1
    $waited++
    
    # Check if API is responding
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5292/.well-known/jwks" -Method Get -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            $apiStarted = $true
            break
        }
    }
    catch {
        # API not ready yet
    }
    
    Write-Host "." -NoNewline -ForegroundColor Gray
}

Write-Host ""

if (-not $apiStarted) {
    Write-Host "? API failed to start within $maxWait seconds" -ForegroundColor Red
    Stop-Job -Job $job
    Remove-Job -Job $job
    exit 1
}

Write-Host "? API started successfully" -ForegroundColor Green

# Step 3: Generate keys via API
Write-Host ""
Write-Host "Step 3: Calling /api/keys/generate endpoint..." -ForegroundColor Yellow

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5292/api/keys/generate" -Method Post
    
    $privateKey = $response.privateKey
    $publicKey = $response.publicKey
    
    Write-Host "? Keys generated successfully" -ForegroundColor Green
    
    # Step 4: Save to User Secrets
    Write-Host ""
    Write-Host "Step 4: Saving keys to User Secrets..." -ForegroundColor Yellow
    
    dotnet user-secrets set "Jwt:PrivateKey" $privateKey
    dotnet user-secrets set "Jwt:PublicKey" $publicKey
    
    Write-Host "? Keys saved to User Secrets" -ForegroundColor Green
    
    # Display the keys
    Write-Host ""
    Write-Host "???????????????????????????????????????" -ForegroundColor Cyan
    Write-Host "?? Generated Keys (for reference)" -ForegroundColor Cyan
    Write-Host "???????????????????????????????????????" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Private Key:" -ForegroundColor Yellow
    Write-Host $privateKey -ForegroundColor Gray
    Write-Host ""
    Write-Host "Public Key:" -ForegroundColor Yellow
    Write-Host $publicKey -ForegroundColor Gray
    Write-Host ""
    
}
catch {
    Write-Host "? Failed to generate keys: $($_.Exception.Message)" -ForegroundColor Red
    Stop-Job -Job $job
    Remove-Job -Job $job
    exit 1
}
finally {
    # Stop the API
    Write-Host "Stopping API..." -ForegroundColor Gray
    Stop-Job -Job $job
    Remove-Job -Job $job
}

# Step 5: Verify
Write-Host ""
Write-Host "Step 5: Verifying configuration..." -ForegroundColor Yellow

$secrets = dotnet user-secrets list

if ($secrets -match "Jwt:PrivateKey" -and $secrets -match "Jwt:PublicKey") {
    Write-Host "? Verification successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "???????????????????????????????????????" -ForegroundColor Green
    Write-Host "? Setup Complete!" -ForegroundColor Green
    Write-Host "???????????????????????????????????????" -ForegroundColor Green
    Write-Host ""
    Write-Host "Your RSA keys are now stored securely in User Secrets." -ForegroundColor White
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Run: dotnet run" -ForegroundColor White
    Write-Host "2. Test: POST http://localhost:5292/oauth/token" -ForegroundColor White
    Write-Host ""
    Write-Host "To view your secrets:" -ForegroundColor Yellow
    Write-Host "  dotnet user-secrets list" -ForegroundColor Gray
    Write-Host ""
    Write-Host "To remove secrets:" -ForegroundColor Yellow
    Write-Host "  dotnet user-secrets clear" -ForegroundColor Gray
    Write-Host ""
}
else {
    Write-Host "??  Warning: Secrets may not be set correctly" -ForegroundColor Yellow
    Write-Host "Run manually:" -ForegroundColor Yellow
    Write-Host "  dotnet user-secrets set `"Jwt:PrivateKey`" `"<key>`"" -ForegroundColor Gray
    Write-Host "  dotnet user-secrets set `"Jwt:PublicKey`" `"<key>`"" -ForegroundColor Gray
}
