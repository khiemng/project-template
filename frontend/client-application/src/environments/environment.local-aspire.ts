export const environment = {
  production: false,
  identityServerUrl: 'https://localhost:7029',
  apiBaseUrl: 'https://localhost:7279/api',
  telemetry: {
    enabled: true,
    exporterUrl: 'http://localhost:4318/v1/traces',
    serviceName: 'client-application',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'local-aspire',
  },
};
