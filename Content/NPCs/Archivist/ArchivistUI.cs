using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace CalamityFandom.Content.NPCs.Archivist
{
    /// <summary>
    /// Wiki: Archivist.txt — the two windows of the Archivist. "Ask": the topics of the page, the answer replaces the
    /// text of the conversation. "Fix": a broken item and its materials become another item after a real time.
    /// [choix] Topics about a boss appear once it is defeated; one repair at a time per player, collected from him.
    /// Only the repairs whose items all exist are listed (the others have no page).
    /// </summary>
    public class ArchivistUI : ModSystem
    {
        public record Repair(string Broken, string Material, int MaterialCount, string Result, int ResultCount, int Seconds);

        public static readonly Repair[] Repairs =
        {
            new("Derelict Brick", "Energy Core", 2, "XO-Tell", 1, 30),
            new("Broken Casing", "Char Matter", 30, "Fusion Fueler", 1, 300),
            new("Rusting Boots", "Effulgent Feather", 10, "Step Enhancer", 1, 180),
            new("Rotten Sample", "Draedon Power Cell", 80, "Cybernetic Mesh", 4, 45),
            new("Infected Armor Plating", "Energy Core", 15, "Energized Nanobots", 1, 20),
            new("Excavator Brain", "Exo Prism", 3, "Advanced Processor", 1, 480),
        };

        public static readonly (string key, Func<bool> known)[] Topics =
        {
            ("Yourself", () => true),
            ("World", () => true),
            ("WulfrumMetal", () => true),
            ("Slimes", () => true),
            ("Elementals", () => true),
            ("DefiledReservoir", () => true),
            ("Scourge", () => DownedBossSystem.downedDesertScourge),
            ("Crabulon", () => DownedBossSystem.downedCrabulon),
            ("Cryogen", () => DownedBossSystem.downedCryogen),
            ("CalamitasClone", () => DownedBossSystem.downedCalamitasClone),
        };

        public static List<(Repair r, int broken, int material, int result)> Available()
            => Repairs.Select(r => (r, WikiRecipes.ResolveItem(r.Broken), WikiRecipes.ResolveItem(r.Material), WikiRecipes.ResolveItem(r.Result)))
                .Where(t => t.Item2 > 0 && t.Item3 > 0 && t.Item4 > 0).ToList();

        private static int npc = -1;
        private static bool fixing;
        private static List<(Repair r, int broken, int material, int result)> cache;

        private static string Text(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Archivist." + key, args);

        public static void Open(int who, bool fix)
        {
            npc = who;
            fixing = fix;
            if (!fix)
                return;
            cache = Available();
            Main.LocalPlayer.SetTalkNPC(-1);
            Main.npcChatText = "";
            Main.playerInventory = true;
        }

        public override void OnWorldUnload() => npc = -1;

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            int type = ModContent.NPCType<Archivist>();
            test.Expect(WikiNames.FindNPCs("Archivist").Contains(type) && ContentSamples.NpcsByNetId[type].townNPC && ContentSamples.NpcsByNetId[type].lifeMax == 7500, "Archivist: found by his page, town NPC, 7,500 HP");
            test.Expect(Available().Any(a => a.broken == ModContent.ItemType<DerelictBrick>() && a.result == ModContent.ItemType<XOTell>()), $"Archivist: {Available().Count} repairs, Derelict Brick -> XO-Tell");
            string lost = string.Join(", ", Topics.SelectMany(t => new[] { "Topics." + t.key, "Dialogue.Ask" + t.key }).Where(k => !Language.Exists("Mods.CalamityFandom.NPCs.Archivist." + k)));
            test.Expect(lost == "", $"Archivist: every topic has its question and answer {lost}");
            NPC him = new();
            him.SetDefaults(type);
            test.Expect(!string.IsNullOrEmpty(him.GetChat()) && !him.GetChat().StartsWith("Mods."), "Archivist: he has something to say");
            lost = string.Join(", ", XOTellPlayer.Milestones.Where(m => !Language.Exists("Mods.CalamityFandom.NPCs.Archivist.Dialogue." + m.line)).Select(m => m.line));
            test.Expect(lost == "" && XOTellUI.Contacts.All(c => c.type() > 0), $"XO-Tell: contacts and messages found {lost}");
        });

        public override void UpdateUI(GameTime gameTime)
        {
            if (npc < 0)
                return;
            Player p = Main.LocalPlayer;
            NPC him = Main.npc[npc];
            bool open = him.active && him.type == ModContent.NPCType<Archivist>() && !p.dead
                && (fixing ? Main.playerInventory && p.Distance(him.Center) < 400f : p.talkNPC == npc);
            if (!open)
                npc = -1;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Archivist", () =>
            {
                if (npc >= 0)
                {
                    if (fixing)
                        DrawRepairs(Main.spriteBatch);
                    else
                        DrawTopics(Main.spriteBatch);
                }
                return true;
            }, InterfaceScaleType.UI));
        }

        private static Rectangle Window(SpriteBatch sb, int x, int y, int width, int height, string title)
        {
            var box = new Rectangle(x, y, width, height);
            if (box.Contains(Main.MouseScreen.ToPoint()))
                Main.LocalPlayer.mouseInterface = true;
            Utils.DrawInvBG(sb, box, new Color(40, 70, 60) * 0.92f);
            Utils.DrawBorderString(sb, title, new Vector2(box.X + 12, box.Y + 10), Color.Gold);
            return box;
        }

        private static void DrawTopics(SpriteBatch sb)
        {
            var known = Topics.Where(t => t.known()).ToList();
            Rectangle box = Window(sb, Main.screenWidth / 2 + 260, 100, 230, 48 + known.Count * 26, Text("AskTitle"));
            int y = box.Y + 40;
            foreach (var (key, _) in known)
            {
                if (Row(sb, new Rectangle(box.X + 8, y, box.Width - 16, 24), Text("Topics." + key), Color.White))
                {
                    Main.npcChatText = Archivist.Line("Ask" + key);
                    SoundEngine.PlaySound(SoundID.Chat);
                }
                y += 26;
            }
        }

        private static void DrawRepairs(SpriteBatch sb)
        {
            Player p = Main.LocalPlayer;
            var job = p.GetModPlayer<ArchivistPlayer>();
            Rectangle box = Window(sb, Main.screenWidth / 2 + 40, 260, 460, 84 + cache.Count * 28, Text("FixTitle"));
            int y = box.Y + 40;
            var line = new Rectangle(box.X + 10, y, box.Width - 20, 24);
            if (job.Result > 0)
            {
                double left = (job.EndUtc - DateTime.UtcNow).TotalSeconds;
                string name = Lang.GetItemNameValue(job.Result);
                if (left > 0)
                    Row(sb, line, Text("Working", name, TimeSpan.FromSeconds(Math.Ceiling(left)).ToString(@"m\:ss")), Color.LightBlue);
                else if (Row(sb, line, Text("Collect", name), Color.LightGreen))
                {
                    p.QuickSpawnItem(p.GetSource_FromThis(), job.Result, job.ResultCount);
                    job.Result = 0;
                    SoundEngine.PlaySound(SoundID.Item37);
                }
            }
            else
                Row(sb, line, Text("Idle"), Color.LightGray);
            y += 30;
            foreach (var (r, broken, material, result) in cache)
            {
                bool can = job.Result == 0 && p.CountItem(broken) >= 1 && p.CountItem(material, r.MaterialCount) >= r.MaterialCount;
                string label = $"{Lang.GetItemNameValue(broken)} + {r.MaterialCount} {Lang.GetItemNameValue(material)} → {(r.ResultCount > 1 ? r.ResultCount + " " : "")}{Lang.GetItemNameValue(result)} ({TimeSpan.FromSeconds(r.Seconds):m\\:ss})";
                if (Row(sb, new Rectangle(box.X + 10, y, box.Width - 20, 24), label, can ? Color.White : Color.Gray) && can)
                {
                    p.ConsumeItem(broken);
                    for (int i = 0; i < r.MaterialCount; i++)
                        p.ConsumeItem(material);
                    job.Result = result;
                    job.ResultCount = r.ResultCount;
                    job.EndUtc = DateTime.UtcNow.AddSeconds(r.Seconds);
                    SoundEngine.PlaySound(SoundID.Item37);
                }
                y += 28;
            }
        }

        /// <summary>One line of a window; true on the frame it is clicked. Shared with the XO-Tell.</summary>
        public static bool Row(SpriteBatch sb, Rectangle r, string label, Color color, bool selected = false)
        {
            bool hover = r.Contains(Main.MouseScreen.ToPoint());
            if (hover || selected)
                sb.Draw(TextureAssets.MagicPixel.Value, r, Color.White * (selected ? 0.2f : 0.12f));
            Utils.DrawBorderString(sb, label, new Vector2(r.X + 4, r.Y + 3), color, 0.8f);
            if (!hover || !Main.mouseLeft || !Main.mouseLeftRelease)
                return false;
            Main.mouseLeftRelease = false;
            return true;
        }
    }

    /// <summary>Repair in progress (one per player); the end time is real and saved.</summary>
    public class ArchivistPlayer : ModPlayer
    {
        public int Result, ResultCount;
        public DateTime EndUtc;

        public override void SaveData(TagCompound tag)
        {
            if (Result <= 0)
                return;
            tag["archivistResult"] = ItemIO.Save(new Item(Result, ResultCount));
            tag["archivistEnd"] = EndUtc.Ticks;
        }

        public override void LoadData(TagCompound tag)
        {
            if (!tag.ContainsKey("archivistResult"))
                return;
            Item item = ItemIO.Load(tag.GetCompound("archivistResult"));
            (Result, ResultCount) = (item.type, item.stack);
            EndUtc = new DateTime(tag.GetLong("archivistEnd"), DateTimeKind.Utc);
        }
    }
}
