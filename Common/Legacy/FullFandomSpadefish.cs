using System;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.WikiData;
using CalamityMod.Items.Fishing;
using CalamityMod.Items.Tools;
using CalamityMod.NPCs.Abyss;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Wiki: Spadefish.txt — 34% pickaxe power in Full Fandom. Calamity's thrown Spadefish digs with a constant (50) and not with the
    /// item's own power, so the power of the page is given to the dig itself.
    /// </summary>
    public class FullFandomSpadefish : ModSystem
    {
        public override void Load()
        {
            Debug.SelfTest.ExtraChecks.Add(Check);
            if (!FandomMode.IsFull)
                return;
            // The stats are read when the hook runs: WikiStats may load after this class
            MonoModHooks.Add(typeof(SpadefishThrown).GetMethod(nameof(SpadefishThrown.Dig)), (Action<int, Point> orig, int power, Point point) =>
                orig(WikiStats.Items.TryGetValue(nameof(Spadefish), out var stats) && stats.Pick is int wiki ? wiki : power, point));
        }

        /// <summary>Powers of the pages: the Full Fandom layer of WikiStats must reach tools that also have values in the common layer.</summary>
        private static void Check(Debug.SelfTest test)
        {
            static Item Of<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()];
            bool full = FandomMode.IsFull;
            int[] picks = { Of<Spadefish>().pick, Of<Gelpick>().pick, Of<SkyfringePickaxe>().pick, Of<MarniteObliterator>().pick, Of<CrystylCrusher>().pick };
            int[] expected = full ? new[] { 34, 100, 75, 50, 300 } : new[] { 50, 105, 105, 59, 1000 };
            test.Expect(picks.SequenceEqual(expected), $"Pickaxe power of the pages: {string.Join(", ", picks)}");
            test.Expect(Of<MarniteObliterator>().axe == (full ? 6 : 0), "Marnite Obliterator: 30% axe power in Full Fandom only");
            test.Expect(NPCID.Sets.NeedsExpertScaling[ModContent.NPCType<ChaoticPuffer>()] == full, "Chaotic Puffer: Expert life of the page in Full Fandom only");
        }
    }
}
