using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VumbaSoft.AdvCronicosApp.Data;
using Volo.Abp.DependencyInjection;

namespace VumbaSoft.AdvCronicosApp.EntityFrameworkCore;

public class EntityFrameworkCoreAdvCronicosAppDbSchemaMigrator
    : IAdvCronicosAppDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreAdvCronicosAppDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the AdvCronicosAppDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<AdvCronicosAppDbContext>()
            .Database
            .MigrateAsync();
    }
}
