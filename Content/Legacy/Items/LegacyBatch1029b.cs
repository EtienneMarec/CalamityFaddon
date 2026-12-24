// Adapted from Calamity Mod (items removed in 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Raider_s Glory.txt — shoots faster Ichor arrows (one more update); "These arrows also cause
    /// enemies to drop more money": they inflict Midas (the old code did not, the wiki is authoritative).
    /// </summary>
    public class RaidersGlory : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 44;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 50;
            Item.height = 22;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.25f;
            Item.value = Item.sellPrice(gold: 7, silver: 20);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 15f;
            Item.useAmmo = AmmoID.Arrow;
        }

        public override void ModifyWeaponCrit(Player player, ref float crit) => crit += 10;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var arrow = Projectile.NewProjectileDirect(source, position, velocity, ProjectileID.IchorArrow, damage, knockback, player.whoAmI);
            arrow.extraUpdates++;
            arrow.GetGlobalProjectile<RaidersGloryArrow>().Midas = true;
            return false;
        }
    }

    /// <summary>Raider's Glory arrows: Midas on contact ("drop more money").</summary>
    public class RaidersGloryArrow : GlobalProjectile
    {
        public bool Midas;

        public override bool InstancePerEntity => true;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Midas)
                target.AddBuff(BuffID.Midas, 300);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Items.Weapons.Magic
{
    /// <summary>Wiki: Bittercold Staff.txt — spray of 2 to 5 homing ice spikes (Frostburn 4 s).</summary>
    public class BittercoldStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 40;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 17;
            Item.width = Item.height = 52;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item46;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<IceSpike>();
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // 2 spikes, +1 at 1/3, +1 at 1/4, +1 at 1/5 (old code); in a 36° fan around the cursor, with a little randomness
            // (feedback of 30/11: the old spread, almost zero, made it look like a single spike)
            int count = 2 + (Main.rand.NextBool(3) ? 1 : 0) + (Main.rand.NextBool(4) ? 1 : 0) + (Main.rand.NextBool(5) ? 1 : 0);
            Vector2 aim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.ToRadians(-18f + 36f * i / (count - 1) + Main.rand.NextFloat(-4f, 4f));
                float speed = Item.shootSpeed * Main.rand.NextFloat(0.85f, 1.1f);
                Projectile.NewProjectile(source, player.MountedCenter, aim.RotatedBy(angle) * speed, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Magic
{
    /// <summary>Bittercold Staff ice spike: seeks nearby enemies, Frostburn 4 s, shatters on contact.</summary>
    public class IceSpike : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/IceRain";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi) + MathHelper.PiOver2 * Projectile.direction;
            Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0f, 0f, 100).noGravity = true;
            CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 10f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            for (int k = 0; k < 5; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.IceTorch);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 240);
    }
}
