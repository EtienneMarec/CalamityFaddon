using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki : Ash_s Cloak.txt — objet d'apparence (haut du corps), 8 défense, rose (5), acheté 20 or ; lâché par les Bone
    /// Serpents (5 %, butin de la page, WikiLoot). Dédié à Silver, Lord of Ash. [choix] Rendu porté : l'Empyrean Cloak de
    /// Calamity (l'image portée du wiki n'est qu'une vue de face, pas une planche) ; la défense compte en emplacement
    /// d'armure.
    /// </summary>
    public class AshsCloak : StandInArmor
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Empyrean/EmpyreanCloak";
        protected override int Defense => 8;
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => Item.buyPrice(gold: 20) / 5;
        protected override bool Vanity => true;
    }
}
