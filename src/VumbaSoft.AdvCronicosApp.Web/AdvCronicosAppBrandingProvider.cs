using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using VumbaSoft.AdvCronicosApp.Localization;

namespace VumbaSoft.AdvCronicosApp.Web;

[Dependency(ReplaceServices = true)]
public class AdvCronicosAppBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AdvCronicosAppResource> _localizer;

    public AdvCronicosAppBrandingProvider(IStringLocalizer<AdvCronicosAppResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
