# MfHost

This project was generated with [Angular CLI](https://github.com/angular/angular-cli) version 18.2.14.

## Development server

Run `ng serve` for a dev server. Navigate to `http://localhost:4200/`. The application will automatically reload if you change any of the source files.

## Code scaffolding

Run `ng generate component component-name` to generate a new component. You can also use `ng generate directive|pipe|service|class|guard|interface|enum|module`.

## Build

Run `ng build` to build the project. The build artifacts will be stored in the `dist/` directory.

## Deployment

The Vercel deployment for this app publishes a single `mf-host` artifact that also contains the two remote microfrontends.

Run `npm run build:vercel` from this folder to:

- build `user-management-app`
- build `client-application`
- build `mf-host`
- copy the remote outputs into `dist/mf-host/user-management-app` and `dist/mf-host/client-application`

The deployed artifact is served from `dist/mf-host`, and production/preview remotes are loaded by path from the same origin:

- `/user-management-app/remoteEntry.js`
- `/client-application/remoteEntry.js`

This keeps the host and both remotes on one Vercel project while still using module federation in the browser.

## Running unit tests

Run `ng test` to execute the unit tests via [Karma](https://karma-runner.github.io).

## Running end-to-end tests

Run `ng e2e` to execute the end-to-end tests via a platform of your choice. To use this command, you need to first add a package that implements end-to-end testing capabilities.

## Further help

To get more help on the Angular CLI use `ng help` or go check out the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
