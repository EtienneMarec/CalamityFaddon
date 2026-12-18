using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki: Ash_s Cloak.txt — vanity item (upper body), 8 defense, pink (5), bought for 20 gold; dropped by Bone
    /// Serpents (5%, page loot, WikiLoot). Dedicated to Silver, Lord of Ash. [choix] Worn look: Calamity's Empyrean Cloak
    /// (the wiki's worn image is only a front view, not a sheet); the defense counts in an armor
    /// slot.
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
