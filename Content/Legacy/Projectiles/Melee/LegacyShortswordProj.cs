// Adapted from Calamity Mod (shortswords removed in 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityMod.Projectiles.BaseProjectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    /// <summary>
    /// Thrust of an old Calamity shortsword: they hit with the item's hitbox (Thrust); turned into thrusts
    /// (Rapier + projectile, like the current shortswords) to get the Shortstrike gauge and real Shortflurry
    /// clones. The image is the item's; one hit per thrust and per enemy.
    /// </summary>
    public abstract class LegacyShortswordProj : BaseShortswordProjectile
    {
        /// <summary>Item whose thrust this is (image, dust).</summary>
        protected abstract int ItemType { get; }

        /// <summary>Dust of the old MeleeEffects (one chance in DustChance), -1 for none.</summary>
        protected virtual int DustType => -1;
        protected virtual int DustChance => 5;

        // The item's image; its wiki resprite if it has one (tools/gen_sprites.py), so the thrust looks like the icon
        public override string Texture
        {
            get
            {
                ModItem item = ModContent.GetModItem(ItemType);
                string generated = $"Assets/Overrides/Generated/Items/{item.Name}";
                return Mod.FileExists(generated + ".rawimg") || Mod.FileExists(generated + ".png") ? $"{Mod.Name}/{generated}" : item.Texture;
            }
        }

        public override void SetDefaults()
        {
            Projectile.Size = new Vector2(16);
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.ownerHitCheck = true;
            Projectile.timeLeft = 360;
            Projectile.hide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void SetVisualOffsets()
        {
            // Image centered on the projectile, whatever its size (32×32, 42×38...)
            Asset<Texture2D> texture = ModContent.Request<Texture2D>(Texture);
            int halfWidth = texture.Width() / 2, halfHeight = texture.Height() / 2;
            DrawOriginOffsetX = 0;
            DrawOffsetX = -(halfWidth - Projectile.width / 2);
            DrawOriginOffsetY = -(halfHeight - Projectile.height / 2);
        }

        public override void ExtraBehavior()
        {
            if (DustType >= 0 && Main.rand.NextBool(DustChance))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType);
        }

        /// <summary>Damage of a support projectile: half that of the thrust (old code: half the base damage, bonuses included).</summary>
        protected int HalfDamage => (int)(Projectile.damage * 0.5f);
    }

    /// <summary>
    /// Orb that seeks an enemy after a short delay (Leeching Dagger leech and Bloody Rupture blood, which
    /// heal for 2 HP: "heal the player for 2 life"; Night's Stabber dark energy, no healing). ai[0] = dust,
    /// ai[1] = healing.
    /// </summary>
    public class LegacyHealingOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 150 && target.CanBeChasedBy(Projectile) ? null : false;

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > 4f)
            {
                for (int i = 0; i < 2; i++)
                {
                    var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, (int)Projectile.ai[0], 0f, 0f, 100);
                    dust.noGravity = true;
                    dust.velocity *= 0f;
                }
            }
            if (Projectile.timeLeft < 150)
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 600f, 6f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 5; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)Projectile.ai[0], Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.ai[1] <= 0f || player.moonLeech || Projectile.owner != Main.myPlayer)
                return;
            player.Heal((int)Projectile.ai[1]);
        }
    }
}
