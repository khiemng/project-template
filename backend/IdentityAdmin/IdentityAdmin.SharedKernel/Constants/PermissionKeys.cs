namespace IdentityAdmin.SharedKernel.Constants
{
    public static class PermissionKeys
    {
        public static class IdentityAdmin
        {
            public static class UserManagement
            {
                public const string Read = "System.UserManagement.Read";
                public const string Write = "System.UserManagement.Write";
                public const string Delete = "System.UserManagement.Delete";
            }

            public static class ApplicationManagement
            {
                public const string Read = "System.ApplicationManagement.Read";
                public const string Write = "System.ApplicationManagement.Write";
                public const string Delete = "System.ApplicationManagement.Delete";
            }
        }
    }
}