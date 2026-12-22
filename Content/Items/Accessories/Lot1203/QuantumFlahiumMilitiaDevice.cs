using CalamityMod;
using CalamityMod.Items.Accessories;
using CalamityMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki: Quantum Flahium Militia Device.txt — Godseeker Mode covering: effects of the Phantomic Soul Artifact and the
    /// Nucleogenesis; +6 minions (not stacking with its components), +3 sentries, +55% summon damage, minion knockback,
    /// whip range +50% and speed +25%, 10% minion crit when a whip has tagged the enemy; minions
    /// inflict Flahmes 3 s. [choix] "Not stacking with lower versions": the +6 minions replace those of the
    /// Nucleogenesis (it gives none); knockback +167% (page text) instead of the Nucleogenesis's +300%.
    /// </summary>
    public class QuantumFlahiumMilitiaDevice : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 1000000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ModContent.GetInstance<Nucleogenesis>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<PhantomicArtifact>().UpdateAccessory(player, hideVisual);
            player.GetKnockback<SummonDamageClass>() -= 3f - 1.67f;
            player.maxMinions += 6;
            player.maxTurrets += 3;
            player.GetDamage<SummonDamageClass>() += 0.55f - 0.15f; // the Nucleogenesis already gives 15%
            player.whipRangeMultiplier += 0.5f;
            player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.25f;
            player.GetModPlayer<MilitiaDevicePlayer>().Active = true;
        }
    }

    public class MilitiaDevicePlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;

        private static bool MinionHit(Projectile proj) => proj.minion || proj.sentry || ProjectileID.Sets.MinionShot[proj.type] || ProjectileID.Sets.SentryShot[proj.type];

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            // 10% crit if a whip has tagged the enemy
            if (Active && MinionHit(proj) && Player.MinionAttackTargetNPC == target.whoAmI && Main.rand.NextBool(10))
                modifiers.SetCrit();
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active && MinionHit(proj))
                target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);
        }
    }
}
