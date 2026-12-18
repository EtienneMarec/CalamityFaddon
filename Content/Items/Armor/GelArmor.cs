using CalamityMod;
using CalamityMod.ExtraJumps;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Gel armor piece (wiki: Gel Armor.txt): pre-Hardmode set made of Unpurified Gel, upgraded into Statigel.
    /// [technique] The wiki only has the icons: the worn look reuses Calamity's Statigel sprites (Helm = melee,
    /// Headgear = ranged, Cap = magic, Hood = summon, Mask = spy).
    /// </summary>
    public abstract class GelArmorPiece : ModItem
    {
        protected abstract EquipType Slot { get; }
        protected abstract string StatigelTexture { get; }
        protected abstract int Defense { get; }
        protected abstract int SellCopper { get; }

        public override void Load()
        {
            if (Main.dedServ)
                return;
            string suffix = Slot switch { EquipType.Head => "_Head", EquipType.Body => "_Body", _ => "_Legs" };
            EquipLoader.AddEquipTexture(Mod, "CalamityMod/Items/Armor/Statigel/" + StatigelTexture + suffix, Slot, this);
        }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            if (Main.dedServ || Slot != EquipType.Body)
                return;
            int slot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
            ArmorIDs.Body.Sets.HidesTopSkin[slot] = true;
            ArmorIDs.Body.Sets.HidesArms[slot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = Item.height = 18;
            Item.rare = ItemRarityID.LightRed;
            Item.value = SellCopper * 5;
            Item.defense = Defense;
            if (Main.dedServ)
                return;
            int slot = EquipLoader.GetEquipSlot(Mod, Name, Slot);
            switch (Slot)
            {
                case EquipType.Head: Item.headSlot = slot; break;
                case EquipType.Body: Item.bodySlot = slot; break;
                default: Item.legSlot = slot; break;
            }
        }
    }

    /// <summary>Gel armor helmet: shared set bonus (jump, immunity after a big hit) and its own.</summary>
    public abstract class GelHead : GelArmorPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override int SellCopper => 10000;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<GelArmor>() && legs.type == ModContent.ItemType<GelGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.GelArmor.SetBonus") + SetBonusText();
            player.GetModPlayer<GelArmorPlayer>().SetBonus = true;
            // Higher jump (+1/3, like the Statigel: about 3 blocks), +6% jump speed (0.3 × 20 on
            // Calamity's scale), extra gel jump (the Statigel's one)
            Player.jumpHeight += 5;
            player.jumpSpeedBoost += 0.3f;
            player.GetJumpState<StatigelJump>().Enable();
            SetBonus(player);
        }

        protected virtual string SetBonusText() => "";

        protected virtual void SetBonus(Player player)
        {
        }
    }

    /// <summary>Wiki: Gel Armor.txt — 7 defense, +3% crit chance.</summary>
    public class GelArmor : GelArmorPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string StatigelTexture => "StatigelArmor";
        protected override int Defense => 7;
        protected override int SellCopper => 8000;

        public override void UpdateEquip(Player player) => player.GetCritChance<GenericDamageClass>() += 3;
    }

    /// <summary>Gel Greaves (Gel Armor page): 5 defense, +3% damage, +5% movement speed.</summary>
    public class GelGreaves : GelArmorPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string StatigelTexture => "StatigelGreaves";
        protected override int Defense => 5;
        protected override int SellCopper => 6000;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += 0.03f;
            player.moveSpeed += 0.05f;
        }
    }

    /// <summary>Gel Helm: 4 defense, +5% melee damage and speed, +3% crit; set: +200 aggro.</summary>
    public class GelHelm : GelHead
    {
        protected override string StatigelTexture => "StatigelHeadMelee";
        protected override int Defense => 4;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>() += 0.05f;
            player.GetAttackSpeed<MeleeDamageClass>() += 0.05f;
            player.GetCritChance<MeleeDamageClass>() += 3;
        }

        protected override string SetBonusText() => "\n" + Language.GetTextValue("Mods.CalamityFandom.GelArmor.Helm");

        protected override void SetBonus(Player player) => player.aggro += 200;
    }

    /// <summary>Gel Headgear: 3 defense, +5% ranged damage and +3% ranged crit.</summary>
    public class GelHeadgear : GelHead
    {
        protected override string StatigelTexture => "StatigelHeadRanged";
        protected override int Defense => 3;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RangedDamageClass>() += 0.05f;
            player.GetCritChance<RangedDamageClass>() += 3;
        }
    }

    /// <summary>Gel Cap: 1 defense, +5% magic damage, -5% mana, +3% crit, +30 max mana.</summary>
    public class GelCap : GelHead
    {
        protected override string StatigelTexture => "StatigelHeadMagic";
        protected override int Defense => 1;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MagicDamageClass>() += 0.05f;
            player.manaCost -= 0.05f;
            player.GetCritChance<MagicDamageClass>() += 3;
            player.statManaMax2 += 30;
        }
    }

    /// <summary>
    /// Gel Hood: 1 defense, more minion knockback; set: +6% minion damage, +1 minion, a Baby Slime.
    /// [choix] Minion knockback +50% (the page gives no number); vanilla Baby Slime at 13 damage (page).
    /// </summary>
    public class GelHood : GelHead
    {
        protected override string StatigelTexture => "StatigelHeadSummon";
        protected override int Defense => 1;

        public override void UpdateEquip(Player player) => player.GetKnockback<SummonDamageClass>() += 0.5f;

        protected override string SetBonusText() => "\n" + Language.GetTextValue("Mods.CalamityFandom.GelArmor.Hood");

        protected override void SetBonus(Player player)
        {
            player.GetDamage<SummonDamageClass>() += 0.06f;
            player.maxMinions += 1;
            if (player.whoAmI != Main.myPlayer)
                return;
            if (!player.HasBuff(BuffID.BabySlime))
                player.AddBuff(BuffID.BabySlime, 3600, true);
            if (player.ownedProjectileCounts[ProjectileID.BabySlime] < 1)
            {
                int damage = (int)player.GetTotalDamage<SummonDamageClass>().ApplyTo(13);
                int p = Projectile.NewProjectile(player.GetSource_FromThis("GelHood"), player.Center, -Microsoft.Xna.Framework.Vector2.UnitY, ProjectileID.BabySlime, damage, 0f, player.whoAmI);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = 13;
            }
        }
    }

    /// <summary>
    /// Gel Mask: 2 defense, +5% spy damage and +3% spy crit, +3% speed, 15% chance not to consume
    /// thrown items; set: spy stealth up to 50.
    /// </summary>
    public class GelMask : GelHead
    {
        protected override string StatigelTexture => "StatigelHeadRogue";
        protected override int Defense => 2;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RogueDamageClass>() += 0.05f;
            player.GetCritChance<RogueDamageClass>() += 3;
            player.moveSpeed += 0.03f;
            player.GetModPlayer<GelArmorPlayer>().ThrowSave = true;
        }

        protected override string SetBonusText() => "\n" + Language.GetTextValue("Mods.CalamityFandom.GelArmor.Mask");

        protected override void SetBonus(Player player)
        {
            var cal = player.Calamity();
            cal.rogueStealthMax += 0.5f;
            cal.wearingRogueArmor = true;
        }
    }

    /// <summary>Gel armor effects: 30 more invulnerability frames after a hit of more than 100 damage; thrown items saved.</summary>
    public class GelArmorPlayer : ModPlayer
    {
        public bool SetBonus, ThrowSave;

        public override void ResetEffects() => SetBonus = ThrowSave = false;

        public override void PostHurt(Player.HurtInfo info)
        {
            if (SetBonus && info.Damage > 100)
                Player.immuneTime += 30;
        }
    }

    public class GelMaskThrowSave : GlobalItem
    {
        public override bool ConsumeItem(Item item, Player player) =>
            !(player.GetModPlayer<GelArmorPlayer>().ThrowSave && item.consumable && item.CountsAsClass<RogueDamageClass>() && Main.rand.NextFloat() < 0.15f);
    }
}
