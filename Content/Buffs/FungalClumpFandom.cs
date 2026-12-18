using CalamityMod.Projectiles.Healing;
using CalamityMod.Projectiles.Typeless;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki: Fungal Clump _buff_.txt — the Fungal Clump's minion (Calamity accessory): 10 base damage that the player's
    /// damage bonuses don't change, healing orbs of 2 HP each (Calamity: damage of the best class, 1 HP).
    /// In both modes (values specific to the wiki: in 2.0.1.005, healing was 25% of the damage).
    /// The Amalgam (250 base on the page) no longer summons the minion in Calamity 2.2.2: not done.
    /// </summary>
    public class FungalClumpFandom : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
            => entity.type == ModContent.ProjectileType<FungalClumpMinion>() || entity.type == ModContent.ProjectileType<FungalHeal>();

        // Calamity recomputes the minion's damage every frame with the player's best class: reset it to the base
        public override void PostAI(Projectile projectile)
        {
            if (projectile.type == ModContent.ProjectileType<FungalClumpMinion>() && projectile.originalDamage > 0)
                projectile.damage = projectile.originalDamage;
        }

        // Healing orb (ai[1] = HP restored) from the minion: 2 HP
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.type == ModContent.ProjectileType<FungalHeal>() && source is EntitySource_Parent { Entity: Projectile parent }
                && parent.type == ModContent.ProjectileType<FungalClumpMinion>())
                projectile.ai[1] = 2f;
        }
    }
}
