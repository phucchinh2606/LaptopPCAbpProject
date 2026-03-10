using Volo.Abp.Modularity;

namespace LaptopPC;

/* Inherit from this class for your domain layer tests. */
public abstract class LaptopPCDomainTestBase<TStartupModule> : LaptopPCTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
