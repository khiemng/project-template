export const environment = {
  production: false,
  apiBaseUrl: 'https://localhost:7279/api',
  uploadServer: 'https://localhost:7279',
  identityServerUrl: 'https://localhost:7029',
  identityServerLogout: 'https://localhost:7029/auth/signout?client_id=mf-host',
  telemetry: {
    enabled: true,
    exporterUrl: 'http://localhost:4318/v1/traces',
    serviceName: 'user-management-app',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'local-aspire',
  },
};
