using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace KitmintysFixes;
public class KitmintysFixes : Mod
{
	public static void Print(string text)
	{
		if (Main.netMode == NetmodeID.SinglePlayer)
			Main.NewText(text);
		else if (Main.netMode == NetmodeID.Server)
			ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), Color.White);
	}
}
