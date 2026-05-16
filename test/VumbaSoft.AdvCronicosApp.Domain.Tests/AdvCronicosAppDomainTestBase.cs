using Volo.Abp.Modularity;

namespace VumbaSoft.AdvCronicosApp;

/* Inherit from this class for your domain layer tests. */
public abstract class AdvCronicosAppDomainTestBase<TStartupModule> : AdvCronicosAppTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
