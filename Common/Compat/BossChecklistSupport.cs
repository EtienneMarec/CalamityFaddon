using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Modes;
using CalamityFandom.Content.NPCs.Acidsighter;
using CalamityFandom.Content.NPCs.AstrageldonSlime;
using CalamityFandom.Content.NPCs.Bizhaarim;
using CalamityFandom.Content.NPCs.Carcinogen;
using CalamityFandom.Content.NPCs.CeasingVoid;
using CalamityFandom.Content.NPCs.Cumulomenace;
using CalamityFandom.Content.NPCs.Derellect;
using CalamityFandom.Content.NPCs.DestroyerofSanity;
using CalamityFandom.Content.NPCs.Empyreon;
using CalamityFandom.Content.NPCs.Exodygen;
using CalamityFandom.Content.NPCs.ForbiddenLantern;
using CalamityFandom.Content.NPCs.Garon;
using CalamityFandom.Content.NPCs.Goozma;
using CalamityFandom.Content.NPCs.GrandThunderCnidrion;
using CalamityFandom.Content.NPCs.Hydrogen;
using CalamityFandom.Content.NPCs.Hypnos;
using CalamityFandom.Content.NPCs.Inventors;
using CalamityFandom.Content.NPCs.Ionogen;
using CalamityFandom.Content.NPCs.MirageMallah;
using CalamityFandom.Content.NPCs.Olistene;
using CalamityFandom.Content.NPCs.Oxygen;
using CalamityFandom.Content.NPCs.Pandora;
using CalamityFandom.Content.NPCs.Pathogen;
using CalamityFandom.Content.NPCs.Phytogen;
using CalamityFandom.Content.NPCs.Polyphemalus;
using CalamityFandom.Content.NPCs.Profusion;
using CalamityFandom.Content.NPCs.Pyrogen;
using CalamityFandom.Content.NPCs.Scramodogen;
using CalamityFandom.Content.NPCs.Sigmund;
using CalamityFandom.Content.NPCs.SkyAbyss;
using CalamityFandom.Content.NPCs.StarbornMoth;
using CalamityFandom.Content.NPCs.SupremeCryogen;
using CalamityFandom.Content.NPCs.TheCauldron;
using CalamityFandom.Content.NPCs.Umbrus;
using CalamityFandom.Content.NPCs.UnstableCalamity;
using CalamityFandom.Content.NPCs.Vehemence;
using CalamityFandom.Content.NPCs.WallofBronze;
using CalamityFandom.Content.NPCs.WulfrumExcavator;
using CalamityFandom.Content.NPCs.Xeroc;
using CalamityFandom.Content.NPCs.Yaldxoroath;
using CalamityFandom.Content.NPCs.YharimWorm;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Compat
{
    /// <summary>
    /// The bosses of the mod in the Boss Checklist mod, when it is installed (Guide: Mod progression.txt recommends it). Order
    /// of the Challenges page, on the scale Calamity uses for its own bosses (Skeletron 6, Plantera 12, Moon Lord 18,
    /// Supreme Calamitas 23). A boss whose summoning item only exists in Calamity++ is hidden in Full Fandom.
    /// </summary>
    public class BossChecklistSupport : ModSystem
    {
        /// <summary>Key of the texts (BossChecklist.[Key]), place, defeated, NPCs, summoning items ("Mod/Name").</summary>
        public record Entry(string Key, float Order, Func<bool> Downed, string[] Npcs, string[] Items, bool MiniBoss = false);

        private static string[] L(params string[] names) => names;

        /// <summary>No flag of its own: killed at least once in this world.</summary>
        private static Func<bool> Killed(string npc) => () => ModContent.TryFind("CalamityFandom", npc, out ModNPC found)
            && Main.BestiaryTracker.Kills.GetKillCount(ContentSamples.NpcsByNetId[found.Type]) > 0;

        public static readonly Entry[] Entries =
        {
            // Before Hardmode
            new("Inventors", 0.1f, () => InventorsDowned.Downed, L("JohnWulfrum", "JaneWulfrum"), L("CalamityFandom/WulfrumSignalTransmitter", "CalamityMod/DraedonPowerCell")),
            new("WulfrumExcavator", 0.2f, () => ExcavatorSystem.Downed, L("WulfrumExcavatorHead", "WulfrumExcavatorBody"), L()),
            new("TheCalamity", 0.5f, () => TheCalamitySystem.Downed, L("TheCalamity"), L("CalamityMod/LoreAwakening")),
            new("GrandThunderCnidrion", 1.59f, () => ThunderCnidrionSystem.Downed, L("GrandThunderCnidrion"), L("CalamityMod/DesertMedallion")),
            new("Acidsighter", 2.66f, () => AcidsighterSystem.Downed, L("Acidsighter"), L("CalamityFandom/PoisonedSclera")),
            new("Goozma", 6.65f, () => GoozmaSystem.Downed, L("GoozmaBoss"), L("CalamityMod/OverloadedSludge", "CalamityFandom/TarGar")),
            new("DestroyerofSanity", 6.9f, () => SanitySystem.Downed, L("DestroyerofSanity"), L("CalamityFandom/FleshlyHorn")),
            // Hardmode
            new("Cumulomenace", 8.4f, () => CumulomenaceSystem.Downed, L("Cumulomenace"), L("CalamityFandom/PuffyAbomination")),
            new("Pyrogen", 8.51f, () => PyrogenSystem.Downed, L("Pyrogen"), L("CalamityMod/CryoKey")),
            new("Ionogen", 8.52f, () => IonogenSystem.Downed, L("Ionogen"), L()),
            new("Phytogen", 8.53f, () => PhytogenSystem.Downed, L("Phytogen"), L()),
            new("Oxygen", 8.54f, () => OxygenSystem.Downed, L("Oxygen"), L()),
            new("Pathogen", 8.55f, () => PathogenSystem.Downed, L("Pathogen"), L()),
            new("Scramodogen", 8.56f, () => ScramodogenSystem.Downed, L("Scramodogen"), L("CalamityMod/CryoKey")),
            new("Carcinogen", 8.57f, () => CarcinogenSystem.Downed, L("Carcinogen"), L()),
            new("Hydrogen", 8.58f, () => HydrogenSystem.Downed, L("Hydrogen"), L()),
            new("Olistene", 8.7f, () => OlisteneSystem.Downed, L("Olistene"), L("CalamityMod/RottingEyeball")),
            new("Pandora", 11.64f, () => PandoraSystem.Downed, L("Pandora"), L("Terraria/SkeletronMask", "CalamityMod/AshenChest")),
            new("TheForbiddenLantern", 11.65f, () => LanternSystem.Downed, L("TheForbiddenLantern"), L("CalamityFandom/LanternShard")),
            new("TheDerellect", 11.8f, () => DerellectSystem.Downed, L("TheDerellect"), L("Terraria/MechanicalWorm", "CalamityMod/BloodyVein")),
            new("Polyphemalus", 12.05f, () => PolyphemalusSystem.Downed, L("Polyphemalus"), L("CalamityFandom/FusedEye")),
            new("AstrageldonSlime", 12.802f, () => AstrageldonSystem.Downed, L("AstrageldonSlime"), L("CalamityMod/AstralChunk")),
            new("TheCauldron", 12.804f, () => CauldronSystem.Downed, L("TheCauldron"), L("CalamityFandom/BurningBrand")),
            new("MirageMallah", 13.5f, () => MirageMallahSystem.Downed, L("MirageMallah"), L("CalamityFandom/CanopicJar")),
            // Godseeker Mode
            new("UnstableCalamity", 18.1f, () => UnstableCalamitySystem.Downed, L("UnstableCalamity"), L("CalamityMod/LoreAwakening")),
            new("YharimWorm", 18.2f, () => YharimWormSystem.Downed, L("YharimWormHead", "YharimWormBody"), L("Terraria/Worm")),
            new("SupremeCryogen", 18.65f, () => SupremeCryogenSystem.Downed, L("SupremeCryogen"), L("CalamityMod/CryoKey")),
            new("CeasingVoid", 19.63f, () => CeasingVoidSystem.Downed, L("CeasingVoid"), L("CalamityFandom/KosFragment")),
            new("Sigmund", 19.64f, () => SigmundSystem.Downed, L("Sigmund"), L("CalamityFandom/KosFragment")),
            new("StarbornMoth", 20.1f, () => StarbornMothSystem.Downed, L("StarbornMoth"), L("CalamityFandom/CelestialGeode")),
            new("DistortionEssenceSphere", 20.11f, Killed("DistortionEssenceSphere"), L("DistortionEssenceSphere"), L("CalamityFandom/CosmicEntangler"), true),
            new("Mechawyrm", 20.12f, Killed("MechawyrmHead"), L("MechawyrmHead", "MechawyrmBody", "MechawyrmTail"), L("CalamityFandom/InterplanetaryWormFood"), true),
            new("Empyreon", 20.13f, () => EmpyreonSystem.Downed, L("Empyreon"), L("CalamityFandom/AstralCommunicator"), true),
            new("Profusion", 20.3f, () => ProfusionSystem.Downed, L("Profusion"), L("CalamityFandom/OddestMushroom")),
            new("Garon", 21.5f, () => GaronSystem.Downed, L("Garon"), L("CalamityFandom/DeliciousWorm")),
            new("TheWallofBronze", 22.5f, () => WallofBronzeSystem.Downed, L("TheWallofBronze"), L("CalamityMod/BloodyVein")),
            new("XP00Hypnos", 22.995f, () => HypnosSystem.Downed, L("XP00Hypnos"), L("CalamityMod/BloodyVein")),
            new("DevilofVehemence", 23.1f, () => VehemenceSystem.Downed, L("DevilofVehemence"), L("CalamityFandom/VehementPrayer")),
            // Superbosses
            new("Bizhaarim", 24f, () => BizhaarimSystem.Downed, L("Bizhaarim"), L()),
            new("Esserwyrm", 24.5f, () => EsserwyrmSystem.Downed, L("EsserwyrmHead", "EsserwyrmBody", "EsserwyrmTail"), L()),
            new("Umbrus", 26.1f, () => UmbrusSystem.Downed, L("Umbrus"), L("CalamityMod/Genesis")),
            new("Exodygen", 26.2f, () => ExodygenSystem.Downed, L("Exodygen"), L("CalamityFandom/Eschaton")),
            new("Xeroc", 26.3f, () => XerocSystem.Downed, L("XerocBoss"), L("CalamityMod/Terminus")),
            new("Yaldxoroath", 26.4f, () => YaldSystem.Downed, L("Yaldxoroath"), L("CalamityFandom/NamelessFishofLight")),
        };

        private static int Item(string name)
        {
            string[] parts = name.Split('/');
            if (parts[0] == "Terraria")
                return ItemID.Search.TryGetId(parts[1], out int id) ? id : 0;
            return ModContent.TryFind(name, out ModItem item) ? item.Type : 0;
        }

        /// <summary>Mask and trophy (Content/Items/WikiTrophies.cs), when the boss has them.</summary>
        private static IEnumerable<int> Collectibles(string key)
        {
            string[] names = key switch
            {
                "Inventors" => L("JohnWulfrum", "JaneWulfrum"),
                "AstrageldonSlime" => L("Astrageldon"),
                "TheDerellect" => L("Derellect"),
                "TheWallofBronze" => L("WallofBronze"),
                "XP00Hypnos" => L("Hypnos"),
                _ => L(key),
            };
            return names.SelectMany(n => new[] { Item($"CalamityFandom/{n}Mask"), Item($"CalamityFandom/{n}Trophy") }).Where(t => t > 0);
        }

        private static int Npc(string name) => ModContent.TryFind("CalamityFandom", name, out ModNPC npc) ? npc.Type : 0;

        private static bool Exists(Entry entry) => !FandomMode.IsFull || !entry.Items.Any(i => ItemLoader.GetItem(Item(i)) is ICalamityPlusOnly);

        public static LocalizedText Info(Entry entry) => Language.GetText($"Mods.CalamityFandom.BossChecklist.{entry.Key}");

        private static string Despawn(Entry entry) => $"Mods.CalamityFandom.BossDespawn.{entry.Key}";

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (Entry entry in Entries)
            {
                string lost = string.Join(", ", entry.Npcs.Where(n => Npc(n) <= 0).Concat(entry.Items.Where(i => Item(i) <= 0)));
                test.Expect(lost == "" && Info(entry).Value != Info(entry).Key && !entry.Downed(), $"Boss Checklist, {entry.Key}: NPCs, items and text found, not defeated {lost}");
            }
            test.Expect(Entries.Count(e => Language.Exists(Despawn(e))) == 20, "Boss Checklist: 20 despawn messages");
            // Every boss with a "defeated" flag has its entry
            var flags = Mod.Code.GetTypes().Where(t => t.Namespace?.StartsWith("CalamityFandom.Content.NPCs") == true && t.GetField("Downed")?.IsStatic == true);
            test.Expect(flags.Count() == Entries.Length - 2, $"Boss Checklist: {flags.Count()} bosses with a flag, {Entries.Length - 2} listed");
        });

        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("BossChecklist", out Mod checklist))
                return;
            foreach (Entry entry in Entries)
            {
                List<int> npcs = entry.Npcs.Select(Npc).Where(t => t > 0).ToList();
                // The self-test spawns the worms without a world, where Boss Checklist has no record to fill
                if (npcs.Count == 0 || Debug.SelfTest.Enabled && npcs.Count > 1)
                    continue;
                var extra = new Dictionary<string, object>
                {
                    ["displayName"] = entry.Key == "Inventors" ? Language.GetText("Mods.CalamityFandom.BossChecklist.InventorsName") : ModContent.GetModNPC(npcs[0]).DisplayName,
                    ["spawnInfo"] = Info(entry),
                    ["spawnItems"] = entry.Items.Select(Item).Where(t => t > 0).ToList(),
                    ["availability"] = (Func<bool>)(() => Exists(entry)),
                    ["collectibles"] = Collectibles(entry.Key).ToList(),
                };
                // "If the Boss Checklist Mod is installed, its unique despawn message will be..." (page of the boss)
                if (Language.Exists(Despawn(entry)))
                    extra["despawnMessage"] = Language.GetText(Despawn(entry));
                checklist.Call(entry.MiniBoss ? "LogMiniBoss" : "LogBoss", Mod, entry.Key, entry.Order, entry.Downed, npcs, extra);
            }
        }
    }
}
