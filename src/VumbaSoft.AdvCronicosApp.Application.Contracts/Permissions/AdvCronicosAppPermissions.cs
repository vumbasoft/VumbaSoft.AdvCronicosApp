namespace VumbaSoft.AdvCronicosApp.Permissions;

public static class AdvCronicosAppPermissions
{
    public const string GroupName = "AdvCronicosApp";


    public static class Books
    {
        public const string Default = GroupName + ".Books";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }
    
    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
