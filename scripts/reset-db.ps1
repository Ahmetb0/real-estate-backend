<#
.SYNOPSIS
    Resets the SQLite database so synthetic seed data is cleanly recreated on next startup.
.EXAMPLE
    .\scripts\reset-db.ps1
    .\scripts\reset-db.ps1 -Docker
#>
param(
    [switch]$Docker
)

$ErrorActionPreference = "Stop"

if ($Docker) {
    Write-Host "Stopping containers and removing named SQLite volume..."
    docker compose down -v
    Write-Host "Rebuilding and starting containers to re-seed synthetic data..."
    docker compose up -d --build
    Write-Host "Done. Verify health with: curl.exe -f http://localhost:8080/health"
    exit 0
}

$targets = @(
    "data\realestate.db",
    "data\realestate.db-shm",
    "data\realestate.db-wal",
    "src\RealEstate.Api\data\realestate.db",
    "src\RealEstate.Api\data\realestate.db-shm",
    "src\RealEstate.Api\data\realestate.db-wal"
)

foreach ($path in $targets) {
    if (Test-Path $path) {
        Remove-Item -Path $path -Force
        Write-Host "Removed $path"
    }
}

Write-Host "Local SQLite database reset complete. Run 'dotnet run --project src/RealEstate.Api' to recreate and re-seed."
