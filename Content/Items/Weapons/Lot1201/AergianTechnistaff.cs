using System;
using System.Linq;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Summon;
using CalamityFandom.Content.Projectiles.Weapons1119m;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Lot1201
{
    /// <summary>
    /// Wiki : Aergian Technistaff.txt — invoque un Aergia Neuron qui tourne autour du joueur et tire vite des lasers exo qui
    /// cherchent ; clic droit maintenu : ils arrêtent de tirer et tournent de plus en plus vite ; au bout d'environ 5 s ils
    /// se relient par des câbles électriques ; relâché une fois chargé, l'anneau est lancé et poursuit les ennemis (gros
    /// dégâts au contact). Lâché par XP-00 Hypnos. [choix] Une place de sbire par neurone ; tir toutes les 30 images ; anneau
    /// lancé 3 s, contact à 300 % des dégâts.
    /// </summary>
    public class AergianTechnistaff : WikiMinionStaff
    {
        protected override int Damage => 127;
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
        protected override int SellCopper => 300000;
        protected override int BuffType => ModContent.BuffType<AergianNeuronBuff>();
        protected override int MinionType => ModContent.ProjectileType<SmallAergiaNeuron>();
        protected override float Knockback => 0f;
        protected override int UseTime => 6;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 98;
            Item.height = 114;
            Item.mana = 28;
        }
    }

    /// <summary>État de l'anneau de neurones : charge (clic droit), lancer.</summary>
    public class AergianPlayer : ModPlayer
    {
        public const int FullCharge = 300;
        public int Charge, Thrown;
        public Vector2 RingCenter, RingVelocity;
        public float Angle, Spin = 0.04f;

        public override void PostUpdate()
        {
            bool holding = Player.HeldItem.type == ModContent.ItemType<AergianTechnistaff>() && Player.ownedProjectileCounts[ModContent.ProjectileType<SmallAergiaNeuron>()] > 0;
            if (Thrown > 0)
            {
                Thrown--;
                NPC target = RingCenter.ClosestNPCAt(1200f);
                Vector2 want = target != null ? (target.Center - RingCenter).SafeNormalize(Vector2.Zero) * 18f : (Player.Center - RingCenter) * 0.05f;
                RingVelocity = Vector2.Lerp(RingVelocity, want, 0.08f);
                RingCenter += RingVelocity;
                Spin = 0.25f;
            }
            else
            {
                RingCenter = Player.Center;
                if (holding && Player.whoAmI == Main.myPlayer && Main.mouseRight && !Player.mouseInterface)
                {
                    Charge = Math.Min(FullCharge, Charge + 1);
                    Spin = MathHelper.Lerp(0.04f, 0.3f, Charge / (float)FullCharge);
                }
                else
                {
                    if (Charge >= FullCharge)
                    {
                        Thrown = 180;
                        RingVelocity = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX) * 18f;
                        SoundEngine.PlaySound(SoundID.Item92, Player.Center);
                    }
                    Charge = 0;
                    Spin = MathHelper.Lerp(Spin, 0.04f, 0.1f);
                }
            }
            Angle += Spin;
        }
    }

    /// <summary>Petit Aergia Neuron : tourne autour du joueur (ou de l'anneau lancé) et tire des lasers exo qui cherchent.</summary>
    public class SmallAergiaNeuron : WikiMinion
    {
        protected override int BuffType => ModContent.BuffType<AergianNeuronBuff>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 30;
            Projectile.localNPCHitCooldown = 15;
        }

        private AergianPlayer Ring => Owner.GetModPlayer<AergianPlayer>();

        public override bool? CanDamage() => Ring.Thrown > 0 ? null : false;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 3f;

        public override void AI()
        {
            if (!KeepAlive())
                return;
            var mine = Main.projectile.Where(p => p.active && p.owner == Projectile.owner && p.type == Type).OrderBy(p => p.whoAmI).ToList();
            int index = mine.IndexOf(Projectile), count = Math.Max(1, mine.Count);
            float radius = 70f + 8f * count;
            Vector2 spot = Ring.RingCenter + (Ring.Angle + MathHelper.TwoPi * index / count).ToRotationVector2() * radius;
            Projectile.velocity = spot - Projectile.Center;
            Projectile.rotation += 0.1f;
            if (Ring.Charge > 0 || Ring.Thrown > 0 || Main.myPlayer != Projectile.owner)
                return;
            NPC target = Projectile.Center.MinionHoming(900f, Owner);
            if (target != null && ++Projectile.ai[0] % 30 == index * 3 % 30)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 14f,
                    ModContent.ProjectileType<AergianPulse>(), Projectile.damage, 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Câbles électriques une fois l'anneau bien chargé (environ 5 s), ou lancé
            if ((Ring.Charge >= AergianPlayer.FullCharge || Ring.Thrown > 0) && Main.myPlayer == Projectile.owner)
            {
                var mine = Main.projectile.Where(p => p.active && p.owner == Projectile.owner && p.type == Type).OrderBy(p => p.whoAmI).ToList();
                int index = mine.IndexOf(Projectile);
                if (mine.Count > 1)
                {
                    Vector2 a = Projectile.Center, b = mine[(index + 1) % mine.Count].Center;
                    Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a - Main.screenPosition + Main.rand.NextVector2Circular(2f, 2f), new Rectangle(0, 0, 1, 1),
                        new Color(140, 220, 255), (b - a).ToRotation(), new Vector2(0f, 0.5f), new Vector2((b - a).Length(), 3f), SpriteEffects.None);
                }
            }
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, 0.8f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Laser exo amical qui cherche les ennemis (image du laser bleu de Hypnos).</summary>
    public class AergianPulse : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Hypnos/BlueExoPulseLaser";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 800f, 14f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, 4, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, new Vector2(frame.Width * 0.75f, frame.Height / 2f), 0.5f, SpriteEffects.None);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    using global::CalamityFandom.Content.Items.Weapons.Lot1201;

    public class AergianNeuronBuff : WikiMinionBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1201/AergianNeuronBuff";
        protected override int MinionType => ModContent.ProjectileType<SmallAergiaNeuron>();
    }
}
