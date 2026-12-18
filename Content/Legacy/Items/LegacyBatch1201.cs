// Adapted from Calamity Mod (items removed before 2.0.1.005), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Buffs.StatBuffs;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Projectiles.BaseProjectiles;
using CalamityMod.Projectiles.Ranged;
using CalamityMod.Projectiles.Rogue;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 01/12 (13): weapons removed from Calamity, ported from their last version (tools/legacy_extract.py) with the
// wiki values: Aeries, Skullmasher (2022-01), Ancient Crusher (2022-01), Crimsaber (2019-04), Heart Rapier (2020-05),
// Demonic Pitchfork (2022-01), Shroomerang (2022-06). No AddRecipes: the recipes come from the wiki (WikiRecipes).

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Aeries.txt — automatic rifle (upgrade of the Cursed Capper): with Musket Balls, shockblast rounds
    /// (Calamity projectile, two hits, 5% life steal). Wiki values.
    /// </summary>
    public class Aeries : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 35;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 56;
            Item.height = 30;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5.5f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item41;
            Item.autoReuse = true;
            Item.shootSpeed = 12f;
            Item.shoot = ModContent.ProjectileType<ShockblastRound>();
            Item.useAmmo = AmmoID.Bullet;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-5, 0);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type == ProjectileID.Bullet ? ModContent.ProjectileType<ShockblastRound>() : type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Skullmasher.txt — 4 very fast bullets in a fan (Calamity's AMRShot) that, on an enemy, call in
    /// more; Marked 10 s (infobox). Dropped by The Devourer of Gods in Malice Mode (Malice does not exist in Calamity
    /// 2.2.2: wiki recipe only, if there is one).
    /// </summary>
    public class Skullmasher : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1100;
            Item.crit = 5;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 142;
            Item.height = 40;
            Item.useTime = Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(gold: 28);
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.UseSound = SoundID.Item92;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 12f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-50, 0);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; ++i)
            {
                Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                int p = Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<AMRShot>(), damage, knockback, player.whoAmI, type, 1f);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].GetGlobalProjectile<SkullmasherMark>().Active = true;
            }
            return false;
        }
    }

    /// <summary>Marked 10 s on the Skullmasher's bullets (infobox).</summary>
    public class SkullmasherMark : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Active;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active)
                target.AddBuff(ModContent.BuffType<MarkedforDeath>(), 600);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Ancient Crusher.txt — each hit makes fossil spikes come out where the enemy was hit; the spikes of a
    /// critical hit deal 50% of the damage.
    /// </summary>
    public class AncientCrusher : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 62;
            Item.scale = 2f;
            Item.damage = 55;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 29;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.knockBack = 8f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.rare = ItemRarityID.Pink;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int damage = hit.Crit ? hit.SourceDamage / 2 : hit.SourceDamage;
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<FossilSpike>(), damage, hit.Knockback, player.whoAmI);
        }
    }

    /// <summary>
    /// Wiki: Crimsaber.txt — a hit inflicts Ichor 1 s and rains ichor streams from the sky toward the cursor (Ichor 10 s,
    /// pierce 5 enemies, not blocks). 2019-04 code: 4 streams (the game's Golden Shower); wiki values.
    /// </summary>
    public class Crimsaber : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 45;
            Item.DamageType = DamageClass.Melee;
            Item.width = 56;
            Item.height = 70;
            Item.useTime = Item.useAnimation = 35;
            Item.useTurn = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shootSpeed = 8f;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 60);
            if (target.type == NPCID.TargetDummy || player.whoAmI != Main.myPlayer)
                return;
            for (int i = 0; i < 4; i++)
            {
                Vector2 from = new Vector2((Main.MouseWorld.X + player.Center.X) / 2f + Main.rand.Next(-200, 201), player.MountedCenter.Y - 600f - 100f * i);
                Vector2 to = Main.MouseWorld - from;
                if (to.Y < 20f)
                    to.Y = 20f;
                Vector2 v = to.SafeNormalize(Vector2.UnitY) * Item.shootSpeed + new Vector2(0f, Main.rand.Next(-180, 181) * 0.02f);
                int p = Projectile.NewProjectile(player.GetSource_ItemUse(Item), from, v, ProjectileID.GoldenShowerFriendly, player.GetWeaponDamage(Item), hit.Knockback, player.whoAmI, 1f, Main.rand.Next(10));
                if (Main.projectile.IndexInRange(p))
                {
                    Main.projectile[p].DamageType = DamageClass.Melee;
                    Main.projectile[p].penetrate = 5;
                    Main.projectile[p].GetGlobalProjectile<CrimsaberIchor>().Active = true;
                }
            }
        }
    }

    /// <summary>Crimsaber ichor streams: Ichor 10 s.</summary>
    public class CrimsaberIchor : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Active;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active)
                target.AddBuff(BuffID.Ichor, 600);
        }
    }

    /// <summary>Wiki: Heart Rapier.txt — spear (Calamity's spear AI) that heals 5 HP for each enemy hit.</summary>
    public class HeartRapier : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 44;
            Item.damage = 38;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.noMelee = true;
            Item.useTurn = true;
            Item.noUseGraphic = true;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.rare = ItemRarityID.Pink;
            Item.shoot = ModContent.ProjectileType<HeartRapierProjectile>();
            Item.shootSpeed = 5f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }
}

