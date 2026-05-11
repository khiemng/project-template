const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

const mfConfig = withModuleFederationPlugin({
  name: 'client_application',
  filename: 'remoteEntry.js',
  exposes: {
    './ClientApplicationList': './src/app/features/client-applications/pages/client-application-list/client-application-list.component.ts',
    './ClientApplicationForm': './src/app/features/client-applications/pages/client-application-form/client-application-form.component.ts',
    './ClientApplicationRoutes': './src/app/features/client-applications/client-application.routes.ts'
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