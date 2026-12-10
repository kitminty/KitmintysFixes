using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace KitmintysFixes;
public class KitmintysFixes : Mod
{
	internal static ModKeybind DebugBRCompletion;
	public override void Load() { 
		DebugBRCompletion = KeybindLoader.RegisterKeybind(this, "DebugBRCompletion", "N");
	}
	
	public static void Print(string text)
	{
		if (Main.netMode == NetmodeID.SinglePlayer)
			Main.NewText(text);
		else if (Main.netMode == NetmodeID.Server)
			ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), Color.White);
	}
}
