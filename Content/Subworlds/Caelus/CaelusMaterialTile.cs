using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Bloc d'un matériau qui ne se pose pas (Meld Blob, Bloodstone, essences...) : la page Caelus fait des structures
    /// « entièrement composées de matériaux » (Orbs) ou remplies de Meld Blobs, Bloodstone, Lumenyl. [choix] Un bloc par
    /// matériau, texture de la pierre teintée de la couleur du matériau ; le casser donne le matériau. Utilisé seulement
    /// quand le nom du wiki ne pose pas déjà une tuile (<see cref="CaelusGen.TileOf"/>).
    /// </summary>
    [Autoload(false)]
    public class CaelusMaterialTile : ModTile
    {
        /// <summary>Matériaux et leur couleur ([choix]).</summary>
        public static readonly (string name, Color color)[] Materials =
        {
            ("Meld Blob", new Color(90, 200, 255)),
            ("Bloodstone", new Color(170, 30, 40)),
            ("Depth Cells", new Color(60, 70, 140)),
            ("Lumenyl", new Color(110, 230, 255)),
            ("Tenebris", new Color(40, 120, 110)),
            ("Stardust", new Color(255, 190, 90)),
            ("Essence of Babil", new Color(120, 220, 90)),
            ("Essence of Chaos", new Color(255, 90, 60)),
            ("Essence of Crystal", new Color(200, 140, 255)),
            ("Essence of Eleum", new Color(120, 200, 255)),
            ("Essence of Law", new Color(255, 240, 160)),
            ("Essence of Myst", new Color(80, 110, 230)),
            ("Essence of Rend", new Color(200, 70, 120)),
            ("Essence of Sunlight", new Color(255, 230, 80)),
            ("Essence of Surt", new Color(255, 130, 30)),
            ("Essence of Zot", new Color(150, 70, 200)),
            ("Darksun Fragment", new Color(255, 160, 70)),
            ("Endothermic Energy", new Color(120, 255, 240)),
            ("Nightmare Fuel", new Color(230, 70, 200)),
            ("Cosmilite Slag", new Color(170, 90, 230)),
            ("Compressed Mana", new Color(70, 120, 255)),
            ("Life Ore", new Color(90, 230, 110)),
        };

        private readonly string material;
        private readonly Color color;
        private int item = -2;

        public CaelusMaterialTile(string material, Color color)
        {
            this.material = material;
            this.color = color;
        }

        public static string Ident(string material) => "CaelusMaterial" + new string(material.Where(char.IsLetterOrDigit).ToArray());

        public override string Name => Ident(material);
        public override string Texture => $"Terraria/Images/Tiles_{TileID.Stone}";

        public static void LoadAll(Mod mod)
        {
            foreach (var (name, color) in Materials)
                mod.AddContent(new CaelusMaterialTile(name, color));
        }

        /// <summary>Tuile du bloc de ce matériau (-1 si ce n'est pas un des matériaux).</summary>
        public static int TypeOf(string material) =>
            ModContent.TryFind<ModTile>("CalamityFandom/" + Ident(material), out var tile) ? tile.Type : -1;

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;
            MineResist = 1.5f;
            HitSound = SoundID.Tink;
            DustType = DustID.Stone;
            AddMapEntry(color);
        }

        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData) =>
            drawData.colorTint = drawData.colorTint.MultiplyRGB(color);

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            if (item == -2)
                item = WikiRecipes.ResolveItem(material);
            if (item > 0)
                yield return new Item(item);
        }
    }
}
