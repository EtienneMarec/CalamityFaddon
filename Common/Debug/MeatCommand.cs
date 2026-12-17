using CalamityFandom.Common.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Test command (single player): "/wikimeat" summons the intoxicated Crabulon of the meat route, without the
    /// 2,147,483,647 Delicious Meat (impossible to gather: personal chests included, a player holds a few hundred
    /// thousand at most).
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
