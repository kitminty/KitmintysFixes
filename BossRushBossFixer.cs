using System;
using CalamityMod;
using CalamityMod.NPCs.AstrumDeus;
using CalamityMod.NPCs.SlimeGod;
using InfernumMode.Content.BehaviorOverrides.BossAIs.GreatSandShark;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityMod.NPCs.ExoMechs;
using CalamityMod.NPCs.ExoMechs.Apollo;
using System.Collections;
using System.Reflection;
using InfernumMode.Core.OverridingSystem;
using static CalamityMod.Events.BossRushEvent;
using static Terraria.ModLoader.ModContent;

namespace KitmintysFixes;

public class BossRushBossFixer : ModSystem
{
    public override void PostSetupContent()
    {
        Bosses.RemoveAll(b => b.EntityID == NPCType<BereftVassal>() || b.EntityID == NPCID.BloodNautilus || b.EntityID == NPCID.SkeletronHead || b.EntityID == NPCID.CultistBoss);
        
        for (int i = 0; i < Bosses.Count; i++)
        {
            if (Bosses[i].EntityID == NPCType<AstrumDeusHead>())
            {
                Bosses.Insert(i+1 , new Boss(NPCID.CultistBoss, spawnContext: type =>
                {
                    Player player = Main.player[ClosestPlayerToWorldCenter];
                    int doctorLooneyTunes = NPC.NewNPC(new EntitySource_WorldEvent(), (int)player.Center.X, (int)player.Center.Y - 400, type, 1);
                    Main.npc[doctorLooneyTunes].direction = Main.npc[doctorLooneyTunes].spriteDirection = Math.Sign(player.Center.X - player.Center.X - 90f);
                    Main.npc[doctorLooneyTunes].timeLeft *= 20;
                    CalamityUtils.BossAwakenMessage(doctorLooneyTunes);
                }, permittedNPCs: [ NPCID.CultistBossClone, NPCID.CultistDragonHead, NPCID.CultistDragonBody1, NPCID.CultistDragonBody2, NPCID.CultistDragonBody3, NPCID.CultistDragonBody4,
                    NPCID.CultistDragonTail, NPCID.AncientCultistSquidhead, NPCID.AncientLight, NPCID.AncientDoom ]));
            }
            
            else if (Bosses[i].EntityID == NPCType<SlimeGodCore>())
            {
                Bosses.Insert(i+1 , new Boss(NPCID.SkeletronHead, TimeChangeContext.Night, type =>
                {
                    Player player = Main.player[ClosestPlayerToWorldCenter];
                    int sans = NPC.NewNPC(new EntitySource_WorldEvent(), (int)(player.position.X + Main.rand.Next(-100, 101)), (int)(player.position.Y - 400f), type, 1);
                    Main.npc[sans].timeLeft *= 20;
                    CalamityUtils.BossAwakenMessage(sans);
                }, permittedNPCs: NPCID.SkeletronHand));
            }
        }
        
        if (BossIDsAfterDeath.TryGetValue(NPCType<Apollo>(), out int[] exoIDs))
        {
            BossIDsAfterDeath[NPCType<Draedon>()] = exoIDs;
            BossIDsAfterDeath.Remove(NPCType<Apollo>());
        }
    }
    
    public override void PostAddRecipes()
    {
        var field = typeof(NPCBehaviorOverride).GetField("BehaviorOverrideSet", BindingFlags.NonPublic | BindingFlags.Static);
        if (field?.GetValue(null) is Array behaviorSet)
        {
            int[] idsToRemove = [NPCID.BrainofCthulhu, NPCID.Creeper, NPCID.Golem, NPCID.GolemFistLeft, NPCID.GolemFistRight, NPCID.GolemHead, NPCID.GolemHeadFree];

            foreach (int id in idsToRemove)
                behaviorSet.SetValue(null, id);
        }
        else
        {
            Mod.Logger.Warn("[KitmintysFixes] BehaviorOverrideSet was STILL null in PostAddRecipes :(");
        }
    }
}