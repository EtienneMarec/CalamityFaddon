using CalamityMod.NPCs.SlimeGod;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Renames
{
    /// <summary>
    /// Wiki : Spiked Crimson Slime Spawn.txt — le slime à piques que le Crimulan Slime God lâche quand on le frappe
    /// (<c>CrimsonSlimeSpawn2</c> de Calamity : il tire des piques vers le haut quand le joueur approche). Calamity lui
    /// donne le nom du Crimson Slime Spawn ordinaire (sans clé de nom à lui) : il prend ici celui de sa page, dans les deux
    /// modes. Éléments et butin de la page par l'alias de classe (glossary.json → npcAliases, qui sépare aussi la page
    /// « Crimson Slime Spawn »). L'ennemi générique du même nom disparaît.
    /// [choix] Stats de Calamity gardées (130 PV, 28 de contact ; la page dit 160 / 320 et 45) : `gen_stats.py` ne voit
    /// que les classes qui ont un nom à elles.
    /// </summary>
    public class SpikedCrimsonSlimeSpawn : GlobalNPC
    {
        public const string Name = "Spiked Crimson Slime Spawn";

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<CrimsonSlimeSpawn2>();

        public override void ModifyTypeName(NPC npc, ref string typeName) => typeName = Name;
    }
}
