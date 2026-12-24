using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.NPCs;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.World;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Writes the real values of every item and NPC of this mod and of Calamity during the self-test, once every change has
    /// been applied: tools/check_infoboxes.py compares them with the infoboxes of the wiki.
    /// </summary>
    public class ContentDump : ModSystem
    {
        public override void Load() => SelfTest.ExtraChecks.Add(_ => Write());

        private static void Write()
        {
            string folder = Environment.GetEnvironmentVariable("CALFANDOM_DUMP");
            if (string.IsNullOrEmpty(folder))
                return;
            var items = new List<object>();
            foreach (ModItem mod in ModContent.GetContent<ModItem>().Where(i => Ours(i.Mod.Name)))
            {
                Item i = ContentSamples.ItemsByType[mod.Type];
                items.Add(new
                {
                    mod = mod.Mod.Name, cls = mod.Name, name = i.Name, i.damage, use = i.useAnimation, i.useTime, i.reuseDelay, knockback = i.knockBack,
                    crit = Crit(i), velocity = i.shootSpeed, i.mana, i.defense, rare = WikiRarity(i.rare), i.value, stack = i.maxStack,
                    i.pick, axe = i.axe * 5, i.hammer, i.consumable, i.accessory, hidden = Modes.FullFandomHiding.HiddenItems.Contains(i.type), type = i.DamageType?.Name,
                    tooltip = Tooltip(i),
                    auto = i.autoReuse, i.channel, buff = i.buffType > 0 ? Lang.GetBuffName(i.buffType) : null, i.buffTime, i.tileBoost, i.bait, fish = i.fishingPole, heal = i.healLife, i.healMana,
                    place = i.createTile >= 0 || i.createWall >= 0, minPick = TileLoader.GetTile(i.createTile)?.MinPick ?? 0, research = i.ResearchUnlockCount,
                    reach = i.shoot > 0 ? ProjectileID.Sets.YoyosMaximumRange[i.shoot] / 16 : 0, spin = i.shoot > 0 ? ProjectileID.Sets.YoyosLifeTimeMultiplier[i.shoot] : 0
                });
            }

            var npcs = new List<object>();
            bool revenge = CalamityWorld.revenge, death = CalamityWorld.death;
            int gameMode = Main.GameMode;
            try
            {
                foreach (ModNPC mod in ModContent.GetContent<ModNPC>().Where(n => Ours(n.Mod.Name)))
                {
                    var life = new List<int>();
                    var damage = new List<int>();
                    NPC npc = null;
                    double coins = 0;
                    // Normal, Expert, Revengeance, Death: the order of {{dv}}
                    for (int level = 0; level < 4; level++)
                    {
                        Main.GameMode = level == 0 ? GameModeID.Normal : GameModeID.Expert;
                        CalamityWorld.revenge = level >= 2;
                        CalamityWorld.death = level == 3;
                        npc = new NPC();
                        npc.SetDefaults(mod.Type, new NPCSpawnParams
                        {
                            gameModeData = Main.GameModeInfo,
                            playerCountForMultiplayerDifficultyOverride = 1
                        });
                        life.Add(npc.lifeMax);
                        if (level == 0) // coins set by the class, before the x1.5 Calamity gives to every NPC
                            coins = Math.Round(npc.value / 1.5);
                        damage.Add(npc.damage);
                    }
                    npcs.Add(new
                    {
                        mod = mod.Mod.Name, cls = mod.Name, name = npc.TypeName, life, damage, npc.defense, value = npc.value, coins,
                        kbResist = npc.knockBackResist, npc.boss, dr = npc.Calamity().DR,
                        immune = Enumerable.Range(1, BuffLoader.BuffCount - 1).Where(b => npc.buffImmune[b]).Select(Lang.GetBuffName).ToArray()
                    });
                }
            }
            finally
            {
                Main.GameMode = gameMode;
                CalamityWorld.revenge = revenge;
                CalamityWorld.death = death;
            }
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, $"ingame_{FandomMode.Current}.json"), JsonSerializer.Serialize(new { items, npcs, stages = WikiStages.Export(), projectiles = WikiProjectileDamage.Export() }));
            File.WriteAllText(Path.Combine(folder, $"ingame_sources_{FandomMode.Current}.json"), JsonSerializer.Serialize(Sources()));
        }

        /// <summary>Where every item comes from: recipes, drops of NPCs and of bags, shops, Shimmer, tiles (tools/check_sources.py).</summary>
        private static object Sources()
        {
            var drops = new List<object>();
            for (int npc = NPCID.NegativeIDCount + 1; npc < NPCLoader.NPCCount; npc++)
                if (npc != 0)
                    drops.Add(new { from = "npc", id = NpcKey(npc), name = Lang.GetNPCNameValue(npc), items = Drops(Main.ItemDropsDB.GetRulesForNPCID(npc, false)), rates = Rates(Main.ItemDropsDB.GetRulesForNPCID(npc, false)) });
            drops.Add(new { from = "npc", id = "every NPC", items = Drops(new GlobalLoot(Main.ItemDropsDB).Get()), rates = Rates(new GlobalLoot(Main.ItemDropsDB).Get()) });
            for (int item = 1; item < ItemLoader.ItemCount; item++)
                if (Main.ItemDropsDB.GetRulesForItemID(item) is { Count: > 0 } rules)
                    drops.Add(new { from = "item", id = ItemKey(item), items = Drops(rules), rates = Rates(rules) });

            return new
            {
                names = Enumerable.Range(1, ItemLoader.ItemCount - 1).ToDictionary(ItemKey, i => Lang.GetItemNameValue(i)),
                hidden = Modes.FullFandomHiding.HiddenItems.Select(ItemKey),
                recipes = Main.recipe.Take(Recipe.numRecipes).Where(r => !r.Disabled).Select(r => new
                {
                    result = ItemKey(r.createItem.type), r.createItem.stack, mod = r.Mod?.Name,
                    needs = r.requiredItem.Select(i => new { item = ItemKey(i.type), i.stack }),
                    groups = r.acceptedGroups.Select(g => RecipeGroup.recipeGroups[g].ValidItems.Select(ItemKey)),
                    tiles = r.requiredTile.Select(TileKey)
                }),
                drops,
                rerated = WikiLoot.Rerated,
                // Crafting stations: tile -> items that place it, or another tile that counts as it
                stations = Enumerable.Range(1, ItemLoader.ItemCount - 1).Where(i => ContentSamples.ItemsByType[i].createTile >= 0)
                    .SelectMany(i => (TileLoader.GetTile(ContentSamples.ItemsByType[i].createTile)?.AdjTiles ?? Array.Empty<int>())
                        .Append(ContentSamples.ItemsByType[i].createTile).Distinct().Select(tile => (tile, item: i)))
                    .GroupBy(p => p.tile).ToDictionary(g => TileKey(g.Key), g => g.Select(p => ItemKey(p.item))),
                shops = NPCShopDatabase.AllShops.Select(s => new
                {
                    npc = NpcKey(s.NpcType),
                    items = s.ActiveEntries.Select(e => ItemKey(e.Item.type)).Concat(WikiShops.Sold.Where(e => e.npc == s.NpcType).Select(e => ItemKey(e.item))).Distinct(),
                    prices = s.ActiveEntries.Where(e => e.Item.shopSpecialCurrency < 0).GroupBy(e => ItemKey(e.Item.type)).ToDictionary(g => g.Key, g => g.First().Item.shopCustomPrice ?? g.First().Item.value)
                }),
                shimmer = Enumerable.Range(1, ItemLoader.ItemCount - 1).Where(i => ItemID.Sets.ShimmerTransformToItem[i] > 0)
                    .Select(i => new { item = ItemKey(i), result = ItemKey(ItemID.Sets.ShimmerTransformToItem[i]) })
            };
        }

        private static IEnumerable<string> Drops(List<IItemDropRule> rules) => DropRates(rules).Select(d => ItemKey(d.itemId)).Distinct().ToList();

        /// <summary>Item, quantity, chance, conditions and difficulty of every drop, in Normal then in Expert (tools/check_drops.py).</summary>
        private static List<object> Rates(List<IItemDropRule> rules)
        {
            int gameMode = Main.GameMode;
            var rates = new List<object>();
            try
            {
                foreach (int mode in new[] { GameModeID.Normal, GameModeID.Expert })
                {
                    Main.GameMode = mode;
                    rates.AddRange(DropRates(rules).Select(d => new object[]
                    {
                        ItemKey(d.itemId), d.stackMin, d.stackMax, Math.Round(d.dropRate, 5),
                        d.conditions?.Select(c => $"{c.GetType().Name}: {Description(c)}").ToArray() ?? Array.Empty<string>(),
                        mode == GameModeID.Expert ? "expert" : "normal"
                    }));
                }
            }
            finally
            {
                Main.GameMode = gameMode;
            }
            return rates;
        }

        private static string Description(IItemDropRuleCondition condition)
        {
            try
            {
                return condition.GetConditionDescription();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static List<DropRateInfo> DropRates(List<IItemDropRule> rules)
        {
            var found = new List<DropRateInfo>();
            foreach (IItemDropRule rule in rules)
                rule.ReportDroprates(found, new DropRateInfoChainFeed(1f));
            return found;
        }

        private static string ItemKey(int type) => type < ItemID.Count ? "Terraria/" + ItemID.Search.GetName(type) : ItemLoader.GetItem(type).FullName;
        private static string NpcKey(int type) => type < NPCID.Count ? "Terraria/" + NPCID.Search.GetName(type) : NPCLoader.GetNPC(type).FullName;
        private static string TileKey(int type) => type < TileID.Count ? "Terraria/" + TileID.Search.GetName(type) : TileLoader.GetTile(type).FullName;

        /// <summary>
        /// The description lines of an item, once Calamity and this mod have changed them (tools/check_tooltips.py). The other mods
        /// are left out: some need the screen. A change that needs a real player is skipped.
        /// </summary>
        private static List<string> Tooltip(Item item)
        {
            var lines = new List<TooltipLine> { Vanilla("ItemName", item.Name) };
            for (int n = 0; n < item.ToolTip.Lines; n++)
                lines.Add(Vanilla("Tooltip" + n, item.ToolTip.GetLine(n)));
            Try(() => item.ModItem.ModifyTooltips(lines));
            foreach (GlobalItem global in item.Globals)
                if (Ours(global.Mod.Name))
                    Try(() => global.ModifyTooltips(item, lines));
            return lines.Where(l => l.Visible && l.Name != "ItemName").Select(l => l.Text).ToList();

            // The constructor of Terraria's own lines is internal
            static TooltipLine Vanilla(string name, string text) => (TooltipLine)Activator.CreateInstance(typeof(TooltipLine),
                BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { name, text }, null);

            static void Try(Action change)
            {
                try
                {
                    change();
                }
                catch (Exception)
                {
                }
            }
        }

        /// <summary>Critical strike chance shown in the tooltip without any equipment, the base 4% included.</summary>
        private static float Crit(Item item)
        {
            try
            {
                float crit = item.crit + 4;
                ItemLoader.ModifyWeaponCrit(item, Main.LocalPlayer, ref crit);
                return crit;
            }
            catch (Exception)
            {
                return item.crit + 4; // needs a real player
            }
        }

        /// <summary>Number of the rarity on the wiki (12 to 17: Calamity's rarities, whose real number depends on the loading order).</summary>
        private static int WikiRarity(int rare)
        {
            for (int wiki = 12; wiki <= 17; wiki++)
                if (WikiData.WikiStats.ResolveRarity(wiki) == rare)
                    return wiki;
            return rare;
        }

        private static bool Ours(string mod) => mod is "CalamityFandom" or "CalamityMod";
    }
}
