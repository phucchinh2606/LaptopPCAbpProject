using Volo.Abp.Modularity;

namespace LaptopPC;

public abstract class LaptopPCApplicationTestBase<TStartupModule> : LaptopPCTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
