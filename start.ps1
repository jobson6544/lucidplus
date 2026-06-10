# ============================================================
# LucidPlus – Start Script
# Runs the ASP.NET Core API which also serves the frontend
# ============================================================

Write-Host ""
Write-Host "  ____  __    __  ___  __ ____  ____  __    __  _  ___" -ForegroundColor Cyan
Write-Host " | |_  | |   | |  | | | || |  \ |  | | |   | || |  | |" -ForegroundColor Cyan
Write-Host " |_|   |_|__ |_|  |_| |_||_|__/ |__| |_|__ |_||_|  |_|" -ForegroundColor Cyan
Write-Host ""
Write-Host "  LucidPlus Rental Platform" -ForegroundColor White
Write-Host "  Starting full application..." -ForegroundColor Gray
Write-Host ""

# Kill any previous instance on port 7001
$existing = Get-NetTCPConnection -LocalPort 7001 -ErrorAction SilentlyContinue
if ($existing) {
    $pid = ($existing | Select-Object -First 1).OwningProcess
    Write-Host "  Stopping previous API instance (PID $pid)..." -ForegroundColor Yellow
    Stop-Process -Id $pid -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 500
}

Write-Host "  Starting API + Frontend server..." -ForegroundColor Green
Write-Host ""
Write-Host "  URLs:" -ForegroundColor White
Write-Host "    App (Frontend):  https://localhost:7001" -ForegroundColor Cyan
Write-Host "    API Swagger:     https://localhost:7001/swagger" -ForegroundColor Cyan
Write-Host "    HTTP fallback:   http://localhost:5001" -ForegroundColor Gray
Write-Host ""
Write-Host "  Demo Accounts:" -ForegroundColor White
Write-Host "    Admin:  admin@lucidplus.com  / Admin@123" -ForegroundColor Gray
Write-Host "    Owner:  owner@lucidplus.com  / Owner@123" -ForegroundColor Gray
Write-Host "    Renter: renter@lucidplus.com / Renter@123" -ForegroundColor Gray
Write-Host ""
Write-Host "  Press Ctrl+C to stop." -ForegroundColor Yellow
Write-Host "  ─────────────────────────────────────────────────────" -ForegroundColor DarkGray
Write-Host ""

# Open browser after a short delay (in background)
Start-Job -ScriptBlock {
    Start-Sleep -Seconds 4
    Start-Process "https://localhost:7001"
} | Out-Null

# Start the API (this blocks until Ctrl+C)
dotnet run --project LucidPlus.API/LucidPlus.API.csproj --urls "https://localhost:7001;http://localhost:5001"
