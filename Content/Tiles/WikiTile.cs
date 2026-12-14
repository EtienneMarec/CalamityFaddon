using CalamityFandom.Content.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles
{
    /// <summary>
    /// Tuile d'un matériau du wiki qui se pose (« Block » dans son infobox, image « (placed) » sur le wiki) : une instance
    /// par matériau de WikiData/items.json qui a un champ « tile » (texture dans Assets/WikiTiles/, tools/gen_items.py).
    /// Bloc : plein, la planche reprend le bloc du milieu de l'image du wiki (sans bordures). Barre : tuile 1 × 1 posée sur
    /// un sol ou une autre barre, comme les barres de métal du jeu. Le matériau tombe quand on la casse (tModLoader).
    /// [choix] Minerais (« Ore », « Slag », « Cluster ») brillants au Spelunker et repérés par le détecteur de métaux ;
    /// pas de pioche minimale, sauf ceux que le monde génère (<see cref="MinPicks"/> : Shatterite Ore après The Forbidden Lantern, Frozen Hellstone : Large Father, pioche 280 ;
    /// blocs du Sky Abyss : 250, Esseric Ore 300 ; Skylac Stone insensible aux explosifs).
    /// </summary>
    [Autoload(false)]
    public class WikiTile : ModTile
    {
        private readonly WikiMaterial.Data data;

        public WikiTile(WikiMaterial.Data data) => this.data = data;

        public override string Name => data.Name + "Tile";
        public override string Texture => $"CalamityFandom/Assets/WikiTiles/{data.Name}";

        private bool IsBar => data.Tile == "bar";

        /// <summary>Pioche minimale des blocs générés (« pickreq » de leur infobox).</summary>
        private static readonly System.Collections.Generic.Dictionary<string, int> MinPicks = new()
        {
            ["ShatteriteOre"] = 200, ["FrozenHellstone"] = 280,
            // Sky Abyss (03/12, pages des blocs)
            ["SkylacStone"] = 250, ["SkylacSand"] = 250, ["Stratostone"] = 250, ["EssericOre"] = 300,
            // Pages inventées marquées « old content », faites quand même (11/12) : Skylac Crystal (Blossom Pickaxe),
            // Darksand (Reactive Pickaxe, Stained Mountains pas encore générées)
            ["SkylacCrystal"] = 250, ["Darksand"] = 350,
        };

        /// <summary>« It emits light » : couleur de l'infobox (Skylac Crystal, #00aaff), intensité [choix] 0,8.</summary>
        private static readonly System.Collections.Generic.Dictionary<string, Vector3> Lights = new()
        {
            ["SkylacCrystal"] = new Vector3(0f, 0.67f, 1f) * 0.8f,
        };

        /// <summary>« It cannot be destroyed with explosives » (pages des blocs).</summary>
        private static readonly System.Collections.Generic.HashSet<string> NoExplode = new() { "SkylacStone", "SkylacCrystal", "Sporezol" };

        /// <summary>« It is impossible to break » (Sporezol, 14/12).</summary>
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
