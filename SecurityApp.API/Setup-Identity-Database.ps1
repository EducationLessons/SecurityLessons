# Identity Migration Script
# Run this script after stopping the running application

Write-Host "Creating Identity Migration..." -ForegroundColor Green

# Create migration
dotnet ef migrations add InitialIdentity

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nMigration created successfully!" -ForegroundColor Green
    Write-Host "`nApplying migration to database..." -ForegroundColor Yellow
    
    # Update database
    dotnet ef database update
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "`nDatabase updated successfully!" -ForegroundColor Green
        Write-Host "`nIdentity tables created:" -ForegroundColor Cyan
        Write-Host "  - Users (AspNetUsers)" -ForegroundColor White
        Write-Host "  - AspNetRoles" -ForegroundColor White
        Write-Host "  - AspNetUserRoles" -ForegroundColor White
        Write-Host "  - AspNetUserClaims" -ForegroundColor White
        Write-Host "  - AspNetUserLogins" -ForegroundColor White
        Write-Host "  - AspNetUserTokens" -ForegroundColor White
        Write-Host "  - AspNetRoleClaims" -ForegroundColor White
    } else {
        Write-Host "`nDatabase update failed!" -ForegroundColor Red
    }
} else {
    Write-Host "`nMigration creation failed!" -ForegroundColor Red
}

Write-Host "`nPress any key to exit..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
