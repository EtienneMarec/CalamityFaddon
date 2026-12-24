using CalamityFandom.Common.Config;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Projectiles.Magic;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>Magic weapons whose current version only lacks a detail of their page, in the Full Fandom mode.</summary>
    /// Wiki: Vehemence.txt
    public class FullFandomMagicDetails : GlobalProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        // Vehemence before its rework: weaker skulls
        public override void Load() => Vehemence.SkullRatio = 0.08f;

        public override void Unload() => Vehemence.SkullRatio = 0.11f;

        /// <summary>Vehemence: Demon Flames for 30 seconds on a direct hit (page), 2 seconds from the skulls (2022).</summary>
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.type == ModContent.ProjectileType<VehemenceBolt>())
                target.AddBuff(ModContent.BuffType<Content.Buffs.DemonFlames>(), 1800);
            else if (projectile.type == ModContent.ProjectileType<VehemenceSkull>())
                target.AddBuff(ModContent.BuffType<Content.Buffs.DemonFlames>(), 120);
        }
    }
}
