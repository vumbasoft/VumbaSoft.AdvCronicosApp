using Volo.Abp.Modularity;

namespace VumbaSoft.AdvCronicosApp;

[DependsOn(
    typeof(AdvCronicosAppApplicationModule),
    typeof(AdvCronicosAppDomainTestModule)
)]
public class AdvCronicosAppApplicationTestModule : AbpModule
{

}
