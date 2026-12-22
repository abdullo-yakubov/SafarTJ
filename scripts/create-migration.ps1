# Usage: .\scripts\create-migration.ps1 -Name "AddPropertyAmenityIndex"
param([Parameter(Mandatory)][string]$Name)

$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=safartj;Username=safartj;Password=safartj_dev_pass"

dotnet ef migrations add $Name `
    --project backend/src/SafarTJ.Infrastructure/SafarTJ.Infrastructure.csproj `
    --startup-project backend/src/SafarTJ.API/SafarTJ.API.csproj `
    --output-dir Persistence/Migrations

Write-Host "Migration '$Name' created. Run 'dotnet ef database update' to apply." -ForegroundColor Green
