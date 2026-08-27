export const environment = {
  production: false,
  identityServerUrl: 'https://project-template-auth-dev.azurewebsites.net',
  userManagementRemoteEntry: '/user-management-app/remoteEntry.js',
  clientApplicationRemoteEntry: '/client-application/remoteEntry.js',
  telemetry: {
    enabled: false,
    exporterUrl: null,
    serviceName: 'mf-host',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'development',
  },
};
