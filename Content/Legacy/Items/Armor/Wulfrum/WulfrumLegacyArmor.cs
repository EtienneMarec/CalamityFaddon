// Adapted from Calamity Mod (2022-07 version, 14d4b448ea), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Old Wulfrum armor (removed before 2.0.1.005): its pieces redirect to "Wulfrum armor" on the wiki (which describes
// Calamity's current armor) but still have their recipes in the wiki's registers. Values from the
// 2022-07 version; recipes from the wiki (Wulfrum Bar, Energy Core).

namespace CalamityFandom.Content.Legacy.Items.Armor.Wulfrum
{
    /// <summary>Helmet of the old Wulfrum armor: shared set bonus (+3 defense, +5 below 50% life) and its own.</summary>
    public abstract class WulfrumLegacyHead : ModItem
    {
        protected abstract int Defense { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 18;
            Item.value = Item.buyPrice(silver: 75);
            Item.rare = ItemRarityID.Blue;
            Item.defense = Defense;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<WulfrumArmor>() && legs.type == ModContent.ItemType<WulfrumLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WulfrumLegacy.SetBonus") + ExtraSetBonus();
            player.statDefense += 3;
            if (player.statLife <= (int)(player.statLifeMax2 * 0.5))
                player.statDefense += 5;
            SetBonus(player);
        }

        protected virtual string ExtraSetBonus() => "";

        protected virtual void SetBonus(Player player)
        {
        }
    }

    /// <summary>Wiki: Wulfrum armor.txt — Wulfrum Helm (melee): 3 defense, +10% melee damage; set: +100 aggro.</summary>
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumHeadMelee : WulfrumLegacyHead
    {
        protected override int Defense => 3;

        public override void UpdateEquip(Player player) => player.GetDamage<MeleeDamageClass>() += 0.1f;

        protected override string ExtraSetBonus() => "\n" + Language.GetTextValue("Mods.CalamityFandom.WulfrumLegacy.MeleeSetBonus");

        protected override void SetBonus(Player player) => player.aggro += 100;
    }

    /// <summary>Wiki: Wulfrum armor.txt — Wulfrum Headgear (ranged): 2 defense, +10% ranged damage.</summary>
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumHeadRanged : WulfrumLegacyHead
    {
        protected override int Defense => 2;

        public override void UpdateEquip(Player player) => player.GetDamage<RangedDamageClass>() += 0.1f;
    }

    /// <summary>Wiki: Wulfrum armor.txt — Wulfrum Visage (magic): 1 defense, +10% magic damage.</summary>
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumHeadMagic : WulfrumLegacyHead
    {
        protected override int Defense => 1;

        public override void UpdateEquip(Player player) => player.GetDamage<MagicDamageClass>() += 0.1f;
    }

    /// <summary>
    /// Wiki: Wulfrum armor.txt — Wulfrum Mask (spy): 1 defense, +10% spy damage; set: stealth (50 at most).
    /// </summary>
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumHeadRogue : WulfrumLegacyHead
    {
        protected override int Defense => 1;

        public override void UpdateEquip(Player player) => player.GetDamage<ThrowingDamageClass>() += 0.1f;

        protected override string ExtraSetBonus() => "\n" + Language.GetTextValue("Mods.CalamityFandom.WulfrumLegacy.RogueSetBonus");

        protected override void SetBonus(Player player)
        {
            var cal = player.Calamity();
            cal.rogueStealthMax += 0.5f;
            cal.wearingRogueArmor = true;
        }
    }

    /// <summary>Wiki: Wulfrum armor.txt — Wulfrum Helmet (summoning): 0 defense, +10% minion damage; set: +1 minion.</summary>
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumHeadSummon : WulfrumLegacyHead
    {
        protected override int Defense => 0;

        public override void UpdateEquip(Player player) => player.GetDamage<SummonDamageClass>() += 0.1f;

        protected override string ExtraSetBonus() => "\n" + Language.GetTextValue("Mods.CalamityFandom.WulfrumLegacy.SummonSetBonus");

        protected override void SetBonus(Player player) => player.maxMinions++;
    }

    /// <summary>Wiki: Wulfrum armor.txt — Wulfrum Armor: 2 defense, +3% critical strike chance.</summary>
    [AutoloadEquip(EquipType.Body)]
    public class WulfrumArmor : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 18;
            Item.value = Item.buyPrice(silver: 75);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 2;
        }

        public override void UpdateEquip(Player player) => player.GetCritChance<GenericDamageClass>() += 3;
    }

    /// <summary>Wiki: Wulfrum armor.txt — Wulfrum Leggings: 1 defense, +5% speed.</summary>
    [AutoloadEquip(EquipType.Legs)]
    public class WulfrumLeggings : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 18;
            Item.value = Item.buyPrice(silver: 75);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 1;
        }

        public override void UpdateEquip(Player player) => player.moveSpeed += 0.05f;
    }
}
