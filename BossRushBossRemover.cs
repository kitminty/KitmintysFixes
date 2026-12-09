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
        On_Projectile.Kill += PreventInactiveBossRushDrops;
    }

    public override void Unload()
    {
        On_Projectile.Kill -= PreventInactiveBossRushDrops;
    }

    private void PreventInactiveBossRushDrops(On_Projectile.orig_Kill orig, Projectile self)
    {
        if (self.type == ProjectileType<BossRushEndEffectThing>() && !BossRushActive)
        {
            self.active = false;
            return;
        }

        orig(self);
    }
    
    public override void PostSetupContent()
    {
        Bosses.RemoveAll(b => b.EntityID == NPCType<BereftVassal>() || b.EntityID == NPCID.BloodNautilus);
    }
}