# ClientApplication

This project is an Angular 18 module-federation remote used for the client application feature surface.

## Development server

Run `ng serve` for a dev server. The remote entry is served from `http://localhost:4202/remoteEntry.js`.

## Code scaffolding

Run `ng generate component component-name` to generate a new component. You can also use `ng generate directive|pipe|service|class|guard|interface|enum|module`.

## Build

Run `ng build` to build the project. The build artifacts will be stored in the `dist/` directory.

## Deployment

The build output is published from `dist/client-application`.

Required GitHub secrets:

- `AZURE_CREDENTIALS`
- `AZURE_WEBAPP_NAME_DEV`
- `AZURE_WEBAPP_NAME_PROD`

Branch mapping:

- `develop` deploys the preview environment
- `master` deploys the production environment

The remote currently exposes placeholder components for client-application list and form pages so feature work can continue in this workspace.

## Running unit tests

Run `ng test` to execute the unit tests via [Karma](https://karma-runner.github.io).

## Running end-to-end tests

Run `ng e2e` to execute the end-to-end tests via a platform of your choice. To use this command, you need to first add a package that implements end-to-end testing capabilities.

## Further help

To get more help on the Angular CLI use `ng help` or go check out the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
