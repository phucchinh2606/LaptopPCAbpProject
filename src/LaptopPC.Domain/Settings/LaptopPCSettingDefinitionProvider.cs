using Volo.Abp.Settings;

namespace LaptopPC.Settings;

public class LaptopPCSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(LaptopPCSettings.MySetting1));
    }
}
