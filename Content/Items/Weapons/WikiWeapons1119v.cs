using System;
using CalamityFandom.Content.Projectiles.Weapons1119v;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Batch Z (19/11): wiki weapons craftable at the Cosmic Anvil (wiki recipes).

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Twin Cranes.txt — 4 monochrome beams in a fan; at the same time, two squares near the player fire round
    /// bullets (2 volleys, straight line, 75%) and diamonds (4 volleys of 5, in waves, 45%) towards the cursor.
    /// [choix] One volley of each per use (use 4); the barrier (key not named on the page) is not done.
    /// </summary>
    public class TwinCranes : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 138;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 4;
            Item.useTime = Item.useAnimation = 4;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item12;
            Item.width = 48;
            Item.height = 60;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 25);
            Item.shoot = ModContent.ProjectileType<CraneRay>();
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.25f, 0.25f, i / 3f)), type, damage, knockback, player.whoAmI, i % 2);
            Vector2 aim = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 square = player.Center + aim.RotatedBy(MathHelper.PiOver2) * 40f * side;
                Projectile.NewProjectile(source, square, (Main.MouseWorld - square).SafeNormalize(aim) * 16f, ModContent.ProjectileType<CraneBullet>(), (int)(damage * 0.75f), knockback, player.whoAmI, 0f);
                Projectile.NewProjectile(source, square, (Main.MouseWorld - square).SafeNormalize(aim) * 12f, ModContent.ProjectileType<CraneBullet>(), (int)(damage * 0.45f), knockback, player.whoAmI, 1f);
            }
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Whipped Bouquet Blade.txt — sword that throws 4 cream pearls that explode (enemy or block) and drop 6 to 8
    /// petals (80% and 10%). Grazing enemy projectiles gives cream points (CreamPointsPlayer); right click spends the
    /// dessert charges on bouquets (150%). [choix] Right click = the page's "open" key.
    /// </summary>
    public class WhippedBouquetBlade : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 620;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 96;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 25);
            Item.shoot = ModContent.ProjectileType<CreamPearl>();
            Item.shootSpeed = 6f;
        }

        public override bool AltFunctionUse(Player player) => player.GetModPlayer<CreamPointsPlayer>().Charges > 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                // One bouquet, plus one per dessert charge
                CreamPointsPlayer cream = player.GetModPlayer<CreamPointsPlayer>();
                int bouquets = cream.Charges + 1;
                cream.Points = 0;
                for (int i = 0; i < bouquets; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(0.12f * (i - (bouquets - 1) / 2f)) * 2f, ModContent.ProjectileType<CreamBouquet>(), (int)(damage * 1.5f), knockback, player.whoAmI);
                SoundEngine.PlaySound(SoundID.Item92 with { Volume = 0.6f }, player.Center);
                return false;
            }
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.3f, 0.3f, i / 3f)) * Main.rand.NextFloat(1f, 1.6f), type, (int)(damage * 0.8f), knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Whipped Bouquet Blade in hand: each enemy projectile that comes within 12 blocks gives 5 cream points, once; every
    /// 120 points = one dessert charge (+20 defense, +5% damage), six at most. All lost on a weapon change, on a hit taken
    /// and out of combat. [choix] Out of combat = 10 s without grazing or hitting.
    /// </summary>
    public class CreamPointsPlayer : ModPlayer
    {
        public const int PerGraze = 5, PerCharge = 120, MaxPoints = 720;

        public int Points;
        private int idle;

        public int Charges => Points / PerCharge;

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(t =>
        {
            var cream = new CreamPointsPlayer { Points = 239 };
            t.Expect(cream.Charges == 1 && MaxPoints / PerCharge == 6, "Whipped Bouquet Blade : une charge tous les 120 points, six au plus");
        });

        public override void PostUpdateEquips()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Player.HeldItem.type != ModContent.ItemType<WhippedBouquetBlade>() || ++idle > 600)
            {
                Points = 0;
                idle = System.Math.Min(idle, 600);
            }
            if (Player.HeldItem.type != ModContent.ItemType<WhippedBouquetBlade>())
                return;
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (!p.hostile || p.damage <= 0 || p.DistanceSQ(Player.Center) > 192f * 192f)
                    continue;
                CreamGraze graze = p.GetGlobalProjectile<CreamGraze>();
                if (graze.Grazed)
                    continue;
                graze.Grazed = true;
                idle = 0;
                Points = System.Math.Min(MaxPoints, Points + PerGraze);
                SoundEngine.PlaySound(SoundID.Item30 with { Volume = 0.25f, Pitch = 0.6f, MaxInstances = 3 }, Player.Center);
                Dust.NewDustPerfect(p.Center, Points >= MaxPoints ? DustID.BlueFairy : DustID.PinkFairy, Vector2.Zero, 0, default, 1.5f).noGravity = true;
            }
            Player.statDefense += 20 * Charges;
            Player.GetDamage(DamageClass.Generic) += 0.05f * Charges;
            // The page's glowing white feathers, one per charge
            for (int i = 0; i < Charges; i++)
            {
                Vector2 spot = Player.Center + (Main.GlobalTimeWrappedHourly * 2f + MathHelper.TwoPi * i / Charges).ToRotationVector2() * 52f;
                Dust.NewDustPerfect(spot, DustID.WhiteTorch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => idle = 0;

        public override void OnHurt(Player.HurtInfo info) => Points = 0;

        public override void UpdateDead() => Points = 0;
    }

    /// <summary>Enemy projectile already grazed by the local player.</summary>
    public class CreamGraze : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Grazed;
    }
}

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki: Cirnogenic Staff.txt — an ice star: as a minion, it rushes at enemies and sometimes spins on itself
    /// throwing ice spikes at random; right click: becomes a sentry (motionless, far more frequent spikes, endo
    /// beam that pierces everything from time to time); Frostburn 1 s. [choix] Spikes every 40 frames (minion) / 10 (sentry),
    /// beam every 3 s; 1 minion slot.
    /// </summary>
    public class CirnogenicStaff : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 128;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.UseSound = SoundID.Item44;
            Item.width = Item.height = 60;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 22);
            Item.buffType = ModContent.BuffType<Buffs.IceStarBuff>();
            Item.shoot = ModContent.ProjectileType<IceStar>();
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.owner == player.whoAmI && p.type == type)
                    {
                        p.ai[0] = p.ai[0] == 1f ? 0f : 1f;
                        p.netUpdate = true;
                    }
                return false;
            }
            player.AddBuff(Item.buffType, 2);
            int s = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(s))
                Main.projectile[s].originalDamage = Item.damage;
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class IceStarBuff : WikiMinionBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Frozen;
        protected override int MinionType => ModContent.ProjectileType<IceStar>();
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119v
{
    /// <summary>Twin Cranes monochrome beam (ai[0] = 0 white, 1 black).</summary>
    public class CraneRay : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 50;
            Projectile.extraUpdates = 2;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, Projectile.ai[0] == 0f ? DustID.WhiteTorch : DustID.Shadowflame, Vector2.Zero, 100, Projectile.ai[0] == 0f ? Color.White : Color.Black, 1.1f).noGravity = true;
        }
    }

    /// <summary>Squares' bullet: ai[0] = 0 round (straight), 1 diamond (waves).</summary>
    public class CraneBullet : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
                Projectile.velocity = Projectile.velocity.RotatedBy(0.08f * (float)Math.Sin(++Projectile.localAI[0] * 0.25f));
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, Projectile.ai[0] == 0f ? DustID.SilverCoin : DustID.Smoke, Vector2.Zero, 100, default, 1f).noGravity = true;
        }
    }

    /// <summary>Cream pearl: explodes (enemy or block) and drops 6 to 8 petals (10%).</summary>
    public class CreamPearl : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.WhitePearl;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.1f;
            Projectile.rotation += 0.15f;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f }, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < Main.rand.Next(6, 9); i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(Main.rand.Next(-60, 61), -200f), new Vector2(Main.rand.NextFloat(-1f, 1f), 6f),
                    ModContent.ProjectileType<CreamPetal>(), (int)(Projectile.damage * 0.1f / 0.8f), 0f, Projectile.owner);
        }
    }

    /// <summary>Cream Bouquet (150%): falls, and explodes into petals (10%) in a flower pattern.</summary>
    public class CreamBouquet : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.FlowerofFrost;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 16f);
            Projectile.rotation += 0.2f * System.Math.Sign(Projectile.velocity.X);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            // Five-petal flower: the speed follows the outline
            for (int i = 0; i < 20; i++)
            {
                float angle = MathHelper.TwoPi * i / 20f;
                float speed = 3f + 5f * Math.Abs((float)Math.Cos(angle * 2.5f));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, angle.ToRotationVector2() * speed, ModContent.ProjectileType<CreamPetal>(),
                    (int)(Projectile.damage / 15f), 0f, Projectile.owner, 1f);
            }
        }
    }

    /// <summary>Cream petal: floats down, goes through enemies and blocks; ai[0] = 1: straight, slowing down (bouquet).</summary>
    public class CreamPetal : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
                Projectile.velocity *= 0.97f;
            else
                Projectile.velocity.X = (float)Math.Sin(++Projectile.localAI[0] * 0.1f) * 2f;
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.PinkFairy, Vector2.Zero, 100, default, 1f).noGravity = true;
        }
    }

    /// <summary>
    /// Cirnogenic Staff ice star: ai[0] = 0 minion (rushes, spins and throws spikes every 40 frames), 1
    /// sentry (motionless, spikes every 10 frames, endo beam every 3 s).
    /// </summary>
    public class IceStar : Weapons1119m.WikiMinion
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/IceStar";
        protected override int BuffType => ModContent.BuffType<Buffs.IceStarBuff>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
            Projectile.scale = 0.7f;
        }

        public override bool? CanDamage() => Projectile.ai[0] == 0f ? null : false;

        public override void AI()
        {
            if (!KeepAlive())
                return;
            NPC target = Projectile.Center.MinionHoming(900f, Owner);
            bool sentry = Projectile.ai[0] == 1f;
            Projectile.ai[1]++;
            if (sentry)
                Projectile.velocity *= 0.8f;
            else if (target == null)
                Idle();
            else
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 12f, 0.06f);
            Projectile.rotation += sentry || Projectile.ai[1] % 120 < 30 ? 0.4f : 0.08f;
            if (target == null || Projectile.owner != Main.myPlayer)
                return;
            int spikeEvery = sentry ? 10 : 40;
            if (Projectile.ai[1] % spikeEvery == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 10f, ModContent.ProjectileType<CirnoIceSpike>(), Projectile.damage / 2, 0f, Projectile.owner);
            if (sentry && Projectile.ai[1] % 180 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 16f, ModContent.ProjectileType<EndoBeam>(), Projectile.damage, 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 60);
    }

    /// <summary>Ice spike (Frostburn 1 s).</summary>
    public class CirnoIceSpike : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FrostShard;

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 80;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 60);
    }

    /// <summary>Endo beam: pierces everything.</summary>
    public class EndoBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, Vector2.Zero, 100, default, 1.5f).noGravity = true;
        }
    }
}
