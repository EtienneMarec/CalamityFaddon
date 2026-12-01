// Adapté de Calamity Mod (objets retirés avant 2.0.1.005), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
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

// Lot du 01/12 (13) : armes retirées de Calamity, portées depuis leur dernière version (tools/legacy_extract.py) avec les
// valeurs du wiki : Aeries, Skullmasher (2022-01), Ancient Crusher (2022-01), Crimsaber (2019-04), Heart Rapier (2020-05),
// Demonic Pitchfork (2022-01), Shroomerang (2022-06). Pas d'AddRecipes : les recettes viennent du wiki (WikiRecipes).

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki : Aeries.txt — fusil automatique (amélioration du Cursed Capper) : avec des Musket Balls, des shockblast rounds
    /// (projectile de Calamity, deux coups, vol de vie de 5 %). Valeurs du wiki.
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
    /// Wiki : Skullmasher.txt — 4 balles très rapides en éventail (AMRShot de Calamity) qui, sur un ennemi, en appellent
    /// d'autres ; Marked 10 s (infobox). Lâché par The Devourer of Gods en Malice Mode (Malice n'existe pas dans Calamity
    /// 2.2.2 : recette du wiki seulement, s'il y en a).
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

    /// <summary>Marked 10 s sur les balles du Skullmasher (infobox).</summary>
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
    /// Wiki : Ancient Crusher.txt — chaque coup fait sortir des pointes fossiles là où l'ennemi a été touché ; les pointes d'un
    /// coup critique font 50 % des dégâts.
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
    /// Wiki : Crimsaber.txt — un coup inflige Ichor 1 s et fait pleuvoir du ciel des jets d'ichor vers le curseur (Ichor 10 s,
    /// traversent 5 ennemis, pas les blocs). Code de 2019-04 : 4 jets (Golden Shower du jeu) ; valeurs du wiki.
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

    /// <summary>Jets d'ichor du Crimsaber : Ichor 10 s.</summary>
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

    /// <summary>Wiki : Heart Rapier.txt — lance (IA de lance de Calamity) qui soigne de 5 PV à chaque ennemi touché.</summary>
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
    /// <summary>Wiki : Demonic Pitchfork.txt — baguette qui tire une fourche démoniaque qui traverse 2 ennemis.</summary>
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
    /// Wiki : Shroomerang.txt — boomerang lent à longue portée qui traverse tout ; frappe furtive : Mushy 12 s au joueur quand
    /// il touche, et des spores qui cherchent (ShroomerangSpore de Calamity). Lâché par Crabulon (WikiLoot).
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
    /// <summary>Boomerang du Shroomerang (IA du Wooden Boomerang) ; furtif : spores toutes les 15 images, Mushy 12 s au joueur.</summary>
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
