// Adapted from Calamity Mod (items removed in 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using CalamityMod;
using CalamityMod.Projectiles.BaseProjectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Crystal Blade.txt — sword that throws a slow cloud of crystal dust (use 24 according to the wiki, 25 in
    /// the old code); dropped by the Crystal Crawler (wiki loot).
    /// </summary>
    public class CrystalBlade : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 66;
            Item.damage = 45;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.knockBack = 4.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(gold: 2, silver: 40);
            Item.rare = ItemRarityID.LightRed;
            Item.shoot = ModContent.ProjectileType<CrystalDust>();
            Item.shootSpeed = 3f;
        }
    }

    /// <summary>
    /// Wiki: Temporal Floe Sword.txt — ice beam at 65% of the damage that splits, on contact with an enemy or a
    /// block, into two beams at 32.5% oriented like the hands of a clock at the game's time. Contact: Glacial State
    /// 1 s and Frostburn 5 s; main beam 0.5 s / 3 s; split beams 0.5 s / 2 s (infobox).
    /// </summary>
    public class TemporalFloeSword : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 60;
            Item.damage = 95;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Yellow;
            Item.shoot = ModContent.ProjectileType<TemporalFloeSwordProjectile>();
            Item.shootSpeed = 16f;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
            => damage = (int)(damage * 0.65f);

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 34);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GlacialState>(), 60);
            target.AddBuff(BuffID.Frostburn, 300);
        }

        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<GlacialState>(), 60);
            target.AddBuff(BuffID.Frostburn, 300);
        }
    }

    /// <summary>Wiki: Marnite Spear.txt — true melee spear, pre-Hardmode.</summary>
    public class MarniteSpear : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 50;
            Item.damage = 26;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.noMelee = true;
            Item.useTurn = true;
            Item.noUseGraphic = true;
            Item.useTime = Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 5.25f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.Blue;
            Item.shoot = ModContent.ProjectileType<MarniteSpearProjectile>();
            Item.shootSpeed = 5f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }
}

