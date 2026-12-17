using System;
using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace CalamityFandom.Common.Config
{
    /// <summary>Effective mode, internal. See docs/MODES.md.</summary>
    public enum FandomAccuracy
    {
        /// <summary>Only what the wiki says: Calamity content after 2.0.1.005 hidden, 2022 values included.</summary>
        FullFandom,
        /// <summary>Internal layer (debug): current Calamity + what is specific to the Fandom, without Calamity++ balancing.</summary>
        Minimal,
        /// <summary>Current Calamity + what is specific to the Fandom + balancing (Balance/).</summary>
        CalamityPlus,
    }

    /// <summary>The two modes offered to players.</summary>
    public enum PlayerAccuracy
    {
        FullFandom,
        CalamityPlus,
    }

    public class FandomConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        // Everything is decided at load time (names, recipes, item existence): changing mode reloads the mod
        [ReloadRequired]
        [DefaultValue(PlayerAccuracy.CalamityPlus)]
        public PlayerAccuracy Accuracy { get; set; } = PlayerAccuracy.CalamityPlus;

        /// <summary>A world remembers the mode it was created with.</summary>
        [DefaultValue(true)]
        public bool WarnOnWorldModeMismatch { get; set; } = true;

        /// <summary>Debug: Calamity++ without its balancing layer (= internal Minimal mode), for comparison.</summary>
        [Header("Debug")]
        [ReloadRequired]
        [DefaultValue(false)]
        public bool DisableBalanceLayer { get; set; }
    }

    /// <summary>
    /// Mode active for the whole session. CALFANDOM_MODE (FullFandom/Minimal/CalamityPlus) forces it, for the self-test.
    /// </summary>
    public static class FandomMode
    {
        public static FandomAccuracy Current
        {
            get
            {
                string forced = Environment.GetEnvironmentVariable("CALFANDOM_MODE");
                if (!string.IsNullOrEmpty(forced) && Enum.TryParse<FandomAccuracy>(forced, true, out var mode))
                    return mode;
                var config = ModContent.GetInstance<FandomConfig>();
                if (config == null)
                    return FandomAccuracy.CalamityPlus;
                if (config.Accuracy == PlayerAccuracy.FullFandom)
                    return FandomAccuracy.FullFandom;
                return config.DisableBalanceLayer ? FandomAccuracy.Minimal : FandomAccuracy.CalamityPlus;
            }
        }

        public static bool IsFull => Current == FandomAccuracy.FullFandom;
        public static bool IsPlus => Current == FandomAccuracy.CalamityPlus;

        /// <summary>Wiki view to read: "fandom" (1st value of {{mode}}) in Full Fandom, "plus" otherwise.</summary>
        public static string WikiView => IsFull ? "fandom" : "plus";

        /// <summary>Does a data entry marked "modes" (generated from a {{mode}}) apply to the current mode?</summary>
        public static bool Applies(System.Collections.Generic.ICollection<string> modes) =>
            modes == null || modes.Count == 0 || modes.Contains(WikiView);
    }
}
