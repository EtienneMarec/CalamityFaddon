// Adapté de Calamity Mod (objets retirés en 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityFandom.Common.Config;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Harpons multiples (Dualpoon, Triploon) : N harpons en éventail (18° d'écart) qui vont un peu loin puis reviennent
    /// au joueur, sans gravité ; chaîne du Harpoon en Calamity++ seulement ([choix] du 30/11 : la Trivia dit « no visible
    /// chains », gardé en Full Fandom). TODO : l'Agent (PNJ inventé du wiki) les donne aussi.
    /// </summary>
    public abstract class MultiHarpoon : ModItem
    {
        protected abstract int Count { get; }
        protected abstract float Reach { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 center = player.RotatedRelativePoint(player.MountedCenter, true);
            Vector2 dir = velocity.SafeNormalize(Vector2.UnitX * player.direction) * Reach;
            bool canHit = Collision.CanHit(center, 0, 0, center + dir, 0, 0);
            for (int i = 0; i < Count; i++)
            {
                // Chaque harpon part de la main dans sa direction de l'éventail (18° d'écart)
                Vector2 spread = dir.RotatedBy(MathHelper.Pi * 0.1f * (i - (Count - 1f) / 2f));
                Vector2 start = canHit ? center + spread * 0.5f : center;
                Projectile.NewProjectile(source, start, spread.SafeNormalize(Vector2.UnitX) * velocity.Length(), type, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }

    /// <summary>Wiki : Dualpoon.txt — deux harpons.</summary>
    public class Dualpoon : MultiHarpoon
    {
        protected override int Count => 2;
        protected override float Reach => 40f;

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 56;
            Item.height = 28;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6.5f;
            Item.value = Item.sellPrice(gold: 7, silver: 20);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item10;
            Item.autoReuse = true;
            Item.shootSpeed = 20f;
            Item.shoot = ModContent.ProjectileType<DualpoonProj>();
        }

        public override Vector2? HoldoutOffset() => new Vector2(-5, 0);
    }

    /// <summary>Wiki : Triploon.txt — trois harpons.</summary>
    public class Triploon : MultiHarpoon
    {
        protected override int Count => 3;
        protected override float Reach => 30f;

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 46;
            Item.height = 24;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7.5f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item10;
            Item.autoReuse = true;
            Item.shootSpeed = 20f;
            Item.shoot = ModContent.ProjectileType<TriploonProj>();
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10, 0);
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    /// <summary>
    /// Harpon : file tout droit jusqu'à 350 px du joueur, puis revient à travers les blocs. Un ennemi touché le fait revenir
    /// au lieu de le détruire (retour du 30/11 : de près, il disparaissait avant d'être vu) ; chaque ennemi n'est touché
    /// qu'une fois par harpon.
    /// </summary>
    public abstract class MultiHarpoonProj : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            player.ChangeDir(Projectile.Center.X > player.Center.X ? 1 : -1);
            Projectile.extraUpdates = Projectile.ai[0] == 0f ? 0 : 1;
            Vector2 toPlayer = player.Center - Projectile.Center;
            float dist = toPlayer.Length();
            if (++Projectile.ai[1] > 1f)
                Projectile.alpha = 0;
            if (Projectile.ai[0] == 0f)
            {
                if (dist > 350f)
                    Projectile.ai[0] = 1f;
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }
            else
            {
                Projectile.tileCollide = false;
                Projectile.rotation = toPlayer.ToRotation() - MathHelper.PiOver2;
                // Ne disparaît qu'arrivé à la main (avant : 50 px, invisible quand l'ennemi était collé au joueur)
                if (dist < 16f)
                    Projectile.Kill();
                Projectile.velocity = toPlayer.SafeNormalize(Vector2.Zero) * 20f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[0] = 1f;
            Projectile.netUpdate = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[0] = 1f;
            Projectile.velocity = oldVelocity;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.alpha >= 255 || FandomMode.IsFull)
                return true;
            // Chaîne du Harpoon vanilla, de la main du joueur au harpon
            Player player = Main.player[Projectile.owner];
            Vector2 hand = player.RotatedRelativePoint(player.MountedCenter, true);
            Texture2D chain = TextureAssets.Chain.Value;
            Vector2 pos = Projectile.Center;
            Vector2 toHand = hand - pos;
            float rotation = toHand.ToRotation() - MathHelper.PiOver2;
            float step = chain.Height;
            int links = (int)(toHand.Length() / step);
            Vector2 dir = toHand.SafeNormalize(Vector2.Zero);
            for (int i = 1; i <= links; i++)
            {
                Vector2 link = pos + dir * step * i;
                Main.EntitySpriteDraw(chain, link - Main.screenPosition, null, Lighting.GetColor(link.ToTileCoordinates()), rotation,
                    chain.Size() / 2f, 1f, SpriteEffects.None, 0);
            }
            return true;
        }
    }

    public class DualpoonProj : MultiHarpoonProj { }

    public class TriploonProj : MultiHarpoonProj { }
}
