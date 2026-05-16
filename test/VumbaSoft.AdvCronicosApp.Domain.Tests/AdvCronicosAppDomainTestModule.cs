using Volo.Abp.Modularity;

namespace VumbaSoft.AdvCronicosApp;

[DependsOn(
    typeof(AdvCronicosAppDomainModule),
    typeof(AdvCronicosAppTestBaseModule)
)]
public class AdvCronicosAppDomainTestModule : AbpModule
{

}
