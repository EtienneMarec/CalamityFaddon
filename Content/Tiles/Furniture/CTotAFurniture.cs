using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles.Furniture
{
    /// <summary>
    /// Tables and work benches of the "Calamity: Tales of the Aquatic" furniture sets: the only furniture of these
    /// sets whose placed image the wiki shows. One item and tile instance per piece of furniture (no class per piece).
    /// Textures: tools/gen_ctota_furniture.py -> Assets/WikiFurniture/. Recipes: WikiRecipes (wiki registers).
    /// Wiki: Tables _CTotA_.txt
    /// Wiki: Work Benches _CTotA_.txt
    /// </summary>
    public static class CTotAFurniture
    {
        /// <summary>Sets from the "Furniture Sets (CTotA)" page, in the order of tools/gen_ctota_furniture.py.</summary>
        public static readonly string[] Sets =
        {
            "Skylac", "Bronze", "Meld", "Aeroplate", "Chaosplate", "Cinderplate", "Crystalplate", "Elumplate", "Lawplate",
            "Mystplate", "Zotplate", "Miracle", "Hypermonolith", "Stiriatic", "Shatterite", "Repaired Shatterite",
        };

        public static void LoadAll(Mod mod)
        {
            foreach (string set in Sets)
            {
                string id = set.Replace(" ", "");
                foreach (bool table in new[] { true, false })
                {
                    string name = id + (table ? "Table" : "WorkBench");
                    mod.AddContent(new CTotAFurnitureItem(name));
                    mod.AddContent(new CTotAFurnitureTile(name, table));
                }
            }
        }
    }

    [Autoload(false)]
    public class CTotAFurnitureItem : ModItem
    {
        private readonly string name;

        public CTotAFurnitureItem(string name) => this.name = name;

        public override string Name => name;
        public override string Texture => $"CalamityFandom/Assets/WikiFurniture/{name}";
        public override string LocalizationCategory => "WikiFurniture";
        protected override bool CloneNewInstances => true;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            // Infobox of both pages: use 14, auto, stack of 9999, no value; rarity "Varies" -> white [choix]
            var size = ModContent.Request<Texture2D>(Texture).Size();
            Item.width = (int)size.X;
            Item.height = (int)size.Y;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = Item.useTime = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = 0;
            Item.rare = ItemRarityID.White;
            Item.createTile = Mod.Find<ModTile>(name + "Tile").Type;
        }
    }

    [Autoload(false)]
    public class CTotAFurnitureTile : ModTile
    {
        private readonly string name;
        private readonly bool table;

        public CTotAFurnitureTile(string name, bool table)
        {
            this.name = name;
            this.table = table;
        }

        public override string Name => name + "Tile";
        public override string Texture => $"CalamityFandom/Assets/WikiFurniture/{name}_Tile";

        public override void SetStaticDefaults()
        {
            // Like the game's tables (3 × 2) and work benches (2 × 1): solid top, counts as a table for houses
            Main.tileTable[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IgnoredByNpcStepUp[Type] = true;
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTable);
            AdjTiles = new int[] { table ? TileID.Tables : TileID.WorkBenches };
            DustType = DustID.Stone;

            TileObjectData.newTile.CopyFrom(table ? TileObjectData.Style3x2 : TileObjectData.Style2x1);
            TileObjectData.newTile.CoordinateHeights = table ? new[] { 16, 16 } : new[] { 16 };
            TileObjectData.addTile(Type);

            AddMapEntry(table ? new Color(140, 120, 100) : new Color(160, 130, 100),
                Language.GetText($"Mods.CalamityFandom.WikiFurniture.{name}.DisplayName"));
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
}
