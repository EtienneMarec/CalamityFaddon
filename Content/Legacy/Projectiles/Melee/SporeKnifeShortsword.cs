// Adapted from Calamity Mod (melee Spore Knife, removed in June 2022 then remade as a rogue weapon), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityMod.Projectiles.BaseProjectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    /// <summary>
    /// Wiki: Spore Knife.txt — thrust of the Spore Knife in Full Fandom (Common/Legacy/FullFandomLegacyWeapons): the shortsword
    /// from the page, not Calamity's throwing knife. An enemy hit releases a spore cloud (vanilla Spore Gas,
    /// half the base damage), like the old code.
    /// </summary>
    public class SporeKnifeShortsword : BaseShortswordProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/SporeKnife";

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
            const int HalfSpriteWidth = 32 / 2;
            const int HalfSpriteHeight = 32 / 2;
            DrawOriginOffsetX = 0;
            DrawOffsetX = -(HalfSpriteWidth - Projectile.width / 2);
            DrawOriginOffsetY = -(HalfSpriteHeight - Projectile.height / 2);
        }

        public override void ExtraBehavior()
        {
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Grass);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // "Enemies release spore clouds on hit"
            if (Projectile.owner != Main.myPlayer)
                return;
            Player owner = Main.player[Projectile.owner];
            int sporeDamage = (int)owner.GetTotalDamage<MeleeDamageClass>().ApplyTo(owner.HeldItem.OriginalDamage * 0.5f);
            var spore = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero,
                Main.rand.Next(ProjectileID.SporeGas, ProjectileID.SporeGas3 + 1), sporeDamage, hit.Knockback, Projectile.owner);
            spore.DamageType = DamageClass.Melee;
        }
    }
}
