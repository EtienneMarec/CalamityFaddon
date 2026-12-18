using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Materials
{
    /// <summary>
    /// Wiki: Auric Sludge Remnant.txt — material dropped by Goozma (24-32, 30-40 in Expert; Goozma's infobox, added
    /// by WikiLoot). Used for the Shadowspec Bar, the Writings of the Creator, and becomes a Quark-Gluon Sludge in Shimmer
    /// (wiki recipes). The original page only contained "meow": infobox rewritten (docs/decisions.md, "Goozma").
    /// Temporary sprite (Quark-Gluon Sludge recolored gold): docs/SPRITES.md.
    /// </summary>
    public class AuricSludgeRemnant : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(silver: 50);
        }
    }
}
