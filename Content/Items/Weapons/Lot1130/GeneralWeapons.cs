using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 30/11 (19): weapons sold by The General (Content/NPCs/TheGeneral): Snowgrave, Wreath of Belial, Halberd of the Holidays.

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>
    /// Wiki: Snowgrave.txt — spell: a snowflake seal charges for 3 s under the cursor, then a colossal fountain of snow
    /// and ice bursts out for 10 s: it kills normal enemies in one hit and deals heavy damage to bosses; Frostburn 3 s,
    /// Glacial State 0.5 s; then, 1 minute without being able to cast the spell again. 200 mana. Sold for 80 gold by The General.
    /// [choix] Use time of 30 frames (the wiki's "use = 1480" would lock the player for 25 s); the seal is placed on the ground
    /// under the cursor (first solid block, otherwise at the cursor); fountain 8 blocks wide and 75 tall, one hit every
    /// 10 frames; the minute of waiting starts when the fountain dies out (13 s after the spell).
    /// </summary>
    public class Snowgrave : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 40;
            Item.damage = 2002;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 200;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.UseSound = SoundID.Item120;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(gold: 80);
            Item.shoot = ModContent.ProjectileType<SnowgraveSigil>();
            Item.shootSpeed = 12f;
        }

        public override bool CanUseItem(Player player) => player.GetModPlayer<SnowgravePlayer>().Cooldown <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 spot = Main.MouseWorld;
            for (int i = 0; i < 50; i++)
            {
                Point t = (spot + new Vector2(0f, 16f * i)).ToTileCoordinates();
                if (WorldGen.SolidTile(t.X, t.Y))
                {
                    spot = new Vector2(spot.X, t.Y * 16f);
                    break;
                }
            }
            Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI);
            player.GetModPlayer<SnowgravePlayer>().Cooldown = SnowgraveSigil.Charge + SnowgraveSigil.Duration + 3600;
            return false;
        }
    }

    public class SnowgravePlayer : ModPlayer
    {
        public int Cooldown;

        public override void PostUpdateMiscEffects()
        {
            if (Cooldown > 0)
                Cooldown--;
        }
    }

    /// <summary>Snowgrave seal then fountain (ai[0] = elapsed time). The center is at the foot of the fountain.</summary>
    public class SnowgraveSigil : ModProjectile
    {
        public const int Charge = 180, Duration = 600, Width = 128, Height = 1200;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Charge + Duration;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        private bool Erupted => Projectile.ai[0] >= Charge;

        public override void AI()
        {
            Projectile.ai[0]++;
            Vector2 foot = Projectile.Center;
            if (!Erupted)
            {
                float r = 30f + 40f * Projectile.ai[0] / Charge;
                for (int i = 0; i < 3; i++)
                {
                    float a = Main.rand.NextFloat(MathHelper.TwoPi);
                    var d = Dust.NewDustPerfect(foot + new Vector2(r, 0f).RotatedBy(a) * new Vector2(1f, 0.35f), DustID.IceTorch, Vector2.Zero, 0, default, 1.3f);
                    d.noGravity = true;
                }
                if (Projectile.ai[0] == Charge - 1)
                    SoundEngine.PlaySound(SoundID.Item28 with { Volume = 1.3f, Pitch = -0.4f }, foot);
                return;
            }
            Lighting.AddLight(foot - new Vector2(0f, 200f), 0.5f, 0.8f, 1.2f);
            for (int i = 0; i < 10; i++)
            {
                var d = Dust.NewDustPerfect(foot + new Vector2(Main.rand.NextFloat(-Width / 2f, Width / 2f), 0f),
                    Main.rand.NextBool(3) ? DustID.SnowflakeIce : DustID.Snow, new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-28f, -14f)), 0, default, 1.6f);
                d.noGravity = true;
            }
            if (Projectile.ai[0] % 30 == 0)
                SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.6f }, foot);
        }

        public override bool? CanDamage() => Erupted ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => new Rectangle((int)(Projectile.Center.X - Width / 2f), (int)(Projectile.Center.Y - Height), Width, Height).Intersects(targetHitbox);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (IsNormal(target))
                modifiers.SetInstantKill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, 180);
            target.AddBuff(ModContent.BuffType<GlacialState>(), 30);
        }

        /// <summary>"Normal" enemy: not a boss, not a boss segment, not counted as a boss.</summary>
        public static bool IsNormal(NPC npc)
        {
            if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || npc.dontTakeDamage)
                return false;
            if (npc.realLife >= 0 && npc.realLife < Main.maxNPCs && Main.npc[npc.realLife].boss)
                return false;
            return true;
        }
    }

    /// <summary>
    /// Wiki: Wreath of Belial.txt — festive wreath that grows as it moves until it touches a block or lasts 10 s, then
    /// explodes into 6 to 8 ice shards; Glacial State 2 s. Stealth strike: the wreath turns black and sucks in
    /// nearby enemies, which stay trapped until the explosion. Sold for 80 gold by The General.
    /// [choix] Size from 0.5 to 2 over 10 s; the wreath pierces enemies (one hit every 20 frames); shards at 50%
    /// damage; suction within 25 blocks, not bosses.
    /// </summary>
    public class WreathofBelial : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 62;
            Item.height = 60;
            Item.damage = 97;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(gold: 80);
            Item.shoot = ModContent.ProjectileType<WreathofBelialProj>();
            Item.shootSpeed = 4f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable())
                proj.Calamity().stealthStrike = true;
            return false;
        }
    }

    public class WreathofBelialProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/WreathofBelial";
        private const int Life = 600;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = Life;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.scale = 0.5f;
        }

        public override void AI()
        {
            float t = 1f - Projectile.timeLeft / (float)Life;
            float scale = 0.5f + 1.5f * t;
            Vector2 c = Projectile.Center;
            Projectile.scale = scale;
            Projectile.width = Projectile.height = (int)(40 * scale);
            Projectile.Center = c;
            Projectile.rotation += 0.05f;
            if (Projectile.Calamity().stealthStrike)
            {
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (!npc.CanBeChasedBy() || npc.boss || npc.Distance(c) > 400f)
                        continue;
                    Vector2 toward = c - npc.Center;
                    npc.velocity = toward.Length() < 24f ? Projectile.velocity : toward.SafeNormalize(Vector2.Zero) * Math.Min(toward.Length(), 14f);
                    npc.netUpdate = true;
                }
                if (Main.rand.NextBool(2))
                {
                    Vector2 off = Main.rand.NextVector2CircularEdge(120f, 120f);
                    Dust.NewDustPerfect(c + off, DustID.Smoke, -off * 0.05f, 150, Color.Black, 1.4f).noGravity = true;
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity) => true;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<GlacialState>(), 120);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            for (int i = 0; i < 20; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, Main.rand.NextVector2Circular(6f, 6f)).noGravity = true;
            if (Main.myPlayer != Projectile.owner)
                return;
            int n = Main.rand.Next(6, 9);
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(10f, 0f).RotatedBy(MathHelper.TwoPi * i / n + Main.rand.NextFloat(-0.2f, 0.2f)),
                    ModContent.ProjectileType<WreathIcicle>(), Math.Max(1, Projectile.damage / 2), 1f, Projectile.owner);
        }

        public override Color? GetAlpha(Color lightColor) => Projectile.Calamity().stealthStrike ? new Color(30, 30, 30, 255) : null;
    }

    public class WreathIcicle : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FrostShard;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity.Y += 0.1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<GlacialState>(), 120);
    }

    /// <summary>
    /// Wiki: Halberd of the Holidays.txt — sword that throws bouncing gift bags (2 chances out of 3 red, otherwise
    /// green); a bag explodes very hard after two bounces or two enemies hit; on the way, every 0.25 s it leaves
    /// a spore cloud of its color at 75% of its damage. Green: Cursed Inferno 2 s; red: On Fire! 5 s. Sold for
    /// 1 Cosmilite Coin by The General after The Devourer of Gods. [choix] Explosion with a 10-block radius, at the bag's
    /// damage; 1 s clouds, motionless.
    /// </summary>
    public class HalberdoftheHolidays : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 84;
            Item.height = 80;
            Item.damage = 298;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.value = Item.sellPrice(platinum: 20);
            Item.shoot = ModContent.ProjectileType<HolidayRedBag>();
            Item.shootSpeed = 18f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int bag = Main.rand.Next(3) == 0 ? ModContent.ProjectileType<HolidayGreenBag>() : ModContent.ProjectileType<HolidayRedBag>();
            Projectile.NewProjectile(source, position, velocity, bag, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>Red gift bag (On Fire! 5 s); <see cref="HolidayGreenBag"/> inherits from it.</summary>
    public class HolidayRedBag : ModProjectile
    {
        protected virtual int Cloud => ModContent.ProjectileType<HolidayRedCloud>();
        protected virtual int DustType => DustID.Torch;
        public virtual void Inflict(NPC target) => target.AddBuff(BuffID.OnFire, 300);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 16f);
            Projectile.rotation += Projectile.velocity.X * 0.03f;
            if (++Projectile.localAI[0] % 15 == 0 && Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, Cloud, (int)(Projectile.damage * 0.75f), 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Inflict(target);
            if (++Projectile.ai[1] >= 2)
                Projectile.Kill();
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (++Projectile.ai[0] >= 2)
                return true;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.7f;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.7f;
            SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.5f }, Projectile.Center);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1.2f }, Projectile.Center);
            for (int i = 0; i < 40; i++)
                Dust.NewDustPerfect(Projectile.Center, DustType, Main.rand.NextVector2Circular(12f, 12f), 0, default, 2f).noGravity = true;
            if (Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<HolidayBlast>(), Projectile.damage, Projectile.knockBack,
                    Projectile.owner, Type == ModContent.ProjectileType<HolidayGreenBag>() ? 1f : 0f);
        }
    }

    public class HolidayGreenBag : HolidayRedBag
    {
        protected override int Cloud => ModContent.ProjectileType<HolidayGreenCloud>();
        protected override int DustType => DustID.CursedTorch;
        public override void Inflict(NPC target) => target.AddBuff(BuffID.CursedInferno, 120);
    }

    /// <summary>Explosion of a bag (ai[0] = 1: green).</summary>
    public class HolidayBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 320;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 5;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 1f)
                target.AddBuff(BuffID.CursedInferno, 120);
            else
                target.AddBuff(BuffID.OnFire, 300);
        }
    }

    public class HolidayRedCloud : ModProjectile
    {
        protected virtual void Inflict(NPC target) => target.AddBuff(BuffID.OnFire, 300);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Projectile.alpha = (int)MathHelper.Lerp(255, 60, Math.Min(1f, Projectile.timeLeft / 20f));
            Projectile.rotation += 0.02f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Inflict(target);
    }

    public class HolidayGreenCloud : HolidayRedCloud
    {
        protected override void Inflict(NPC target) => target.AddBuff(BuffID.CursedInferno, 120);
    }
}
