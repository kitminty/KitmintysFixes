using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace KitmintysFixes
{
    public class BossRushTeleportOverride : ModSystem
    {
        private Hook _teleportOverrideHook;

        public override void Load()
        {
            if (ModLoader.TryGetMod("InfernalEclipseAPI", out Mod infernalMod))
            {
                Type targetType = infernalMod.Code.GetType("InfernalEclipseAPI.Core.Systems.BossRush.BossRushTeleports");
                
                MethodInfo targetMethod = targetType?.GetMethod("BringPlayersBackToSpawn", BindingFlags.Public | BindingFlags.Static);

                if (targetMethod != null)
                {
                    _teleportOverrideHook = new Hook(targetMethod, CustomBringPlayersBackToSpawn);
                }
            }
        }

        public override void Unload()
        {
            _teleportOverrideHook?.Dispose();
            _teleportOverrideHook = null;
        }

        private static void CustomBringPlayersBackToSpawn(Action orig)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Player player = Main.LocalPlayer;
                if (player.active && !player.dead)
                {
                    player.Spawn(PlayerSpawnContext.RecallFromItem);
                }
            }

            if (Main.netMode == NetmodeID.Server)
            {
                foreach (Player player in Main.ActivePlayers)
                {
                    if (player.active && !player.dead)
                    {
                        int spawnTileX = Main.spawnTileX;
                        int spawnTileY = Main.spawnTileY;
                        
                        Vector2 spawnWorldPos = new Point(spawnTileX, spawnTileY).ToWorldCoordinates(8f, 0f) - new Vector2(player.width / 2f, player.height);
                        
                        player.Teleport(spawnWorldPos, TeleportationStyleID.RecallPotion);
                        NetMessage.SendData(
                            MessageID.TeleportEntity, 
                            -1, 
                            -1, 
                            null, 
                            0, 
                            player.whoAmI, 
                            spawnWorldPos.X, 
                            spawnWorldPos.Y, 
                            TeleportationStyleID.DebugTeleport //change this later if you want particles and sound
                        );
                    }
                }
            }
        }
    }
}