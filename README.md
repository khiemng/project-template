# Identity Admin

## Local development modes

This repository supports two local Aspire workflows:

- `Aspire AppHost`: one orchestrated local developer workflow for backend services, frontend apps, and the Aspire dashboard.
- `Aspire standalone`: run the Aspire dashboard separately with Docker while starting backend and frontend processes yourself.

Choose the mode based on what you need:

- Use `Aspire AppHost` for the normal developer experience.
- Use `Aspire standalone` when you want the dashboard running independently from AppHost.

## Run Aspire AppHost

Use this mode for day-to-day local development.

What it does:

- Starts `IdentityAdmin.API`
- Starts `IdentityAdmin.Web`
- Starts `IdentityAdmin.EmailWorker`
- Starts `mf-host`
- Starts `client-application`
- Starts `user-management-app`
- Starts the Aspire dashboard managed by AppHost

How to run:

1. Open `backend/IdentityAdmin/IdentityAdmin.sln` or the `IdentityAdmin.AppHost` project in your IDE.
2. Start `IdentityAdmin.AppHost` with the `https` launch profile.
3. Wait for the backend services, frontend dev servers, and dashboard to start.
4. Open the dashboard URL shown by AppHost.

Frontend behavior in this mode:

- AppHost starts frontend apps by calling `npm start`.
- `npm start` uses the Angular `local` configuration.
- Browser traces from the frontend are exported to the AppHost OTLP/HTTP endpoint.

Backend behavior in this mode:

- Backend services export telemetry using the OpenTelemetry .NET SDK configured in each service.
- The AppHost dashboard receives both backend and frontend traces.

## Run Aspire standalone

Use this mode when you want the Aspire dashboard independent from AppHost.

### Start the standalone dashboard

From `backend/IdentityAdmin`:

```powershell
docker compose up -d aspire-dashboard
```

Current local standalone endpoints:

- Dashboard UI: `http://localhost:18888`
- OTLP/gRPC: `http://localhost:18889`
- OTLP/gRPC compatibility alias: `http://localhost:4317`
- OTLP/HTTP: `http://localhost:18890`
- OTLP/HTTP browser alias: `http://localhost:4318/v1/traces`

### Start backend services for standalone mode

Run backend services normally with their local profiles.

- `IdentityAdmin.Web` exports OTLP/gRPC to `http://localhost:18889`
- `IdentityAdmin.API` exports OTLP/gRPC to `http://localhost:18889`

### Start frontend services for standalone mode

Run each frontend app with the Aspire-specific Angular configuration:

```powershell
cd frontend/mf-host
npm run start:aspire
```

```powershell
cd frontend/user-management-app
npm run start:aspire
```

```powershell
cd frontend/client-application
npm run start:aspire
```

Frontend behavior in this mode:

- `start:aspire` uses the Angular `local-aspire` configuration.
- Browser traces are exported over OTLP/HTTP to `http://localhost:4318/v1/traces`.
- This mode is required if you want frontend traces in the standalone dashboard.

## Switch quickly between modes

Use these rules to switch without editing files:

- For `Aspire AppHost`, run AppHost and use `npm start` if you run frontends manually.
- For `Aspire standalone`, run `docker compose up -d aspire-dashboard` and use `npm run start:aspire` for each frontend.
- Stop the existing frontend dev server before starting the same app in the other mode, otherwise the port is already in use.

Quick mapping:

- `npm start` => AppHost-oriented frontend flow
- `npm run start:aspire` => standalone dashboard frontend flow

## Troubleshooting traces

- If frontend traces do not appear in standalone mode, confirm the frontend was started with `npm run start:aspire` rather than `npm start`.
- If backend traces do not appear in standalone mode, confirm the dashboard container is running and port `18889` is published.
- If frontend traces do not appear in AppHost mode, restart the frontend dev servers after AppHost starts so the current local telemetry configuration is loaded.
- Standalone mode focuses on telemetry. Resource views are more limited unless a resource service is configured.

## Production deployment

Production backend deployment is handled by `.github/workflows/deploy-backend-production.yml`.
Build, test, packaging, and deployment metadata generation are handled by `.github/workflows/backend-ci.yml`.

The deployment model now uses two layers:

