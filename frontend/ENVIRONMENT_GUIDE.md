# Frontend Environment Guide

This repository uses three frontend environments across all Angular applications under `frontend/`:

- `local`: frontend talks to backend services running on the local machine
- `development`: frontend talks to the shared development environment
- `production`: frontend talks to the production environment

## Current Defaults

The defaults are intentionally split by use case:

- `ng serve` defaults to `local`
- `ng build` defaults to `development`

That means:

- local day-to-day development is convenient without extra flags
- CI and deployment builds do not accidentally target localhost
- no one needs to edit environment files by hand before building

## Environment Meaning

### local

Use `local` when you want the frontend to work with services running on your machine.

Current local backend conventions in this repo:

- Identity server: `https://localhost:44321`
- API: `https://localhost:44329/api`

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
- `npm run start:dev`
- `npm run start:prod`
- `npm run build`
- `npm run build:local`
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
- `environment.ts` = development
- `environment.prod.ts` = production

## Recommendation

Do not repurpose `development` to mean local machine development. Keep the meanings stable:

- `local` stays local-only
- `development` stays shared dev
- `production` stays production

If deployment eventually needs one artifact reused across multiple environments without rebuilding, move runtime URLs out of Angular build-time environments and into a runtime config layer.