using CalamityFandom.Content.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Tiles
{
    /// <summary>
    /// Wall of a wiki material ("Wall" in its infobox, "(placed)" image on the wiki): one instance per material of
    /// WikiData/items.json that has "wall" (texture in Assets/WikiWalls/, tools/gen_items.py). [choix] The sheet reuses
    /// the 32 px square from the middle of the wiki image in all its frames (no edge variants); a wall placed by the
    /// player gives the item back when broken.
    /// </summary>
    [Autoload(false)]
    public class WikiWall : ModWall
    {
        private readonly WikiMaterial.Data data;

        public WikiWall(WikiMaterial.Data data) => this.data = data;

        public override string Name => data.Name + "Wall";
        public override string Texture => $"CalamityFandom/Assets/WikiWalls/{data.Name}";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            var color = data.MapColor is { Length: 3 } c ? new Color(c[0], c[1], c[2]) : Color.Gray;
            AddMapEntry(color);
            DustType = DustID.Stone;
        }
    }
}
