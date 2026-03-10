using LaptopPC.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace LaptopPC.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(LaptopPCEntityFrameworkCoreModule),
    typeof(LaptopPCApplicationContractsModule)
)]
public class LaptopPCDbMigratorModule : AbpModule
{
}
