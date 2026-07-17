const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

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
  // remotes: {
  //   'mf-host': 'http://localhost:4200/remoteEntry.js',
  // },
});

module.exports = {
  ...mfConfig,
  output: {
    ...(mfConfig.output || {}),
    publicPath: 'auto',
  },
};
