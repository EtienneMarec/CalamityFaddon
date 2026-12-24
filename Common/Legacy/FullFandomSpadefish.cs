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
    /// Wiki: Spadefish.txt — an ordinary melee pickaxe in Full Fandom (34% power, speed 10). Calamity later made it a thrown rogue weapon.
    /// </summary>
    public class FullFandomSpadefish : ModSystem
    {
        public override void Load()
        {
            Debug.SelfTest.ExtraChecks.Add(Check);
            if (!FandomMode.IsFull)
                return;
            // No mining toggle: it always digs
            MonoModHooks.Add(typeof(Spadefish).GetMethod(nameof(Spadefish.CanRightClick)), (Func<Spadefish, bool> orig, Spadefish self) => false);
        }

        /// <summary>Powers of the pages: the Full Fandom layer of WikiStats must reach tools that also have values in the common layer.</summary>
        private static void Check(Debug.SelfTest test)
        {
            static Item Of<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()];
            bool full = FandomMode.IsFull;
            int[] picks = { Of<Spadefish>().pick, Of<Gelpick>().pick, Of<SkyfringePickaxe>().pick, Of<MarniteObliterator>().pick, Of<CrystylCrusher>().pick };
            int[] expected = full ? new[] { 34, 100, 75, 50, 300 } : new[] { 50, 105, 105, 59, 1000 };
            test.Expect(picks.SequenceEqual(expected), $"Pickaxe power of the pages: {string.Join(", ", picks)}");
            test.Expect(Of<Spadefish>().CountsAsClass(DamageClass.Melee) == full && Of<Spadefish>().shoot == 0 == full, "Spadefish: melee pickaxe in Full Fandom only");
            int[] speeds = { Of<Spadefish>().useTime, Of<Gelpick>().useTime, Of<SkyfringePickaxe>().useTime, Of<AstralPickaxe>().useTime };
            test.Expect(!full || speeds.SequenceEqual(new[] { 10, 10, 9, 6 }), $"Tool speeds of the pages: {string.Join(", ", speeds)}");
            test.Expect(Of<MarniteObliterator>().axe == (full ? 6 : 0), "Marnite Obliterator: 30% axe power in Full Fandom only");
            test.Expect(NPCID.Sets.NeedsExpertScaling[ModContent.NPCType<ChaoticPuffer>()] == full, "Chaotic Puffer: Expert life of the page in Full Fandom only");
        }
    }

    public class SpadefishPickaxe : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.type == ModContent.ItemType<Spadefish>();

        public override void SetDefaults(Item item)
        {
            item.DamageType = DamageClass.Melee;
            item.shoot = ProjectileID.None;
            item.shootSpeed = 0f;
            item.noMelee = item.noUseGraphic = false;
            item.useTurn = true;
        }
    }
}
