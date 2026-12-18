// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Buffs.Potions;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// Potions removed from Calamity after 2.0.1.005 and documented on the wiki (02/11). Effects from the old CalamityPlayer (the
// buffs only set a flag there), infobox values (rarity, duration, price); recipes from the wiki (WikiRecipes).
// The Tesla Potion (electric aura, Galvanic Corrosion debuff) is not ported yet.

namespace CalamityFandom.Content.Legacy.Items.Potions
{
    public abstract class LegacyBuffPotion : ModItem
    {
        protected abstract int Buff { get; }
        protected abstract int Seconds { get; }
        protected abstract int Rarity { get; }
        protected abstract (int width, int height) Size { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            (Item.width, Item.height) = Size;
            Item.useTurn = true;
            Item.maxStack = 9999;
            Item.rare = Rarity;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.buffType = Buff;
            Item.buffTime = Seconds * 60;
            Item.value = Item.sellPrice(silver: 40);
        }
    }

    /// <summary>Wiki: Holy Wrath Potion.txt — +12% damage, Holy Flames 3 s on each hit; removes the Wrath buff.</summary>
    public class HolyWrathPotion : LegacyBuffPotion
    {
        protected override int Buff => ModContent.BuffType<HolyWrathBuff>();
        protected override int Seconds => 300;
        protected override int Rarity => ItemRarityID.Purple;
        protected override (int, int) Size => (44, 36);
    }

    /// <summary>
    /// Wiki: Penumbra Potion.txt — Spy stealth +15% while moving; at night, +15% also when standing still; during an eclipse,
    /// +20% in both cases (page values; the old code gave +10% while moving, +15% when standing still).
    /// </summary>
    public class PenumbraPotion : LegacyBuffPotion
    {
        protected override int Buff => ModContent.BuffType<PenumbraBuff>();
        protected override int Seconds => 480;
        protected override int Rarity => ItemRarityID.Lime;
        protected override (int, int) Size => (26, 30);
    }

    /// <summary>
    /// Wiki: Profaned Rage Potion.txt — +12% crit, +5% horizontal flight speed; removes the Rage buff.
    /// [choix] Flight speed: +5% movement speed while flying (the old code gave none).
    /// </summary>
    public class ProfanedRagePotion : LegacyBuffPotion
    {
        protected override int Buff => ModContent.BuffType<ProfanedRageBuff>();
        protected override int Seconds => 300;
        protected override int Rarity => ItemRarityID.Purple;
        protected override (int, int) Size => (34, 42);
    }

    /// <summary>
    /// Wiki: Titan Scale Potion.txt — increased knockback, +5 defense, +5% damage reduction; for 10 s after a true
    /// melee hit: +25 defense and +10% in total (10 s: old code).
    /// </summary>
    public class TitanScalePotion : LegacyBuffPotion
    {
        protected override int Buff => ModContent.BuffType<TitanScale>();
        protected override int Seconds => 480;
        protected override int Rarity => ItemRarityID.Yellow;
        protected override (int, int) Size => (24, 34);
    }

    /// <summary>
    /// Wiki: Triumph Potion.txt — enemy contact damage reduced by 15% × the share of life they are missing (Calamity's
    /// contact reduction).
    /// </summary>
    public class TriumphPotion : LegacyBuffPotion
    {
        protected override int Buff => ModContent.BuffType<TriumphBuff>();
        protected override int Seconds => 240;
        protected override int Rarity => ItemRarityID.Green;
        protected override (int, int) Size => (28, 18);
    }
}

namespace CalamityFandom.Content.Legacy.Buffs.Potions
{
    public abstract class LegacyPotionBuff : ModBuff
    {
        public override void SetStaticDefaults() => Main.pvpBuff[Type] = true;
    }

    public class HolyWrathBuff : LegacyPotionBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.buffImmune[BuffID.Wrath] = true;
            player.GetDamage<GenericDamageClass>() += 0.12f;
            player.GetModPlayer<PotionEffectsPlayer1102>().HolyWrath = true;
        }
    }

    public class PenumbraBuff : LegacyPotionBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            var cal = player.Calamity();
            float boost = Main.eclipse ? 0.2f : 0.15f;
            cal.stealthGenMoving += boost;
            if (!Main.dayTime || Main.eclipse)
                cal.stealthGenStandstill += boost;
        }
    }

    public class ProfanedRageBuff : LegacyPotionBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.buffImmune[BuffID.Rage] = true;
            player.GetCritChance<GenericDamageClass>() += 12;
            if (player.wingTime > 0f && player.velocity.Y != 0f)
                player.moveSpeed += 0.05f;
        }
    }

    public class TitanScale : LegacyPotionBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.endurance += 0.05f;
            player.statDefense += 5;
            player.kbBuff = true;
            if (player.GetModPlayer<PotionEffectsPlayer1102>().TitanBoost > 0)
            {
                player.statDefense += 20;
                player.endurance += 0.05f;
            }
        }
    }

    public class TriumphBuff : LegacyPotionBuff
    {
        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<PotionEffectsPlayer1102>().Triumph = true;
    }

    /// <summary>Effects of the active potions that depend on hits dealt or taken.</summary>
    public class PotionEffectsPlayer1102 : ModPlayer
    {
        public bool HolyWrath, Triumph;
        public int TitanBoost;

        public override void ResetEffects()
        {
            HolyWrath = Triumph = false;
            if (TitanBoost > 0)
                TitanBoost--;
            if (!Player.HasBuff<TitanScale>())
                TitanBoost = 0;
        }

        private void OnAnyHit(NPC target, bool trueMelee)
        {
            if (HolyWrath)
                target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
            if (trueMelee && Player.HasBuff<TitanScale>())
                TitanBoost = 600;
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) =>
            OnAnyHit(target, item.CountsAsClass(DamageClass.Melee));

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) =>
            OnAnyHit(target, proj.CountsAsClass<TrueMeleeDamageClass>() || proj.CountsAsClass<TrueMeleeNoSpeedDamageClass>());

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            // Triumph: 15% × the enemy's missing life
            if (Triumph && npc.lifeMax > 0)
                modifiers.FinalDamage *= 1f - 0.15f * (1f - npc.life / (float)npc.lifeMax);
        }
    }
}
