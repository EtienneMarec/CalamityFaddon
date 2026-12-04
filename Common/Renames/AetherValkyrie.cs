using CalamityMod.Items.Tools.ClimateChange;
using CalamityMod.NPCs.NormalNPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Renames
{
    /// <summary>
    /// Wiki : Aether Valkyrie.txt — le Cloud Elemental de Calamity (« ThiccWaifu » dans les fichiers, d'après la Trivia ;
    /// mêmes dégâts de contact, Eye of the Storm), renommé par le wiki : nom (glossary.json → nameOnly, classe PNJ seule,
    /// le buff Cloud Elemental garde le sien), stats (WikiStats), butin et éléments par le nom. La page ajoute l'invocation
    /// par la Torrential Tear à hauteur des Floating Islands, dès le pré-Hardmode : faite ici, dans les deux modes.
    /// [choix] Torrential Tear utilisée dans l'espace (hauteur du ciel), qu'elle lance ou arrête la pluie, s'il n'y a pas
    /// déjà une Aether Valkyrie ; son apparition naturelle de Calamity (ciel, pluie, Hardmode) reste.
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
