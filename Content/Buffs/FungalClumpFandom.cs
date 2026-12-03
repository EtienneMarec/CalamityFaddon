using CalamityMod.Projectiles.Healing;
using CalamityMod.Projectiles.Typeless;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki : Fungal Clump _buff_.txt — le sbire du Fungal Clump (accessoire de Calamity) : 10 dégâts de base que les bonus
    /// de dégâts du joueur ne changent pas, orbes de soin de 2 PV chacun (Calamity : dégâts de la meilleure classe, 1 PV).
    /// Dans les deux modes (valeurs propres au wiki : en 2.0.1.005, le soin valait 25 % des dégâts).
    /// The Amalgam (250 de base sur la page) n'invoque plus le sbire dans Calamity 2.2.2 : non fait.
    /// </summary>
    public class FungalClumpFandom : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
            => entity.type == ModContent.ProjectileType<FungalClumpMinion>() || entity.type == ModContent.ProjectileType<FungalHeal>();

        // Calamity recalcule les dégâts du sbire à chaque image avec la meilleure classe du joueur : on les remet à la base
        public override void PostAI(Projectile projectile)
        {
            if (projectile.type == ModContent.ProjectileType<FungalClumpMinion>() && projectile.originalDamage > 0)
                projectile.damage = projectile.originalDamage;
        }

        // Orbe de soin (ai[1] = PV rendus) venu du sbire : 2 PV
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.type == ModContent.ProjectileType<FungalHeal>() && source is EntitySource_Parent { Entity: Projectile parent }
                && parent.type == ModContent.ProjectileType<FungalClumpMinion>())
                projectile.ai[1] = 2f;
        }
    }
}
