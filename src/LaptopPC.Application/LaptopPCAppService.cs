using LaptopPC.Localization;
using Volo.Abp.Application.Services;

namespace LaptopPC;

/* Inherit your application services from this class.
 */
public abstract class LaptopPCAppService : ApplicationService
{
    protected LaptopPCAppService()
    {
        LocalizationResource = typeof(LaptopPCResource);
    }
}
