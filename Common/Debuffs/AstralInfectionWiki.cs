using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debuffs
{
    /// <summary>
    /// Wiki : Astral Infection _debuff_.txt — le debuff de Calamity selon sa page : « -10 health per second, -6 defense and
    /// -15% movement speed (if player) ; -37.5 health per second and -6 defense (if enemy) ».
    /// Calamity 2.2.2 : -12 PV/s pour le joueur, rien d'autre ; -37,5 PV/s pour les ennemis (déjà la valeur de la page).
    /// - -6 de défense (joueur et ennemis) : propre au wiki → tous les modes.
    /// - -10 PV/s et -15 % de vitesse du joueur : valeurs de Calamity 2.0.1.005 → Full Fandom seulement (règle des stats
    ///   du 21/10). Le -10 % de dégâts de 2.0.1.005 n'est pas sur la page : pas repris.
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

    /// <summary>Full Fandom : -10 PV/s au lieu des -12 de Calamity (qui applique 24 de régénération négative, x1,25 en Death).</summary>
    public class AstralInfectionWikiPlayer : ModPlayer
    {
        public override void UpdateBadLifeRegen()
        {
            if (!FandomMode.IsFull)
                return;
            var cal = Player.Calamity();
            if (!cal.astralInfection || cal.hideOfDeus)
                return;
            // [technique] Rendu après Calamity (chargé avant nous) : +4 de régénération, avec le bonus du Death Mode ;
            // les réductions d'armure (Reaver, Tequila Sunrise) ne sont pas recalculées.
            Player.lifeRegen += (int)(4 * (CalamityWorld.death ? 1.25f : 1f));
        }
    }

    /// <summary>-6 de défense pour les ennemis sous Astral Infection (tous les modes).</summary>
    public class AstralInfectionWikiNPC : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (npc.HasBuff(ModContent.BuffType<AstralInfectionDebuff>()))
                modifiers.Defense.Flat -= AstralInfectionWiki.DefenseLoss;
        }
    }
}
