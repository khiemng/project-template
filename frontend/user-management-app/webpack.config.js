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
    './UserManagement': './src/app/app.component.ts',
    './UserList': './src/app/components/users/user-list/user-list.component.ts',
    './UserForm': './src/app/components/users/user-form/user-form.component.ts',
    './UserProfile': './src/app/components/users/user-profile/user-profile.component.ts',
    './UserChangePassword': './src/app/components/users/change-password/change-password.component.ts',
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
