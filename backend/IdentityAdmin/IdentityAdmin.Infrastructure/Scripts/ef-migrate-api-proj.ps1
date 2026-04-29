# ef-migrate.ps1
param(
    [Parameter(Mandatory=$true)]
    [string]$MigrationName
)

$project = "..\IdentityAdmin.Infrastructure.csproj"
$startup = "..\..\IdentityAdmin.API\IdentityAdmin.API.csproj"

Write-Host "==> Creating migration: $MigrationName"
dotnet ef migrations add $MigrationName --project $project --startup-project $startup

if ($LASTEXITCODE -eq 0) {
    Write-Host "Migration completed successfully."
} else {
    Write-Host "Migration failed. Database update skipped."
}