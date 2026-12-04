using CalamityFandom.Common.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Commande de test (solo) : « /wikimeat » appelle le Crabulon intoxiqué de la route de la viande, sans les
    /// 2 147 483 647 Delicious Meat (impossibles à réunir : coffres personnels compris, il en tient au plus quelques
    /// centaines de milliers).
    /// </summary>
    public class MeatCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikimeat";
        public override string Usage => "/wikimeat";
        public override string Description => "Summons the intoxicated Crabulon of the Delicious Meat route (single player)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                caller.Reply("/wikimeat: single player only", Color.Orange);
                return;
            }
            if (CrabulonMeatSystem.RouteDone)
                caller.Reply("/wikimeat: the meat route is already over in this world", Color.Orange);
            CrabulonMeatSystem.Summon(caller.Player.whoAmI);
        }
    }
}
