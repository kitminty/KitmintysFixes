using static CalamityMod.Events.BossRushEvent;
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
            BossRushStage++;
            Main.NewText(BossRushStage-1+" to "+BossRushStage);
        }
    }
}