# MfHost

This project was generated with [Angular CLI](https://github.com/angular/angular-cli) version 18.2.14.

## Development server

Run `ng serve` for a dev server. Navigate to `http://localhost:4200/`. The application will automatically reload if you change any of the source files.

## Code scaffolding

Run `ng generate component component-name` to generate a new component. You can also use `ng generate directive|pipe|service|class|guard|interface|enum|module`.

## Build

Run `ng build` to build the project. The build artifacts will be stored in the `dist/` directory.

## Deployment

This repository deploys to Azure Web App using GitHub Actions.

Required GitHub secrets:

- `AZURE_CREDENTIALS`
- `AZURE_WEBAPP_NAME_DEV`
- `AZURE_WEBAPP_NAME_PROD`

Branch mapping:

- `develop` deploys the preview environment
- `master` deploys the production environment

The Angular build output is deployed from `dist/mf-host`.

For Azure App Service hosting:

- `public/web.config` handles SPA route rewrites on Windows/IIS App Service.
- `deploy/azure-app-service/server.js` and `deploy/azure-app-service/package.json` are copied into the build output so the same artifact can run on Linux App Service with the Node runtime.

Service principal setup:

1. Create or reuse an Azure App Registration / Service Principal with permission to deploy to both Web Apps.
2. Create a client secret for that Service Principal.
3. Save a JSON credential into `AZURE_CREDENTIALS` with this shape:

```json
{
  "clientId": "<application-client-id>",
  "clientSecret": "<client-secret>",
  "subscriptionId": "<azure-subscription-id>",
  "tenantId": "<directory-tenant-id>"
}
```

1. Save each App Service name into:
   - `AZURE_WEBAPP_NAME_DEV`
   - `AZURE_WEBAPP_NAME_PROD`

## Running unit tests

Run `ng test` to execute the unit tests via [Karma](https://karma-runner.github.io).

## Running end-to-end tests

Run `ng e2e` to execute the end-to-end tests via a platform of your choice. To use this command, you need to first add a package that implements end-to-end testing capabilities.

## Further help

To get more help on the Angular CLI use `ng help` or go check out the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
