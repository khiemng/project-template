namespace IdentityAdmin.Infrastructure.Services.Email
{
    public static class EmailTemplates
    {
        public static class Subjects
        {
            public const string AccountActivation = "Account Activation";
            public const string PasswordReset = "Password Reset Request";
            public const string SetPassword = "Set Your Account Password";
        }

        public static class Bodies
        {
            // {0}=temporary password, {1}=activation url
            public const string ActivationWithTempPasswordHtml =
                @"Welcome!<br/> Your temporary password: <b>{0}</b><br/> Please <a href=""{1}"">click here</a> to activate your account and change your password.";

            // {0}=reset url
            public const string PasswordResetHtml =
                @"Click <a href=""{0}"">here</a> to reset your password.";

            // {0}=set password url
            public const string SetPasswordHtml =
                @"Welcome!<br/> Please <a href=""{0}"">click here</a> to set your password and activate your account.";
        }
    }
}
