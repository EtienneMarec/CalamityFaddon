using CalamityMod;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki: Flahmes.txt — debuff of Flahium items: the target loses 500 HP/s and its damage reduction drops by 35%.
    /// [choix] 35 fewer reduction points (not 35% of its value), never below 0, applied on top of Calamity's
    /// calculation.
    /// </summary>
    public class Flahmes : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex) => npc.GetGlobalNPC<FlahmesNPC>().Burning = true;
    }

    public class FlahmesNPC : GlobalNPC
    {
        public const float DRReduction = 0.35f;
        public bool Burning;

        public override bool InstancePerEntity => true;

        public override void ResetEffects(NPC npc) => Burning = false;

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (!Burning)
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= 1000;
            if (damage < 100)
                damage = 100;
        }

        // Calamity multiplies damage by (1 - reduction): compensate for a reduction 35 points lower
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            float dr = npc.Calamity().DR;
            if (!Burning || dr <= 0f || dr >= 1f)
                return;
            modifiers.FinalDamage *= (1f - System.Math.Max(0f, dr - DRReduction)) / (1f - dr);
        }
    }
}
