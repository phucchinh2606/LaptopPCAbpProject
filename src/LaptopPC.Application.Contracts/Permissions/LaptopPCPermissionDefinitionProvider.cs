using LaptopPC.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace LaptopPC.Permissions;

public class LaptopPCPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(LaptopPCPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(LaptopPCPermissions.MyPermission1, L("Permission:MyPermission1"));

        var categoriesPermission = myGroup.AddPermission(LaptopPCPermissions.Categories.Default, L("Permission:Categories"));
        categoriesPermission.AddChild(LaptopPCPermissions.Categories.Create, L("Permission:Categories.Create"));
        categoriesPermission.AddChild(LaptopPCPermissions.Categories.Edit, L("Permission:Categories.Edit"));
        categoriesPermission.AddChild(LaptopPCPermissions.Categories.Delete, L("Permission:Categories.Delete"));

        var productsPermission = myGroup.AddPermission(LaptopPCPermissions.Products.Default, L("Permission:Products"));
        productsPermission.AddChild(LaptopPCPermissions.Products.Create, L("Permission:Products.Create"));
        productsPermission.AddChild(LaptopPCPermissions.Products.Edit, L("Permission:Products.Edit"));
        productsPermission.AddChild(LaptopPCPermissions.Products.Delete, L("Permission:Products.Delete"));

        var cartsPermission = myGroup.AddPermission(LaptopPCPermissions.Carts.Default, L("Permission:Carts"));

        var ordersPermission = myGroup.AddPermission(LaptopPCPermissions.Orders.Default, L("Permission:Orders"));
        ordersPermission.AddChild(LaptopPCPermissions.Orders.UpdateStatus, L("Permission:Orders.UpdateStatus"));

        var addressesPermission = myGroup.AddPermission(LaptopPCPermissions.Addresses.Default, L("Permission:Addresses"));
        addressesPermission.AddChild(LaptopPCPermissions.Addresses.Create, L("Permission:Addresses.Create"));
        addressesPermission.AddChild(LaptopPCPermissions.Addresses.Edit, L("Permission:Addresses.Edit"));
        addressesPermission.AddChild(LaptopPCPermissions.Addresses.Delete, L("Permission:Addresses.Delete"));
        addressesPermission.AddChild(LaptopPCPermissions.Addresses.View, L("Permission:Addresses.View"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<LaptopPCResource>(name);
    }
}
