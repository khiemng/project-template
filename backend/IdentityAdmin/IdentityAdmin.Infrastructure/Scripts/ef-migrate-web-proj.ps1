# ef-migrate.ps1
param(
    [Parameter(Mandatory=$true)]
    [string]$MigrationName
)

$project = "..\IdentityAdmin.Infrastructure.csproj"
$startup = "..\..\IdentityAdmin.Web\IdentityAdmin.Web.csproj"

Write-Host "==> Creating migration: $MigrationName"
dotnet ef migrations add $MigrationName --project $project --startup-project $startup

if ($LASTEXITCODE -eq 0) {
    Write-Host "==> Updating database..."
    dotnet ef database update --project $project --startup-project $startup
} else {
    Write-Host "Migration failed. Database update skipped."
}