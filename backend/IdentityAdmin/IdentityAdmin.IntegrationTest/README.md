# IdentityAdmin.IntegrationTest

This project contains the integration test suite for the IdentityAdmin backend.

## What it uses

- SQL Server, not SQLite
- One shared test database for the whole test project
- A reset step before each test run
- An optional cleanup step after the process exits

The database name is fixed to `project-template_integration_test` and it is created on the local SQL Server instance at `localhost`.

## Requirements

Make sure the following are available before running the tests:

- .NET 9 SDK
- A local SQL Server instance reachable at `localhost`
- Permission to create and delete databases on that instance

## Run the tests

From the repository root:

```powershell
dotnet test .\backend\IdentityAdmin\IdentityAdmin.IntegrationTest\IdentityAdmin.IntegrationTest.csproj
```

## Keep the database after tests

By default, the test harness deletes the database when the test process finishes.

To keep the database for inspection, set this environment variable before running the tests:

```powershell
$env:KEEP_INTEGRATION_TEST_DB = "true"
dotnet test .\backend\IdentityAdmin\IdentityAdmin.IntegrationTest\IdentityAdmin.IntegrationTest.csproj
```

Supported values:

- `1`
- `true`
- `yes`
- `on`

## Launch profile

The project also includes a launch profile in `Properties/launchSettings.json`.
That profile sets `KEEP_INTEGRATION_TEST_DB=true`, which is useful when you debug or run the project from Visual Studio or VS Code.

## Notes

- The integration test harness resets the database before each test run, so test data does not leak between runs.
- If you want to inspect data in SSMS, enable `KEEP_INTEGRATION_TEST_DB` and run the tests again.
