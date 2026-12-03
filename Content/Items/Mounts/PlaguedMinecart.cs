using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Mounts
{
    /// <summary>
    /// Wiki : Plagued Minecart.txt — wagonnet de la Plaguebringer Goliath (10 %, Revengeance) : sur les rails, une ruée de
    /// 60 cases qui lâche une salve de roquettes de la peste à tête chercheuse (360 dégâts) ; 5 s de recharge, un son à la fin
    /// de la recharge. 68 mph, accélération 15 cases/s².
    /// [choix] Ruée : double appui gauche/droite (ou la touche de ruée de Calamity), 24 px/tick pendant 40 ticks ; 6 roquettes
    /// en éventail vers l'arrière et le haut ; dégâts « génériques ».
    /// </summary>
    public class PlaguedMinecart : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.Minecart);
            Item.width = 48;
            Item.height = 32;
            Item.useTime = Item.useAnimation = 19;
            Item.mountType = ModContent.MountType<PlagueCartMount>();
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 10);
        }
    }

    public class PlagueCartBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.BasicMountData[Type] = new BuffID.Sets.BuffMountData { mountID = ModContent.MountType<PlagueCartMount>() };
        }
    }

    public class PlagueCartMount : ModMount
    {
        // 68 mph ≈ 13,6 px/tick ; 15 cases/s² = 240 px/s² ≈ 0,067 px/tick²
        public const float TopSpeed = 13.6f;

        public override void SetStaticDefaults()
        {
            MountID.Sets.Cart[Type] = true;
            MountID.Sets.FacePlayersVelocity[Type] = true;
            Mount.SetAsMinecart(MountData, ModContent.BuffType<PlagueCartBuff>(), MountData.frontTexture);
            MountData.runSpeed = MountData.MinecartUpgradeRunSpeed = TopSpeed;
            MountData.dashSpeed = MountData.MinecartUpgradeDashSpeed = TopSpeed;
            MountData.acceleration = MountData.MinecartUpgradeAcceleration = 0.067f;
            MountData.spawnDust = DustID.GreenTorch;
            MountData.delegations.MinecartDust = DelegateMethods.Minecart.Sparks;
            if (!Main.dedServ)
            {
                MountData.textureWidth = 84;
                MountData.textureHeight = 102;
            }
        }
    }

    public class PlagueCartPlayer : ModPlayer
    {
        public const int DashTicks = 40;
        public const float DashSpeed = 24f;
        public const int Cooldown = 300;

        private int dashTime;
        private int dashDir;
        private int cooldown;

        private bool Riding => Player.mount.Active && Player.mount.Type == ModContent.MountType<PlagueCartMount>();

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Riding || cooldown > 0 || dashTime > 0)
                return;
            int dir = 0;
            if (Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[2] < 15)
                dir = 1;
            else if (Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[3] < 15)
                dir = -1;
            else if (CalamityMod.CalamityKeybinds.DashHotkey?.JustPressed == true)
                dir = Player.direction;
            if (dir != 0)
                StartDash(dir);
        }

        private void StartDash(int dir)
        {
            dashDir = dir;
            dashTime = DashTicks;
            cooldown = Cooldown;
            SoundEngine.PlaySound(SoundID.Item92, Player.Center);
            if (Player.whoAmI != Main.myPlayer)
                return;
            // Salve de roquettes de la peste (360 dégâts, page)
            int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(360);
            for (int r = 0; r < 6; r++)
            {
                Vector2 vel = new Vector2(-dir * 4f, -7f).RotatedBy(MathHelper.Lerp(-0.6f, 0.6f, r / 5f)) * Main.rand.NextFloat(0.9f, 1.1f);
                Projectile.NewProjectile(Player.GetSource_FromThis("PlaguedMinecart"), Player.Center, vel,
                    ModContent.ProjectileType<PlagueCartRocket>(), damage, 3f, Player.whoAmI);
            }
        }

        public override void PostUpdateRunSpeeds()
        {
            if (dashTime <= 0)
                return;
            if (!Riding)
            {
                dashTime = 0;
                return;
            }
            dashTime--;
            Player.maxRunSpeed = Player.accRunSpeed = DashSpeed;
            Player.velocity.X = dashDir * DashSpeed;
            // Flamme décorative du propulseur
            if (!Main.dedServ)
                for (int d = 0; d < 3; d++)
                {
                    Dust dust = Dust.NewDustPerfect(Player.Bottom + new Vector2(-dashDir * 40f, -10f) + Main.rand.NextVector2Circular(4f, 4f),
                        DustID.CursedTorch, new Vector2(-dashDir * Main.rand.NextFloat(2f, 5f), Main.rand.NextFloat(-1f, 1f)), 0, default, 1.6f);
                    dust.noGravity = true;
                }
        }

        public override void PostUpdate()
        {
            if (cooldown > 0 && --cooldown == 0 && Player.whoAmI == Main.myPlayer)
                SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
        }
    }

    /// <summary>Roquette de la peste du Plagued Minecart : vole un peu, puis cherche l'ennemi le plus proche ; explose.</summary>
    public class PlagueCartRocket : ModProjectile
    {
        public override string Texture => "CalamityMod/NPCs/PlaguebringerGoliath/PlagueHomingMissile";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 240;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            if (++Projectile.ai[0] > 15f)
            {
                NPC target = Projectile.Center.ClosestNPCAt(800f);
                if (target != null)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 14f, 0.08f);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Dust smoke = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity, DustID.CursedTorch, Vector2.Zero, 100, default, 1.1f);
            smoke.noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int d = 0; d < 12; d++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CursedTorch, 0f, 0f, 100, default, 1.5f);
                dust.velocity *= 2.5f;
                dust.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int h = tex.Height / 4;
            Rectangle frame = new Rectangle(0, h * Projectile.frame, tex.Width, h);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }
}
