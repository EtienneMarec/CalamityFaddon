using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Materials
{
    /// <summary>
    /// Wiki : Auric Sludge Remnant.txt — matériau lâché par Goozma (24-32, 30-40 en Expert ; infobox de Goozma, ajouté
    /// par WikiLoot). Sert à la Shadowspec Bar, aux Writings of the Creator, et devient une Quark-Gluon Sludge au Shimmer
    /// (recettes du wiki). La page d'origine ne contenait que « meow » : infobox réécrite (docs/decisions.md, « Goozma »).
    /// Sprite provisoire (Quark-Gluon Sludge recolorée en or) : docs/SPRITES.md.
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
