using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.NPCs.Garon;
using CalamityFandom.Content.NPCs.Hypnos;
using CalamityFandom.Content.NPCs.Umbrus;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Lines that the "Quotes" sections of the boss pages give and that the bosses did not say (WikiData/boss_quotes.json):
    /// on arrival, at a share of their life, when they enrage, when a player eats something, on death. The bosses of Calamity
    /// only say them in Full Fandom; silent during the Boss Rush, like the dialogues of Calamity.
    /// </summary>
    public class WikiBossQuotes : ModSystem
    {
        internal class QuoteLine
        {
            public string On { get; set; }
            public string Text { get; set; }
            public float[] At { get; set; }
            public string Item { get; set; }
            internal int ItemType = -1;
        }

        internal class BossLines
        {
            public bool Full { get; set; }
            public string Color { get; set; }
            public QuoteLine[] Lines { get; set; }
            internal Color TextColor => new(Convert.ToInt32(Color[..2], 16), Convert.ToInt32(Color[2..4], 16), Convert.ToInt32(Color[4..], 16));
        }

        private class QuotesFile
        {
            public Dictionary<string, BossLines> Bosses { get; set; }
        }

        internal static readonly Dictionary<int, BossLines> ByType = new();
        private static readonly List<(string text, Color color, int time)> pending = new();

        public override void PostSetupContent()
        {
            QuotesFile file = JsonSerializer.Deserialize<QuotesFile>(Mod.GetFileBytes("WikiData/boss_quotes.json"), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            List<string> unknown = new();
            foreach ((string name, BossLines boss) in file.Bosses)
            {
                if (!ModContent.TryFind(name, out ModNPC npc))
                    unknown.Add(name);
                else if (!boss.Full || FandomMode.IsFull)
                    ByType[npc.Type] = boss;
            }
            SelfTest.ExtraChecks.Add(test =>
            {
                test.Expect(unknown.Count == 0 && ByType.Count == (FandomMode.IsFull ? file.Bosses.Count : file.Bosses.Values.Count(b => !b.Full)),
                    $"répliques des boss : {ByType.Count} boss ({string.Join(", ", unknown)})");
                string[] missing = ByType.Values.SelectMany(b => b.Lines).Where(l => l.Item != null && l.ItemType <= 0).Select(l => l.Item).Distinct().ToArray();
                test.Expect(missing.Length == 0, $"répliques des boss : objets trouvés ({string.Join(", ", missing)})");
                test.Expect(Due(ByType[ModContent.NPCType<Garon>()], 1f, 0.5f, 0).Count() == 2, "répliques des boss : Garon à 55 % (deux répliques, pas celles d'avant)");
                int[] silent = ByType.Keys.Where(t => !ContentSamples.NpcsByNetId[t].TryGetGlobalNPC(out WikiBossQuotesNPC _)).ToArray();
                test.Expect(silent.Length == 0, $"répliques des boss : suivies sur chaque boss ({string.Join(", ", silent.Select(Lang.GetNPCNameValue))})");
            });
        }

        public override void PostAddRecipes()
        {
            foreach (QuoteLine line in ByType.Values.SelectMany(b => b.Lines).Where(l => l.Item != null))
                line.ItemType = WikiRecipes.ResolveItem(line.Item);
        }

        public override void Unload()
        {
            ByType.Clear();
            pending.Clear();
        }

        public override void OnWorldUnload() => pending.Clear();

        internal static int Difficulty => CalamityWorld.death ? 3 : CalamityWorld.revenge ? 2 : Main.expertMode ? 1 : 0;

        /// <summary>Lines of the lowest threshold crossed between two life ratios: a big hit does not play all the ones above.</summary>
        internal static IEnumerable<QuoteLine> Due(BossLines boss, float before, float now, int difficulty)
        {
            QuoteLine[] crossed = boss.Lines.Where(l => l.On == "life" && before * 100f > l.At[difficulty] && now * 100f <= l.At[difficulty]).ToArray();
            return crossed.Where(l => l.At[difficulty] == crossed.Min(c => c.At[difficulty]));
        }

        /// <summary>Queues lines one after the other, 3 seconds apart (server or single player).</summary>
        internal static void Say(BossLines boss, IEnumerable<QuoteLine> lines)
        {
            int delay = 1;
            foreach (QuoteLine line in lines)
            {
                pending.Add((line.Text, boss.TextColor, delay));
                delay += 180;
            }
        }

        public override void PostUpdateWorld()
        {
            for (int i = 0; i < pending.Count; i++)
            {
                (string text, Color color, int time) = pending[i];
                pending[i] = (text, color, time - 1);
                if (time <= 1)
                    WikiMessages.Say(text, color);
            }
            pending.RemoveAll(p => p.time <= 0);
        }
    }

    public class WikiBossQuotesNPC : GlobalNPC
    {
        private const int EnrageCooldown = 1800;
        private float lastLife = 1f;
        private int age, enrageWait;
        private bool wasEnraged;
        private readonly HashSet<WikiBossQuotes.QuoteLine> eaten = new();

        public override bool InstancePerEntity => true;

        // The types are only known after PostSetupContent: every boss gets an instance
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && entity.boss;

        private static bool Enraged(NPC npc) => npc.ModNPC switch
        {
            Garon garon => garon.Enraged,
            Umbrus umbrus => umbrus.Enraged,
            _ => npc.Calamity().CurrentlyEnraged
        };

        public override void PostAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || BossRushEvent.BossRushActive || !WikiBossQuotes.ByType.TryGetValue(npc.type, out WikiBossQuotes.BossLines boss))
                return;
            age++;
            if (age == 1)
                WikiBossQuotes.Say(boss, boss.Lines.Where(l => l.On == "spawn" || l.On == (npc.ModNPC is XP00Hypnos && HypnosSystem.Downed ? "again" : "first")));
            WikiBossQuotes.Say(boss, boss.Lines.Where(l => l.On == "time" && age == (int)(l.At[0] * 60f)));

            float life = npc.life / (float)npc.lifeMax;
            if (life < lastLife)
            {
                WikiBossQuotes.Say(boss, WikiBossQuotes.Due(boss, lastLife, life, WikiBossQuotes.Difficulty));
                lastLife = life; // never goes back up: a line is said once
            }

            bool enraged = Enraged(npc);
            enrageWait--;
            if (enraged && !wasEnraged && enrageWait <= 0)
            {
                WikiBossQuotes.Say(boss, boss.Lines.Where(l => l.On == "enrage"));
                enrageWait = EnrageCooldown;
            }
            wasEnraged = enraged;

            foreach (WikiBossQuotes.QuoteLine line in boss.Lines)
                if (line.On == "item" && line.ItemType > 0 && !eaten.Contains(line))
                    foreach (Player player in Main.ActivePlayers)
                        if (player.itemAnimation > 0 && player.HeldItem.type == line.ItemType && eaten.Add(line))
                            WikiBossQuotes.Say(boss, new[] { line });
        }

        public override void OnKill(NPC npc)
        {
            // A tamed boss was not beaten
            if (!BossRushEvent.BossRushActive && !TamingSystem.TamingNow && WikiBossQuotes.ByType.TryGetValue(npc.type, out WikiBossQuotes.BossLines boss))
                WikiBossQuotes.Say(boss, boss.Lines.Where(l => l.On == "death"));
        }
    }
}
