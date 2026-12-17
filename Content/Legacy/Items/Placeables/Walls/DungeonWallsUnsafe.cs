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
    /// Wiki: Dungeon Wall Unsafe.txt — 9 murs de Donjon « dangereux » (brique, dalle, carrelage ; bleu, vert, rose),
    /// vendus par le Clothier 10 pièces de cuivre. Ils posent le mur naturel du Donjon (mêmes ID) : les ennemis du Donjon
    /// y apparaissent. Cassés, ils rendent le mur normal (comportement de Terraria, comme le dit la page).
    /// [technique] Icônes : celles des murs normaux de Terraria (le wiki montre les mêmes images).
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

    /// <summary>Le Clothier vend les 9 murs 10 pièces de cuivre chacun (page Dungeon Wall Unsafe).</summary>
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
