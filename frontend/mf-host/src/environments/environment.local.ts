export const environment = {
  production: false,
  identityServerUrl: 'https://localhost:7029',
  userManagementRemoteEntry: 'http://localhost:4201/remoteEntry.js',
  clientApplicationRemoteEntry: 'http://localhost:4202/remoteEntry.js',
  telemetry: {
    enabled: true,
    exporterUrl: 'https://localhost:16175/v1/traces',
    serviceName: 'mf-host',
    serviceNamespace: 'identity-admin.frontend',
    deploymentEnvironment: 'local',
  },
};