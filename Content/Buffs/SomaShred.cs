using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Shred of the Soma Prime page (Full Fandom): 750 damage per second for 6 s, 10% chance per hit. The Shred of Calamity stacks
    /// and scales with the player instead.
    /// </summary>
    public class SomaShred : WikiDebuff
    {
        public override string Texture => "CalamityMod/Buffs/DamageOverTime/Shred";

        protected override int PlayerLoss => 750;
        protected override int NPCLoss => 750;
    }

    /// <summary>Marks the bullets fired by the Soma Prime.</summary>
    public class SomaPrimeBullet : GlobalProjectile
    {
        public bool shreds;

        public override bool InstancePerEntity => true;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (shreds && Main.rand.NextBool(10))
                target.AddBuff(ModContent.BuffType<SomaShred>(), 360);
        }
    }
}
