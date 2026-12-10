using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using CalamityMod.Events;
using System.Linq;
using static CalamityMod.Events.BossRushEvent;

namespace KitmintysFixes;

public class BossRushProgressFix : ModSystem
{
    private Hook _onBossKillHook;
    
    public override void Load()
    {
        MethodInfo onBossKill = typeof(BossRushEvent).GetMethod("OnBossKill", BindingFlags.NonPublic | BindingFlags.Static);

        if (onBossKill != null)
        {
            _onBossKillHook = new Hook(onBossKill, OnBossKill_Addon);
        }
    }

    public override void Unload()
    {
        _onBossKillHook?.Dispose();
        _onBossKillHook = null;
    }

    private static void OnBossKill_Addon(Action<NPC, Mod> orig, NPC npc, Mod mod)
    {
        if (!BossRushActive)
        {
            orig(npc, mod);
            return;
        }
        
        int killedIndex = Bosses.FindIndex(b => b.EntityID == npc.type || (BossIDsAfterDeath.TryGetValue(b.EntityID, out int[] deathIDs) && deathIDs.Contains(npc.type)));
        
        KitmintysFixes.Print("Index of just killed: "+killedIndex);
        KitmintysFixes.Print("BossRush Index: "+BossRushStage);

        if (killedIndex != BossRushStage && killedIndex >= 0)
        {
            BossRushStage = killedIndex;
        }
        
        orig(npc, mod);
    }
}