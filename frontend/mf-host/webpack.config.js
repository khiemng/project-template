const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

// Build Module Federation config first
const mfConfig = withModuleFederationPlugin({
  name: 'mf-host',
  filename: 'remoteEntry.js',
  exposes: {
    './SharedAuthService': './src/app/core/auth/shared-auth.service.ts',
    // './AlertService': './src/app/services/alert.service.ts',
    './AlertBus': './src/app/services/host-alert-bus.ts'
  },
  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
    'angular-auth-oidc-client': { singleton: true, strictVersion: true },
    '@khiemng/mf-alert-contract': {
      singleton: true,
      strictVersion: false
    }
  },
});

// Export and ensure our output.publicPath overrides plugin defaults
module.exports = {
  ...mfConfig,
  output: {
    ...(mfConfig.output || {}),
    publicPath: '/', // avoid runtime import.meta by disabling auto publicPath
  },
};