using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Tiles
{
    /// <summary>
    /// Wiki blocks "affected by gravity": the falling block of a <see cref="WikiTile"/>, one instance per block of
    /// <see cref="Names"/>. It becomes a block again where it lands, or an item if there is no room (Terraria's falling block AI).
    /// </summary>
    [Autoload(false)]
    public class FallingWikiBlock : ModProjectile
    {
        /// <summary>Skylac Sand and Grimesand are left out: the Sky Abyss and the floating islands would collapse.</summary>
        public static readonly HashSet<string> Names = new() { "TitanicSnow", "Darksand", "ExoterrestrialDust" };

        private readonly string block;

        public FallingWikiBlock(string block) => this.block = block;

        protected override bool CloneNewInstances => true;
        public override string Name => block + "Falling";
        public override string Texture => "CalamityFandom/Assets/WikiItems/" + block;

        public static int TypeOf(string block) => ModContent.Find<ModProjectile>("CalamityFandom", block + "Falling").Type;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
            ProjectileID.Sets.ForcePlateDetection[Type] = true;
            if (ModContent.TryFind("CalamityFandom", block + "Tile", out ModTile tile) && ModContent.TryFind("CalamityFandom", block, out ModItem item))
                ProjectileID.Sets.FallingBlockTileItem[Type] = new(tile.Type, item.Type);
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.EbonsandBallFalling);
            AIType = ProjectileID.EbonsandBallFalling;
        }

        public override Color? GetAlpha(Color lightColor) => lightColor;
    }
}