- `Backend CI Pipeline` builds, tests, and publishes deployable artifacts.
- Production and Development deploy workflows consume artifacts from a successful CI run instead of rebuilding during deployment.

Instead of splitting production into multiple independent workflow files, the production pipeline keeps database ordering in one place and only runs the jobs that are actually needed for the changed backend slice.

The workflow is designed to:

1. Detect whether the change affects the database, API, Web, or a shared backend project.
2. Build and test the affected backend slice in `Backend CI Pipeline`.
3. Publish deployable API, Web, and migration artifacts only for changed targets.
4. Apply the SQL script to the production database in the `Production` GitHub environment when database changes exist.
5. Deploy `IdentityAdmin.API` only when API or shared backend code changes.
6. Deploy `IdentityAdmin.Web` only when Web or shared backend code changes.
7. Run smoke tests only for the applications that were deployed.

This keeps the safe ordering of `database -> application` when required, while avoiding unnecessary redeploys for unchanged projects.

## Required GitHub configuration

Create a GitHub environment named `Production` and configure required reviewers before allowing the database job to run.

Add these repository or environment secrets:

- `AZURE_CREDENTIALS`
- `AZURE_RESOURCE_GROUP`
- `AZURE_SUBSCRIPTION_ID`
- `AZURE_PROJECT_TEMPLATE_API_PROD_NAME`
- `AZURE_PROJECT_TEMPLATE_AUTH_PROD_NAME`
- `DB_CONNECTION_PROD`
- `IDENTITY_ADMIN_API_PROD_URL`
- `IDENTITY_ADMIN_WEB_PROD_URL`

Notes:

- `DB_CONNECTION_PROD` is used both for the database migration step and for App Service configuration.
- `IDENTITY_ADMIN_API_PROD_URL` should point to the production API base URL.
- `IDENTITY_ADMIN_WEB_PROD_URL` should point to the production web base URL.
- The `Production` environment should have required reviewers so the database job stays gated.

## How to run

You can run the production workflow in two ways:

1. Push changes to `main` that affect `backend/**`.
The `Backend CI Pipeline` run on `main` will produce artifacts, then `deploy-backend-production.yml` will start automatically from `workflow_run` when CI succeeds.
2. Run the production workflow manually with `workflow_dispatch` from the GitHub Actions UI.
When running manually, provide `backend_ci_run_id` from a successful `Backend CI Pipeline` run and choose one target: `all`, `db`, `api`, or `web`.

## Change routing

On `push`, `Backend CI Pipeline` automatically decides what to package and what the deploy workflow should run:

- Changes under `IdentityAdmin.Infrastructure/Migrations` trigger the database job.
- Changes under `IdentityAdmin.API` trigger API deployment.
- Changes under `IdentityAdmin.Web` trigger Web deployment.
- Changes under shared backend projects such as `IdentityAdmin.Features`, `IdentityAdmin.Domain`, `IdentityAdmin.SharedKernel`, or non-migration `IdentityAdmin.Infrastructure` trigger both API and Web deployment.

## Concurrency

Deploy workflows use GitHub Actions `concurrency` to cancel older in-progress runs for the same branch or environment when a newer commit arrives.
This reduces wasted runner time and shortens the path to the latest deployable revision.

## Failure handling

If the database migration step fails:

- App deployment will not continue.
- Review the generated migration and the target database permissions.
- Fix the migration or the target environment, then rerun the workflow.

If the API deploy fails after the database step succeeds:

- The database may already be on the new schema.
- Redeploy the matching application build as the first recovery action.
- Avoid rolling back the database manually unless the migration was designed to be reversed safely.

If the smoke test fails:

- Check App Service settings, startup configuration, and production URLs.
- Review the deployment logs in GitHub Actions and Azure App Service.

## Operational notes

- Production app settings explicitly keep `ApplyMigrations=false` so schema changes stay controlled by the workflow.
- The migration script is generated as idempotent SQL, which makes reruns safer than calling `dotnet ef database update` directly in production.
- Deploy jobs no longer rebuild applications; they download artifacts from `Backend CI Pipeline`, which reduces deploy duration and removes duplicated compilation work.
- A single orchestrator workflow is safer here than multiple independent production workflows because it preserves deployment ordering when database changes and application changes happen in the same push.
- If you later add staging, keep the same pattern: change detection first, gated database job second, then conditional app deploys and smoke tests.
