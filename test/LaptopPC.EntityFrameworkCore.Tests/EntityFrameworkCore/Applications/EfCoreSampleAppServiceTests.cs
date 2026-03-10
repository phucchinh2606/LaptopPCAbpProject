using LaptopPC.Samples;
using Xunit;

namespace LaptopPC.EntityFrameworkCore.Applications;

[Collection(LaptopPCTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<LaptopPCEntityFrameworkCoreTestModule>
{

}
