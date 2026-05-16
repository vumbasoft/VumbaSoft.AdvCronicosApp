using Volo.Abp.Modularity;

namespace VumbaSoft.AdvCronicosApp;

public abstract class AdvCronicosAppApplicationTestBase<TStartupModule> : AdvCronicosAppTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