namespace CalamityFandom.Content.Legacy.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Sylvan Slasher.txt — burst of slashes at the cursor (like the Arkhalis); each hit on an enemy (contact
    /// damage ≥ 5 or boss, not a statue) gives 5 stealth points, at most 10 times per second; 1 chance in 8
    /// to throw a sword wave from the player, opposite the cursor. Does not consume stealth, no stealth
    /// strike. Sold for 5 platinum by the Bandit after Providence.
    /// </summary>
    public class SylvanSlasher : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 72;
            Item.height = 78;
            Item.damage = 52;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.useAnimation = 25;
            Item.useTime = 5;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 24);
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
            Item.shoot = ModContent.ProjectileType<SylvanSlashAttack>();
            Item.shootSpeed = 24f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Worn items sold by the Bandit (item pages): Sylvan Slasher after Providence (5 platinum), Bouncing Betty
    /// and Latcher Mine after a mechanical boss (4 and 3 silver, their price). Slick Cane (Calamity's Walking Cane, Bandit
    /// page, batch 158): 25 gold in Hardmode, in both modes.
    /// </summary>
    public class LegacyBanditShop : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (!ModContent.TryFind<ModNPC>("CalamityMod", "Bandit", out var bandit) || shop.NpcType != bandit.Type)
                return;
            shop.Add(new Item(ModContent.ItemType<SylvanSlasher>()) { shopCustomPrice = Item.buyPrice(platinum: 5) },
                CalamityMod.CalamityConditions.DownedProvidence);
            shop.Add(ModContent.ItemType<BouncingBetty>(), Condition.DownedMechBossAny);
            shop.Add(ModContent.ItemType<LatcherMine>(), Condition.DownedMechBossAny);
            shop.Add(new Item(ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.WalkingCane>()) { shopCustomPrice = Item.buyPrice(gold: 25) }, Condition.Hardmode);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    /// <summary>Crystal dust cloud (invisible, dust), pierces 3 enemies.</summary>
    public class CrystalDust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 100;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] <= 4f)
                return;
            int dustType = Main.rand.Next(3) switch { 0 => 173, 1 => 57, _ => 58 };
            for (int i = 0; i < 5; i++)
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 100, default, 2f);
                dust.noGravity = true;
                dust.velocity = Vector2.Zero;
            }
        }
    }

    /// <summary>
    /// Temporal Floe Sword beam: at its end (enemy or block), two split beams. [choix] The wiki's clock: the
    /// minute hand turns 6° per minute, the hour hand 15° per hour (24 h dial, the 2022 code used 12 h),
    /// clockwise, hands pointing up at noon.
    /// </summary>
    public class TemporalFloeSwordProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.coldDamage = true;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, (255 - Projectile.alpha) * 0.05f / 255f, (255 - Projectile.alpha) * 0.35f / 255f);
            if (Main.rand.NextBool(2))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 56);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 595)
                return false;
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(50, 50, 255, Projectile.alpha);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            if (Projectile.owner != Main.myPlayer)
                return;
            // Game time over 24 h (Main.time counts from 4:30 during the day, 19:30 at night)
            double hours = Main.time / 3600.0 + (Main.dayTime ? 4.5 : 19.5);
            hours %= 24.0;
            double minutes = (hours - Math.Floor(hours)) * 60.0;
            double sinceNoon = (hours - 12.0 + 24.0) % 24.0;
            int type = ModContent.ProjectileType<TemporalFloeNumberTwo>();
            foreach (double degrees in new[] { Math.Floor(minutes) * 6.0, Math.Floor(sinceNoon) * 15.0 })
            {
                // Clockwise from the top of the screen (y pointing down)
                float angle = MathHelper.ToRadians((float)degrees);
                Vector2 velocity = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * 8f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GlacialState>(), 30);
            target.AddBuff(BuffID.Frostburn, 180);
        }
    }

    /// <summary>Split beam of the Temporal Floe Sword (32.5% of the sword's damage), goes through everything for 1 s.</summary>
    public class TemporalFloeNumberTwo : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Melee/TemporalFloeSwordProjectile";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.coldDamage = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, (255 - Projectile.alpha) * 0.05f / 255f, (255 - Projectile.alpha) * 0.35f / 255f);
            if (Main.rand.NextBool(2))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 56);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(50, 50, 255, Projectile.alpha);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 1; i < 27; i++)
            {
                Vector2 back = Projectile.oldVelocity * (30f / i);
                var dust = Dust.NewDustDirect(Projectile.oldPosition - back, 8, 8, 56, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.8f);
                dust.noGravity = true;
                dust.velocity *= 0.5f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GlacialState>(), 30);
            target.AddBuff(BuffID.Frostburn, 120);
        }
    }

    /// <summary>Marnite Spear spear (Calamity's spear AI).</summary>
    public class MarniteSpearProjectile : BaseSpearProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 50;
            // No vanilla spear aiStyle: it flipped the sprite to the right (same fix as the Diseased Pike)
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
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Rogue
{
    /// <summary>
    /// Sylvan Slasher slashes: follow the cursor while the weapon is held. Stealth: +5 points per hit (one
    /// hit counted every 3 frames at most), never on an enemy with less than 5 contact damage (except bosses) nor on
    /// a statue enemy; 1 chance in 8 per hit to throw a wave (50% of the damage).
    /// </summary>
    public class SylvanSlashAttack : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 28;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 68;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (++Projectile.frame >= Main.projFrames[Type])
                Projectile.frame = 0;
            if (--Projectile.soundDelay <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item15, Projectile.Center);
                Projectile.soundDelay = 24;
            }
            if (Projectile.ai[0] > 0)
                Projectile.ai[0]--;
            if (Main.myPlayer != Projectile.owner)
                return;

            Vector2 center = player.RotatedRelativePoint(player.MountedCenter, true);
            if (!player.channel || player.noItems || player.CCed)
            {
                Projectile.Kill();
                return;
            }
            Vector2 aim = (Main.MouseWorld - center).SafeNormalize(Vector2.UnitX * player.direction) * player.HeldItem.shootSpeed * Projectile.scale;
            if (aim != Projectile.velocity)
                Projectile.netUpdate = true;
            Projectile.velocity = aim;

            Vector2 lightPos = Projectile.Center + Projectile.velocity * 3f;
            Lighting.AddLight(lightPos, 0.2f, 2f, 3f);
            if (Main.rand.NextBool(3))
            {
                var dust = Dust.NewDustDirect(lightPos - Projectile.Size / 2f, Projectile.width, Projectile.height, 111, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 2f);
                dust.noGravity = true;
                dust.position -= Projectile.velocity;
            }
            Projectile.Center = Main.MouseWorld;
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.Pi : 0f);
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = player.itemAnimation = 2;
            player.itemRotation = MathF.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Player player = Main.player[Projectile.owner];
            var calPlayer = player.Calamity();
            if (Projectile.ai[0] <= 0f && (target.damage > 5 || target.boss) && !target.SpawnedFromStatue
                && calPlayer.wearingRogueArmor && calPlayer.rogueStealthMax != 0 && calPlayer.rogueStealth < calPlayer.rogueStealthMax)
            {
                calPlayer.rogueStealth = Math.Min(calPlayer.rogueStealth + 0.05f, calPlayer.rogueStealthMax);
                Projectile.ai[0] = 3f;
            }
            if (Main.rand.NextBool(8))
            {
                Vector2 away = -(Projectile.Center - player.Center).SafeNormalize(Vector2.UnitX);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), player.Center, away * Main.rand.NextFloat(3f, 6f), ModContent.ProjectileType<SylvanSlash>(),
                    (int)(Projectile.damage * 0.5f), Projectile.knockBack, Projectile.owner);
            }
        }
    }

    /// <summary>Sylvan Slasher sword wave ("Sylvan Backslash"), slows down with each enemy hit, 2 enemies.</summary>
    public class SylvanSlash : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 2;
            Projectile.alpha = 120;
            Projectile.timeLeft = 200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item92, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            Lighting.AddLight(Projectile.Center, 0.1f, 1f, 2f);
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi) + MathHelper.PiOver2 * Projectile.direction;
            if (Main.rand.NextBool(2))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 111, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 195)
                return false;
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, Projectile.alpha);

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 3; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 111, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.velocity *= 0.5f;
    }
}
