using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.Modes;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Items.Tools;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Tiles.Caelus
{
    /// <summary>
    /// Wiki: Primordial Ore.txt — Epilogue ore of the Pitchblende planetoids at the top of Caelus (CaelusGen). Pickaxe 275
    /// (Heaven Piercer, World Breaker). Mined, it drops one random ore from the page's list (not Flahium Slag nor
    /// Pitchblende); mined with the Braxaxe, it drops itself. Rarity 16, sell 33 gold 33 silver 33 copper (infobox).
    /// [choix] One ore per block; animated icon and tile (one frame in four of the wiki's GIFs).
    /// </summary>
    public class PrimordialOre : ModItem
    {
        public override string Texture => "CalamityFandom/Content/Tiles/Caelus/PrimordialOre";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 10));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<PrimordialOreTile>());
            Item.width = Item.height = 16;
            Item.maxStack = 9999;
            Item.useTime = Item.useAnimation = 14;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(gold: 33, silver: 33, copper: 33);
        }
    }

    public class PrimordialOreTile : ModTile
    {
        public override string Texture => "CalamityFandom/Content/Tiles/Caelus/PrimordialOreTile";

        /// <summary>"List of droppable Ores" (page table), wiki names resolved like recipe ingredients.</summary>
        public static readonly string[] Ores =
        {
            "Copper Ore", "Tin Ore", "Iron Ore", "Lead Ore", "Silver Ore", "Tungsten Ore", "Gold Ore", "Platinum Ore",
            "Demonite Ore", "Crimtane Ore", "Sea Prism", "Meteorite", "Obsidian", "Hellstone", "Aerialite Ore", "Arsenic Ore",
            "Silicon Ore", "Cobalt Ore", "Palladium Ore", "Mythril Ore", "Orichalcum Ore", "Charred Ore", "Adamantite Ore",
            "Titanium Ore", "Cryonic Ore", "Hallowed Ore", "Chlorophyte Ore", "Perennial Ore", "Scoria Ore", "Apocalyptic Ore",
            "Life Ore", "Astral Ore", "Luminite", "Exodium Cluster", "Cosmilite Slag", "Tarragon Ore", "Auric Ore", "Shadowspec Ore",
        };

        private static int[] oreTypes;

        /// <summary>Item types of <see cref="Ores"/> that exist (the name table is built after the recipes).</summary>
        public static int[] OreTypes => oreTypes ??= Ores.Select(WikiRecipes.ResolveItem).Where(t => t > 0).Distinct().ToArray();

        public override void Unload() => oreTypes = null;

        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                int[] ores = OreTypes;
                t.Expect(ores.Length >= 34, $"Primordial Ore : {ores.Length} minerais sur {Ores.Length} trouvés");
                t.Expect(ores.Contains(ItemID.CopperOre) && ores.Contains(ItemID.LunarOre) && ores.Contains(ModContent.ItemType<CalamityMod.Items.Placeables.Ores.UelibloomOre>()),
                    "Primordial Ore : Copper Ore, Luminite et Tarragon Ore (Uelibloom) dans la liste");
                t.Expect(!ores.Contains(ModContent.ItemType<PrimordialOre>()), "Primordial Ore : ne se donne pas lui-même");
                t.Expect(WikiRecipes.ResolveItem("Primordial Ore") == ModContent.ItemType<PrimordialOre>(), "Primordial Ore : nom du wiki résolu");
                t.Expect(FullFandomHiding.HiddenItems.Contains(ModContent.ItemType<Pitchblende>()) == FandomMode.IsFull,
                    "Pitchblende masquée en Full Fandom seulement");
                t.Expect(Subworlds.Caelus.CaelusGen.Kinds.Any(k => k.Name == "Pitchblende Planetoid"), "Caelus : planétoïde de Pitchblende");
            });
        }

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileShine[Type] = 900;
            Main.tileShine2[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 900;
            TileID.Sets.Ore[Type] = true;
            MinPick = 275;
            HitSound = SoundID.Tink;
            DustType = DustID.RainbowMk2;
            AnimationFrameHeight = 270;
            AddMapEntry(new Color(125, 198, 0), Language.GetText("Mods.CalamityFandom.Items.PrimordialOre.DisplayName"));
        }

        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 6)
            {
                frameCounter = 0;
                frame = (frame + 1) % 11;
            }
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int player = Player.FindClosest(new Vector2(i, j) * 16f, 16, 16);
            bool braxaxe = player >= 0 && Main.player[player].active && Main.player[player].HeldItem.type == ModContent.ItemType<Braxaxe>();
            int[] ores = OreTypes;
            int type = braxaxe || ores.Length == 0 ? ModContent.ItemType<PrimordialOre>() : ores[Main.rand.Next(ores.Length)];
            yield return new Item(type);
        }
    }

    /// <summary>
    /// Wiki: Pitchblende.txt — page written for the mod (named by Caelus, Ores, Heaven Piercer, Primordial Ore and
    /// Primordial Rainbow Slime, no page on the Fandom): Calamity++ only. Crust of the Primordial Ore planetoids, tier 23 of
    /// the Ores table, mined with the Heaven Piercer or World Breaker. [choix] Pickaxe 275 like Primordial Ore, rarity 16,
    /// sell 50 silver; images of the Fandom (Pitchblende.png, Pitchblende (placed).png).
    /// </summary>
    public class Pitchblende : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "CalamityFandom/Content/Tiles/Caelus/Pitchblende";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<PitchblendeTile>());
            Item.width = Item.height = 20;
            Item.maxStack = 9999;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(silver: 50);
        }
    }

    public class PitchblendeTile : ModTile
    {
        public override string Texture => "CalamityFandom/Content/Tiles/Caelus/PitchblendeTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileMerge[Type][ModContent.TileType<PrimordialOreTile>()] = true;
            Main.tileMerge[ModContent.TileType<PrimordialOreTile>()][Type] = true;
            MinPick = 275;
            HitSound = SoundID.Tink;
            DustType = DustID.Stone;
            AddMapEntry(new Color(96, 93, 38), Language.GetText("Mods.CalamityFandom.Items.Pitchblende.DisplayName"));
        }
    }
}
