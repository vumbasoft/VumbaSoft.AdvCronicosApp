using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace VumbaSoft.AdvCronicosApp.Data;

/* This is used if database provider does't define
 * IAdvCronicosAppDbSchemaMigrator implementation.
 */
public class NullAdvCronicosAppDbSchemaMigrator : IAdvCronicosAppDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
