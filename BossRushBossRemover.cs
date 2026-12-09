using InfernumMode.Content.BehaviorOverrides.BossAIs.GreatSandShark;
using Terraria.ID;
using Terraria.ModLoader;
using static CalamityMod.Events.BossRushEvent;
using static Terraria.ModLoader.ModContent;

namespace KitmintysFixes;

public class BossRushBossRemover : ModSystem
{
    public override void PostSetupContent()
    {
        Bosses.RemoveAll(b => b.EntityID == NPCType<BereftVassal>() || b.EntityID == NPCID.BloodNautilus || b.EntityID == NPCID.BrainofCthulhu);
    }
}