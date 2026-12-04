using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Items
{
    /// <summary>
    /// Masques et trophées des boss du mod (pages Boss Masks et Trophies) : une instance par nom de <see cref="Masks"/> et
    /// <see cref="Trophies"/> (sprites générés par tools/gen_trophies.py dans Assets/WikiTrophies/, même liste ; textes dans
    /// Mods.CalamityFandom.WikiTrophies). Ils tombent via le butin des infobox (WikiData/loot.json, WikiLoot) et servent aux
    /// recettes du wiki (Starborn Moth Trophy pour son objet de lore).
    /// Masque : vanité de tête (« rare = 1 », sans prix sur la page : 75 pièces d'argent comme ceux de Calamity).
    /// Trophée : « rare = 1 », « sell = 1 gold », « use = 14 », 3 × 3 sur un mur, comme ceux de Calamity.
    /// Wiki : Boss Masks.txt
    /// Wiki : Trophies.txt
    /// </summary>
    [Autoload(false)]
    public class WikiTrophyItem : ModItem
    {
        public static readonly string[] Masks =
        {
            "Carcinogen", "Ceasing Void", "Derellect", "Hydrogen", "Hypnos", "Ionogen", "Jane Wulfrum",
            "John Wulfrum", "Oxygen", "Pathogen", "Phytogen", "Pyrogen", "Wall of Bronze",
        };

        public static readonly string[] Trophies =
        {
            "Ceasing Void", "Derellect", "Garon", "Goozma", "Hypnos", "Jane Wulfrum", "John Wulfrum", "Pandora",
            "Profusion", "Pyrogen", "Starborn Moth", "The Forbidden Lantern", "Wall of Bronze", "Wulfrum Excavator",
        };

        private readonly string name;
        private readonly bool mask;

        public WikiTrophyItem(string name, bool mask)
        {
            this.name = name;
            this.mask = mask;
        }

        public static string Ident(string displayName) => System.Text.RegularExpressions.Regex.Replace(displayName, "[^A-Za-z0-9]", "");

        public override string Name => name;
        public override string Texture => $"CalamityFandom/Assets/WikiTrophies/{name}";
        public override string LocalizationCategory => "WikiTrophies";
        protected override bool CloneNewInstances => true;

        public static void LoadAll(Mod mod)
        {
            foreach (string boss in Masks)
                mod.AddContent(new WikiTrophyItem(Ident(boss + " Mask"), true));
            foreach (string boss in Trophies)
            {
                string id = Ident(boss + " Trophy");
                mod.AddContent(new WikiTrophyItem(id, false));
                mod.AddContent(new Tiles.WikiTrophyTile(id));
            }
        }

        public override void Load()
        {
            if (mask)
                EquipLoader.AddEquipTexture(Mod, $"CalamityFandom/Assets/WikiTrophies/{name}_Head", EquipType.Head, this);
        }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            if (mask)
                ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }

        public override void SetDefaults()
        {
            Item.rare = ItemRarityID.Blue;
            if (mask)
            {
                Item.width = 28;
                Item.height = 20;
                Item.value = Item.sellPrice(silver: 75);
                Item.vanity = true;
                Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
            }
            else
            {
                Item.DefaultToPlaceableTile(Mod.Find<ModTile>(Name + "Tile").Type);
                Item.width = 30;
                Item.height = 30;
                Item.useTime = Item.useAnimation = 14;
                Item.maxStack = 9999;
                Item.value = Item.sellPrice(gold: 1);
            }
        }
    }
}

namespace CalamityFandom.Content.Tiles
{
    /// <summary>Trophée posé d'un boss du mod (<see cref="Items.WikiTrophyItem"/>) : 3 × 3 sur un mur, comme ceux de Calamity.</summary>
    [Autoload(false)]
    public class WikiTrophyTile : ModTile
    {
        private readonly string item;

        public WikiTrophyTile(string item) => this.item = item;

        public override string Name => item + "Tile";
        public override string Texture => $"CalamityFandom/Assets/WikiTrophies/{item}_Tile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileSpelunker[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.addTile(Type);
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Trophy"));
            DustType = DustID.WoodFurniture;
        }
    }
}
