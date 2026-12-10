using System;
using System.Reflection;
using CalamityMod;
using CalamityMod.NPCs.SlimeGod;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using CalamityMod.Events;
using CalamityMod.CalPlayer;


namespace KitmintysFixes;

public class SlimeGodTeleportFix : ModSystem
{
    private static bool _inSlimeGodKill;
    private Hook _onBossKillHook;
    private Hook _underworldHook;
    
    public override void Load()
    {
        MethodInfo onBossKill = typeof(BossRushEvent).GetMethod("OnBossKill", BindingFlags.NonPublic | BindingFlags.Static);
        MethodInfo getUnderworld = typeof(CalamityPlayer).GetMethod("GetUnderworldPosition", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);

        if (onBossKill != null && getUnderworld != null)
        {
            _onBossKillHook = new Hook(onBossKill, OnBossKill_Detour);
            _underworldHook = new Hook(getUnderworld, GetUnderworldPosition_Detour);
        }
    }

    public override void Unload()
    {
        _onBossKillHook?.Dispose();
        _onBossKillHook = null;
        _underworldHook?.Dispose();
        _underworldHook = null;
    }

    private static void OnBossKill_Detour(Action<NPC, Mod> orig, NPC npc, Mod mod)
    {
        bool isSlimeGod = npc.type == ModContent.NPCType<SlimeGodCore>();
        _inSlimeGodKill = isSlimeGod;
        try
        {
            orig(npc, mod);
        }
        finally
        {
            _inSlimeGodKill = false;
        }

        if (isSlimeGod)
        {
            foreach (Player p in Main.ActivePlayers)
                p.Calamity().BossRushReturnPosition = null;
        }
    }

    private static Vector2? GetUnderworldPosition_Detour(Func<Player, Vector2?> orig, Player player)
    {
        return _inSlimeGodKill ? null : orig(player);
    }
}