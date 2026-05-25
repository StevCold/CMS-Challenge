namespace CmsSync.Infrastructure.Auth
{
    /// <summary>
    /// constants for the two Basic Authentication schemes.
    /// </summary>
    public static class BasicAuthDefaults
    {
        public const string CmsScheme = "CmsBasic";
        public const string UserScheme = "UserBasic";

        public const string CmsUsername = "cms-webhook-01";
        public const string CmsPassword = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";

        public const string RegularUserEmail = "regular@example.com";
        public const string RegularUserPassword = "Pass123!";

        public const string AdminUserEmail = "admin@example.com";
        public const string AdminUserPassword = "Admin123!";
    }
}
