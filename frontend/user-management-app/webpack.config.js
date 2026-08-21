const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

const isServeScript = typeof process !== 'undefined'
  && typeof process.env?.npm_lifecycle_event === 'string'
  && process.env.npm_lifecycle_event.startsWith('start');

const mfHostRemote = isServeScript
  ? 'http://localhost:4200/remoteEntry.js'
  : '/remoteEntry.js';

const mfConfig = withModuleFederationPlugin({
  name: 'user-management-app',
  filename: 'remoteEntry.js',
  exposes: {
    './UserManagement': './src/exposes/user-management.ts',
    './UserList': './src/exposes/user-list.ts',
    './UserForm': './src/exposes/user-form.ts',
    './UserProfile': './src/exposes/user-profile.ts',
    './UserChangePassword': './src/exposes/user-change-password.ts',
  },
  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
    'angular-auth-oidc-client': { singleton: true, strictVersion: true },
    '@angular/core': { singleton: true, strictVersion: true },
    '@angular/common': { singleton: true, strictVersion: true },
    'rxjs': { singleton: true, strictVersion: true },
    '@khiemng/mf-alert-contract': {
      singleton: true,
      strictVersion: false,
    },
  },
  remotes: {
    'mf-host': mfHostRemote,
  },
});

module.exports = {
  ...mfConfig,
  output: {
    ...(mfConfig.output || {}),
    publicPath: 'auto',
  },
};
