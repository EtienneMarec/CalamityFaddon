using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debuffs
{
    /// <summary>
    /// Wiki: Astral Infection _debuff_.txt — Calamity's debuff as its page describes it: "-10 health per second, -6 defense and
    /// -15% movement speed (if player) ; -37.5 health per second and -6 defense (if enemy)".
    /// Calamity 2.2.2: -12 HP/s for the player, nothing else; -37.5 HP/s for enemies (already the page's value).
    /// - -6 defense (player and enemies): specific to the wiki → all modes.
    /// - -10 HP/s and -15% player speed: values of Calamity 2.0.1.005 → Full Fandom only (stats rule
    ///   of 21/10). The -10% damage of 2.0.1.005 is not on the page: not kept.
    /// </summary>
    public class AstralInfectionWiki : GlobalBuff
    {
        public const int DefenseLoss = 6;

        public override void Update(int type, Player player, ref int buffIndex)
        {
            if (type != ModContent.BuffType<AstralInfectionDebuff>())
                return;
            player.statDefense -= DefenseLoss;
            if (FandomMode.IsFull)
                player.moveSpeed -= 0.15f;
        }
    }

    /// <summary>Full Fandom: -10 HP/s instead of Calamity's -12 (which applies 24 negative regeneration, x1.25 in Death).</summary>
    public class AstralInfectionWikiPlayer : ModPlayer
    {
        public override void UpdateBadLifeRegen()
        {
            if (!FandomMode.IsFull)
                return;
            var cal = Player.Calamity();
            if (!cal.astralInfection || cal.hideOfDeus)
                return;
            // [technique] Given back after Calamity (loaded before us): +4 regeneration, with the Death Mode bonus;
            // armor reductions (Reaver, Tequila Sunrise) are not recomputed.
            Player.lifeRegen += (int)(4 * (CalamityWorld.death ? 1.25f : 1f));
        }
    }

    /// <summary>-6 defense for enemies under Astral Infection (all modes).</summary>
    public class AstralInfectionWikiNPC : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (npc.HasBuff(ModContent.BuffType<AstralInfectionDebuff>()))
                modifiers.Defense.Flat -= AstralInfectionWiki.DefenseLoss;
        }
    }
}
