using Terraria.ModLoader;

namespace KitmintysFixes
{
	public class KitmintysFixes : Mod
	{
		internal static ModKeybind DebugBRCompletion;
		public override void Load() { 
			DebugBRCompletion = KeybindLoader.RegisterKeybind(this, "DebugBRCompletion", "N");
		}
	}
}
