using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.World
{
    /// <summary>
    /// Wiki: Char Matter.txt — "obtained by burning items directly or from collecting fuel as residue". Burning: a wooden item thrown
    /// into lava comes back as Char Matter, with the amounts of the page. Residue: 1 wood = 1 at a Furnace (recipes of the wiki).
    /// A wooden object of the page is an item with a recipe made of wood only (docs/decisions.md).
    /// </summary>
    public class CharMatterBurning : ModSystem
    {
        private static readonly Dictionary<int, int> amounts = new();
        private static int charMatter;

        public static int Amount(int type)
        {
            if (amounts.Count == 0)
                Build();
            return amounts.GetValueOrDefault(type);
        }

        public override void Load()
        {
            On_Item.CheckLavaDeath += Burn;
            Debug.SelfTest.ExtraChecks.Add(test =>
            {
                (int type, int amount)[] expected = { (ItemID.Wood, 2), (ItemID.Pearlwood, 3), (ItemID.WoodenChair, 4), (ItemID.WoodenSword, 5), (ItemID.WoodenHammer, 5),
                    (ItemID.WoodBreastplate, 7), (ItemID.StoneBlock, 0), (ItemID.WoodenArrow, 0) };
                foreach (var (type, amount) in expected)
                    test.Expect(Amount(type) == amount, $"Char Matter: {Lang.GetItemNameValue(type)} burns into {amount} ({Amount(type)})");
            });
        }

        public override void Unload() => amounts.Clear();

        public override void PostSetupContent()
        {
            charMatter = ModContent.TryFind("CalamityFandom/CharMatter", out ModItem item) ? item.Type : 0;
            if (charMatter > 0)
                ItemID.Sets.IsLavaImmuneRegardlessOfRarity[charMatter] = true;
        }

        /// <summary>First use, once every recipe is known.</summary>
        private static void Build()
        {
            foreach (int wood in new int[] { ItemID.Wood, ItemID.RichMahogany, ItemID.BorealWood, ItemID.PalmWood, ItemID.SpookyWood, ItemID.AshWood, ItemID.DynastyWood })
                amounts[wood] = 2;
            foreach (int wood in new int[] { ItemID.Ebonwood, ItemID.Shadewood, ItemID.Pearlwood })
                amounts[wood] = 3;
            var woods = amounts.Keys.ToHashSet();
            foreach (Recipe recipe in Main.recipe.Take(Recipe.numRecipes))
            {
                Item made = recipe.createItem;
                if (recipe.Disabled || made.type == charMatter || recipe.requiredItem.Count == 0 || amounts.ContainsKey(made.type) || recipe.requiredItem.Any(i => !woods.Contains(i.type)))
                    continue;
                int amount = made.pick > 0 || made.axe > 0 || made.hammer > 0 ? 5
                    : made.defense > 0 ? 7
                    : made.damage > 0 && made.ammo == AmmoID.None ? 5
                    : made.createTile >= 0 && Main.tileFrameImportant[made.createTile] ? 4 : 0;
                if (amount > 0)
                    amounts[made.type] = amount;
            }
        }

        private static void Burn(On_Item.orig_CheckLavaDeath orig, Item self, int i)
        {
            int amount = self.active && charMatter > 0 ? Amount(self.type) : 0;
            if (amount == 0 || self.playerIndexTheItemIsReservedFor != Main.myPlayer)
            {
                orig(self, i);
                return;
            }
            int left = self.stack * amount;
            var at = self.Center;
            self.TurnToAir();
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendData(MessageID.SyncItem, number: i);
            while (left > 0)
            {
                int index = Item.NewItem(new Terraria.DataStructures.EntitySource_Misc("CharMatter"), at, charMatter, System.Math.Min(left, 9999), noGrabDelay: true);
                left -= 9999;
                if (index >= Main.maxItems)
                    break;
                // Thrown out of the lava
                Main.item[index].velocity = new(Main.rand.NextFloat(-2f, 2f), -7f);
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.SyncItem, number: index);
            }
        }
    }
}
