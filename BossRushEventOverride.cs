using System.Reflection;
using CalamityMod;
using CalamityMod.NPCs.AstrumDeus;
using CalamityMod.NPCs.Leviathan;
using CalamityMod.NPCs.SlimeGod;
using CalamityMod.Projectiles.Typeless;
using CalamityMod.Skies;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using CalamityMod.Events;
using System.Linq;
using Terraria.DataStructures;


namespace KitmintysFixes;

public class BossRushEventOverride : ModSystem
{
    private Hook _bossRushEventOverrideHook;
    
    internal static IEntitySource Source => new EntitySource_WorldEvent("CalamityMod_BossRush");
    
    
    private delegate void OrigOnBossKill(NPC npc, Mod mod);

    public override void Load()
    {
        MethodInfo targetMethod = typeof(BossRushEvent).GetMethod("OnBossKill", BindingFlags.NonPublic | BindingFlags.Static);

        if (targetMethod != null)
        {
            _bossRushEventOverrideHook = new Hook(targetMethod, CustomOnBossKill);
        }
    }

    public override void Unload()
    {
        _bossRushEventOverrideHook?.Dispose();
        _bossRushEventOverrideHook = null;
    }

    private static void CustomOnBossKill(OrigOnBossKill orig, NPC npc, Mod mod)
    {
        // Eater of Worlds splits in Boss Rush now, so you have to kill every single segment to progress.
            // Vanilla sets npc.boss to true for the last Eater of Worlds segment to die in NPC.checkDead.
            // This means we do not need to manually check for other segments ourselves.
            if (npc.type == NPCID.EaterofWorldsHead || npc.type == NPCID.EaterofWorldsBody || npc.type == NPCID.EaterofWorldsTail)
            {
                if (npc.boss)
                {
                    BossRushEvent.BossRushStage++;
                    CalamityUtils.KillAllHostileProjectiles();
                    BossRushEvent.HostileProjectileKillCounter = 3;
                }
            }

            // Anahita and Leviathan manually check for each other (this probably isn't necessary).
            else if (npc.type == ModContent.NPCType<Anahita>() || npc.type == ModContent.NPCType<Leviathan>())
            {
                int bossType = (npc.type == ModContent.NPCType<Anahita>()) ? ModContent.NPCType<Leviathan>() : ModContent.NPCType<Anahita>();
                if (!NPC.AnyNPCs(bossType))
                {
                    BossRushEvent.BossRushStage++;
                    CalamityUtils.KillAllHostileProjectiles();
                    BossRushEvent.HostileProjectileKillCounter = 3;
                }
            }

            // Killing any split Deus head ends the fight instantly. You don't need to kill both.
            else if (npc.type == ModContent.NPCType<AstrumDeusHead>() && npc.Calamity().newAI[0] != 0f)
            {
                BossRushEvent.BossRushStage++;
                CalamityUtils.KillAllHostileProjectiles();
                BossRushEvent.HostileProjectileKillCounter = 3;
            }

            // All Slime God entities must be killed to progress to the next stage.
            else if (npc.type == ModContent.NPCType<SlimeGodCore>())
            {
                BossRushEvent.BossRushStage++;
                CalamityUtils.KillAllHostileProjectiles();
                BossRushEvent.HostileProjectileKillCounter = 3;
            }

            // This is the generic form of "Are there any remaining NPCs on the boss list for this boss rush stage?" check.
            else if ((BossRushEvent.Bosses.Any(boss => boss.EntityID == npc.type) && !BossRushEvent.BossIDsAfterDeath.ContainsKey(npc.type)) ||
                     BossRushEvent.BossIDsAfterDeath.Values.Any(killList => killList.Contains(npc.type)))
            {
                BossRushEvent.BossRushStage++;
                CalamityUtils.KillAllHostileProjectiles();
                BossRushEvent.HostileProjectileKillCounter = 3;

                if (BossRushEvent.BossDeathEffects.ContainsKey(npc.type))
                {
                    BossRushEvent.BossDeathEffects[npc.type].Invoke(npc);
                }

                if (npc.type == BossRushEvent.Bosses[BossRushEvent.Bosses.Count - 1].EntityID)
                {
                    // Mark Boss Rush as complete
                    DownedBossSystem.downedBossRush = true;
                    CalamityNetcode.SyncWorld();

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        Projectile.NewProjectile(Source, npc.Center, Vector2.Zero, ModContent.ProjectileType<BossRushEndEffectThing>(), 0, 0f, Main.myPlayer);
                }
            }

            // Sync the stage and progress of Boss Rush whenever a relevant boss dies.
            if (Main.netMode == NetmodeID.Server)
            {
                var netMessage = mod.GetPacket();
                netMessage.Write((byte)CalamityModMessageType.BossRushStage);
                netMessage.Write(BossRushEvent.BossRushStage);
                netMessage.Send();
                var netMessage2 = mod.GetPacket();
                netMessage2.Write((byte)CalamityModMessageType.BRHostileProjKillSync);
                netMessage2.Write(BossRushEvent.HostileProjectileKillCounter);
                netMessage2.Send();
            }

            BossRushSky.CurrentInterest = 0.85f;
    }
}