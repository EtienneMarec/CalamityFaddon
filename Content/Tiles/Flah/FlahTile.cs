using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles.Flah
{
    /// <summary>
    /// Wiki: Flah.txt — Hardmode grass that grows on Brimstone Slag after Calamitas and Plantera (or planted with
    /// Flah Seeds, also in Clay Pots and Planter Boxes). Blooms during a Blood Moon or an eclipse (brimstone
    /// flames, bright red glow); only drops seeds (1 to 3) when in bloom.
    /// [choix] Three frames (sprout, stem, flower): the flower can be picked (1 Flah); in bloom it also drops the seeds.
    /// [choix] Natural growth: 1 chance in 400 per random update of an exposed Brimstone Slag block, with no
    /// other Flah within 4 blocks.
    /// </summary>
    public class FlahTile : ModTile
    {
        public const int FrameWidth = 18;
        public const int Sprout = 0, Stem = 1, Flower = 2;

        public override string Texture => "CalamityFandom/Content/Tiles/Flah/FlahTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileNoFail[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
            AddMapEntry(new Color(150, 30, 40), Language.GetText("Mods.CalamityFandom.WikiItems.Flah.DisplayName"));

            TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
            TileObjectData.newTile.AnchorValidTiles = new[] { ModContent.TileType<CalamityMod.Tiles.Crags.BrimstoneSlag>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] { TileID.ClayPot, TileID.PlanterBox };
            TileObjectData.addTile(Type);

            HitSound = SoundID.Grass;
            DustType = DustID.Torch;
        }

        public static int Stage(Tile tile) => tile.TileFrameX / FrameWidth;
        public static bool Blooming(Tile tile) => Stage(tile) == Flower && (Main.bloodMoon || Main.eclipse);

        public override bool CanPlace(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            return !tile.HasTile || tile.TileType == Type && Stage(tile) == Flower;
        }

        public override void SetSpriteEffects(int i, int j, ref Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects)
        {
            if (i % 2 == 0)
                spriteEffects = Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipHorizontally;
        }

        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (Stage(tile) < Flower && Main.rand.NextBool(Stage(tile) == Sprout ? 3 : 6))
            {
                tile.TileFrameX += FrameWidth;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendTileSquare(-1, i, j, 1);
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (Blooming(Main.tile[i, j]))
            {
                r = 1.2f;
                g = 0.25f;
                b = 0.15f;
            }
        }

        public override void DrawEffects(int i, int j, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (Blooming(Main.tile[i, j]) && Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustDirect(new Vector2(i * 16 + 4, j * 16 - 4), 8, 8, ModContent.DustType<CalamityMod.Dusts.BrimstoneFlame>());
                dust.noGravity = true;
                dust.velocity = new Vector2(0f, -1.2f);
                dust.scale = 1.1f;
            }
        }

        public override bool CanDrop(int i, int j) => Stage(Main.tile[i, j]) == Flower;

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            int flah = ModContent.TryFind<ModItem>("CalamityFandom", "Flah", out var f) ? f.Type : 0;
            if (flah > 0)
                yield return new Item(flah);
            // Seeds: in bloom, or with the Staff of Regrowth / Axe of Regrowth on a grown plant (Flah Seeds page).
            Player player = Main.player[Player.FindClosest(new Vector2(i * 16, j * 16), 16, 16)];
            bool regrowth = player.HeldItem.type == ItemID.StaffofRegrowth || player.HeldItem.type == ItemID.AcornAxe;
            if (Blooming(tile) || regrowth)
                yield return new Item(ModContent.ItemType<FlahSeeds>(), Main.rand.Next(1, 4));
        }
    }

    /// <summary>
    /// Wiki: Flah Seeds.txt — planted on Brimstone Slag, in Clay Pots and Planter Boxes; 90 silver coins.
    /// Also in the Flahr (5 to 15).
    /// </summary>
    public class FlahSeeds : ModItem
    {
        public override string Texture => "CalamityFandom/Content/Tiles/Flah/FlahSeeds";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<FlahTile>();
            Item.placeStyle = 0;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(silver: 90);
        }
    }

    /// <summary>
    /// Wiki: Decayed Flahium.txt — Epilogue waste: Flahium Bars become Decayed Flahium 72 minutes after
    /// being crafted (Shimmer: Alloy Bar, wiki recipe).
    /// </summary>
    public class DecayedFlahium : ModItem
    {
        public override string Texture => "CalamityFandom/Content/Tiles/Flah/DecayedFlahium";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Gray;
            Item.value = 0;
        }
    }

    /// <summary>
    /// Decay of Flahium Bars (Decayed Flahium page): 72 minutes after crafting, the stack becomes Decayed
    /// Flahium. [choix] Time only counts in the player's inventory and on the ground (not in chests); two stacks
    /// of different ages keep the age of the oldest.
    /// </summary>
    public class FlahiumDecay : GlobalItem
    {
        public const int DecayTicks = 72 * 60 * 60;
        /// <summary>In both modes for now (decision pending, docs/TESTS.md).</summary>
        public static bool Enabled => true;
        public int Age;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.ModItem?.Mod.Name == "CalamityFandom" && entity.ModItem.Name == "FlahiumBar";

        private void Tick(Item item)
        {
            if (Enabled && ++Age >= DecayTicks)
            {
                int stack = item.stack;
                item.SetDefaults(ModContent.ItemType<DecayedFlahium>());
                item.stack = stack;
            }
        }

        public override void UpdateInventory(Item item, Player player) => Tick(item);
        public override void Update(Item item, ref float gravity, ref float maxFallSpeed) => Tick(item);

        public override void OnStack(Item destination, Item source, int numToTransfer)
        {
            if (source.TryGetGlobalItem(out FlahiumDecay other))
                Age = System.Math.Max(Age, other.Age);
        }

        public override void SaveData(Item item, TagCompound tag)
        {
            if (Age > 0)
                tag["flahiumAge"] = Age;
        }

        public override void LoadData(Item item, TagCompound tag) => Age = tag.GetInt("flahiumAge");

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!Enabled)
                return;
            int minutes = (DecayTicks - Age) / 3600 + 1;
            tooltips.Add(new TooltipLine(Mod, "FlahiumDecay", Language.GetTextValue("Mods.CalamityFandom.FlahiumDecay", minutes)) { OverrideColor = new Color(160, 160, 160) });
        }
    }

    /// <summary>Wild Flah: grows on exposed Brimstone Slag after Calamitas and Plantera.</summary>
    public class FlahNaturalGrowth : GlobalTile
    {
        public override void RandomUpdate(int i, int j, int type)
        {
            if (type != ModContent.TileType<CalamityMod.Tiles.Crags.BrimstoneSlag>() || !DownedBossSystem.downedCalamitasClone || !NPC.downedPlantBoss)
                return;
            if (!Main.rand.NextBool(400) || j < 2)
                return;
            Tile above = Framing.GetTileSafely(i, j - 1);
            if (above.HasTile || above.LiquidAmount > 0 || !Main.tile[i, j].HasUnactuatedTile || Main.tile[i, j].IsHalfBlock || Main.tile[i, j].Slope != SlopeType.Solid)
                return;
            int flah = ModContent.TileType<FlahTile>();
            for (int x = i - 4; x <= i + 4; x++)
                for (int y = j - 3; y <= j + 1; y++)
                    if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == flah)
                        return;
            if (WorldGen.PlaceTile(i, j - 1, flah, mute: true) && Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 1);
        }
    }
}
