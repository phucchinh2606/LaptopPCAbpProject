namespace LaptopPC.Permissions;

public static class LaptopPCPermissions
{
    public const string GroupName = "LaptopPC";

    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";

    public static class Categories
    {
        public const string Default = GroupName + ".Categories";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Products
    {
        public const string Default = GroupName + ".Products";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Carts
    {
        public const string Default = GroupName + ".Cart";
    }

    public static class Orders
    {
        public const string Default = GroupName + ".Orders";
        public const string UpdateStatus = Default + ".UpdateStatus"; // Quyền cập nhật trạng thái
    }

    public static class Addresses
    {
        public const string Default = GroupName + ".Addresses";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string View = Default + ".View";
    }
}
