using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Items.Weapons.Rogue;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Spy
{
    /// <summary>
    /// Spy stealth as the "Spy" page describes it (Stealth section), in Full Fandom: each stealth point
    /// (1% of the meter) gives +0.5% Spy damage, +0.67% per point once the meter is full, and -4 aggro.
    /// Replaces the bonus of Calamity 2.2.2 (based on weapon speed and fill time), applied in its
    /// PostUpdateMiscEffects, which runs before ours (this mod loads after Calamity). Calamity++ keeps the current system.
    /// </summary>
    public class FandomStealthPlayer : ModPlayer
    {
        public const float DamagePerPoint = 0.005f, DamagePerPointFull = 0.0067f;
        public const int AggroPerPoint = 4;

        public override void PostUpdateMiscEffects()
        {
            if (!FandomMode.IsFull)
                return;
            var cal = Player.Calamity();
            if (!cal.wearingRogueArmor || cal.rogueStealthMax <= 0f)
                return;
            float points = cal.rogueStealth * 100f;
            float bonus = points * (cal.rogueStealth >= cal.rogueStealthMax ? DamagePerPointFull : DamagePerPoint);
            // Calamity does not add its bonus while holding the Elephant Killer
            if (Player.HeldItem.type != ModContent.ItemType<ElephantKiller>())
                Player.GetDamage<RogueDamageClass>() += bonus - cal.stealthDamage;
            cal.stealthDamage = bonus;
            // Calamity already removes 300 aggro per full meter (3 per point): complement up to 4 per point
            Player.aggro -= (int)(points * (AggroPerPoint - 3));
        }
    }
}
