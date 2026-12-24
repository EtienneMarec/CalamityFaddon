// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using CalamityFandom.Common.Legacy;
using CalamityMod;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.SmallItems
{
    /// <summary>
    /// Coin of the Thief's Dime in Full Fandom: circles its owner, steals coins from the enemies it touches.
    /// Wiki: Thief's Dime.txt
    /// </summary>
    public class OrbitingDime : ModProjectile
    {
        private const float Radius = 80f, Turn = 0.03f;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 5;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.GetModPlayer<SmallItemsPlayer>().Dime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.ai[0] = MathHelper.WrapAngle(Projectile.ai[0] + Turn);
            Projectile.Center = owner.Center + Projectile.ai[0].ToRotationVector2() * Radius;
            Projectile.rotation = Projectile.ai[0] + MathHelper.PiOver2;
            Projectile.frame = (int)(Main.GameUpdateCount / 7 % 5);
            Lighting.AddLight(Projectile.Center, 0.15f, 0.15f, 0.01f);
        }

        /// <summary>"20% chance it will spawn 10 to 20 Silver coins, and a 10% chance to spawn a Gold coin"</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Midas, 360);
            if (Projectile.owner != Main.myPlayer || target.SpawnedFromStatue || target.damage <= 5 && !target.boss)
                return;
            if (Main.rand.NextBool(5))
                Drop(target, ItemID.SilverCoin, Main.rand.Next(10, 21));
            if (Main.rand.NextBool(10))
                Drop(target, ItemID.GoldCoin, 1);
        }

        private void Drop(NPC target, int type, int stack)
        {
            int coin = Item.NewItem(Projectile.GetSource_OnHit(target), target.Hitbox, type, stack);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncItem, number: coin, number2: 1f);
        }
    }

    /// <summary>
    /// Crystal of the Relic of Convergence in Full Fandom: charges for four seconds, then heals its owner.
    /// Wiki: Relic of Convergence.txt
    /// </summary>
    public class ConvergingCrystal : ModProjectile
    {
        private const int Charge = 240, AuraStart = 90, Heal = 70;
        private const float AuraRadius = 45f;

        public override string Texture => "CalamityMod/Projectiles/Typeless/RelicOfConvergenceCrystal";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 46;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Charge;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.channel)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center + Vector2.UnitX * 15f * owner.direction;
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;

            int time = Charge - Projectile.timeLeft;
            Projectile.Opacity = MathHelper.Clamp(time / (float)AuraStart, 0.2f, 1f);
            if (time % 15 == 0)
                SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.5f }, Projectile.Center);
            if (time == AuraStart)
                SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, Projectile.Center);
            if (time >= AuraStart)
                Aura(owner, MathHelper.Clamp((time - AuraStart) / 30f, 0f, 1f) * AuraRadius);
            if (Projectile.timeLeft == 1)
                Converge(owner);
        }

        private void Aura(Player owner, float radius)
        {
            for (float angle = Main.rand.NextFloat(0.2f); angle < MathHelper.TwoPi; angle += 0.25f)
            {
                Vector2 side = angle.ToRotationVector2();
                Dust dust = Dust.NewDustPerfect(owner.Center + side * radius, (int)CalamityDusts.ProfanedFire, owner.velocity);
                dust.noGravity = true;
                if (Main.rand.NextBool(15))
                    dust.velocity = side * -4.5f;
            }
        }

        private void Converge(Player owner)
        {
            for (int i = 0; i < 45; i++)
                Dust.NewDustPerfect(owner.Center, (int)CalamityDusts.ProfanedFire, Main.rand.NextVector2Circular(28f, 28f)).noGravity = true;
            SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, owner.Center);
            if (owner.whoAmI == Main.myPlayer)
                owner.Heal(Heal);
        }
    }

    /// <summary>
    /// Black hole of the Shadow Potion with bombs, in Full Fandom: does not pull the enemies.
    /// Wiki: Shadow Potion.txt
    /// </summary>
    public class ShadowBlackHole : ModProjectile
    {
        private const int Life = 60, Fade = 15;

        public override string Texture => "CalamityMod/Projectiles/Rogue/SealedSingularityBlackhole";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 7;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.timeLeft = Life;
        }

        public override void AI()
        {
            Projectile.frame = Projectile.timeLeft / 5 % 7;
            Projectile.Opacity = Projectile.scale = MathHelper.Clamp(Projectile.timeLeft / (float)Fade, 0f, 1f);
        }
    }
}
