using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LaptopPC.Data;
using Volo.Abp.DependencyInjection;

namespace LaptopPC.EntityFrameworkCore;

public class EntityFrameworkCoreLaptopPCDbSchemaMigrator
    : ILaptopPCDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreLaptopPCDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the LaptopPCDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<LaptopPCDbContext>()
            .Database
            .MigrateAsync();
    }
}
