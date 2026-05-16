using VumbaSoft.AdvCronicosApp.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace VumbaSoft.AdvCronicosApp.Web.Pages;

public abstract class AdvCronicosAppPageModel : AbpPageModel
{
    protected AdvCronicosAppPageModel()
    {
        LocalizationResourceType = typeof(AdvCronicosAppResource);
    }
}
