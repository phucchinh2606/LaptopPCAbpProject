using Xunit;

namespace LaptopPC.EntityFrameworkCore;

[CollectionDefinition(LaptopPCTestConsts.CollectionDefinitionName)]
public class LaptopPCEntityFrameworkCoreCollection : ICollectionFixture<LaptopPCEntityFrameworkCoreFixture>
{

}
