using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace LaptopPC.Data;

/* This is used if database provider does't define
 * ILaptopPCDbSchemaMigrator implementation.
 */
public class NullLaptopPCDbSchemaMigrator : ILaptopPCDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
