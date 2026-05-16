using VumbaSoft.AdvCronicosApp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace VumbaSoft.AdvCronicosApp.Permissions;

public class AdvCronicosAppPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AdvCronicosAppPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(AdvCronicosAppPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(AdvCronicosAppPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(AdvCronicosAppPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(AdvCronicosAppPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(AdvCronicosAppPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AdvCronicosAppResource>(name);
    }
}
