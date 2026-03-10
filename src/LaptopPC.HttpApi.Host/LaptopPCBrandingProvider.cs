using Microsoft.Extensions.Localization;
using LaptopPC.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace LaptopPC;

[Dependency(ReplaceServices = true)]
public class LaptopPCBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<LaptopPCResource> _localizer;

    public LaptopPCBrandingProvider(IStringLocalizer<LaptopPCResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
