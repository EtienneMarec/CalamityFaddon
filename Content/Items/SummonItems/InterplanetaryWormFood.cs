using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki : Martian Boss Summoning Items.txt (Interplanetary Worm Food) — appelle le Mechawyrm hors de la Martian Madness,
    /// avec toute sa vie (« as if they were in their own waves ») ; pas consommé. Recette du wiki (Ancient Manipulator,
    /// WikiRecipes). [choix] Rareté 13 et sans valeur, comme l'Astral Communicator (pas d'infobox) ; utilisable partout.
    /// </summary>
    public class InterplanetaryWormFood : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 18;
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 18;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
            Item.value = 0;
        }

        public override bool CanUseItem(Player player)
            => Main.invasionType != InvasionID.MartianMadness && !NPC.AnyNPCs(ModContent.NPCType<NPCs.Mechawyrm.MechawyrmHead>());

        public override bool? UseItem(Player player)
        {
            int type = ModContent.NPCType<NPCs.Mechawyrm.MechawyrmHead>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
