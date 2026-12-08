using CalamityMod;
using Terraria;
using Terraria.ModLoader;
using Terraria.GameInput;

namespace KitmintysFixes;

public class DebugBRCompletion : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (KitmintysFixes.DebugBRCompletion.JustPressed)
        {
            Main.NewText(DownedBossSystem.downedBossRush);
        }
    }
}