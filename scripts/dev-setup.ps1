# SafarTJ — Developer Setup Script
# Run from repo root: .\scripts\dev-setup.ps1

param(
    [switch]$SkipDocker,
    [switch]$SkipMigrations,
    [switch]$SkipFrontend
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Write-Step([string]$msg) {
    Write-Host "`n==> $msg" -ForegroundColor Cyan
}

function Assert-Command([string]$cmd) {
    if (-not (Get-Command $cmd -ErrorAction SilentlyContinue)) {
        Write-Host "ERROR: '$cmd' not found in PATH. Please install it first." -ForegroundColor Red
        exit 1
    }
}

# Prerequisites
Write-Step "Checking prerequisites"
Assert-Command "docker"
Assert-Command "dotnet"
Assert-Command "node"
Assert-Command "npm"

# Start infra
if (-not $SkipDocker) {
    Write-Step "Starting PostgreSQL + Redis via Docker"
    docker compose up -d db redis
    Write-Host "Waiting for services to be healthy..." -ForegroundColor Yellow
    Start-Sleep -Seconds 8
}

# Migrations
if (-not $SkipMigrations) {
    Write-Step "Applying EF Core migrations"
    $apiProject = "backend/src/SafarTJ.API/SafarTJ.API.csproj"
    $infraProject = "backend/src/SafarTJ.Infrastructure/SafarTJ.Infrastructure.csproj"

    $env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5433;Database=safartj;Username=safartj;Password=CHANGE_ME"

    $migrationExists = dotnet ef migrations list `
        --project $infraProject `
        --startup-project $apiProject `
        2>&1 | Select-String "InitialCreate"

    if (-not $migrationExists) {
        Write-Host "Creating initial migration..."
        dotnet ef migrations add InitialCreate `
            --project $infraProject `
            --startup-project $apiProject `
            --output-dir Persistence/Migrations
    }

    dotnet ef database update `
        --project $infraProject `
        --startup-project $apiProject
    Write-Host "Migrations applied." -ForegroundColor Green
}

# Backend
Write-Step "Building backend"
dotnet build backend/SafarTJ.slnx -c Debug --nologo -v q

# Frontend
if (-not $SkipFrontend) {
    Write-Step "Installing frontend dependencies"
    Push-Location frontend
    npm ci
    Pop-Location
}

# Tests
Write-Step "Running unit tests"
dotnet test backend/tests/SafarTJ.Tests/SafarTJ.Tests.csproj `
    --no-build -c Debug --verbosity minimal

Write-Host "`nSetup complete! Start dev servers:" -ForegroundColor Green
Write-Host "  Backend :  dotnet run --project backend/src/SafarTJ.API" -ForegroundColor White
Write-Host "  Frontend:  cd frontend && npm run dev" -ForegroundColor White
Write-Host "  Swagger :  http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  Admin   :  cd SafarTJ.Admin && dotnet run" -ForegroundColor White
