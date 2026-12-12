using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Items
{
    /// <summary>
    /// Bannières des ennemis du mod (page Banners) : une instance par nom de <see cref="Enemies"/>, posée sur la tuile
    /// unique <see cref="Tiles.WikiBannerTile"/> (style = rang dans la liste ; sprites générés par tools/gen_banners.py
    /// dans Assets/WikiBanners/, même liste et même ordre ; textes dans Mods.CalamityFandom.WikiBanners).
    /// Infobox : « rare = 1 », « sell = 2 silver », « use = 14 », 1 × 3, « Nearby players get a bonus against: [enemy] ».
    /// Chaque ennemi la lâche toutes les 50 victimes (règle de Terraria) via <see cref="Apply"/> dans son SetDefaults.
    /// Les ennemis de Calamity ont déjà les leurs ; ici seulement ceux du mod qui ont un sprite de bannière sur le wiki.
    /// Wiki : Banners.txt
    /// </summary>
    [Autoload(false)]
    public class WikiBannerItem : ModItem
    {
        public static readonly string[] Enemies =
        {
            "Angry Dog", "Aquatic Parasite", "Aquatic Seeker", "Armored Digger", "Blighted Eye", "Chasm Beast",
            "Cosmic Elemental", "Ogsculian Burrower", "Parasea", "Phantom Debris", "Sand Tortoise", "Sea Urchin",
            "Side Mollusk", "Sun Bat", "Wulfrum Mine", "Wulfrum Pylon", "Wulfrum Slime",
            "Secretary",
        };

        private readonly string name;
        private readonly int style;

        public WikiBannerItem(string name, int style)
        {
            this.name = name;
            this.style = style;
        }

        public static string Ident(string displayName) => System.Text.RegularExpressions.Regex.Replace(displayName, "[^A-Za-z0-9]", "");

        public override string Name => name;
        public override string Texture => $"CalamityFandom/Assets/WikiBanners/{name}";
        public override string LocalizationCategory => "WikiBanners";
        protected override bool CloneNewInstances => true;

        /// <summary>
        /// Ennemis du wiki qui se sont révélés être des PNJ de Calamity renommés (04/12 : Angry Dog = Rimehound, Wulfrum
        /// Pylon = Wulfrum Amplifier) : ils ont la bannière de Calamity, la nôtre n'est plus chargée. Ils restent dans
        /// <see cref="Enemies"/> pour garder le style (rang) des autres bannières déjà posées.
        /// </summary>
        public static readonly string[] Retired = { "Angry Dog", "Wulfrum Pylon" };

        public static void LoadAll(Mod mod)
        {
            for (int i = 0; i < Enemies.Length; i++)
                if (System.Array.IndexOf(Retired, Enemies[i]) < 0)
                    mod.AddContent(new WikiBannerItem(Ident(Enemies[i]) + "Banner", i));
        }

        /// <summary>
        /// À appeler dans le SetDefaults d'un ennemi du mod : lui donne sa bannière si <paramref name="enemy"/> (nom du wiki)
        /// en a une. <paramref name="head"/> : type de la tête pour les segments d'un ver (sinon l'ennemi lui-même).
        /// </summary>
        public static void Apply(ModNPC npc, string enemy, int head = 0)
        {
            if (!npc.Mod.TryFind(Ident(enemy) + "Banner", out ModItem banner))
                return;
            npc.Banner = head > 0 ? head : npc.Type;
            npc.BannerItem = banner.Type;
        }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.WikiBannerTile>(), style);
            Item.width = 10;
            Item.height = 24;
            Item.useTime = Item.useAnimation = 14;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 2);
        }
    }
}

namespace CalamityFandom.Content.Tiles
{
    /// <summary>
    /// Bannières posées des ennemis du mod (<see cref="Items.WikiBannerItem"/>), un style par bannière : accrochées sous un
    /// bloc ou une plateforme, 1 × 3, se balancent. Le bonus contre l'ennemi est donné par <see cref="ModBannerTile"/>.
    /// </summary>
    public class WikiBannerTile : ModBannerTile
    {
        public override string Texture => "CalamityFandom/Assets/WikiBanners/WikiBannerTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.MultiTileSway[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Banners, 0));
            TileObjectData.addTile(Type);
            DustType = -1;
            AddMapEntry(new Color(13, 88, 130), Language.GetText("MapObject.Banner"));
        }
    }
}
