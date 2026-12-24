using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Content.Items.Accessories;
using CalamityFandom.Content.Legacy.NPCs.TownNPCs;
using CalamityFandom.Content.NPCs.Derellect;
using CalamityFandom.Content.NPCs.Hydrogen;
using CalamityFandom.Content.NPCs.Polyphemalus;
using CalamityFandom.Content.NPCs.Snowman;
using CalamityFandom.Content.NPCs.TheGeneral;
using CalamityMod;
using CalamityMod.NPCs.AstrumDeus;
using CalamityMod.NPCs.ExoMechs;
using CalamityMod.NPCs.ExoMechs.Apollo;
using CalamityMod.NPCs.ExoMechs.Ares;
using CalamityMod.NPCs.ExoMechs.Thanatos;
using CalamityMod.NPCs.TownNPCs;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Lines of the "Quotes" sections that town NPCs did not say (WikiData/town_quotes.json). One chat out of four uses one of
    /// the lines whose condition is met; the others keep the dialogue of the NPC.
    /// </summary>
    public class WikiTownLines : GlobalNPC
    {
        private class TownLine
        {
            public string When { get; set; }
            public string Text { get; set; }
            public bool Full { get; set; }
        }

        private class TownFile
        {
            public Dictionary<string, TownLine[]> Npcs { get; set; }
        }

        private static readonly Dictionary<int, TownLine[]> byType = new();

        /// <summary>The conditions of the data file; they also give the name shown in the line, or an empty text.</summary>
        private static readonly Dictionary<string, Func<NPC, Player, string>> conditions = new()
        {
            ["NameLaura"] = (npc, _) => npc.GivenName == "Laura" ? "" : null,
            ["NameJames"] = (npc, _) => npc.GivenName == "James" ? "" : null,
            ["Homeless"] = (npc, _) => npc.homeless ? "" : null,
            ["BloodMoon"] = (_, _) => Main.bloodMoon ? "" : null,
            ["ScrapBoss"] = (_, _) => (NPC.downedPlantBoss || DownedBossSystem.downedCalamitasClone || DerellectSystem.Downed) && !PolyphemalusSystem.Downed ? "" : null,
            ["Hydrogen"] = (_, _) => HydrogenSystem.Downed ? "" : null,
            ["SpysLootbox"] = (_, player) => Enumerable.Range(3, 7).Any(i => player.armor[i].type == ModContent.ItemType<SpysLootbox>()) ? "" : null,
            ["RaggedyPlush"] = (_, player) => player.HasItem(ModContent.ItemType<RaggedyPlush>()) ? "" : null,
            ["Snowman"] = (_, _) => NameOf(ModContent.NPCType<Snowman>()),
            ["BrimstoneWitch"] = (_, _) => NameOf(ModContent.NPCType<BrimstoneWitch>()),
            ["DrunkPrincess"] = (_, _) => NameOf(ModContent.NPCType<DrunkPrincess>()),
            ["Draedon"] = (_, _) => NameOf(ModContent.NPCType<Draedon>()),
            ["Angler"] = (_, _) => NameOf(NPCID.Angler),
            ["Cyborg"] = (_, _) => NameOf(NPCID.Cyborg),
            ["Invasion"] = (_, _) => Main.invasionType > 0 ? "" : null,
            ["OldOnesArmy"] = (_, _) => DD2Event.Ongoing ? "" : null,
            ["AstralDeus"] = (_, _) => NameOf(ModContent.NPCType<AstrumDeusHead>()),
            ["Alcohol"] = (_, player) => player.HasBuff(BuffID.Tipsy) || player.Calamity().alcoholPoisonLevel > 0 ? "" : null,
            ["SignusDefeated"] = (_, _) => DownedBossSystem.downedSignus ? "" : null,
            // Draedon stays for a while after the fight
            ["DraedonAlone"] = (_, _) => DownedBossSystem.downedExoMechs && !NPC.AnyNPCs(ModContent.NPCType<ThanatosHead>()) && !NPC.AnyNPCs(ModContent.NPCType<AresBody>())
                && !NPC.AnyNPCs(ModContent.NPCType<Apollo>()) ? NameOf(ModContent.NPCType<Draedon>()) : null,
            // The worlds that start with another NPC than the Guide
            ["NoGuide"] = (_, _) => (Main.drunkWorld || Main.getGoodWorld || Main.tenthAnniversaryWorld || Main.notTheBeesWorld) && !NPC.AnyNPCs(NPCID.Guide) ? "" : null,
            ["NotConstant"] = (_, _) => !Main.dontStarveWorld ? "" : null,
            ["NameAries"] = (_, player) => player.name is "Aries" or "kkpro" ? "" : null
        };

        private static string NameOf(int type)
        {
            int index = NPC.FindFirstNPC(type);
            return index < 0 ? null : Main.npc[index].GivenOrTypeName;
        }

        public override void SetStaticDefaults()
        {
            TownFile file = JsonSerializer.Deserialize<TownFile>(Mod.GetFileBytes("WikiData/town_quotes.json"), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            List<string> wrong = new();
            foreach ((string name, TownLine[] lines) in file.Npcs)
            {
                if (ModContent.TryFind(name, out ModNPC npc))
                    byType[npc.Type] = lines.Where(l => FandomMode.IsFull || !l.Full).ToArray();
                else
                    wrong.Add(name);
                wrong.AddRange(lines.Where(l => !conditions.ContainsKey(l.When)).Select(l => l.When));
            }
            SelfTest.ExtraChecks.Add(test =>
            {
                test.Expect(wrong.Count == 0, $"répliques des PNJ de ville : PNJ et conditions connus ({string.Join(", ", wrong)})");
                bool blood = Main.bloodMoon;
                Main.bloodMoon = true;
                NPC seaKing = new();
                seaKing.SetDefaults(ModContent.NPCType<SeaKing>());
                bool says = Ready(seaKing, Main.player[Main.maxPlayers]).Any(t => t.StartsWith("I'm never keen"));
                Main.bloodMoon = blood;
                NPC general = new();
                general.SetDefaults(ModContent.NPCType<TheGeneral>());
                test.Expect(Ready(general, Main.player[Main.maxPlayers]).Count > 0, "répliques des PNJ de ville : The General");
                test.Expect(says == FandomMode.IsFull, "répliques des PNJ de ville : Sea King pendant une Blood Moon (Full Fandom)");
            });
        }

        public override void Unload() => byType.Clear();

        private static List<string> Ready(NPC npc, Player player) => byType.TryGetValue(npc.type, out TownLine[] lines)
            ? lines.Select(l => (l.Text, name: conditions[l.When](npc, player))).Where(l => l.name != null).Select(l => string.Format(l.Text, l.name)).ToList()
            : new List<string>();

        public override void GetChat(NPC npc, ref string chat)
        {
            List<string> lines = Ready(npc, Main.LocalPlayer);
            if (lines.Count > 0 && Main.rand.NextBool(4))
                chat = Main.rand.Next(lines);
        }
    }
}
