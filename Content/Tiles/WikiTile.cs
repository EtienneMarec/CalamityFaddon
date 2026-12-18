using CalamityFandom.Content.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles
{
    /// <summary>
    /// Tile of a placeable wiki material ("Block" in its infobox, "(placed)" image on the wiki): one instance
    /// per material of WikiData/items.json that has a "tile" field (texture in Assets/WikiTiles/, tools/gen_items.py).
    /// Block: solid, the sheet reuses the middle block of the wiki image (without borders). Bar: 1 × 1 tile placed on
    /// the ground or on another bar, like the game's metal bars. The material drops when it is broken (tModLoader).
    /// [choix] Ores ("Ore", "Slag", "Cluster") glow with Spelunker and are picked up by the metal detector;
    /// no minimum pickaxe, except those the world generates (<see cref="MinPicks"/>: Shatterite Ore after The Forbidden Lantern, Frozen Hellstone: Large Father, pickaxe 280;
    /// Sky Abyss blocks: 250, Esseric Ore 300; Skylac Stone immune to explosives).
    /// </summary>
    [Autoload(false)]
    public class WikiTile : ModTile
    {
        private readonly WikiMaterial.Data data;

        public WikiTile(WikiMaterial.Data data) => this.data = data;

        public override string Name => data.Name + "Tile";
        public override string Texture => $"CalamityFandom/Assets/WikiTiles/{data.Name}";

        private bool IsBar => data.Tile == "bar";

        /// <summary>Minimum pickaxe power of generated blocks ("pickreq" from their infobox).</summary>
        private static readonly System.Collections.Generic.Dictionary<string, int> MinPicks = new()
        {
            ["ShatteriteOre"] = 200, ["FrozenHellstone"] = 280,
            // Sky Abyss (03/12, block pages)
            ["SkylacStone"] = 250, ["SkylacSand"] = 250, ["Stratostone"] = 250, ["EssericOre"] = 300,
            // Made-up pages marked "old content", done anyway (11/12): Skylac Crystal (Blossom Pickaxe),
            // Darksand (Reactive Pickaxe, Stained Mountains not generated yet)
            ["SkylacCrystal"] = 250, ["Darksand"] = 350,
        };

        /// <summary>"It emits light": infobox color (Skylac Crystal, #00aaff), intensity [choix] 0.8.</summary>
        private static readonly System.Collections.Generic.Dictionary<string, Vector3> Lights = new()
        {
            ["SkylacCrystal"] = new Vector3(0f, 0.67f, 1f) * 0.8f,
        };

        /// <summary>"It cannot be destroyed with explosives" (block pages).</summary>
        private static readonly System.Collections.Generic.HashSet<string> NoExplode = new() { "SkylacStone", "SkylacCrystal", "Sporezol" };

        /// <summary>"It is impossible to break" (Sporezol, 14/12).</summary>
        private static readonly System.Collections.Generic.HashSet<string> Unbreakable = new() { "Sporezol" };

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => !Unbreakable.Contains(data.Name);

        public override void SetStaticDefaults()
        {
            if (IsBar)
            {
                Main.tileShine[Type] = 1100;
                Main.tileSolidTop[Type] = true;
                Main.tileFrameImportant[Type] = true;
                TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
                TileObjectData.newTile.LavaDeath = false;
                TileObjectData.addTile(Type);
            }
            else
            {
                Main.tileSolid[Type] = true;
                Main.tileBlockLight[Type] = true;
                string lower = data.DisplayName.ToLowerInvariant();
                if (lower.EndsWith(" ore") || lower.EndsWith(" slag") || lower.EndsWith(" cluster"))
                {
                    TileID.Sets.Ore[Type] = true;
                    Main.tileSpelunker[Type] = true;
                    Main.tileOreFinderPriority[Type] = 500;
                }
                if (MinPicks.TryGetValue(data.Name, out int pick))
                    MinPick = pick;
            }
            var color = data.MapColor is { Length: 3 } c ? new Color(c[0], c[1], c[2]) : Color.Gray;
            AddMapEntry(color);
            DustType = DustID.Stone;
        }

        public override bool CanExplode(int i, int j) => !NoExplode.Contains(data.Name);

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (Lights.TryGetValue(data.Name, out Vector3 light))
                (r, g, b) = (light.X, light.Y, light.Z);
        }
    }
}
