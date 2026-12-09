using CalamityMod;
using InfernalEclipseAPI.Core.Systems.BossRush;
using InfernumMode.Content.BehaviorOverrides.BossAIs.GreatSandShark;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static CalamityMod.Events.BossRushEvent;
using static Terraria.ModLoader.ModContent;

namespace KitmintysFixes;

public class BossRushBossRemover : ModSystem
{
    public override void PostSetupContent()
    {
        Bosses.RemoveAll(b => b.EntityID == NPCType<BereftVassal>() || b.EntityID == NPCID.BloodNautilus || b.EntityID == NPCID.BrainofCthulhu || b.EntityID == NPCID.SkeletronHead);
        
        Bosses.Add(new Boss(NPCID.SkeletronHead, TimeChangeContext.Night, type =>
        {
            Player player = Main.player[ClosestPlayerToWorldCenter];
            int sans = NPC.NewNPC(new EntitySource_WorldEvent(), (int)(player.position.X + Main.rand.Next(-100, 101)), (int)(player.position.Y - 400f), type, 1);
            Main.npc[sans].timeLeft *= 20;
            CalamityUtils.BossAwakenMessage(sans);
        }, permittedNPCs: NPCID.SkeletronHand));
    }
}