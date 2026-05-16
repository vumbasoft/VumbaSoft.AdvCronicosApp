using System.Threading.Tasks;

namespace VumbaSoft.AdvCronicosApp.Data;

public interface IAdvCronicosAppDbSchemaMigrator
{
    Task MigrateAsync();
}
