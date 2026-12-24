using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.Modes;
using CalamityMod;
using CalamityMod.World;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Full Fandom: town NPCs sell what the wiki says, at the price and under the conditions of the page (WikiData/shops.json, tools/gen_shops.py).
    /// The pages of the Archmage, the Sea King and the Bandit give their whole shop; for the NPCs of Terraria, the items are added to theirs.
    /// Calamity++ keeps the shops of Calamity.
    /// </summary>
    public class WikiShops : GlobalNPC
    {
        private class Entry
        {
            public string Item { get; set; }
            public long[] Price { get; set; }
            public string[] When { get; set; } = Array.Empty<string>();
            public int Type;
        }

        private class Shop
        {
            public bool Whole { get; set; }
            public List<Entry> Items { get; set; } = new();
        }

        private class ShopFile
        {
            public Dictionary<string, Shop> Full { get; set; } = new();
        }

        private static Dictionary<int, Shop> shops;
        private static readonly List<string> missing = new();

        /// <summary>What each NPC sells on top of its registered shop (exported by the self-test).</summary>
        public static IEnumerable<(int npc, int item)> Sold => Shops.SelectMany(s => s.Value.Items.Select(e => (s.Key, e.Type)));

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        public override void Unload()
        {
            shops = null;
            missing.Clear();
        }

        // Item names can only be resolved once every recipe is added
        private static Dictionary<int, Shop> Shops
        {
            get
            {
                if (shops != null)
                    return shops;
                shops = new();
                if (!FandomMode.IsFull)
                    return shops;
                Mod mod = ModContent.GetInstance<CalamityFandom>();
                var file = JsonSerializer.Deserialize<ShopFile>(mod.GetFileBytes("WikiData/shops.json"), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                foreach (var (name, shop) in file.Full)
                {
                    int npc = NpcType(name);
                    if (npc <= 0)
                    {
                        missing.Add(name);
                        continue;
                    }
                    foreach (Entry entry in shop.Items)
                    {
                        entry.Type = WikiRecipes.ResolveItem(entry.Item);
                        if (entry.Type <= 0)
                            missing.Add($"{entry.Item} ({name})");
                    }
                    shop.Items.RemoveAll(e => e.Type <= 0 || FullFandomHiding.HiddenItems.Contains(e.Type));
                    shops[npc] = shop;
                }
                return shops;
            }
        }

        private static int NpcType(string name)
        {
            string inner = name.Replace(" ", "");
            return NPCID.Search.TryGetId(inner, out int id) ? id
                : ModContent.TryFind("CalamityMod", inner, out ModNPC npc) || ModContent.TryFind("CalamityFandom", inner, out npc) ? npc.Type : 0;
        }

        public override void ModifyActiveShop(NPC npc, string shopName, Item[] items)
        {
            if (shopName != NPCShopDatabase.GetShopName(npc.type) || !Shops.TryGetValue(npc.type, out Shop shop))
                return;
            var stock = items.Where(i => i != null && !i.IsAir).ToList();
            var sold = new List<Item>();
            foreach (Entry entry in shop.Items.Where(e => e.When.All(Met)))
            {
                // An item already sold keeps its place in the shop of a Terraria NPC
                Item item = stock.Find(i => i.type == entry.Type) ?? new Item(entry.Type);
                item.shopCustomPrice = (int)entry.Price[entry.Price.Length == 1 || !Main.hardMode ? 0 : NPC.downedMoonlord ? 2 : 1];
                if (!stock.Contains(item))
                    sold.Add(item);
                else if (shop.Whole)
                {
                    stock.Remove(item);
                    sold.Add(item);
                }
            }
            var result = shop.Whole ? sold.Concat(stock.Where(i => (i.ModItem?.Mod is CalamityFandom || IsPylon(i)) && !shop.Items.Any(e => e.Type == i.type))).ToList() : stock.Concat(sold).ToList();
            for (int slot = 0; slot < items.Length; slot++)
                items[slot] = slot < result.Count ? result[slot] : null;
        }

        private static bool IsPylon(Item item) => item.createTile >= 0 && TileID.Sets.CountsAsPylon.Contains(item.createTile);

        private static bool Met(string condition)
        {
            Player player = Main.LocalPlayer;
            if (condition.StartsWith("has:"))
                return condition[4..].Split(';').Any(name => player.HasItem(WikiRecipes.ResolveItem(name)));
            if (condition.StartsWith("npc:"))
                return NPC.AnyNPCs(NpcType(condition[4..]));
            return condition switch
            {
                "Hardmode" => Main.hardMode,
                "Expert" => Main.expertMode,
                "FullMoon" => Main.GetMoonPhase() == Terraria.Enums.MoonPhase.Full,
                "Revengeance" => CalamityWorld.revenge,
                "Death" => CalamityWorld.death,
                "Corruption" => !WorldGen.crimson || Main.drunkWorld,
                "Crimson" => WorldGen.crimson || Main.drunkWorld,
                "Orb" => WorldGen.shadowOrbSmashed,
                "Hallow" => player.ZoneHallow,
                "Eye" => NPC.downedBoss1,
                "BossTwo" => NPC.downedBoss2,
                "Skeletron" => NPC.downedBoss3,
                "QueenBee" => NPC.downedQueenBee,
                "AnyMech" => NPC.downedMechBossAny,
                "AllMechs" => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3,
                "Plantera" => NPC.downedPlantBoss,
                "Golem" => NPC.downedGolemBoss,
                "Fishron" => NPC.downedFishron,
                "FrostMoon" => NPC.downedChristmasIceQueen && NPC.downedChristmasTree && NPC.downedChristmasSantank,
                "Pirates" => NPC.downedPirates,
                "MoonLord" => NPC.downedMoonlord,
                "HiveMind" => DownedBossSystem.downedHiveMind,
                "Perforators" => DownedBossSystem.downedPerforator,
                "SlimeGod" => DownedBossSystem.downedSlimeGod,
                "AcidRain" => DownedBossSystem.downedEoCAcidRain,
                "Calamitas" => DownedBossSystem.downedCalamitasClone,
                "Providence" => DownedBossSystem.downedProvidence,
                "Polterghast" => DownedBossSystem.downedPolterghast,
                "DevourerOfGods" => DownedBossSystem.downedDoG,
                "Yharon" => DownedBossSystem.downedYharon,
                "Stealth" => player.Calamity().rogueStealthMax > 0f && player.Calamity().wearingRogueArmor,
                "Wings" => player.wingTimeMax > 0,
                _ => throw new ArgumentException($"shops.json: unknown condition {condition}")
            };
        }

        private static void Check(SelfTest test)
        {
            test.Expect(Shops.Count == 20 && missing.Count == 0, $"boutiques : {Shops.Count} PNJ (20), introuvables : {string.Join(", ", missing)}");
            foreach (Entry entry in Shops.Values.SelectMany(s => s.Items))
                foreach (string condition in entry.When)
                    Met(condition); // throws on an unknown condition

            (bool eye, bool hard, bool moon, bool golem) = (NPC.downedBoss1, Main.hardMode, NPC.downedMoonlord, NPC.downedGolemBoss);
            try
            {
                (NPC.downedBoss1, Main.hardMode, NPC.downedMoonlord, NPC.downedGolemBoss) = (true, true, false, false);
                Item[] merchant = Open(NPCID.Merchant);
                Item archery = merchant.FirstOrDefault(i => i?.type == ItemID.ArcheryPotion);
                test.Expect(archery?.shopCustomPrice == Item.buyPrice(gold: 4), $"boutiques : Archery Potion du Merchant à {archery?.shopCustomPrice} (4 or en Hardmode)");
                Item[] bandit = Open(NpcType("Bandit"));
                test.Expect(bandit[0]?.Name == "Cinquedea" && bandit[0].shopCustomPrice == Item.buyPrice(gold: 9) && bandit.Any(i => i?.type == ItemID.NightOwlPotion) && bandit.Any(i => i?.type == ItemID.TeleportationPylonPurity)
                    && !bandit.Any(i => i?.ModItem?.Name is "MomentumCapacitor" or "EtherealExtorter"), $"boutiques : Bandit : {string.Join(", ", bandit.Where(i => i != null).Select(i => i.Name))}");
            }
            finally
            {
                (NPC.downedBoss1, Main.hardMode, NPC.downedMoonlord, NPC.downedGolemBoss) = (eye, hard, moon, golem);
            }
        }

        private static Item[] Open(int type)
        {
            var items = new Item[Chest.maxItems];
            var npc = new NPC();
            npc.SetDefaults(type);
            string name = NPCShopDatabase.GetShopName(type);
            NPCShopDatabase.TryGetNPCShop(name, out AbstractNPCShop shop);
            shop.FillShop(items, npc, out _);
            items[^1] = new Item(ItemID.TeleportationPylonPurity); // sold when the NPC is happy
            ModContent.GetInstance<WikiShops>().ModifyActiveShop(npc, name, items);
            return items;
        }
    }
}
