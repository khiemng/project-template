namespace IdentityAdmin.SharedKernel.Constants
{
    public static class AppStrings
    {
        public static class Errors
        {
            public const string UserNotFound = "User not found.";
            public const string WindowsOnlyOperation = "This operation is only supported on Windows.";
            public const string LoginFailure = "Login not successfull.";
            public const string ResetPasswordFailure = "Reset password not successfull.";
            public const string UnsupportedGrantType = "unsupported_grant_type";
            public const string UnsupportedGrantTypeDescription = "The specified grant type is not supported.";
            public const string InvalidTokenDescription = "The access token is invalid.";
            public const string DirectLoginNotAllowed = "Direct login not allowed. Please login via client app.";
            public const string InvalidReturnUrl = "Invalid returnUrl.";
            public const string InvalidReturnUrlShort = "Invalid returnUrl";
            public const string InvalidLoginAttempt = "Invalid login attempt.";
            public const string LoginFailed = "Login failed.";
            public const string PleaseEnterEmailOrUsername = "Please enter your email or username.";
            public const string InvalidTokenOrEmail = "Invalid token or email.";
            public const string PasswordsDoNotMatch = "Passwords do not match.";
            public const string ResetFailed = "Reset failed. Token may be invalid or expired.";
            public const string UserIdAndTokenRequired = "UserId and token are required.";
            public const string ActivationFailed = "Activation failed. Token may be invalid or expired.";
            public const string UserLockedOut = "Your account is locked out. Please contact support.";
            public const string LoginNotAllowed = "Login is not allowed for this user.";
            public const string RequiresTwoFactor = "Two-factor authentication is required.";
        }

        public static class Success
        {
            public const string ResetLinkSent = "Reset link sent. Please check your email.";
            public const string PasswordResetSuccess = "Password reset successful. Please login.";
            public const string AccountActivated = "Account activated successfully. Please login.";
            public const string UserCreated = "User created successfully.";
            public const string UserDeleted = "User deleted successfully.";
            public const string UserUpdated = "User updated successfully.";
        }

        public static class Warning
        {
            public const string WindowsOnlyOperation = "This operation is only supported on Windows.";
        }

        public static class Logging
        {
            public const string SeedSkippedUsersExist = "Seed skipped: users already exist.";
            public const string SeedAdminFailed = "Admin seed failed: {Errors}";
            public const string SeedAdminCreated = "Admin user created: {User} / {Email}";
        }

        public static class ConfigKeys
        {
            public const string SeedAdminSection = "Seed:Admin";
            public const string SeedAdminUserName = "UserName";
            public const string SeedAdminEmail = "Email";
            public const string SeedAdminPassword = "Password";
            public const string IdentityServerUserActivation = "IdentityServer:UserActivation";
            public const string IdentityServerBaseUrl = "IdentityServer:BaseUrl";
            public const string ApiScope = "OpenIddict:ApiScope";
            public const string AllowedReturnUrlPrefixes = "OpenIddict:AllowedReturnUrlPrefixes";
            public const string ShellApp = "Frontends:ShellApp";
            public const string ShellAppResetPassword = "Frontends:ShellAppResetPassword";
        }

        public static class Routes
        {
            public const string Authorize = "~/connect/authorize";
            public const string Token = "~/connect/token";
            public const string UserInfo = "~/connect/userinfo";
            public const string Login = "~/Auth/Login";
            public const string LoginAlt = "~/Account/Login";
            public const string LoginWindows = "~/Auth/LoginWindows";
            public const string RequestResetPassword = "~/Auth/RequestResetPassword";
            public const string ResetPassword = "~/Auth/ResetPassword";
            public const string ActivateAccount = "~/Auth/ActivateAccount";
            public const string SignOut = "~/auth/signout";
        }

        public static class ReturnUrlAllowedPrefixes
        {
            public const string Authorize = "/connect/authorize";
            public const string AuthChangePassword = "/Auth/ChangePassword";
            public const string AccountChangePassword = "/Account/ChangePassword";
        }

        public static class Claims
        {
            public const string AuthenticationType = "AuthenticationType";
            public const string Permissions = "Permissions";
        }

        public static class ClientCredentials
        {
            public const string GrantTypeKey = "grant_type";
            public const string GrantTypeValue = "client_credentials";
            public const string ClientIdKey = "client_id";
            public const string ClientSecretKey = "client_secret";
            public const string ScopeKey = "scope";
        }

        public static class Enviroment
        {
            public const string Local = "Local";
        }
    }
}
