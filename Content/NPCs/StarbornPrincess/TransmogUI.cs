using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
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

namespace CalamityFandom.Content.NPCs.StarbornPrincess
{
    /// <summary>
    /// Wiki : Starborn Princess.txt (Transmogrification) — un objet principal et un matériau secondaire deviennent un autre objet
    /// au bout d'un temps réel qu'on ne peut pas accélérer (table de la page). [choix] Pas d'emplacement : la liste des
    /// transmogrifications possibles, une ligne cliquable par recette (vert si on a tout) ; une seule à la fois par joueur ;
    /// le résultat se récupère auprès d'elle une fois le temps écoulé (horloge réelle, conservée en quittant le jeu) ; les
    /// objets principaux de la liste brillent dans l'inventaire pendant que la fenêtre est ouverte (« marked with an aura »).
    /// La ligne sans objet principal (Light God's Brilliance) n'est pas reprise.
    /// </summary>
    public class TransmogUI : ModSystem
    {
        public record Transmog(string Main, string Secondary, int SecondaryCount, string Result, int ResultCount, int Seconds);

        public static readonly Transmog[] Recipes =
        {
            new("Astral Blaster", "Sea Prism", 10, "Clock Gatlignum", 1, 20),
            new("Tarragon Breastplate", "Cosmilite Slag", 10, "Prismatic Greaves", 1, 60),
            new("The Oracle", "Fallen Star", 40, "The Microwave", 1, 30),
            new("Pole Warper", "Endothermic Energy", 5, "North Pole", 1, 60),
            new("Rotting Eyeball", "Rotten Matter", 20, "Bloody Vein", 1, 1800),
            new("Frogfish", "Sulphuric Scale", 5, "Catfish", 1, 20),
            new("Leviathan Ambergris", "Nucleogenesis", 1, "Shrimp", 1, 20),
            new("Cryo Stone", "Essence of Sunlight", 1, "Water Bucket", 1, 0),
            new("Yharim Bar", "Unholy Essence", 20, "Divine Bar", 20, 60),
            new("Yharim Bar", "Phantoplasm", 10, "Ruinous Soul", 10, 180),
            new("Yharim Bar", "Endothermic Energy", 20, "Nightmare Fuel", 20, 60),
            new("Yharim Bar", "Nightmare Fuel", 20, "Endothermic Energy", 20, 60),
            new("Yharim Bar", "Soul of Night", 20, "Darksun Fragment", 20, 60),
            new("Yharim Bar", "Auric Ore", 5, "Yharon Soul Fragment", 5, 300),
            new("Yharim Bar", "Ashes of Annihilation", 5, "Exo Prism", 5, 600),
            new("Yharim Bar", "Exo Prism", 5, "Ashes of Annihilation", 5, 600),
            new("Soul of Cryogen", "Cryonic Bar", 25, "Delicious Meat", 1, 300),
            new("Soul of Pyrogen", "Hellstone Bar", 25, "Delicious Meat", 1, 300),
            new("Soul of Phytogen", "Perennial Bar", 25, "Delicious Meat", 1, 300),
            new("Soul of Pathogen", "Shroomite Bar", 25, "Delicious Meat", 1, 300),
            new("Soul of Oxygen", "Aerialite Bar", 25, "Delicious Meat", 1, 300),
            new("Soul of Carcinogen", "Scoria Bar", 25, "Delicious Meat", 1, 300),
            new("Soul of Hydrogen", "Sea Prism", 25, "Delicious Meat", 1, 300),
            new("Soul of Ionogen", "Corroded Fossil", 25, "Delicious Meat", 1, 300),
            new("Washed Flah", "Orb of Boon", 1, "Blessed Flah", 1, 10),
        };

        /// <summary>Recettes dont les trois objets existent (résolues une fois les noms connus).</summary>
        public static List<(Transmog r, int main, int sec, int result)> Available()
        {
            var list = new List<(Transmog, int, int, int)>();
            foreach (var r in Recipes)
            {
                int m = WikiRecipes.ResolveItem(r.Main), s = WikiRecipes.ResolveItem(r.Secondary), res = WikiRecipes.ResolveItem(r.Result);
                if (m > 0 && s > 0 && res > 0)
                    list.Add((r, m, s, res));
            }
            return list;
        }

        private static int npc = -1, scroll;
        private static List<(Transmog r, int main, int sec, int result)> cache;
        public static bool IsOpen => npc >= 0;
        public static HashSet<int> MainIngredients = new();

