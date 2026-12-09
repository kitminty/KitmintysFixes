using Terraria.ModLoader;
using InfernalEclipseAPI.Core.Configs;
using Terraria.ModLoader.Config;
using System.Reflection;

namespace KitmintysFixes;

public class ConfigChanger : ModSystem
{
    public override void PostSetupContent()
    {
        var config = InfernalConfig.Instance;
        if (config != null)
        {
            config.DreadnautillusInBossRush = false;
            config.OnChanged();
            typeof(ConfigManager).GetMethod("Save", BindingFlags.NonPublic | BindingFlags.Static)?.Invoke(null, new object[] { config });
        }
    }
}