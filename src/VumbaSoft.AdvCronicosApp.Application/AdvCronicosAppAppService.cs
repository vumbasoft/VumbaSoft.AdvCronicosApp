using VumbaSoft.AdvCronicosApp.Localization;
using Volo.Abp.Application.Services;

namespace VumbaSoft.AdvCronicosApp;

/* Inherit your application services from this class.
 */
public abstract class AdvCronicosAppAppService : ApplicationService
{
    protected AdvCronicosAppAppService()
    {
        LocalizationResource = typeof(AdvCronicosAppResource);
    }
}
