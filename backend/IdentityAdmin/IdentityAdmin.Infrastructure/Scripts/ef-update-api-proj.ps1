# ef-update.ps1
$project = "..\IdentityAdmin.Infrastructure.csproj"
$startup = "..\..\IdentityAdmin.API\IdentityAdmin.API.csproj"
$msbuildPath = "..\obj"

Write-Host "==> Updating database..."
dotnet ef database update --project $project --startup-project $startup --msbuildprojectextensionspath $msbuildPath

if ($LASTEXITCODE -eq 0) {
    Write-Host "Database update completed successfully."
}