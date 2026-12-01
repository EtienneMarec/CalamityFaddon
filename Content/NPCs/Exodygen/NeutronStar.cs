using System;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Exodygen
{
    /// <summary>
    /// Wiki : Neutron Star.txt — arme sans classe lâchée par Exodygen ; clic droit : change d'attaque parmi 5. 1 : orbe qui file,
    /// ralentit puis explose très fort (pas de nouvel orbe tant que l'orbe ou l'explosion est là). 2 : rayon comme le Last
    /// Prism, chargé en 0,5 s, traverse les blocs, tourne lentement ; ce qu'il touche fait naître des Exo Slashes. 3 : orbe
    /// boomerang qui traverse ; chaque ennemi touché lâche de petits orbes qui s'écartent puis reviennent au joueur. 4 : comme
    /// 1, mais devient des rayons qui tournent (sens au hasard). 5 : comme 3, mais tire vite de grands rayons vers le curseur.
    /// Exo Annihilate 0,5 s. [choix] Utilisation de 20 images ; explosion de 600 px à 300 % ; Exo Slash à 30 % (une toutes les
    /// 15 images par ennemi) ; petits orbes à 25 % ; rayons de l'attaque 4 pendant 3 s ; rayons de l'attaque 5 à 50 %.
    /// </summary>
    public class NeutronStar : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 60;
            Item.scale = 0.5f;
            Item.damage = 1000;
            Item.crit = 16;
            Item.DamageType = DamageClass.Generic;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item117;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.HotPink>();
            Item.value = Item.sellPrice(platinum: 30);
            Item.shoot = ModContent.ProjectileType<NeutronOrb>();
            Item.shootSpeed = 14f;
        }

        public override bool AltFunctionUse(Player player) => true;

        private static int Mode(Player p) => p.GetModPlayer<NeutronPlayer>().Mode;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                var np = player.GetModPlayer<NeutronPlayer>();
                np.Mode = (np.Mode + 1) % 5;
                if (player.whoAmI == Main.myPlayer)
                    CombatText.NewText(player.Hitbox, Color.Cyan, Language.GetTextValue("Mods.CalamityFandom.NeutronStar.Mode" + np.Mode));
                SoundEngine.PlaySound(SoundID.MenuTick, player.Center);
                return true;
            }
            int mode = Mode(player);
            Item.channel = mode == 1;
            if (mode == 0 && (player.ownedProjectileCounts[ModContent.ProjectileType<NeutronOrb>()] > 0 || player.ownedProjectileCounts[ModContent.ProjectileType<NeutronExplosion>()] > 0))
                return false;
            if (mode == 1 && player.ownedProjectileCounts[ModContent.ProjectileType<NeutronPrism>()] > 0)
                return false;
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
                return false;
            switch (Mode(player))
            {
                case 0: Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<NeutronOrb>(), damage, knockback, player.whoAmI, 0f); break;
                case 1: Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<NeutronPrism>(), damage, knockback, player.whoAmI); break;
                case 2: Projectile.NewProjectile(source, position, velocity * 1.2f, ModContent.ProjectileType<NeutronBoomerang>(), damage, knockback, player.whoAmI, 0f); break;
                case 3: Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<NeutronOrb>(), damage, knockback, player.whoAmI, 1f); break;
                default: Projectile.NewProjectile(source, position, velocity * 1.2f, ModContent.ProjectileType<NeutronBoomerang>(), damage, knockback, player.whoAmI, 1f); break;
            }
            return false;
        }
    }

    public class NeutronPlayer : ModPlayer
    {
        public int Mode;
    }

    /// <summary>Base des projectiles de la Neutron Star : Exo Annihilate 0,5 s, halo arc-en-ciel.</summary>
    public abstract class NeutronProjectile : ModProjectile
    {
        public override string Texture => "CalamityMod/Particles/BloomCircle";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<ExoAnnihilate>(), 30);

        protected Color Rainbow => Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.6f + Projectile.whoAmI * 0.1f) % 1f, 1f, 0.65f);

        protected void Bloom(float scale)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Rainbow with { A = 0 }, 0f, tex.Size() / 2f, scale, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 }, 0f, tex.Size() / 2f, scale * 0.5f, SpriteEffects.None);
        }

        protected static void Line(Vector2 from, Vector2 dir, float length, float width, Color c) =>
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, from - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, dir.ToRotation(), new Vector2(0f, 0.5f),
                new Vector2(length, width), SpriteEffects.None);
    }

    /// <summary>Attaques 1 et 4 : orbe qui ralentit puis explose (ai[0] = 0) ou devient des rayons qui tournent (ai[0] = 1).</summary>
    public class NeutronOrb : NeutronProjectile
    {
        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            if (Projectile.timeLeft == 1 && Main.myPlayer == Projectile.owner)
            {
                if (Projectile.ai[0] == 0f)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<NeutronExplosion>(), Projectile.damage * 3, 6f, Projectile.owner);
                else
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<NeutronSpinner>(), Projectile.damage, 2f, Projectile.owner,
                        Main.rand.NextBool() ? 1f : -1f);
            }
            Lighting.AddLight(Projectile.Center, 0.6f, 0.6f, 1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Bloom(0.3f);
            return false;
        }
    }

    public class NeutronExplosion : NeutronProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 600;
            Projectile.timeLeft = 20;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1.5f, Pitch = -0.4f }, Projectile.Center);
            if (Main.LocalPlayer.Distance(Projectile.Center) < 2000f)
                Main.LocalPlayer.Calamity().GeneralScreenShakePower = 8f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Bloom(3.5f * Projectile.timeLeft / 20f);
            return false;
        }
    }

    /// <summary>Rayons qui tournent (attaque 4), 3 s.</summary>
    public class NeutronSpinner : NeutronProjectile
    {
        private const float Length = 700f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 180;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI() => Projectile.rotation += 0.05f * Projectile.ai[0];

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < 4; i++)
            {
                float _ = 0f;
                Vector2 dir = (Projectile.rotation + MathHelper.PiOver2 * i).ToRotationVector2();
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + dir * Length, 20f, ref _))
                    return true;
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Bloom(0.4f);
            for (int i = 0; i < 4; i++)
                Line(Projectile.Center, (Projectile.rotation + MathHelper.PiOver2 * i).ToRotationVector2(), Length, 14f, Rainbow);
            return false;
        }
    }

    /// <summary>Attaque 2 : rayon tenu (comme le Last Prism), chargé en 30 images, traverse les blocs, tourne lentement.</summary>
    public class NeutronPrism : NeutronProjectile
    {
        private const float Length = 1800f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 2;
            Projectile.localNPCHitCooldown = 8;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.channel || owner.dead || owner.HeldItem.type != ModContent.ItemType<NeutronStar>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            Projectile.Center = owner.Center;
            Projectile.localAI[0]++;
            if (Main.myPlayer == Projectile.owner)
            {
                float want = (Main.MouseWorld - owner.Center).ToRotation();
                Projectile.rotation = Projectile.localAI[0] <= 1 ? want : Projectile.rotation.AngleTowards(want, 0.035f);
                Projectile.netUpdate = Projectile.localAI[0] % 10 == 0;
            }
            owner.ChangeDir(Math.Cos(Projectile.rotation) > 0 ? 1 : -1);
        }

        public override bool? CanDamage() => Projectile.localAI[0] >= 30 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.rotation.ToRotationVector2() * Length, 28f, ref _);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (Main.myPlayer == Projectile.owner && Main.rand.NextBool(2))
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2Unit() * 6f, ModContent.ProjectileType<NeutronSlash>(),
                    (int)(Projectile.damage * 0.3f), 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float charge = Math.Min(1f, Projectile.localAI[0] / 30f);
            Line(Projectile.Center, Projectile.rotation.ToRotationVector2(), Length, charge < 1f ? 3f * charge + 1f : 22f, Rainbow * (0.3f + 0.7f * charge));
            return false;
        }
    }

    /// <summary>Exo Slash : petite entaille qui file.</summary>
    public class NeutronSlash : NeutronProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/ExobeamSlash";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 30;
            Projectile.penetrate = 2;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White with { A = 100 }, Projectile.rotation, tex.Size() / 2f, 0.4f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Attaques 3 et 5 : orbe boomerang qui traverse ; ai[0] = 1 : tire des rayons vers le curseur.</summary>
    public class NeutronBoomerang : NeutronProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > 35)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(owner.Center) * 20f, 0.12f);
                if (Projectile.Distance(owner.Center) < 30f)
                    Projectile.Kill();
            }
            if (Projectile.ai[0] == 1f && Main.myPlayer == Projectile.owner && Projectile.localAI[0] % 6 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * 24f,
                    ModContent.ProjectileType<NeutronBeam>(), Projectile.damage / 2, 2f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (Main.myPlayer != Projectile.owner || Projectile.ai[0] == 1f)
                return;
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2Unit() * 8f, ModContent.ProjectileType<NeutronMini>(),
                    Projectile.damage / 4, 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Bloom(0.35f);
            return false;
        }
    }

    /// <summary>Petit orbe : s'écarte puis revient au joueur.</summary>
    public class NeutronMini : NeutronProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 12;
            Projectile.timeLeft = 150;
            Projectile.penetrate = 3;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (++Projectile.localAI[0] > 25)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(owner.Center) * 16f, 0.1f);
                if (Projectile.Distance(owner.Center) < 20f)
                    Projectile.Kill();
            }
            else
                Projectile.velocity *= 0.95f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Bloom(0.12f);
            return false;
        }
    }

    /// <summary>Grand rayon (attaque 5) : trait rapide.</summary>
    public class NeutronBeam : NeutronProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 16;
            Projectile.timeLeft = 50;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Line(Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.UnitX) * 60f, Projectile.velocity, 80f, 10f, Rainbow);
            return false;
        }
    }
}