        private static string Text(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.Transmog." + key, args);

        public static void Open(int who)
        {
            npc = who;
            cache = Available();
            MainIngredients = cache.Select(c => c.main).ToHashSet();
            Main.LocalPlayer.SetTalkNPC(-1);
            Main.npcChatText = "";
            Main.playerInventory = true;
        }

        private static void Close() => npc = -1;

        public override void UpdateUI(GameTime gameTime)
        {
            if (npc < 0)
                return;
            Player p = Main.LocalPlayer;
            if (!Main.npc[npc].active || Main.npc[npc].type != ModContent.NPCType<StarbornPrincess>() || p.Distance(Main.npc[npc].Center) > 400f || !Main.playerInventory || p.dead)
                Close();
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Transmogrification", () =>
            {
                if (npc >= 0)
                    Draw(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static int Count(Player p, int type) => p.inventory.Where(i => i.type == type).Sum(i => i.stack);

        private static void Take(Player p, int type, int amount)
        {
            foreach (Item i in p.inventory)
            {
                if (amount <= 0)
                    break;
                if (i.type != type)
                    continue;
                int take = Math.Min(i.stack, amount);
                i.stack -= take;
                amount -= take;
                if (i.stack <= 0)
                    i.TurnToAir();
            }
        }

        private static void Draw(SpriteBatch sb)
        {
            Player p = Main.LocalPlayer;
            var job = p.GetModPlayer<TransmogPlayer>();
            var box = new Rectangle(Main.screenWidth / 2 + 40, 260, 520, 420);
            if (box.Contains(Main.MouseScreen.ToPoint()))
                p.mouseInterface = true;
            Utils.DrawInvBG(sb, box, new Color(60, 40, 90) * 0.92f);
            Utils.DrawBorderString(sb, Text("Title"), new Vector2(box.X + 12, box.Y + 10), Color.Gold);
            int y = box.Y + 40;

            // Travail en cours
            if (job.Result > 0)
            {
                double left = (job.EndUtc - DateTime.UtcNow).TotalSeconds;
                string name = Lang.GetItemNameValue(job.Result);
                if (left > 0)
                    Utils.DrawBorderString(sb, Text("Working", name, job.ResultCount, TimeSpan.FromSeconds(Math.Ceiling(left)).ToString(@"mm\:ss")), new Vector2(box.X + 12, y), Color.LightBlue, 0.85f);
                else if (Row(sb, new Rectangle(box.X + 10, y - 2, box.Width - 20, 24), Text("Collect", name, job.ResultCount), Color.LightGreen))
                {
                    p.QuickSpawnItem(p.GetSource_FromThis(), job.Result, job.ResultCount);
                    job.Result = 0;
                    SoundEngine.PlaySound(SoundID.Item4);
                }
                y += 30;
            }

            int wheel = Terraria.GameInput.PlayerInput.ScrollWheelDeltaForUI;
            if (wheel != 0 && box.Contains(Main.MouseScreen.ToPoint()))
            {
                scroll = Math.Clamp(scroll - Math.Sign(wheel), 0, Math.Max(0, cache.Count - 12));
                Terraria.GameInput.PlayerInput.ScrollWheelDeltaForUI = 0;
            }
            for (int i = scroll; i < Math.Min(cache.Count, scroll + 12); i++)
            {
                var (r, main, sec, result) = cache[i];
                bool can = job.Result == 0 && Count(p, main) >= 1 && Count(p, sec) >= r.SecondaryCount;
                string time = r.Seconds == 0 ? Text("Instant") : TimeSpan.FromSeconds(r.Seconds).ToString(r.Seconds >= 3600 ? @"h\:mm\:ss" : @"m\:ss");
                string label = $"{Lang.GetItemNameValue(main)} + {r.SecondaryCount} {Lang.GetItemNameValue(sec)} → {r.ResultCount} {Lang.GetItemNameValue(result)} ({time})";
                if (Row(sb, new Rectangle(box.X + 10, y - 2, box.Width - 20, 24), label, can ? Color.White : Color.Gray) && can)
                {
                    Take(p, main, 1);
                    Take(p, sec, r.SecondaryCount);
                    job.Result = result;
                    job.ResultCount = r.ResultCount;
                    job.EndUtc = DateTime.UtcNow.AddSeconds(r.Seconds);
                    SoundEngine.PlaySound(SoundID.Item29);
                }
                y += 28;
            }
        }

        private static bool Row(SpriteBatch sb, Rectangle r, string label, Color color)
        {
            bool hover = r.Contains(Main.MouseScreen.ToPoint());
            if (hover)
                sb.Draw(TextureAssets.MagicPixel.Value, r, Color.White * 0.12f);
            Utils.DrawBorderString(sb, label, new Vector2(r.X + 4, r.Y + 3), color, 0.8f);
            if (hover && Main.mouseLeft && Main.mouseLeftRelease)
            {
                Main.mouseLeftRelease = false;
                return true;
            }
            return false;
        }
    }

    /// <summary>Transmogrification en cours (une par joueur) ; l'heure de fin est réelle et sauvegardée.</summary>
    public class TransmogPlayer : ModPlayer
    {
        public int Result, ResultCount;
        public DateTime EndUtc;

        public override void SaveData(TagCompound tag)
        {
            if (Result <= 0)
                return;
            tag["transmogResult"] = ItemIO.Save(new Item(Result, ResultCount));
            tag["transmogEnd"] = EndUtc.Ticks;
        }

        public override void LoadData(TagCompound tag)
        {
            if (!tag.ContainsKey("transmogResult"))
                return;
            Item item = ItemIO.Load(tag.GetCompound("transmogResult"));
            Result = item.type;
            ResultCount = item.stack;
            EndUtc = new DateTime(tag.GetLong("transmogEnd"), DateTimeKind.Utc);
        }
    }

    /// <summary>« An item marked with an aura » : les objets principaux brillent dans l'inventaire tant que la fenêtre est ouverte.</summary>
    public class TransmogAura : GlobalItem
    {
        public override void PostDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if (!TransmogUI.IsOpen || !TransmogUI.MainIngredients.Contains(item.type))
                return;
            float pulse = 0.4f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, position, new Rectangle(0, 0, 1, 1), new Color(255, 200, 255) * pulse * 0.4f, 0f, new Vector2(0.5f), 30f * scale, SpriteEffects.None, 0f);
        }
    }
}
