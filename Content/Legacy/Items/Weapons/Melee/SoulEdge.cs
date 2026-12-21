// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Soul Edge.txt — sword removed from Calamity: fires two ghostly souls (small, medium or large,
    /// projectiles still in Calamity), Crush Depth 5 s on contact. Wiki values: use 22 (23 in the old code),
    /// rarity 13, sells for 26 gold.
    /// </summary>
    public class SoulEdge : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 88;
            Item.height = 88;
            Item.damage = 174;
            Item.DamageType = DamageClass.Melee;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 22;
            Item.useTurn = true;
            Item.knockBack = 5.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<GhastlySoulLarge>();
            Item.shootSpeed = 12f;
            Item.value = Item.sellPrice(gold: 26);
            Item.rare = ModContent.RarityType<PureGreen>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // The old code assumed the three souls were consecutive (type + 0..2): we name them
            int[] souls = { ModContent.ProjectileType<GhastlySoulLarge>(), ModContent.ProjectileType<GhastlySoulMedium>(), ModContent.ProjectileType<GhastlySoulSmall>() };
            // "Crush Depth 3 / 2 / 1 seconds (Large / Medium / Small Soul)" (infobox); Calamity 2.2.2's souls no longer inflict it
            int[] crushDepth = { 180, 120, 60 };
            for (int i = 0; i < 2; i++)
            {
                Vector2 spread = velocity + new Vector2(Main.rand.Next(-40, 41), Main.rand.Next(-40, 41)) * 0.05f;
                int pick = Main.rand.Next(souls.Length);
                var soul = Projectile.NewProjectileDirect(source, position, spread, souls[pick], damage, knockback, player.whoAmI, 0f, Main.rand.NextFloat() + 0.5f);
                LegacyHitDebuff.Give(soul, ModContent.BuffType<CrushDepth>(), crushDepth[pick]);
            }
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 300);

        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 300);
    }
}
