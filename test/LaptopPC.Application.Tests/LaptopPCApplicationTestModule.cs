using Volo.Abp.Modularity;

namespace LaptopPC;

[DependsOn(
    typeof(LaptopPCApplicationModule),
    typeof(LaptopPCDomainTestModule)
)]
public class LaptopPCApplicationTestModule : AbpModule
{

}
