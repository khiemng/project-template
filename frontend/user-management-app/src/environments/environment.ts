export const environment = {
  production: false,
  apiBaseUrl: 'https://project-template-api-dev.azurewebsites.net/api',
  uploadServer: 'https://project-template-api-dev.azurewebsites.net',
  identityServerUrl: 'https://project-template-auth-dev.azurewebsites.net',
  identityServerLogout: 'https://project-template-auth-dev.azurewebsites.net/auth/signout?client_id=mf-host',
  telemetry: {
    enabled: false,
    exporterUrl: null,
    serviceName: 'user-management-app',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'development',
  },
};
