using Microsoft.Xna.Framework;
using Terraria;

namespace CalamityFandom
{
    /// <summary>
    /// Terraria's DirectionTo gives "not a number" when both points are the same, and a player or an NPC that gets such a speed
    /// is lost for good. Entities use CalamityUtils.SafeDirectionTo; this one is for two points.
    /// </summary>
    public static class SafeDirections
    {
        public static Vector2 SafeDirectionTo(this Vector2 from, Vector2 to) => (to - from).SafeNormalize(Vector2.Zero);
    }
}
