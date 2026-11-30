using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Lot du 30/11 (19) : pistolets de Tales of the Aquatic (Shattered → Aquarel → Abysscent → Lacescent), Blobfish Plushie,
// Incandescent Nox. Avec des Musket Balls, chaque pistolet tire une balle qui éclate en morceaux (25 % des dégâts chacun)
// après une distance donnée ; ni la balle ni les morceaux ne traversent les ennemis ou les murs.
// [choix] La balle n'éclate qu'à la distance prévue (pas au contact d'un ennemi ou d'un bloc : elle disparaît simplement) ;
// éventail des morceaux de 12° ; les autres munitions tirent normalement.

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>Pistolet qui change les Musket Balls en balle éclatante (<typeparamref name="TShot"/>).</summary>
    public abstract class ShatterPistol<TShot> : ModItem where TShot : ModProjectile
    {
        protected abstract void Stats();

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.Ranged;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.Bullet;
            Stats();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (source.AmmoItemIdUsed == ItemID.MusketBall)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<TShot>(), damage, knockback, player.whoAmI);
                return false;
            }
            return true;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);
    }

    /// <summary>Wiki : Shattered Pistol.txt — balle seashatter qui éclate en 6 après ~8 blocs ; Suffocation et Wet 2 s. Lâché par The Forbidden Lantern (5 %, TODO avec le boss).</summary>
    public class ShatteredPistol : ShatterPistol<SeashatterBullet>
    {
        protected override void Stats()
        {
            Item.width = 44; Item.height = 28;
            Item.damage = 60; Item.knockBack = 5.5f;
            Item.useTime = Item.useAnimation = 21;
            Item.shootSpeed = 24f;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 15);
        }
    }

    /// <summary>Wiki : Aquarel Pistol.txt — balle aquarel qui éclate en 8 après ~9 blocs ; Suffocation, Wet, Frostbite 2 s.</summary>
    public class AquarelPistol : ShatterPistol<AquarelBullet>
    {
        protected override void Stats()
        {
            Item.width = 50; Item.height = 36;
            Item.damage = 87; Item.knockBack = 7.5f;
            Item.useTime = Item.useAnimation = 22;
            Item.shootSpeed = 24f;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 45);
        }
    }

    /// <summary>Wiki : Abysscent Pistol.txt — requin faucheur qui cherche un peu, puis éclate en 4 dents qui cherchent après ~12 blocs ; Crush Depth 2 s.</summary>
    public class AbysscentPistol : ShatterPistol<ReaperShullet>
    {
        protected override void Stats()
        {
            Item.width = 44; Item.height = 30;
            Item.damage = 115; Item.knockBack = 7.5f;
            Item.useTime = Item.useAnimation = 23;
            Item.shootSpeed = 24f;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.value = Item.sellPrice(platinum: 1);
        }
    }

    /// <summary>
    /// Wiki : Lacescent Pistol.txt — pierre de skylac (150 % des dégâts) qui éclate en 3 à 5 morceaux après ~5 blocs ; Evercold 2 s.
    /// Rareté « C1 » inventée : 0 (règle des stats).
    /// </summary>
    public class LacescentPistol : ShatterPistol<SkylacStoneShot>
    {
        protected override void Stats()
        {
            Item.width = 80; Item.height = 54;
            Item.damage = 425; Item.knockBack = 7.5f;
            Item.useTime = Item.useAnimation = 30;
            Item.shootSpeed = 18f;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(platinum: 4);
        }

        public override Vector2? HoldoutOffset() => new Vector2(-12f, 0f);
    }

    /// <summary>Balle qui éclate après <see cref="Range"/> pixels en <see cref="PieceCount"/> morceaux.</summary>
    public abstract class ShatterShot : ModProjectile
    {
        protected abstract float Range { get; }
        protected abstract int PieceCount();
        protected abstract int PieceType { get; }
        protected virtual float DamageMult => 1f;
        protected virtual bool Homing => false;
        protected virtual Color Tint => Color.White;
        public abstract void Inflict(NPC target);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.damage = (int)(Projectile.damage * DamageMult);

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Homing)
                CalamityUtils.HomeInOnNPC(Projectile, false, 400f, Projectile.velocity.Length(), 40f);
            Projectile.localAI[0] += Projectile.velocity.Length();
            if (Projectile.localAI[0] >= Range)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    int n = PieceCount();
                    int dmg = Math.Max(1, (int)(Projectile.damage / DamageMult * 0.25f));
                    for (int i = 0; i < n; i++)
                    {
                        float spread = n == 1 ? 0f : MathHelper.ToRadians(-6f + 12f * i / (n - 1));
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedBy(spread) * Main.rand.NextFloat(0.85f, 1f),
                            PieceType, dmg, Projectile.knockBack * 0.5f, Projectile.owner);
                    }
                }
                SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.5f }, Projectile.Center);
                for (int i = 0; i < 8; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.Water, Main.rand.NextVector2Circular(3f, 3f)).noGravity = true;
                Projectile.Kill();
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Inflict(target);

        public override Color? GetAlpha(Color lightColor) => Tint;
    }

    /// <summary>Morceau d'une balle éclatée : 25 % des dégâts, mêmes debuffs que sa balle.</summary>
    public abstract class ShatterPiece<TShot> : ModProjectile where TShot : ShatterShot
    {
        protected virtual bool Homing => false;
        protected virtual Color Tint => Color.White;
        protected virtual float Scale => 0.6f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
            Projectile.scale = Scale;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Homing && Projectile.timeLeft < 110)
                CalamityUtils.HomeInOnNPC(Projectile, false, 600f, Math.Max(Projectile.velocity.Length(), 14f), 20f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ModContent.GetInstance<TShot>().Inflict(target);

        public override Color? GetAlpha(Color lightColor) => Tint;
    }

    public class SeashatterBullet : ShatterShot
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bullet;
        protected override float Range => 8 * 16f;
        protected override int PieceCount() => 6;
        protected override int PieceType => ModContent.ProjectileType<SeashatterPiece>();
        protected override Color Tint => new Color(110, 200, 255);

        public override void Inflict(NPC target)
        {
            target.AddBuff(BuffID.Suffocation, 120);
            target.AddBuff(BuffID.Wet, 120);
        }
    }

    public class SeashatterPiece : ShatterPiece<SeashatterBullet>
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bullet;
        protected override Color Tint => new Color(110, 200, 255);
    }

    public class AquarelBullet : ShatterShot
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bullet;
        protected override float Range => 9 * 16f;
        protected override int PieceCount() => 8;
        protected override int PieceType => ModContent.ProjectileType<AquarelPiece>();
        protected override Color Tint => new Color(170, 235, 255);

        public override void Inflict(NPC target)
        {
            target.AddBuff(BuffID.Suffocation, 120);
            target.AddBuff(BuffID.Wet, 120);
            target.AddBuff(BuffID.Frostburn2, 120);
        }
    }

    public class AquarelPiece : ShatterPiece<AquarelBullet>
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bullet;
        protected override Color Tint => new Color(170, 235, 255);
    }

    /// <summary>Requin faucheur (sprite du Baby Reaper Shark réduit).</summary>
    public class ReaperShullet : ShatterShot
    {
        protected override float Range => 12 * 16f;
        protected override int PieceCount() => 4;
        protected override int PieceType => ModContent.ProjectileType<ReaperShulletTooth>();
        protected override bool Homing => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 18;
            Projectile.scale = 0.4f;
        }

        public override void AI()
        {
            base.AI();
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
        }

        public override void Inflict(NPC target) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            bool left = Projectile.velocity.X < 0;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation + (left ? MathHelper.Pi : 0f),
                tex.Size() / 2f, Projectile.scale, left ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    public class ReaperShulletTooth : ShatterPiece<ReaperShullet>
    {
        protected override bool Homing => true;
        protected override float Scale => 0.4f;
    }

    /// <summary>Pierre de skylac : 150 % des dégâts, 3 à 5 morceaux.</summary>
    public class SkylacStoneShot : ShatterShot
    {
        protected override float Range => 5 * 16f;
        protected override int PieceCount() => Main.rand.Next(3, 6);
        protected override int PieceType => ModContent.ProjectileType<SkylacStonePiece>();
        protected override float DamageMult => 1.5f;

        public override void AI()
        {
            base.AI();
            Projectile.rotation += 0.3f;
        }

        public override void Inflict(NPC target) => target.AddBuff(ModContent.BuffType<Buffs.Evercold>(), 120);
    }

    public class SkylacStonePiece : ShatterPiece<SkylacStoneShot>
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/SkylacStoneShot";
        protected override float Scale => 0.5f;
    }

    /// <summary>
    /// Wiki : Blobfish Plushie.txt — peluche de spy qui traverse 2 ennemis ; Stinky 5 s. Frappe furtive : lancée plus fort
    /// (vitesse 18, 36 dégâts), elle éclate en cotons au contact d'un ennemi ou d'un bloc : 15 de pénétration d'armure,
    /// traversent 3 ennemis, tombent lentement. Pêchée dans la Sulphurous Sea (5 %).
    /// [choix] 6 cotons à 25 % des dégâts, 4 s.
    /// </summary>
    public class BlobfishPlushie : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 40;
            Item.damage = 28;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 4.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 50);
            Item.shoot = ModContent.ProjectileType<BlobfishPlush>();
            Item.shootSpeed = 6f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            if (stealth)
            {
                velocity *= 3f;
                damage = (int)(damage * 36f / 28f);
            }
            var proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (stealth)
                proj.Calamity().stealthStrike = true;
            return false;
        }
    }

    public class BlobfishPlush : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 2;
            Projectile.timeLeft = 300;
            Projectile.scale = 0.5f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 14f);
            Projectile.rotation += 0.15f * Math.Sign(Projectile.velocity.X == 0 ? 1 : Projectile.velocity.X);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Stinky, 300);
            if (Projectile.Calamity().stealthStrike)
            {
                Cotton();
                Projectile.Kill();
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.Calamity().stealthStrike)
                Cotton();
            return true;
        }

        private void Cotton()
        {
            if (Projectile.localAI[0] == 1f)
                return;
            Projectile.localAI[0] = 1f;
            SoundEngine.PlaySound(SoundID.Item16 with { Pitch = 0.4f }, Projectile.Center);
            if (Main.myPlayer != Projectile.owner)
                return;
            for (int i = 0; i < 6; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-4f, -1f)),
                    ModContent.ProjectileType<BlobfishCotton>(), Math.Max(1, Projectile.damage / 4), 0f, Projectile.owner);
        }
    }

    public class BlobfishCotton : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 3;
            Projectile.ArmorPenetration = 15;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.velocity.X *= 0.97f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.05f, 1f);
            if (Main.rand.NextBool(2))
            {
                var d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), DustID.Cloud, Vector2.Zero, 0, Color.White, 0.9f);
                d.noGravity = true;
            }
        }
    }

    /// <summary>Pêche du Blobfish Plushie : 5 % des prises dans la Sulphurous Sea (pas les caisses, ni le poisson de quête).</summary>
    public class BlobfishPlushieFishing : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (attempt.inLava || attempt.inHoney || attempt.crate || npcSpawn > 0 || itemDrop == attempt.questFish
                || !Player.Calamity().ZoneSulphur || Main.rand.NextFloat() >= 0.05f)
                return;
            itemDrop = ModContent.ItemType<BlobfishPlushie>();
        }
    }

    /// <summary>
    /// Wiki : Incandescent Nox.txt — javelot de spy non consommable : Vaporfied 2,5 s. Frappe furtive : au contact d'un
    /// ennemi ou d'un bloc, il lâche des braises qui durent et infligent Holy Flames 1,5 s. Lâché par Aetherial Guardian,
    /// Olistene (TODO avec le boss). [choix] 5 braises à 30 % des dégâts, 3 s.
    /// </summary>
    public class IncandescentNox : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.damage = 51;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item60;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
            Item.shoot = ModContent.ProjectileType<IncandescentNoxJavelin>();
            Item.shootSpeed = 15f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable())
                proj.Calamity().stealthStrike = true;
            return false;
        }
    }

    public class IncandescentNoxJavelin : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/IncandescentNox";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 20)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 16f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.1f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Vaporfied>(), 150);

        public override void OnKill(int timeLeft)
        {
            if (!Projectile.Calamity().stealthStrike)
                return;
            SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);
            if (Main.myPlayer != Projectile.owner)
                return;
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-5f, -2f)),
                    ModContent.ProjectileType<IncandescentEmber>(), Math.Max(1, (int)(Projectile.damage * 0.3f)), 0f, Projectile.owner);
        }
    }

    public class IncandescentEmber : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Projectile.velocity.X *= 0.98f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 6f);
            var d = Dust.NewDustPerfect(Projectile.Center, Main.rand.NextBool() ? DustID.Torch : DustID.GoldFlame, Vector2.Zero, 0, default, 1.2f);
            d.noGravity = true;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.1f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 90);
    }
}
