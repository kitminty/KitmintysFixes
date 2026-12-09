using CalamityMod.Projectiles.Typeless;
using InfernumMode.Content.BehaviorOverrides.BossAIs.GreatSandShark;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static CalamityMod.Events.BossRushEvent;
using static Terraria.ModLoader.ModContent;

namespace KitmintysFixes;

public class BossRushBossRemover : ModSystem
{
    public override void Load()
    {
        On_Projectile.Kill += FixInstancedRewards;
    }

    public override void Unload()
    {
        On_Projectile.Kill -= FixInstancedRewards;
    }

    private static void FixInstancedRewards(On_Projectile.orig_Kill orig, Projectile self)
    {
        if (Main.netMode != NetmodeID.Server || !self.active || self.type != ProjectileType<BossRushEndEffectThing>())
        {
            orig(self);
            return;
        }

        bool[] wasActive = new bool[Main.maxItems];
        for (int i = 0; i < Main.maxItems; i++)
            wasActive[i] = Main.item[i].active;

        orig(self);
        
        for (int i = 0; i < Main.maxItems; i++)
        {
            if (!wasActive[i] && Main.item[i].active && Main.timeItemSlotCannotBeReusedFor[i] > 0)
                Main.item[i].active = false;
        }
    }
    
    public override void PostSetupContent()
    {
        Bosses.RemoveAll(b => b.EntityID == NPCType<BereftVassal>() || b.EntityID == NPCID.BloodNautilus || b.EntityID == NPCID.BrainofCthulhu);
    }
}