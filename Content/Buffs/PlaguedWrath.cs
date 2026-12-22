using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Wiki: The Syringe.txt — attack bonuses, paid for with life regeneration and defense (Full Fandom).</summary>
    public class PlaguedWrath : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Generic) += 0.1f;
            player.GetCritChance(DamageClass.Generic) += 5f;
            player.moveSpeed += 0.2f;
            player.lifeRegen -= 4;
            player.endurance -= 0.05f;
            player.statDefense.FinalMultiplier *= 0.92f;
            foreach (int debuff in new[] { ModContent.BuffType<Irradiated>(), ModContent.BuffType<Plague>(), BuffID.Poisoned, BuffID.Venom })
                player.buffImmune[debuff] = true;
        }
    }

    /// <summary>Wiki: Wulfrum Screwdriver.txt — -5 life regeneration, projectiles pierce once more (Full Fandom).</summary>
    public class WulfrumScrewdriverDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex) => player.lifeRegen -= 5;
    }
}
