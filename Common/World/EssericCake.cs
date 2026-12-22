using System;
using System.Collections.Generic;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Tiles.Hypercomputer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Common.World
{
    /// <summary>
    /// Wiki: Esseric Cake.txt — replaces 5% of the Esseric Ore of a Sky Abyss that appears on April First. Carrying one makes
    /// every item of the inventory look like it and inflicts Evercold; selling it costs 22 copper.
    /// </summary>
    public class EssericCakeSystem : ModSystem
    {
        /// <summary>Copper lost per cake sold (infobox).</summary>
        public const int SellPenalty = 22;

        public static int ItemType => WikiSources.Item("EssericCake");

        public static bool IsAprilFirst(DateTime date) => date.Month == 4 && date.Day == 1;

        /// <summary>Turns 5% of the Esseric Ore of the area into cake; returns the number of blocks replaced.</summary>
        public static int Bake(Rectangle area, UnifiedRandom rand)
        {
            int ore = WikiOres.TileOf("EssericOre"), cake = WikiOres.TileOf("EssericCake"), count = 0;
            if (ore < 0 || cake < 0)
                return 0;
            for (int x = area.Left; x < area.Right; x++)
                for (int y = area.Top; y < area.Bottom; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && tile.TileType == ore && rand.NextBool(20))
                    {
                        tile.TileType = (ushort)cake;
                        count++;
                    }
                }
            return count;
        }

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            test.Expect(ItemType > 0 && WikiOres.TileOf("EssericCake") > 0, "Esseric Cake: item and block found");
            test.Expect(IsAprilFirst(new DateTime(2027, 4, 1)) && !IsAprilFirst(new DateTime(2027, 4, 2)), "Esseric Cake: only on April First");
        });
    }

    public class EssericCakePlayer : ModPlayer
    {
        public bool Caked;

        public override void PostUpdateMiscEffects()
        {
            Caked = EssericCakeSystem.ItemType is > 0 and int cake && Player.HasItem(cake);
            if (Caked)
                Player.AddBuff(ModContent.BuffType<Evercold>(), 2);
        }

        public override void PostSellItem(NPC vendor, Item[] shopInventory, Item item)
        {
            if (item.type == EssericCakeSystem.ItemType)
                Player.BuyItem(EssericCakeSystem.SellPenalty * Math.Max(1, item.stack));
        }
    }

    public class EssericCakeDisguise : GlobalItem
    {
        private static bool Disguised(Item item)
        {
            if (Main.gameMenu || item.IsAir || item.type == EssericCakeSystem.ItemType)
                return false;
            Player player = Main.LocalPlayer;
            return player.active && player.GetModPlayer<EssericCakePlayer>().Caked;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == EssericCakeSystem.ItemType)
            {
                string price = Language.GetTextValue("Mods.CalamityFandom.EssericCake.Price", EssericCakeSystem.SellPenalty * item.stack);
                int index = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name is "Price" or "SpecialPrice");
                if (index >= 0)
                    tooltips[index].Text = price;
                return;
            }
            // Main.HoverItem is a copy: the type tells whether it is one of the inventory's items
            if (!Disguised(item) || !Main.LocalPlayer.HasItem(item.type))
                return;
            var name = tooltips.Find(l => l.Mod == "Terraria" && l.Name == "ItemName");
            tooltips.Clear();
            if (name == null)
                return;
            name.Text = Lang.GetItemNameValue(EssericCakeSystem.ItemType) + (item.stack > 1 ? $" ({item.stack})" : "");
            tooltips.Add(name);
            var lines = Lang.GetTooltip(EssericCakeSystem.ItemType);
            for (int k = 0; k < lines.Lines; k++)
                tooltips.Add(new TooltipLine(Mod, "Cake" + k, lines.GetLine(k)));
        }

        public override bool PreDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if (!Disguised(item) || Array.IndexOf(Main.LocalPlayer.inventory, item) < 0)
                return true;
            Main.instance.LoadItem(EssericCakeSystem.ItemType);
            Texture2D cake = TextureAssets.Item[EssericCakeSystem.ItemType].Value;
            spriteBatch.Draw(cake, position, null, drawColor, 0f, cake.Size() / 2f, Main.inventoryScale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
