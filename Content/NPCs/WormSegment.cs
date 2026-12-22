using Terraria;
using Terraria.ID;

namespace CalamityFandom.Content.NPCs
{
    /// <summary>
    /// Link between the pieces of a worm (or the roots of a boss) and its head, in multiplayer: the game doesn't send realLife to
    /// the clients, and a piece can reach them before its head. A piece that removes itself there never comes back.
    /// </summary>
    public static class WormSegment
    {
        /// <summary>To call every tick once the head is found: hits on the piece go to the head on every side.</summary>
        public static void Link(NPC segment, NPC head) => segment.realLife = head.whoAmI;

        /// <summary>
        /// The head or the previous piece is missing. The server removes the piece and tells the clients; a client only removes
        /// it when the head it already knew is gone, otherwise it waits for the head to arrive.
        /// </summary>
        public static void Lose(NPC segment)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient && (segment.realLife < 0 || Main.npc[segment.realLife].active))
                return;
            segment.life = 0;
            segment.HitEffect();
            segment.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: segment.whoAmI);
        }
    }
}
