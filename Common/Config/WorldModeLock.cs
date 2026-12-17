using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Config
{
    /// <summary>
    /// Stores in the world the mode it was created with, and warns if it is loaded in another mode
    /// (content is fixed when the mod loads: switching automatically is impossible).
    /// </summary>
    public class WorldModeLock : ModSystem
    {
        public static FandomAccuracy? WorldMode { get; private set; }

        public override void OnWorldLoad() => WorldMode = null;
        public override void OnWorldUnload() => WorldMode = null;

        public override void SaveWorldData(TagCompound tag) => tag["mode"] = (int)(WorldMode ?? FandomMode.Current);

        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.ContainsKey("mode"))
                WorldMode = (FandomAccuracy)tag.GetInt("mode");
        }

        public override void PostWorldGen() => WorldMode = FandomMode.Current;

        // Only switching Full Fandom <-> the rest changes content (hidden items); balancing only changes numbers
        public static bool Mismatch => WorldMode is { } mode && (mode == FandomAccuracy.FullFandom) != FandomMode.IsFull;
    }

    /// <summary>Player-side warning when entering a world created with another mode.</summary>
    public class WorldModeLockPlayer : ModPlayer
    {
        public override void OnEnterWorld()
        {
            if (!WorldModeLock.Mismatch || !ModContent.GetInstance<FandomConfig>().WarnOnWorldModeMismatch)
                return;
            string world = Language.GetTextValue($"Mods.CalamityFandom.Modes.{WorldModeLock.WorldMode}");
            string current = Language.GetTextValue($"Mods.CalamityFandom.Modes.{FandomMode.Current}");
            Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Modes.Mismatch", world, current), Color.OrangeRed);
        }
    }
}
