using System;
using System.Reflection;
using CalamityMod.Events;
using InfernumMode.Core.OverridingSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace KitmintysFixes
{
    public class ReVanillaAI : ModSystem
    {
        public override void Load()
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod cal))
                return;

            var overrideNpcType = cal.Code.GetType("CalamityMod.NPCs.CalamityVanillaAIOverrideNPC");
            if (overrideNpcType == null)
            {
                return;
            }

            var appliesToEntity = overrideNpcType.GetMethod("AppliesToEntity", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (appliesToEntity != null)
            {
                MonoModHooks.Add(appliesToEntity, (Func<Func<object, NPC, bool, bool>, object, NPC, bool, bool>)((orig, self, entity, late) =>
                {
                    if (entity.type == NPCID.BrainofCthulhu || entity.type == NPCID.Creeper)
                        return false;

                    return orig(self, entity, late);
                }));
            }
            else
            {
                var preAI = overrideNpcType.GetMethod("PreAI", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (preAI != null)
                {
                    MonoModHooks.Add(preAI, (Func<Func<object, NPC, bool>, object, NPC, bool>)((orig, self, npc) =>
                        (npc.type == NPCID.BrainofCthulhu || npc.type == NPCID.Creeper) ? true : orig(self, npc)));
                }

                var checkDead = overrideNpcType.GetMethod("CheckDead", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (checkDead != null)
                {
                    MonoModHooks.Add(checkDead, (Func<Func<object, NPC, bool>, object, NPC, bool>)((orig, self, npc) =>
                        (npc.type == NPCID.BrainofCthulhu || npc.type == NPCID.Creeper) ? true : orig(self, npc)));
                }

                var preDraw = overrideNpcType.GetMethod("PreDraw", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (preDraw != null)
                {
                    MonoModHooks.Add(preDraw, (Func<Func<object, NPC, SpriteBatch, Vector2, Color, bool>, object, NPC, SpriteBatch, Vector2, Color, bool>)((orig, self, npc, sb, pos, color) =>
                        (npc.type == NPCID.BrainofCthulhu || npc.type == NPCID.Creeper) ? true : orig(self, npc, sb, pos, color)));
                }

                var findFrame = overrideNpcType.GetMethod("FindFrame", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (findFrame != null)
                {
                    MonoModHooks.Add(findFrame, (Action<Action<object, NPC, int>, object, NPC, int>)((orig, self, npc, frameHeight) =>
                    {
                        if (npc.type != NPCID.BrainofCthulhu && npc.type != NPCID.Creeper)
                            orig(self, npc, frameHeight);
                    }));
                }
            }
        }

        public override void PostAddRecipes()
        {
            var behaviorField = typeof(NPCBehaviorOverride).GetField("BehaviorOverrideSet", BindingFlags.NonPublic | BindingFlags.Static);
            if (behaviorField?.GetValue(null) is Array behaviorSet)
            {
                int[] idsToClear =
                [
                    NPCID.BrainofCthulhu,
                    NPCID.Creeper,
                    NPCID.Golem,
                    NPCID.GolemFistLeft,
                    NPCID.GolemFistRight,
                    NPCID.GolemHead,
                    NPCID.GolemHeadFree
                ];

                foreach (int id in idsToClear)
                    behaviorSet.SetValue(null, id);
            }
        }
    }

    public class VanillaBoCBossRushGuard : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        private Player _crimsonSpoofPlayer;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            entity.type == NPCID.BrainofCthulhu;

        public override bool PreAI(NPC npc)
        {
            _crimsonSpoofPlayer = null;
            if (BossRushEvent.BossRushActive && npc.target >= 0 && npc.target < Main.maxPlayers)
            {
                Player target = Main.player[npc.target];
                if (target.active && !target.dead && !target.ZoneCrimson)
                {
                    target.ZoneCrimson = true;
                    _crimsonSpoofPlayer = target;
                }
            }
            return true;
        }

        public override void PostAI(NPC npc)
        {
            if (_crimsonSpoofPlayer != null)
            {
                _crimsonSpoofPlayer.ZoneCrimson = false;
                _crimsonSpoofPlayer = null;
            }

            if (BossRushEvent.BossRushActive)
            {
                npc.localAI[3] = 0f;
                if (npc.timeLeft < 60)
                    npc.timeLeft = 60;
            }
        }
    }
}