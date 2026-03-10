using System.Threading.Tasks;

namespace LaptopPC.Data;

public interface ILaptopPCDbSchemaMigrator
{
    Task MigrateAsync();
}
