export const environment = {
  production: true,
  identityServerUrl: 'https://project-template-auth.azurewebsites.net',
  userManagementRemoteEntry: '/user-management-app/remoteEntry.js',
  clientApplicationRemoteEntry: '/client-application/remoteEntry.js',
  telemetry: {
    enabled: false,
    exporterUrl: null,
    serviceName: 'mf-host',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'production',
  },
};
