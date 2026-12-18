using System;
using System.Collections.Generic;
using CalamityFandom.Common.WikiData;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles.SunkenSea
{
    /// <summary>
    /// Wiki: Forgotten Chest.txt — chest in the center of the Sunken Sea, under the largest geode; locked, it opens with a
    /// Sea-Imbued Key (consumed). Always contains a Chilled Soda Blade and the page's loot. Item: rarity 0,
    /// sells for 1 silver, placeable (open style).
    /// [choix] Tile sheet made from the wiki's two icons (no opening animation).
    /// </summary>
    public class ForgottenChest : ModItem
    {
        public override string Texture => "CalamityFandom/Content/Tiles/ForgottenChest/ForgottenChest";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ForgottenChestTile>(), 0);
            Item.width = Item.height = 32;
            Item.useTime = Item.useAnimation = 14;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(silver: 1);
        }
    }

    /// <summary>
    /// Wiki: Sea-Imbued Key.txt — opens the Forgotten Chest (consumed). Rarity 9, sells for 5 gold; wiki recipe at
    /// the Eutrophic Shelf (data).
    /// </summary>
    public class SeaImbuedKey : ModItem
    {
        public override string Texture => "CalamityFandom/Content/Tiles/ForgottenChest/SeaImbuedKey";

        public override void SetDefaults()
        {
            Item.width = 58;
            Item.height = 22;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Cyan;
            Item.value = Item.sellPrice(gold: 5);
        }
    }

    public class ForgottenChestTile : ModTile
    {
        public override string Texture => "CalamityFandom/Content/Tiles/ForgottenChest/ForgottenChestTile";

        public override void SetStaticDefaults()
        {
            Main.tileSpelunker[Type] = true;
            Main.tileContainer[Type] = true;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 1200;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileOreFinderPriority[Type] = 500;
            TileID.Sets.HasOutlines[Type] = false;
            TileID.Sets.BasicChest[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.AvoidedByNPCs[Type] = true;
            TileID.Sets.InteractibleByNPCs[Type] = true;
            TileID.Sets.IsAContainer[Type] = true;
            TileID.Sets.GeneralPlacementTiles[Type] = false;
            DustType = DustID.Water;
            AdjTiles = new int[] { TileID.Containers };
            AddMapEntry(new Color(68, 156, 207), this.GetLocalization("MapEntry0"), MapChestName);
            AddMapEntry(new Color(40, 100, 150), this.GetLocalization("MapEntry1"), MapChestName);
            RegisterItemDrop(ModContent.ItemType<ForgottenChest>(), 1);
            RegisterItemDrop(ModContent.ItemType<ForgottenChest>());

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
            TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook(Chest.FindEmptyChest, -1, 0, true);
            TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook(Chest.AfterPlacement_Hook, -1, 0, false);
            TileObjectData.newTile.AnchorInvalidTiles = new int[] { TileID.MagicalIceBlock, TileID.Boulder, TileID.BouncyBoulder, TileID.LifeCrystalBoulder, TileID.RollingCactus };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
        }

        public override ushort GetMapOption(int i, int j) => (ushort)(Main.tile[i, j].TileFrameX / 36);
        public override LocalizedText DefaultContainerName(int frameX, int frameY) => this.GetLocalization("MapEntry" + frameX / 36);
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override bool IsLockedChest(int i, int j) => Main.tile[i, j].TileFrameX / 36 == 1;

        public override bool UnlockChest(int i, int j, ref short frameXAdjustment, ref int dustType, ref bool manual)
        {
            dustType = DustID.Water;
            return true;
        }

        public static string MapChestName(string name, int i, int j)
        {
            (int left, int top) = TopLeft(i, j);
            int chest = Chest.FindChest(left, top);
            if (chest < 0)
                return Language.GetTextValue("LegacyChestType.0");
            return Main.chest[chest].name == "" ? name : name + ": " + Main.chest[chest].name;
        }

        private static (int, int) TopLeft(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            return (tile.TileFrameX % 36 != 0 ? i - 1 : i, tile.TileFrameY != 0 ? j - 1 : j);
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;

        public override void KillMultiTile(int i, int j, int frameX, int frameY) => Chest.DestroyChest(i, j);

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            Main.mouseRightRelease = false;
            (int left, int top) = TopLeft(i, j);
            player.CloseSign();
            player.SetTalkNPC(-1);
            Main.npcChatCornerItem = 0;
            Main.npcChatText = "";
            if (Main.editChest)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                Main.editChest = false;
                Main.npcChatText = string.Empty;
            }
            if (player.editedChestName)
            {
                NetMessage.SendData(MessageID.SyncPlayerChest, -1, -1, NetworkText.FromLiteral(Main.chest[player.chest].name), player.chest, 1f);
                player.editedChestName = false;
            }
            bool isLocked = Chest.IsLocked(left, top);
            if (Main.netMode == NetmodeID.MultiplayerClient && !isLocked)
            {
                if (left == player.chestX && top == player.chestY && player.chest != -1)
                {
                    player.chest = -1;
                    Recipe.FindRecipes();
                    SoundEngine.PlaySound(SoundID.MenuClose);
                }
                else
                {
                    NetMessage.SendData(MessageID.RequestChestOpen, -1, -1, null, left, top);
                    Main.stackSplit = 600;
                }
            }
            else if (isLocked)
            {
                int key = ModContent.ItemType<SeaImbuedKey>();
                if (player.HasItemInInventoryOrOpenVoidBag(key) && Chest.Unlock(left, top) && player.ConsumeItem(key, includeVoidBag: true)
                    && Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.LockAndUnlock, -1, -1, null, player.whoAmI, 1f, left, top);
            }
            else
            {
                int chest = Chest.FindChest(left, top);
                if (chest != -1)
                {
                    Main.stackSplit = 600;
                    if (chest == player.chest)
                    {
                        player.chest = -1;
                        SoundEngine.PlaySound(SoundID.MenuClose);
                    }
                    else
                    {
                        SoundEngine.PlaySound(player.chest < 0 ? SoundID.MenuOpen : SoundID.MenuTick);
                        player.OpenChest(left, top, chest);
                    }
                    Recipe.FindRecipes();
                }
            }
            return true;
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            (int left, int top) = TopLeft(i, j);
            int chest = Chest.FindChest(left, top);
            player.cursorItemIconID = -1;
            if (chest < 0)
                player.cursorItemIconText = Language.GetTextValue("LegacyChestType.0");
            else
            {
                string defaultName = TileLoader.DefaultContainerName(Main.tile[i, j].TileType, Main.tile[i, j].TileFrameX, Main.tile[i, j].TileFrameY);
                player.cursorItemIconText = Main.chest[chest].name.Length > 0 ? Main.chest[chest].name : defaultName;
                if (player.cursorItemIconText == defaultName)
                {
                    player.cursorItemIconID = Main.tile[left, top].TileFrameX / 36 == 1 ? ModContent.ItemType<SeaImbuedKey>() : ModContent.ItemType<ForgottenChest>();
                    player.cursorItemIconText = "";
                }
            }
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
        }

        public override void MouseOverFar(int i, int j)
        {
            MouseOver(i, j);
            Player player = Main.LocalPlayer;
            if (player.cursorItemIconText == "")
            {
                player.cursorItemIconEnabled = false;
                player.cursorItemIconID = 0;
            }
        }
    }

    /// <summary>
    /// Places the Forgotten Chest (locked) in the center of the Sunken Sea: at world generation, or on the first load of a world
    /// created before (only once per world).
    /// [choix] Center = average of the Navystone / Eutrophic Sand blocks; go down from the largest Sea Prism cluster
    /// near the center (the "geode") to the first free floor, otherwise the free floor closest to the center.
    /// Page loot: Chilled Soda Blade; 10 items at 50% each (5-15); 50-99 Sea Prism; 10-20 gold coins.
    /// </summary>
    public class ForgottenChestSystem : ModSystem
    {
        public static bool Placed;
        private static readonly string[] HalfLoot =
        {
            "Seafood", "Zerg Potion", "Ashes of the Sunken Sea", "Revivify Potion", "Evergreen Gin", "Cream Soda", "Barolegs",
            "Cobalt Skin Potion", "Wrath Potion", "Rage Potion",
        };

        public override void ClearWorld() => Placed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Placed)
                tag["forgottenChestPlaced"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Placed = tag.ContainsKey("forgottenChestPlaced");

        public override void PostWorldGen()
        {
            Place();
            Placed = true;
        }

        public override void PreUpdateWorld()
        {
            if (Placed || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Placed = true;
            Place();
        }

        /// <summary>Places the chest; returns its position (top-left corner) or null.</summary>
        public static Point? Place()
        {
            if (!ModContent.TryFind<ModTile>("CalamityMod", "Navystone", out var navy) || !ModContent.TryFind<ModTile>("CalamityMod", "EutrophicSand", out var sand))
                return null;
            ModContent.TryFind<ModTile>("CalamityMod", "SeaPrism", out var prism);
            long sumX = 0, sumY = 0, n = 0;
            for (int x = 0; x < Main.maxTilesX; x++)
                for (int y = (int)Main.worldSurface; y < Main.maxTilesY - 200; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (t.HasTile && (t.TileType == navy.Type || t.TileType == sand.Type))
                    {
                        sumX += x;
                        sumY += y;
                        n++;
                    }
                }
            if (n < 200)
                return null;
            int cx = (int)(sumX / n), cy = (int)(sumY / n);
            // Largest Sea Prism cluster within 60 blocks of the center (block count in a 7-tile square)
            int gx = cx, gy = cy, best = 0;
            if (prism != null)
                for (int x = cx - 60; x <= cx + 60; x += 3)
                    for (int y = cy - 40; y <= cy + 40; y += 3)
                    {
                        int count = 0;
                        for (int dx = -3; dx <= 3; dx++)
                            for (int dy = -3; dy <= 3; dy++)
                                if (WorldGen.InWorld(x + dx, y + dy) && Main.tile[x + dx, y + dy].HasTile && Main.tile[x + dx, y + dy].TileType == prism.Type)
                                    count++;
                        if (count > best)
                        {
                            best = count;
                            gx = x;
                            gy = y;
                        }
                    }
            for (int r = 0; r < 80; r++)
                for (int dx = -r; dx <= r; dx++)
                    foreach (int dy in r == 0 ? new[] { 0 } : new[] { -r, r })
                    {
                        int x = gx + dx, y = gy + Math.Abs(dy);
                        if (TryPlaceAt(x, y) is Point p)
                            return p;
                    }
            return null;
        }

        private static Point? TryPlaceAt(int x, int y)
        {
            if (!WorldGen.InWorld(x, y - 2, 10) || !WorldGen.InWorld(x + 1, y + 1, 10))
                return null;
            for (int dx = 0; dx < 2; dx++)
            {
                if (Main.tile[x + dx, y].HasTile || Main.tile[x + dx, y - 1].HasTile)
                    return null;
                Tile floor = Main.tile[x + dx, y + 1];
                if (!floor.HasTile || !Main.tileSolid[floor.TileType] || Main.tileSolidTop[floor.TileType] || floor.IsHalfBlock || floor.Slope != SlopeType.Solid)
                    return null;
            }
            int index = WorldGen.PlaceChest(x, y, (ushort)ModContent.TileType<ForgottenChestTile>(), false, 1);
            if (index < 0)
                return null;
            Fill(Main.chest[index]);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, x, y - 1, 2, 2);
            return new Point(Main.chest[index].x, Main.chest[index].y);
        }

        private static void Fill(Chest chest)
        {
            var items = new List<(int type, int stack)> { (ModContent.ItemType<Items.Weapons.Lot1201.ChilledSodaBlade>(), 1) };
            foreach (string name in HalfLoot)
            {
                int type = WikiRecipes.ResolveItem(name);
                if (type > 0 && WorldGen.genRand.NextBool())
                    items.Add((type, WorldGen.genRand.Next(5, 16)));
            }
            int prismItem = WikiRecipes.ResolveItem("Sea Prism");
            if (prismItem > 0)
                items.Add((prismItem, WorldGen.genRand.Next(50, 100)));
            items.Add((ItemID.GoldCoin, WorldGen.genRand.Next(10, 21)));
            for (int s = 0; s < items.Count && s < Chest.maxItems; s++)
            {
                chest.item[s].SetDefaults(items[s].type);
                chest.item[s].stack = Math.Min(items[s].stack, chest.item[s].maxStack);
            }
        }
    }
}
