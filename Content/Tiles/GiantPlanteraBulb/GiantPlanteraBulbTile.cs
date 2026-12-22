using System;
using CalamityFandom.Common.WikiData;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Tiles.GiantPlanteraBulb
{
    /// <summary>
    /// Wiki: Giant Plantera Bulb.txt — Jungle decoration in three stages: green and indestructible before
    /// Hardmode, pink after the Wall of Flesh (broken: Plantera, 10 Spores and 30 harmless spore clouds), golden after
    /// the Moon Lord (broken: 10 Life Fruits and one Rare Plantera Fruit). Never grows back. Map color: #6B7D21,
    /// #F352AB, #F7B538.
    /// [choix] 8 × 9 tiles, drawn at 2× the wiki image ("Giant"); 3 to 6 bulbs depending on world size, in the underground
    /// Jungle, also placed in existing worlds on first load.
    /// </summary>
    public class GiantPlanteraBulbTile : ModTile
    {
        public const int Width = 8;
        public const int Height = 9;
        private const float DrawScale = 2f;

        private static Asset<Texture2D>[] stages;

        /// <summary>0 green (before Hardmode), 1 pink (Hardmode), 2 golden (after the Moon Lord).</summary>
        public static int Stage => NPC.downedMoonlord ? 2 : Main.hardMode ? 1 : 0;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileReplaceIfOnTopOfIt[Type] = true;

            TileObjectData.newTile.Width = Width;
            TileObjectData.newTile.Height = Height;
            TileObjectData.newTile.Origin = new Point16(Width / 2, Height - 1);
            TileObjectData.newTile.CoordinateHeights = new int[Height];
            Array.Fill(TileObjectData.newTile.CoordinateHeights, 16);
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(0x6B, 0x7D, 0x21), name);
            AddMapEntry(new Color(0xF3, 0x52, 0xAB), name);
            AddMapEntry(new Color(0xF7, 0xB5, 0x38), name);
            DustType = DustID.JungleGrass;
            HitSound = SoundID.Grass;

            if (!Main.dedServ)
                stages = new[]
                {
                    ModContent.Request<Texture2D>(Texture.Replace("GiantPlanteraBulbTile", "GiantPlanteraBulb_Green")),
                    ModContent.Request<Texture2D>(Texture.Replace("GiantPlanteraBulbTile", "GiantPlanteraBulb_Pink")),
                    ModContent.Request<Texture2D>(Texture.Replace("GiantPlanteraBulbTile", "GiantPlanteraBulb_Gold")),
                };
        }

        public override void Unload() => stages = null;

        public override ushort GetMapOption(int i, int j) => (ushort)Stage;

        // Indestructible before Hardmode (pickaxe, explosives, replacement)
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => Main.hardMode;

        public override bool CanExplode(int i, int j) => Main.hardMode;

        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;

        public override bool CanDrop(int i, int j) => false;

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 2;

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
                Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
            return false;
        }

        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (stages == null)
                return;
            Texture2D tex = stages[Stage].Value;
            Vector2 offScreen = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            // Placed at the middle of the bottom edge, sunk 2 pixels into the ground
            Vector2 bottom = new Vector2(i * 16 + Width * 8, (j + Height) * 16 + 2);
            Color light = Lighting.GetColor(i + Width / 2, j + Height / 2);
            spriteBatch.Draw(tex, bottom - Main.screenPosition + offScreen, null, light, 0f,
                new Vector2(tex.Width / 2f, tex.Height), DrawScale, SpriteEffects.None, 0f);
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (WorldGen.generatingWorld)
                return;
            Vector2 center = new Vector2(i * 16 + Width * 8, j * 16 + Height * 8);
            int stage = Stage;
            if (stage == 1)
            {
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Roar, center);
                    // 30 harmless spore clouds (decoration)
                    for (int c = 0; c < 30; c++)
                    {
                        Vector2 at = center + Main.rand.NextVector2Circular(96f, 80f);
                        for (int d = 0; d < 8; d++)
                        {
                            Dust dust = Dust.NewDustPerfect(at + Main.rand.NextVector2Circular(12f, 12f), DustID.JungleSpore,
                                Main.rand.NextVector2Circular(0.6f, 0.6f) - Vector2.UnitY * 0.3f, 100, default, Main.rand.NextFloat(1.2f, 2f));
                            dust.noGravity = true;
                        }
                    }
                }
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    return;
                var source = new EntitySource_TileBreak(i, j);
                if (!NPC.AnyNPCs(NPCID.Plantera))
                {
                    int p = NPC.NewNPC(source, (int)center.X, (int)center.Y, NPCID.Plantera);
                    if (p < Main.maxNPCs)
                    {
                        if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue("Announcement.HasAwoken", Main.npc[p].TypeName), 175, 75, 255);
                        else
                            ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", Main.npc[p].GetTypeNetName()), new Color(175, 75, 255));
                    }
                }
                for (int s = 0; s < 10; s++)
                {
                    Vector2 at = center + Main.rand.NextVector2Circular(64f, 64f);
                    NPC.NewNPC(source, (int)at.X, (int)at.Y, NPCID.Spore);
                }
            }
            else if (stage == 2 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                var source = new EntitySource_TileBreak(i, j);
                Item.NewItem(source, center, ItemID.LifeFruit, 10);
                int fruit = WikiRecipes.ResolveItem("Rare Plantera Fruit");
                if (fruit > 0)
                    Item.NewItem(source, center, fruit);
            }
        }
    }

    /// <summary>Bulb placement: at world creation, or on the first load of an existing world.</summary>
    public class GiantPlanteraBulbSystem : ModSystem
    {
        private static bool placed;

        public override void ClearWorld() => placed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (placed)
                tag["giantPlanteraBulbs"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => placed = tag.GetBool("giantPlanteraBulbs");

        public override void PostWorldGen()
        {
            Generate(WorldGen.genRand);
            placed = true;
        }

        public override void PostUpdateWorld()
        {
            // Not in the dimensions: no Jungle there, and their worlds are too low for the search below
            if (placed || Main.netMode == NetmodeID.MultiplayerClient || SubworldLibrary.SubworldSystem.Current != null)
                return;
            placed = true;
            Generate(new Terraria.Utilities.UnifiedRandom());
        }

        /// <summary>[choix] 3 / 4 / 6 bulbs (small / medium / large world), at least 80 tiles apart.</summary>
        public static int Generate(Terraria.Utilities.UnifiedRandom rand)
        {
            int goal = Math.Max(3, Main.maxTilesX / 1400);
            int count = 0;
            var spots = new System.Collections.Generic.List<Point>();
            for (int attempt = 0; attempt < 60000 && count < goal; attempt++)
            {
                int x = rand.Next(50, Main.maxTilesX - 50 - GiantPlanteraBulbTile.Width);
                int y = rand.Next((int)Main.worldSurface + 20, Main.UnderworldLayer - 30);
                if (!Main.tile[x, y].HasTile || Main.tile[x, y].TileType != TileID.JungleGrass && Main.tile[x, y].TileType != TileID.Mud)
                    continue;
                // Go up to the ground surface
                while (y > Main.worldSurface && Main.tile[x, y - 1].HasTile && Main.tileSolid[Main.tile[x, y - 1].TileType])
                    y--;
                bool far = true;
                foreach (Point p in spots)
                    if (Math.Abs(p.X - x) < 80 && Math.Abs(p.Y - y) < 80)
                        far = false;
                if (far && TryPlace(x, y))
                {
                    spots.Add(new Point(x, y));
                    count++;
                }
            }
            return count;
        }

        /// <summary>Places a bulb whose bottom edge rests on row <paramref name="ground"/> (Jungle ground).</summary>
        public static bool TryPlace(int x, int ground, bool anyGround = false)
        {
            int w = GiantPlanteraBulbTile.Width, h = GiantPlanteraBulbTile.Height;
            if (x < 10 || x + w > Main.maxTilesX - 10 || ground - h < 10 || ground > Main.maxTilesY - 10)
                return false;
            for (int dx = 0; dx < w; dx++)
            {
                Tile g = Main.tile[x + dx, ground];
                if (!g.HasTile || !Main.tileSolid[g.TileType] || !anyGround && g.TileType != TileID.JungleGrass && g.TileType != TileID.Mud)
                    return false;
                for (int dy = 1; dy <= h; dy++)
                {
                    Tile t = Main.tile[x + dx, ground - dy];
                    if (t.HasTile && !Main.tileCut[t.TileType] || t.LiquidAmount > 0 && t.LiquidType != LiquidID.Water
                        || t.WallType == WallID.LihzahrdBrickUnsafe)
                        return false;
                }
            }
            ushort type = (ushort)ModContent.TileType<GiantPlanteraBulbTile>();
            for (int dx = 0; dx < w; dx++)
            {
                Tile g = Main.tile[x + dx, ground];
                g.Slope = SlopeType.Solid;
                g.IsHalfBlock = false;
                for (int dy = 0; dy < h; dy++)
                {
                    Tile t = Main.tile[x + dx, ground - h + dy];
                    t.ClearTile();
                    t.HasTile = true;
                    t.TileType = type;
                    t.TileFrameX = (short)(dx * 18);
                    t.TileFrameY = (short)(dy * 18);
                    t.LiquidAmount = 0;
                }
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, x, ground - h, w, h + 1);
            return true;
        }
    }

    /// <summary>[technique] Test: /wikibulb places a bulb on the ground under the player (any solid ground).</summary>
    public class GiantPlanteraBulbCommand : ModCommand
    {
        public override CommandType Type => CommandType.World;
        public override string Command => "wikibulb";
        public override string Usage => "/wikibulb";
        public override string Description => "Places a Giant Plantera Bulb on the ground below you (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            Point feet = caller.Player.Bottom.ToTileCoordinates();
            int x = feet.X - GiantPlanteraBulbTile.Width / 2;
            for (int y = feet.Y; y < feet.Y + 20; y++)
                if (GiantPlanteraBulbSystem.TryPlace(x, y, anyGround: true))
                {
                    caller.Reply("Giant Plantera Bulb placed (stage " + GiantPlanteraBulbTile.Stage + ").");
                    return;
                }
            caller.Reply("No flat, free 8-tile-wide ground below you.", Color.Red);
        }
    }
}
