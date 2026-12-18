// Adapted from Calamity Mod (items removed before 2.0.1.005), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Placeables.Walls
{
    /// <summary>
    /// Wiki: Dungeon Wall Unsafe.txt — 9 "unsafe" Dungeon walls (brick, slab, tiled; blue, green, pink),
    /// sold by the Clothier for 10 copper coins. They place the natural Dungeon wall (same IDs): Dungeon enemies
    /// spawn on them. Broken, they give back the normal wall (Terraria behavior, as the page says).
    /// [technique] Icons: those of Terraria's normal walls (the wiki shows the same images).
    /// </summary>
    public abstract class DungeonWallUnsafe : ModItem
    {
        protected abstract ushort Wall { get; }
        protected abstract int SafeItem { get; }
        public override string Texture => "Terraria/Images/Item_" + SafeItem;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 400;

        public override void SetDefaults()
        {
            Item.width = 12;
            Item.height = 12;
            Item.maxStack = 999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 14;
            Item.useTime = 7;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createWall = Wall;
            Item.value = 0;
        }
    }

    public class BlueBrickWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.BlueDungeonUnsafe; protected override int SafeItem => ItemID.BlueBrickWall; }
    public class BlueSlabWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.BlueDungeonSlabUnsafe; protected override int SafeItem => ItemID.BlueSlabWall; }
    public class BlueTiledWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.BlueDungeonTileUnsafe; protected override int SafeItem => ItemID.BlueTiledWall; }
    public class GreenBrickWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.GreenDungeonUnsafe; protected override int SafeItem => ItemID.GreenBrickWall; }
    public class GreenSlabWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.GreenDungeonSlabUnsafe; protected override int SafeItem => ItemID.GreenSlabWall; }
    public class GreenTiledWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.GreenDungeonTileUnsafe; protected override int SafeItem => ItemID.GreenTiledWall; }
    public class PinkBrickWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.PinkDungeonUnsafe; protected override int SafeItem => ItemID.PinkBrickWall; }
    public class PinkSlabWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.PinkDungeonSlabUnsafe; protected override int SafeItem => ItemID.PinkSlabWall; }
    public class PinkTiledWallUnsafe : DungeonWallUnsafe { protected override ushort Wall => WallID.PinkDungeonTileUnsafe; protected override int SafeItem => ItemID.PinkTiledWall; }

    /// <summary>The Clothier sells the 9 walls for 10 copper coins each (Dungeon Wall Unsafe page).</summary>
    public class DungeonWallUnsafeShop : GlobalNPC
    {
        public static int[] Types => new[]
        {
            ModContent.ItemType<BlueBrickWallUnsafe>(), ModContent.ItemType<BlueSlabWallUnsafe>(), ModContent.ItemType<BlueTiledWallUnsafe>(),
            ModContent.ItemType<GreenBrickWallUnsafe>(), ModContent.ItemType<GreenSlabWallUnsafe>(), ModContent.ItemType<GreenTiledWallUnsafe>(),
            ModContent.ItemType<PinkBrickWallUnsafe>(), ModContent.ItemType<PinkSlabWallUnsafe>(), ModContent.ItemType<PinkTiledWallUnsafe>(),
        };

        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType != NPCID.Clothier)
                return;
            foreach (int type in Types)
                shop.Add(new Item(type) { shopCustomPrice = 10 });
        }
    }
}
