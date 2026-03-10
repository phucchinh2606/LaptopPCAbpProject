using LaptopPC.Samples;
using Xunit;

namespace LaptopPC.EntityFrameworkCore.Domains;

[Collection(LaptopPCTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<LaptopPCEntityFrameworkCoreTestModule>
{

}
