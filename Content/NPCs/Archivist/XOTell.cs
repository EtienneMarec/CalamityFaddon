using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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
    /// Wiki: XO-Tell.txt — phone obtained by having the Archivist fix a Derelict Brick. Opens the XOTellUI menu.
    /// Rarity "a" on the page: [choix] blue, the rarity before Hardmode.
    /// </summary>
    public class XOTell : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 32;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 10);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.ItemAnimationJustStarted)
                XOTellUI.Toggle();
            return true;
        }
    }

    /// <summary>
    /// Wiki: XO-Tell.txt — "Call" (the NPCs of the page the player has met) and "Message" (what was said on the phone).
    /// Arrows, Enter, Backspace and Escape as on the page, or the mouse. Dying hangs up.
    /// [choix] A call gives one of the NPC's usual lines. The Auric Veteran of the page does not exist. The Archivist sends
    /// a message (his lines of the page) at the start of Hardmode, after the Calamitas Clone and The Devourer of Gods.
    /// </summary>
    public class XOTellUI : ModSystem
    {
        private enum Screen { Closed, Menu, Contacts, Messages, Reading }

        /// <summary>Contacts of the page: key and NPC.</summary>
        public static readonly (string key, Func<int> type)[] Contacts =
        {
            ("Archivist", ModContent.NPCType<Archivist>),
            ("SeaKing", ModContent.NPCType<CalamityMod.NPCs.TownNPCs.SeaKing>),
            ("Stylist", () => NPCID.Stylist),
            ("Bandit", ModContent.NPCType<CalamityMod.NPCs.TownNPCs.Bandit>),
            ("Tavernkeep", () => NPCID.DD2Bartender),
            ("Archmage", ModContent.NPCType<CalamityMod.NPCs.TownNPCs.Archmage>),
            ("BrimstoneWitch", ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>),
        };

        private const int VisibleRows = 11, VisibleLines = 15;
        private static Screen screen, back;
        private static int selected, scroll;
        private static string title;
        private static string[] lines = Array.Empty<string>();

        public static bool IsOpen => screen != Screen.Closed;

        private static string Text(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.XOTell." + key, args);

        public static void Toggle()
        {
            Go(IsOpen ? Screen.Closed : Screen.Menu);
            SoundEngine.PlaySound(IsOpen ? SoundID.MenuOpen : SoundID.MenuClose);
        }

        private static void Go(Screen to)
        {
            screen = to;
            selected = scroll = 0;
        }

        private static void Read(string header, string text, Screen from)
        {
            Go(Screen.Reading);
            back = from;
            title = header;
            lines = Utils.WordwrapString(text, FontAssets.MouseText.Value, 330, 60, out int last).Take(last + 1).ToArray();
        }

        public override void OnWorldUnload() => screen = Screen.Closed;

        /// <summary>Lines of the current screen, with what choosing them does.</summary>
        private static List<(string label, Action choose)> Rows()
        {
            var rows = new List<(string, Action)>();
            var phone = Main.LocalPlayer.GetModPlayer<XOTellPlayer>();
            switch (screen)
            {
                case Screen.Menu:
                    rows.Add((Text("Call"), () => Go(Screen.Contacts)));
                    rows.Add((Text("Message", phone.Messages.Count), () => Go(Screen.Messages)));
                    break;
                case Screen.Contacts:
                    foreach (var (key, type) in Contacts)
                        if (phone.Met.Contains(key))
                            rows.Add((Lang.GetNPCNameValue(type()), () => Call(type())));
                    break;
                case Screen.Messages:
                    foreach (var (from, text) in Enumerable.Reverse(phone.Messages))
                        rows.Add(($"{from}: {text}", () => Read(from, text, Screen.Messages)));
                    break;
            }
            return rows;
        }

        private static void Call(int type)
        {
            var phone = Main.LocalPlayer.GetModPlayer<XOTellPlayer>();
            int who = NPC.FindFirstNPC(type);
            if (who < 0)
            {
                Read(Lang.GetNPCNameValue(type), Text("Unavailable"), Screen.Contacts);
                return;
            }
            string name = Main.npc[who].FullName;
            string answer = Main.npc[who].GetChat();
            phone.Add(name, answer);
            Read(name, answer, Screen.Contacts);
            SoundEngine.PlaySound(SoundID.Chat);
        }

        private static bool Pressed(Keys key) => Main.keyState.IsKeyDown(key) && !Main.oldKeyState.IsKeyDown(key);

        public override void UpdateUI(GameTime gameTime)
        {
            if (!IsOpen)
                return;
            Player p = Main.LocalPlayer;
            if (p.dead || !XOTellPlayer.HasPhone(p))
            {
                Go(Screen.Closed);
                return;
            }
            if (Main.drawingPlayerChat || Main.editSign || Main.editChest)
                return;
            Main.chatRelease = false; // Enter chooses a line instead of opening the chat
            int count = screen == Screen.Reading ? 0 : Rows().Count;
            int step = (Pressed(Keys.Down) ? 1 : 0) - (Pressed(Keys.Up) ? 1 : 0);
            if (screen == Screen.Reading)
                scroll = Math.Clamp(scroll + step, 0, Math.Max(0, lines.Length - VisibleLines));
            else if (step != 0 && count > 0)
            {
                selected = (selected + step + count) % count;
                scroll = Math.Clamp(scroll, Math.Max(0, selected - VisibleRows + 1), selected);
                SoundEngine.PlaySound(SoundID.MenuTick);
            }
            if (Pressed(Keys.Escape))
                Go(screen == Screen.Menu ? Screen.Closed : Screen.Menu);
            else if (Pressed(Keys.Back))
                GoBack();
            else if (Pressed(Keys.Enter) && selected < count)
                Rows()[selected].choose();
        }

        private static void GoBack() => Go(screen switch
        {
            Screen.Menu => Screen.Closed,
            Screen.Reading => back,
            _ => Screen.Menu,
        });

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: XO-Tell", () =>
            {
                if (IsOpen)
                    Draw(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static void Draw(SpriteBatch sb)
        {
            var box = new Rectangle(Main.screenWidth / 2 - 180, Main.screenHeight / 2 - 210, 360, 420);
            if (box.Contains(Main.MouseScreen.ToPoint()))
            {
                Main.LocalPlayer.mouseInterface = true;
                int wheel = Math.Sign(Terraria.GameInput.PlayerInput.ScrollWheelDeltaForUI);
                int most = screen == Screen.Reading ? lines.Length - VisibleLines : Rows().Count - VisibleRows;
                scroll = Math.Clamp(scroll - wheel, 0, Math.Max(0, most));
                Terraria.GameInput.PlayerInput.ScrollWheelDeltaForUI = 0;
            }
            Utils.DrawInvBG(sb, box, new Color(25, 35, 50) * 0.96f);
            string header = screen == Screen.Reading ? title : Text("Title." + screen);
            Utils.DrawBorderString(sb, header, new Vector2(box.X + 14, box.Y + 12), Color.Gold);
            int y = box.Y + 46;
            if (screen == Screen.Reading)
            {
                foreach (string line in lines.Skip(scroll).Take(VisibleLines))
                {
                    if (line != null)
                        Utils.DrawBorderString(sb, line, new Vector2(box.X + 14, y), Color.White, 0.9f);
                    y += 21;
                }
            }
            else
            {
                var rows = Rows();
                if (rows.Count == 0)
                    Utils.DrawBorderString(sb, Text("Empty"), new Vector2(box.X + 14, y), Color.Gray, 0.85f);
                for (int i = scroll; i < Math.Min(rows.Count, scroll + VisibleRows); i++)
                {
                    string label = rows[i].label.Length > 44 ? rows[i].label[..42] + "..." : rows[i].label;
                    if (ArchivistUI.Row(sb, new Rectangle(box.X + 10, y, box.Width - 20, 26), label, Color.White, i == selected))
                    {
                        rows[i].choose();
                        return;
                    }
                    y += 29;
                }
            }
            if (ArchivistUI.Row(sb, new Rectangle(box.X + 10, box.Bottom - 34, box.Width - 20, 24), Text(screen == Screen.Menu ? "Close" : "Back"), Color.LightGray))
                GoBack();
        }
    }

    /// <summary>Contacts met, messages kept (40 at most) and milestones the Archivist has already written about.</summary>
    public class XOTellPlayer : ModPlayer
    {
        private const int MaxMessages = 40;
        public readonly HashSet<string> Met = new();
        public readonly List<(string from, string text)> Messages = new();
        private readonly HashSet<string> written = new();

        public static readonly (string key, string line, Func<bool> reached)[] Milestones =
        {
            ("hardmode", "Hardmode1", () => Main.hardMode),
            ("calamitasClone", "CalamitasClone0", () => DownedBossSystem.downedCalamitasClone),
            ("devourer", "DevourerofGods0", () => DownedBossSystem.downedDoG),
        };

        public static bool HasPhone(Player p) => p.HasItem(ModContent.ItemType<XOTell>()) || p.HasItem(ModContent.ItemType<Items.Tools.Lot1130.Aurikia5220>());

        public void Add(string from, string text)
        {
            Messages.Add((from, text));
            if (Messages.Count > MaxMessages)
                Messages.RemoveAt(0);
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.GameUpdateCount % 60 != 0)
                return;
            foreach (var (key, type) in XOTellUI.Contacts)
                if (!Met.Contains(key) && NPC.AnyNPCs(type()))
                    Met.Add(key);
            if (!HasPhone(Player))
                return;
            int archivist = NPC.FindFirstNPC(ModContent.NPCType<Archivist>());
            if (archivist < 0)
                return;
            foreach (var (key, line, reached) in Milestones)
            {
                if (written.Contains(key) || !reached())
                    continue;
                written.Add(key);
                string name = Main.npc[archivist].FullName;
                Add(name, Archivist.Line(line));
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.XOTell.NewMessage", name), Color.LightSkyBlue);
                SoundEngine.PlaySound(SoundID.Item35);
            }
        }

        // Escape goes back in the phone instead of opening the inventory
        public override void SetControls()
        {
            if (Player.whoAmI == Main.myPlayer && XOTellUI.IsOpen && Main.keyState.IsKeyDown(Keys.Escape))
                Player.controlInv = false;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["phoneMet"] = Met.ToList();
            tag["phoneFrom"] = Messages.Select(m => m.from).ToList();
            tag["phoneText"] = Messages.Select(m => m.text).ToList();
            tag["phoneWritten"] = written.ToList();
        }

        public override void LoadData(TagCompound tag)
        {
            Met.UnionWith(tag.GetList<string>("phoneMet"));
            written.UnionWith(tag.GetList<string>("phoneWritten"));
            Messages.AddRange(tag.GetList<string>("phoneFrom").Zip(tag.GetList<string>("phoneText")));
        }
    }
}
