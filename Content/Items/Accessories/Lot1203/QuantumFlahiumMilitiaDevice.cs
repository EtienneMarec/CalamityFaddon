using CalamityMod;
using CalamityMod.Items.Accessories;
using CalamityMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki : Quantum Flahium Militia Device.txt — covering de Godseeker Mode : effets du Phantomic Soul Artifact et de la
    /// Nucleogenesis ; +6 sbires (sans cumul avec ses composants), +3 tourelles, +55 % de dégâts d'invocation, recul des sbires,
    /// portée des fouets +50 % et vitesse +25 %, 10 % de critique des sbires quand un fouet a marqué l'ennemi ; les sbires
    /// infligent Flahmes 3 s. [choix] « Sans cumul avec les versions inférieures » : les +6 sbires remplacent ceux de la
    /// Nucleogenesis (elle n'en donne pas) ; recul +167 % (texte de la page) au lieu des +300 % de la Nucleogenesis.
    /// </summary>
    public class QuantumFlahiumMilitiaDevice : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 10000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ModContent.GetInstance<Nucleogenesis>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<PhantomicArtifact>().UpdateAccessory(player, hideVisual);
            player.GetKnockback<SummonDamageClass>() -= 3f - 1.67f;
            player.maxMinions += 6;
            player.maxTurrets += 3;
            player.GetDamage<SummonDamageClass>() += 0.55f - 0.15f; // la Nucleogenesis en donne déjà 15 %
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
            // 10 % de critique si un fouet a marqué l'ennemi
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
