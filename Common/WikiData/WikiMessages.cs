using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod.Enums;
using CalamityMod.NPCs.DevourerofGods;
using CalamityMod.Systems;
using CalamityMod.UI.DialogueDisplay;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Wiki: Status messages.txt — Full Fandom: chat messages, boss lines and death messages of the page where Calamity has
    /// rewritten or removed them (WikiData/messages.json). Calamity++ keeps the texts of Calamity.
    /// </summary>
    public class WikiMessages : ModSystem
    {
        private class MessagesFile
        {
            public Dictionary<string, string> Full { get; set; } = new();
            public Dictionary<string, string> Worthy { get; set; } = new();
            public string[] DevourerHead { get; set; }
            public string[] DevourerTail { get; set; }
            public string LunaticCultist { get; set; }
            public string MoonLord { get; set; }
            public string[][] BossRush { get; set; }
            public string BossRushEnd { get; set; }
        }

        private static readonly Color BossRushColor = new(240, 128, 128);
        private static MessagesFile texts;
        private static readonly Queue<(string text, int delay)> pending = new();

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load()
        {
            texts = JsonSerializer.Deserialize<MessagesFile>(Mod.GetFileBytes("WikiData/messages.json"), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            MonoModHooks.Add(typeof(BossRushDialogueSystem).GetMethod(nameof(BossRushDialogueSystem.StartDialogue)), BossRushDialogue);
            SelfTest.ExtraChecks.Add(test =>
            {
                string[] wrong = texts.Full.Where(t => Language.GetTextValue("Mods.CalamityMod." + t.Key) != t.Value).Select(t => t.Key).ToArray();
                test.Expect(wrong.Length == 0, $"messages du wiki : {texts.Full.Count} textes en place ({string.Join(", ", wrong.Take(5))})");
                test.Expect(DevourerDialogue("Head")?.Pages[0].Lines[0].Contains(texts.DevourerHead[0]) == true
                    && DevourerDialogue("Phases")?.Pages[0].Lines[0].Contains("POWER OF A WORM") == true, "messages du wiki : textes du Devourer of Gods");
                string before = Language.GetTextValue("Mods.CalamityMod.Status.Boss.SCalBH5Text");
                SetWorthy(true);
                test.Expect(texts.Worthy.All(t => Language.Exists("Mods.CalamityMod." + t.Key) && Language.GetTextValue("Mods.CalamityMod." + t.Key) == t.Value), "messages du wiki : phrases For the Worthy");
                SetWorthy(false);
                test.Expect(Language.GetTextValue("Mods.CalamityMod.Status.Boss.SCalBH5Text") == before, "messages du wiki : phrases habituelles remises");
                pending.Clear();
                BossRushDialogueSystem.StartDialogue(BossRushDialoguePhase.TierThreeComplete);
                test.Expect(pending.Count == 2 && BossRushDialogueSystem.Phase == BossRushDialoguePhase.None, "messages du wiki : dialogue du Boss Rush");
                pending.Clear();
            });
        }

        public override void Unload()
        {
            texts = null;
            pending.Clear();
        }

        public override void OnWorldUnload()
        {
            pending.Clear();
            SetWorthy(false);
        }

        private static readonly Dictionary<string, string> usual = new();

        private static void SetText(string key, string text) =>
            typeof(LocalizedText).GetProperty(nameof(LocalizedText.Value)).GetSetMethod(true).Invoke(Language.GetText("Mods.CalamityMod." + key), new object[] { text });

        /// <summary>Lines said only in a For the Worthy world, put back when leaving it.</summary>
        private static void SetWorthy(bool worthy)
        {
            if (worthy == usual.Count > 0 || Language.ActiveCulture.LegacyId != (int)GameCulture.CultureName.English)
                return;
            foreach ((string key, string text) in worthy ? texts.Worthy : new Dictionary<string, string>(usual))
            {
                if (worthy)
                    usual[key] = Language.GetTextValue("Mods.CalamityMod." + key);
                SetText(key, text);
            }
            if (!worthy)
                usual.Clear();
        }

        // Every side: a line is broadcast as a key and read by each client
        public override void PostUpdateEverything() => SetWorthy(Main.getGoodWorld);

        /// <summary>Also called when the language changes: the texts are read again from the files each time.</summary>
        public override void OnLocalizationsLoaded()
        {
            if (texts == null || Language.ActiveCulture.LegacyId != (int)GameCulture.CultureName.English)
                return;
            usual.Clear();
            foreach ((string key, string text) in texts.Full)
                if (Language.Exists("Mods.CalamityMod." + key))
                    SetText(key, text);
            string[] phases = new[] { "DoGSpawn", "DoGSubphase1", "DoGPhase2", "DoGPhase3" }.Select(k => texts.Full["Status.Boss." + k]).ToArray();
            Rewrite(DevourerDialogue("Head"), texts.DevourerHead);
            Rewrite(DevourerDialogue("Phases"), phases);
        }

        /// <summary>The large texts above the Devourer of Gods: every page gets a line of the list, in a loop.</summary>
        private static void Rewrite(DialogueTextData dialogue, string[] lines)
        {
            for (int i = 0; i < (dialogue?.Pages.Length ?? 0); i++)
                dialogue.Pages[i].Lines = new[] { $"[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):{lines[i % lines.Length]}]]" };
        }

        private static DialogueTextData DevourerDialogue(string group)
        {
            object[] args = { "Mods.CalamityMod.DevourerOfGods." + group, null };
            typeof(DialogueTextData).Assembly.GetTypes().First(t => t.Name == "DialogueLoader").GetMethod("TryGetDialogue").Invoke(null, args);
            return args[1] as DialogueTextData;
        }

        /// <summary>
        /// The short dialogue of the page instead of Calamity's: the original is not called, so its phase stays at None and
        /// the next boss is not held back while the lines are read.
        /// </summary>
        private static void BossRushDialogue(Action<BossRushDialoguePhase> orig, BossRushDialoguePhase phase)
        {
            string[] lines = phase switch
            {
                BossRushDialoguePhase.Start or BossRushDialoguePhase.StartRepeat => texts.BossRush[0],
                BossRushDialoguePhase.TierOneComplete => texts.BossRush[1],
                BossRushDialoguePhase.TierTwoComplete => texts.BossRush[2],
                BossRushDialoguePhase.TierThreeComplete => texts.BossRush[3],
                BossRushDialoguePhase.TierFourComplete => texts.BossRush[4],
                BossRushDialoguePhase.End or BossRushDialoguePhase.EndRepeat => new[] { texts.BossRushEnd },
                _ => null
            };
            if (lines == null)
                orig(phase);
            else if (Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = 0; i < lines.Length; i++)
                    pending.Enqueue((lines[i], i == 0 ? 1 : 180)); // "shortly after"
        }

        public override void PostUpdateWorld()
        {
            if (pending.Count == 0)
                return;
            (string text, int delay) = pending.Dequeue();
            if (delay > 1)
            {
                // Put back at the front of the queue
                (string, int)[] rest = pending.ToArray();
                pending.Clear();
                pending.Enqueue((text, delay - 1));
                foreach ((string, int) next in rest)
                    pending.Enqueue(next);
            }
            else
                Say(text, BossRushColor);
        }

        internal static void Say(string text, Color color)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(text, color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
        }

        /// <summary>The messages of the first kills, and the line of the Devourer of Gods' tail.</summary>
        private class MessageNPC : GlobalNPC
        {
            public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

            public override void OnKill(NPC npc)
            {
                if (npc.type == NPCID.CultistBoss && !NPC.downedAncientCultist)
                    Say(texts.LunaticCultist, new Color(255, 215, 0));
                else if (npc.type == NPCID.MoonLordCore && !NPC.downedMoonlord)
                    Say(texts.MoonLord, new Color(238, 130, 238));
            }

            public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
            {
                if (npc.type == ModContent.NPCType<DevourerofGodsTail>() && target.whoAmI == Main.myPlayer)
                    CombatText.NewText(target.Hitbox, Color.Cyan, Main.rand.Next(texts.DevourerTail), true);
            }
        }
    }
}
