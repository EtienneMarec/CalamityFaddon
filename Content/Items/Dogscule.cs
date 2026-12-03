using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items
{
    /// <summary>
    /// Wiki : Dogscule.txt — objet d'avant le Hardmode ; « Using it will do nothing ». Vente : 1 cuivre.
    /// [choix] Utilisable (balancement, sans effet), blanc (pas de rareté sur la page) ; la page ne dit pas d'où il vient :
    /// pas de source.
    /// </summary>
    public class Dogscule : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 54;
            Item.height = 78;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(copper: 1);
        }

        public override bool? UseItem(Player player) => true;
    }
}
