using VumbaSoft.AdvCronicosApp.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace VumbaSoft.AdvCronicosApp.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AdvCronicosAppController : AbpControllerBase
{
    protected AdvCronicosAppController()
    {
        LocalizationResource = typeof(AdvCronicosAppResource);
    }
}
