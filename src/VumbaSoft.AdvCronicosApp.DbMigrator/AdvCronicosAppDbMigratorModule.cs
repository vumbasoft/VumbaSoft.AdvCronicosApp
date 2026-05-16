using VumbaSoft.AdvCronicosApp.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace VumbaSoft.AdvCronicosApp.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AdvCronicosAppEntityFrameworkCoreModule),
    typeof(AdvCronicosAppApplicationContractsModule)
)]
public class AdvCronicosAppDbMigratorModule : AbpModule
{
}
