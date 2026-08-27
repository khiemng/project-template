# Frontend Environment Guide

This repository uses four frontend environments across all Angular applications under `frontend/`:

- `local`: frontend talks to backend services running on the local machine
- `local-aspire`: frontend talks to backend services on the local machine and exports browser traces to the standalone Aspire dashboard
- `development`: frontend talks to the shared development environment
- `production`: frontend talks to the production environment

## Current Defaults

The defaults are intentionally split by use case:

- `ng serve` defaults to `local`
- `ng build` defaults to `development`

That means:

- local day-to-day development is convenient without extra flags
- Aspire standalone tracing stays opt-in and does not change the default AppHost developer flow
- CI and deployment builds do not accidentally target localhost
- no one needs to edit environment files by hand before building

## Environment Meaning

### local

Use `local` when you want the frontend to work with services running on your machine.

This mode keeps the existing AppHost developer flow on the same `npm start` commands and exports browser traces to the Aspire AppHost OTLP/HTTP endpoint.

Current local AppHost telemetry convention in this repo:

- Aspire AppHost OTLP HTTP endpoint: `https://localhost:16175/v1/traces`

### local-aspire

Use `local-aspire` when you want the frontend to work with services running on your machine and publish browser traces to a standalone Aspire dashboard.

Current local Aspire telemetry convention in this repo:

- Standalone Aspire dashboard UI: `http://localhost:18888`
- Standalone Aspire dashboard OTLP gRPC endpoint: `http://localhost:4317`
- Standalone Aspire dashboard OTLP HTTP endpoint: `http://localhost:4318/v1/traces`

Current local backend conventions in this repo:

- Identity server: `https://localhost:7029`
- API: `https://localhost:7279/api`

### development

Use `development` when the frontend should call the shared dev environment.

This is the default build target for all three frontend apps.

### production

Use `production` only for production-oriented builds and deployments.

## Default Behavior Summary

For each app:

- `npm start` runs `ng serve --configuration local`
- `npm run build` runs `ng build --configuration development`

If you call Angular CLI directly:

- `npx ng s` uses `local`
- `npx ng build` uses `development`

## Available Commands

The same script pattern is available in each app:

- `npm start`
- `npm run start:local`
- `npm run start:aspire`
- `npm run start:dev`
- `npm run start:prod`
- `npm run build`
- `npm run build:local`
- `npm run build:aspire`
- `npm run build:dev`
- `npm run build:prod`

## App Ports

- `mf-host`: `http://localhost:4200`
- `user-management-app`: `http://localhost:4201`
- `client-application`: `http://localhost:4202`

## Common Workflows

### Run the local stack

Start backend services with their `Local` environment, then start the frontend apps:

1. `frontend/mf-host`: `npm start`
2. `frontend/user-management-app`: `npm start`
3. `frontend/client-application`: `npm start`

This is also the flow used by Aspire AppHost today because [backend/IdentityAdmin/IdentityAdmin.AppHost/AppHost.cs](backend/IdentityAdmin/IdentityAdmin.AppHost/AppHost.cs) still calls the existing `start` script for each JavaScript app.

### Run Aspire AppHost mode

Use this when you want the normal orchestrated local developer workflow.

1. Start `IdentityAdmin.AppHost` with the `https` profile.
2. Let AppHost start the three frontend apps.
3. If you run any frontend manually in this mode, use `npm start`.
4. Open the Aspire dashboard URL shown by AppHost.

Behavior in this mode:

- `npm start` uses the Angular `local` configuration.
- Frontend browser traces are sent to the AppHost OTLP/HTTP endpoint.
- This is the expected mode for local developer usage with AppHost.

### Run the standalone Aspire dashboard with frontend traces

1. Start the dashboard from `backend/IdentityAdmin`: `docker compose up aspire-dashboard`
2. Start each frontend with `npm run start:aspire`
3. Open the apps, generate browser and API traffic, then inspect `Traces` in the dashboard

Important detail:

- Browser frontends must send OTLP over HTTP to `http://localhost:4318/v1/traces`
- Port `4317` is for OTLP/gRPC and is not the correct browser exporter target
- Standalone dashboard OTLP CORS must allow the `Content-Type` header or the browser preflight for OTLP/HTTP export will fail before any trace is sent
- The existing .NET backend launch profiles in this repo export OTLP/gRPC to `http://localhost:18889`, so the standalone dashboard keeps that host port published for compatibility

### Switch between AppHost and standalone mode

Use this quick rule:

- `npm start` when frontend is participating in `IdentityAdmin.AppHost`
- `npm run start:aspire` when frontend should send traces to standalone Aspire Dashboard

Before switching:

1. Stop the currently running frontend dev server for that app.
2. Start the same app again with the command for the target mode.

If you do not restart the dev server, the app keeps using the previous Angular environment and telemetry endpoint.

### Build for shared development

Use this when preparing or validating an artifact for the dev environment:

1. `npm run build`
2. or `npm run build:dev`

### Build for production

Use this only when you explicitly want production endpoints:

1. `npm run build:prod`

## Where the Values Live

Each app keeps its environment values in `src/environments/`:

- `environment.local.ts`
- `environment.ts`
- `environment.prod.ts`

Current convention:

- `environment.local.ts` = local
- `environment.local-aspire.ts` = local + standalone Aspire browser tracing
- `environment.ts` = development
- `environment.prod.ts` = production

## Recommendation

Do not repurpose `development` to mean local machine development. Keep the meanings stable:

- `local` stays local-only
- `local-aspire` stays local-only with standalone Aspire telemetry enabled
- `development` stays shared dev
- `production` stays production

If deployment eventually needs one artifact reused across multiple environments without rebuilding, move runtime URLs out of Angular build-time environments and into a runtime config layer.