namespace CalamityFandom.Content.Legacy.Items.Weapons.Magic
{
    /// <summary>Wiki: Demonic Pitchfork.txt — wand that fires a demonic pitchfork that pierces 2 enemies.</summary>
    public class DemonicPitchfork : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 82;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 11;
            Item.width = 52;
            Item.height = 48;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<DemonicPitchforkProj>();
            Item.shootSpeed = 13f;
        }

        public override Vector2? HoldoutOrigin() => new Vector2(15, 15);
    }
}

namespace CalamityFandom.Content.Legacy.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Shroomerang.txt — slow long-range boomerang that goes through everything; stealth strike: Mushy 12 s to the player when
    /// it hits, and homing spores (Calamity's ShroomerangSpore). Dropped by Crabulon (WikiLoot).
    /// </summary>
    public class Shroomerang : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 50;
            Item.damage = 18;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1.5f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 40);
            Item.shoot = ModContent.ProjectileType<Projectiles.Rogue.LegacyShroomerangProj>();
            Item.shootSpeed = 15f;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!player.Calamity().StealthStrikeAvailable())
                return true;
            int p = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].Calamity().stealthStrike = true;
            return false;
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    public class FossilSpike : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Dirt, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            if (++Projectile.frameCounter > 4)
            {
                Projectile.frame = (Projectile.frame + 1) % 4;
                Projectile.frameCounter = 0;
            }
        }
    }

    public class HeartRapierProjectile : BaseSpearProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 44;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.timeLeft = 90;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
        }

        public override float InitialSpeed => 3f;
        public override float ReelbackSpeed => 1.1f;
        public override float ForwardSpeed => 0.95f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.type == NPCID.TargetDummy || !target.canGhostHeal)
                return;
            Player player = Main.player[Projectile.owner];
            player.statLife = Math.Min(player.statLifeMax2, player.statLife + 5);
            player.HealEffect(5);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Magic
{
    public class DemonicPitchforkProj : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 600;
            AIType = ProjectileID.UnholyTridentFriendly;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.2f / 255f, (255 - Projectile.alpha) * 0.01f / 255f, (255 - Projectile.alpha) * 0.2f / 255f);
            if (Projectile.localAI[1] > 7f)
            {
                int type = Main.rand.Next(3) switch { 0 => 14, 1 => 27, _ => 173 };
                int d = Dust.NewDust(new Vector2(Projectile.position.X - Projectile.velocity.X * 4f + 2f, Projectile.position.Y + 2f - Projectile.velocity.Y * 4f), 8, 8, type, 0f, 0f, 100, default, 1.25f);
                Main.dust[d].velocity *= 0.1f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 2; k++)
                foreach (int type in new[] { 14, 27, 173 })
                    Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, type, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Rogue
{
    /// <summary>Shroomerang boomerang (Wooden Boomerang AI); stealth: spores every 15 frames, Mushy 12 s to the player.</summary>
    public class LegacyShroomerangProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Items/Weapons/Rogue/Shroomerang";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.aiStyle = ProjAIStyleID.Boomerang;
            Projectile.timeLeft = 300;
            AIType = ProjectileID.WoodenBoomerang;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, (255 - Projectile.alpha) * 0.35f / 255f, (255 - Projectile.alpha) * 0.5f / 255f);
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.GlowingMushroom, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            if (Projectile.Calamity().stealthStrike && Projectile.timeLeft % 15 == 0 && Projectile.owner == Main.myPlayer)
            {
                Vector2 away = (Projectile.Center - Main.player[Projectile.owner].Center).SafeNormalize(Vector2.UnitY) * Main.rand.Next(45, 65) * 0.1f;
                away = away.RotatedBy((Main.rand.NextDouble() - 0.5) * MathHelper.PiOver2);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, away, ModContent.ProjectileType<ShroomerangSpore>(), (int)(Projectile.damage * 0.1), Projectile.knockBack * 0.2f, Projectile.owner, -10f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.Calamity().stealthStrike)
                Main.player[Projectile.owner].AddBuff(ModContent.BuffType<Mushy>(), 720);
        }
    }
}
