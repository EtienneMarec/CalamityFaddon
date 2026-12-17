using CalamityMod.Items.Tools.ClimateChange;
using CalamityMod.NPCs.NormalNPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Renames
{
    /// <summary>
    /// Wiki: Aether Valkyrie.txt — Calamity's Cloud Elemental ("ThiccWaifu" in the files, according to the Trivia;
    /// same contact damage, Eye of the Storm), renamed by the wiki: name (glossary.json → nameOnly, NPC class only,
    /// the Cloud Elemental buff keeps its own), stats (WikiStats), loot and elements by name. The page adds summoning
    /// by the Torrential Tear at Floating Islands height, from pre-Hardmode on: done here, in both modes.
    /// [choix] Torrential Tear used in space (sky height), whether it starts or stops the rain, if there is not
    /// already an Aether Valkyrie; its natural spawn from Calamity (sky, rain, Hardmode) stays.
    /// </summary>
    public class AetherValkyrieSummon : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<TorrentialTear>();

        public override bool? UseItem(Item item, Player player)
        {
            int type = ModContent.NPCType<CloudElemental>();
            if (player.whoAmI != Main.myPlayer || !player.ZoneSkyHeight || NPC.AnyNPCs(type))
                return null;
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return null;
        }
    }
}
