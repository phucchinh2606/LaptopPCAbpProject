using Volo.Abp.Modularity;

namespace LaptopPC;

[DependsOn(
    typeof(LaptopPCDomainModule),
    typeof(LaptopPCTestBaseModule)
)]
public class LaptopPCDomainTestModule : AbpModule
{

}
