Here's the improved README.md file incorporating the new content while maintaining the existing structure and information:

# Project Title

## Description
A brief description of the project, its purpose, and its main features.

## Installation
Instructions on how to install and set up the project.

## Usage
Examples and instructions on how to use the project effectively.

### Local Aspire modes

This backend folder supports two local observability workflows:

- `AppHost mode`: `IdentityAdmin.AppHost` orchestrates backend services, frontend apps, and the Aspire dashboard.
- `Standalone mode`: the Aspire dashboard runs from Docker Compose while backend and frontend apps are started separately.

### Run AppHost mode

Use this as the default developer workflow.

1. Start `IdentityAdmin.AppHost` with the `https` profile.
2. Let AppHost launch backend services and frontend apps.
3. Open the dashboard URL shown by AppHost.

Notes:

- Frontend apps are started by AppHost using their existing `npm start` scripts.
- Browser traces from the frontend go to the AppHost OTLP/HTTP endpoint.

### Run standalone mode

Start the dashboard from this folder:

```powershell
docker compose up -d aspire-dashboard
```

Standalone dashboard ports:

- Dashboard UI: `http://localhost:18888`
- OTLP/gRPC for backend services: `http://localhost:18889`
- OTLP/HTTP for browser exporters: `http://localhost:4318/v1/traces`

When using standalone mode:

- Run `IdentityAdmin.Web` and `IdentityAdmin.API` with their local launch profiles.
- Run frontend apps with `npm run start:aspire` so browser traces go to the standalone dashboard.

### Switching modes

- Switch to AppHost mode: stop standalone frontend dev servers started with `start:aspire`, then start `IdentityAdmin.AppHost`.
- Switch to standalone mode: keep backend local services running if needed, start `aspire-dashboard` with Docker Compose, then restart frontends with `start:aspire`.

### Email Outbox Worker
Transactional emails are now queued into the database outbox and delivered by the `IdentityAdmin.EmailWorker` background service.

Before running the full stack locally:
- apply the latest EF Core migrations so the `OutboxMessages` table exists
- start the API together with the email worker, preferably via `IdentityAdmin.AppHost`

The API no longer sends create-user or reset-password emails inline during the HTTP request.

## Configuration

### Seed Data
The default admin account is configured through the `SeedData` section in `appsettings.json` and can be overridden by environment variables or Azure Key Vault.

Required keys:
- `SeedData:DefaultAdmin:UserName`
- `SeedData:DefaultAdmin:Email`
- `SeedData:DefaultAdmin:FirstName`
- `SeedData:DefaultAdmin:LastName`
- `SeedData:DefaultAdmin:AuthenticationType`
- `SeedData:DefaultAdmin:Password`
- `SeedData:DefaultAdmin:Roles`

The password must never be hardcoded in source code.

## Contributing
Guidelines for contributing to the project.

## License
Information about the project's license.

This version maintains the original structure while seamlessly integrating the new configuration section.