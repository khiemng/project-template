export const environment = {
  production: true,
  apiBaseUrl: 'https://project-template-api.azurewebsites.net/api',
  uploadServer: 'https://project-template-api.azurewebsites.net',
  identityServerUrl: 'https://project-template-auth.azurewebsites.net',
  identityServerLogout: 'https://project-template-auth.azurewebsites.net/auth/signout?client_id=mf-host',
  telemetry: {
    enabled: false,
    exporterUrl: null,
    serviceName: 'user-management-app',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'production',
  },
};
