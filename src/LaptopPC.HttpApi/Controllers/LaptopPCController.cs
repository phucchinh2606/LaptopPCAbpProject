using LaptopPC.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace LaptopPC.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class LaptopPCController : AbpControllerBase
{
    protected LaptopPCController()
    {
        LocalizationResource = typeof(LaptopPCResource);
    }
}
