using CalamityFandom.Common.Config;
using CalamityMod.NPCs.SlimeGod;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Renames
{
    /// <summary>
    /// Wiki: Spiked Crimson Slime Spawn.txt — the spiked slime the Crimulan Slime God drops when hit
    /// (Calamity's <c>CrimsonSlimeSpawn2</c>: it shoots spikes upwards when the player gets close). Calamity gives it
    /// the name of the ordinary Crimson Slime Spawn (no name key of its own): here it takes its page's name, in both
    /// modes. Elements and loot of the page through the class alias (glossary.json → npcAliases, which also separates the
    /// "Crimson Slime Spawn" page). The generic enemy of the same name disappears.
    /// Full Fandom: 160 life (320 in Expert) 45 contact damage and 10 defense, as on the page; `gen_stats.py` only sees classes that have a
    /// name of their own. Calamity++ keeps Calamity's 130 life, 28 damage and 6 defense.
    /// </summary>
    public class SpikedCrimsonSlimeSpawn : GlobalNPC
    {
        public const string Name = "Spiked Crimson Slime Spawn";

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<CrimsonSlimeSpawn2>();

        public override void SetDefaults(NPC npc)
        {
            if (!FandomMode.IsFull)
                return;
            npc.lifeMax = 160;
            npc.damage = 45;
            npc.defense = 10;
        }

        public override void ModifyTypeName(NPC npc, ref string typeName) => typeName = Name;
    }
}
