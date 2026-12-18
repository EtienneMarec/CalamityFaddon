// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    // 2.0.1.005 flamethrowers that Calamity renamed when remaking them (Chromatic Eruption, Dead Sun's Wind, Wildfire
    // Bloom). Rule of 30/10: our port in Full Fandom (Calamity's item is hidden there), Calamity's item under the
    // wiki name in Calamity++ (the port is hidden there): WikiData/baseline.json, tools/gen_baseline.py.
    // Infobox values; recipes and elements from the wiki data.

    /// <summary>Base of the three flamethrowers: gel, held fire, share of gel saved.</summary>
    public abstract class LegacyFlamethrower : ModItem
    {
        protected abstract float AmmoSaved { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        protected void Defaults(int damage, int useTime, int useAnimation, float knockBack, float shootSpeed, int shoot, int rare, int sellGold)
        {
            Item.damage = damage;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 64;
            Item.height = 34;
            Item.useTime = useTime;
            Item.useAnimation = useAnimation;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = knockBack;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = shoot;
            Item.shootSpeed = shootSpeed;
            Item.useAmmo = AmmoID.Gel;
            Item.rare = rare;
            Item.value = Item.sellPrice(gold: sellGold);
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10, 0);

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextFloat() >= AmmoSaved;
    }

    /// <summary>
    /// Wiki: Elemental Eruption.txt — three or four rainbow flames in a spread, which go through one enemy (Plague,
    /// Brimstone Flames, On Fire!, Frostburn: the page's "Elemental Mix"); 90% of gel saved. Renamed Chromatic
    /// Eruption and remade by Calamity.
    /// </summary>
    public class ElementalEruption : LegacyFlamethrower
    {
        protected override float AmmoSaved => 0.9f;

        public override void SetDefaults() =>
            Defaults(77, 14, 14, 3.5f, 10f, ModContent.ProjectileType<LegacyTerraFireRainbow>(), ItemRarityID.Purple, 22);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int streams = Main.rand.Next(3, 5);
            for (int i = 0; i < streams; i++)
            {
                Vector2 v = velocity + new Vector2(Main.rand.Next(-20, 21), Main.rand.Next(-20, 21)) * 0.05f;
                Projectile.NewProjectile(source, position, v, Item.shoot, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }

    /// <summary>
    /// Wiki: God_s Bellows.txt — long green and purple flame that goes through everything (not blocks), three per use;
    /// 70% of gel saved. Renamed Dead Sun's Wind and remade by Calamity.
    /// </summary>
    public class GodsBellows : LegacyFlamethrower
    {
        protected override float AmmoSaved => 0.7f;

        public override void SetDefaults()
        {
            Defaults(80, 6, 18, 3.5f, 9f, ModContent.ProjectileType<LegacyCosmicFire>(), ItemRarityID.Cyan, 19);
            Item.width = 90;
            Item.height = 40;
        }
    }

    /// <summary>
    /// Wiki: Terra Flameburster.txt — long green flame that goes through enemies (not blocks), five per use,
    /// Cursed Inferno and On Fire!; 80% of gel saved. Renamed Wildfire Bloom and remade by Calamity.
    /// </summary>
    public class TerraFlameburster : LegacyFlamethrower
    {
        protected override float AmmoSaved => 0.8f;

        public override void SetDefaults()
        {
            Defaults(43, 3, 15, 3.25f, 7.5f, ModContent.ProjectileType<LegacyTerraFireGreen>(), ItemRarityID.Yellow, 16);
            Item.width = 68;
            Item.height = 26;
        }
    }
}
