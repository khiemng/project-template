const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

const mfConfig = withModuleFederationPlugin({
  name: 'client_application',
  filename: 'remoteEntry.js',
  exposes: {
    './ClientApplicationList': './src/exposes/client-application-list.ts',
    './ClientApplicationForm': './src/exposes/client-application-form.ts',
    './ClientApplicationRoutes': './src/exposes/client-application-routes.ts'
  },
  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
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
    publicPath: 'auto',
  },
};