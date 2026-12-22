using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Content.Subworlds.Caelus;
using CalamityFandom.Content.Subworlds.DragonsAerie;
using CalamityFandom.Content.Subworlds.Exosphere;
using CalamityFandom.Content.Subworlds.TheVoid;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace CalamityFandom.Content.Items.Tools.Lot1130
{
    /// <summary>
    /// Wiki: Aurikia-5220.txt — destinations shown clockwise around the player: Spawn, Home, Ocean, Underworld, the five
    /// Bio-center labs and the subworlds. [choix] A subworld is offered once the player has been there by its own way;
    /// from a subworld, only Spawn works, and leaves it. Labs of worlds older than Calamity 1.5 have no known position.
    /// </summary>
    public class AurikiaMenu : ModSystem
    {
        public record Destination(string Key, Func<int> Icon, Func<bool> Available, Action Go);

        private static readonly Func<Vector2>[] Labs =
        {
            () => CalamityWorld.SunkenSeaLabCenter,
            () => CalamityWorld.PlanetoidLabCenter,
            () => CalamityWorld.JungleLabCenter,
            () => CalamityWorld.HellLabCenter,
            () => CalamityWorld.IceLabCenter,
        };

        public static readonly Destination[] Destinations =
        {
            new("Spawn", () => ItemID.ShellphoneSpawn, () => true, GoSpawn),
            new("Home", () => ItemID.Shellphone, OnSurface, () => Main.LocalPlayer.Spawn(PlayerSpawnContext.RecallFromItem)),
            new("Ocean", () => ItemID.ShellphoneOcean, OnSurface, () => Vanilla(1)),
            new("Underworld", () => ItemID.ShellphoneHell, OnSurface, () => Vanilla(2)),
            Lab("SunkenSeaLab", 0, ModContent.ItemType<CalamityMod.Items.LabFinders.CyanSeekingMechanism>),
            Lab("PlanetoidLab", 1, ModContent.ItemType<CalamityMod.Items.LabFinders.YellowSeekingMechanism>),
            Lab("JungleLab", 2, ModContent.ItemType<CalamityMod.Items.LabFinders.GreenSeekingMechanism>),
            Lab("UnderworldLab", 3, ModContent.ItemType<CalamityMod.Items.LabFinders.RedSeekingMechanism>),
            Lab("IceLab", 4, ModContent.ItemType<CalamityMod.Items.LabFinders.WhiteSeekingMechanism>),
            Dimension<Caelus>("Caelus", ModContent.ItemType<QCSTT>),
            Dimension<TheVoid>("TheVoid", ModContent.ItemType<CaveEntranceItem>),
            Dimension<DragonsAerie>("DragonsAerie", ModContent.ItemType<AerieGatewayItem>),
            Dimension<TheExosphere>("TheExosphere", ModContent.ItemType<CalamityMod.Items.Materials.ExoPrism>),
        };

        private static Destination Lab(string key, int index, Func<int> icon) => new(key, icon, () => OnSurface() && (Main.netMode == NetmodeID.MultiplayerClient || Labs[index]() != Vector2.Zero), () =>
        {
            // Only the server knows the labs and their tiles
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
                packet.Write((byte)CalamityFandom.ExtraPacket.LabTeleport);
                packet.Write((byte)index);
                packet.Send();
            }
            else
                ToLab(Main.LocalPlayer, index);
        });

        private static Destination Dimension<T>(string key, Func<int> icon) where T : Subworld => new(key, icon,
            () => OnSurface() && Main.LocalPlayer.GetModPlayer<AurikiaPlayer>().Visited.Contains(typeof(T).Name), () => SubworldSystem.Enter<T>());

        private static bool OnSurface() => !SubworldSystem.AnyActive();

        private static void GoSpawn()
        {
            if (SubworldSystem.AnyActive())
            {
                VoidSystem.ReturnToEntrance = false;
                SubworldSystem.Exit();
            }
            else
                Vanilla(3);
        }

        /// <summary>Terraria's own trips: 1 ocean, 2 Underworld, 3 world spawn (the numbers of the network message).</summary>
        private static void Vanilla(int trip)
        {
            Player p = Main.LocalPlayer;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.RequestTeleportationByServer, -1, -1, null, trip);
            else if (trip == 1)
                p.MagicConch();
            else if (trip == 2)
                p.DemonConch();
            else
                p.Shellphone_Spawn();
        }

        public static void Receive(BinaryReader reader, int whoAmI)
        {
            int index = reader.ReadByte();
            if (Main.netMode == NetmodeID.Server && index < Labs.Length)
                ToLab(Main.player[whoAmI], index);
        }

        private static void ToLab(Player p, int index)
        {
            Vector2 center = Labs[index]();
            if (center == Vector2.Zero || !FreeSpot(center.ToTileCoordinates(), out Vector2 spot))
            {
                Terraria.Chat.ChatHelper.SendChatMessageToClient(NetworkText.FromKey("Mods.CalamityFandom.Aurikia.NoLab"), Color.Gray, p.whoAmI);
                return;
            }
            p.Teleport(spot, TeleportationStyleID.RecallPotion);
            p.velocity = Vector2.Zero;
            if (Main.netMode == NetmodeID.Server)
            {
                RemoteClient.CheckSection(p.whoAmI, p.position);
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, p.whoAmI, spot.X, spot.Y, TeleportationStyleID.RecallPotion);
            }
        }

        /// <summary>Closest place to the center where a player stands on a solid tile, without lava.</summary>
        public static bool FreeSpot(Point center, out Vector2 spot)
        {
            for (int radius = 0; radius <= 40; radius++)
                for (int x = center.X - radius; x <= center.X + radius; x++)
                    for (int y = center.Y - radius; y <= center.Y + radius; y++)
                    {
                        if (Math.Max(Math.Abs(x - center.X), Math.Abs(y - center.Y)) != radius || !WorldGen.InWorld(x, y, 10))
                            continue;
                        spot = new Vector2(x * 16 + 6, y * 16 - 42);
                        if (Collision.SolidCollision(new Vector2(x * 16, y * 16), 32, 16) && !Collision.SolidCollision(spot, 20, 42)
                            && !Collision.LavaCollision(spot, 20, 42))
                            return true;
                    }
            spot = Vector2.Zero;
            return false;
        }

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            string lost = string.Join(", ", Destinations.Where(d => d.Icon() <= 0 || !Language.Exists("Mods.CalamityFandom.Aurikia." + d.Key)).Select(d => d.Key));
            test.Expect(Destinations.Length == 13 && lost == "", $"Aurikia-5220: 13 destinations with icon and name {lost}");
            var recipes = Main.recipe.Take(Recipe.numRecipes).Where(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Aurikia5220>()).ToList();
            test.Expect(recipes.Count == 1 && recipes[0].Conditions.Count > 0 && recipes[0].HasIngredient(ModContent.ItemType<NPCs.Archivist.XOTell>()), $"Aurikia-5220: {recipes.Count} recipe, with the XO-Tell, one per player");
            test.Expect(Terraria.GameContent.ShimmerTransforms.GetDecraftingRecipeIndex(ModContent.ItemType<Aurikia5220>()) < 0, "Aurikia-5220: cannot be decrafted");
        });

        private const int Radius = 150;
        private static bool open;
        private static Action pending;

        public static void Toggle()
        {
            open = !open;
            SoundEngine.PlaySound(open ? SoundID.MenuOpen : SoundID.MenuClose);
        }

        public override void OnWorldUnload()
        {
            open = false;
            pending = null;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            Player p = Main.LocalPlayer;
            if (p.dead || p.HeldItem.type != ModContent.ItemType<Aurikia5220>())
                open = false;
            // The trip starts here and not while drawing
            Action go = pending;
            pending = null;
            if (go != null && !p.dead)
            {
                SoundEngine.PlaySound(SoundID.Item6, p.Center);
                go();
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Aurikia-5220", () =>
            {
                if (open)
                    Draw(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static void Draw(SpriteBatch sb)
        {
            var middle = new Vector2(Main.screenWidth, Main.screenHeight) / 2f;
            string label = null;
            for (int i = 0; i < Destinations.Length; i++)
            {
                Destination d = Destinations[i];
                Vector2 at = middle + (MathHelper.TwoPi * i / Destinations.Length - MathHelper.PiOver2).ToRotationVector2() * Radius;
                var box = new Rectangle((int)at.X - 24, (int)at.Y - 24, 48, 48);
                bool hover = box.Contains(Main.MouseScreen.ToPoint()), available = d.Available();
                Utils.DrawInvBG(sb, box, (hover && available ? new Color(90, 130, 200) : new Color(40, 50, 80)) * 0.9f);
                var item = ContentSamples.ItemsByType[d.Icon()];
                ItemSlot.DrawItemIcon(item, ItemSlot.Context.InventoryItem, sb, at, 1f, 36f, available ? Color.White : Color.Gray * 0.4f);
                if (!hover)
                    continue;
                Main.LocalPlayer.mouseInterface = true;
                label = Language.GetTextValue("Mods.CalamityFandom.Aurikia." + d.Key) + (available ? "" : "\n" + Language.GetTextValue("Mods.CalamityFandom.Aurikia.Unavailable"));
                if (available && Main.mouseLeft && Main.mouseLeftRelease)
                {
                    Main.mouseLeftRelease = false;
                    open = false;
                    pending = d.Go;
                }
            }
            if (label == null)
                return;
            Vector2 size = FontAssets.MouseText.Value.MeasureString(label);
            Utils.DrawBorderString(sb, label, middle - new Vector2(size.X / 2f, 90f), Color.White);
        }
    }

    /// <summary>Subworlds already visited, and the rules of the page: never trashed nor sold.</summary>
    public class AurikiaPlayer : ModPlayer
    {
        public readonly HashSet<string> Visited = new();

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Main.GameUpdateCount % 60 == 0 && SubworldSystem.Current is { } current && current.Mod == Mod)
                Visited.Add(current.Name);
            if (Player.trashItem.type == ModContent.ItemType<Aurikia5220>())
            {
                Item saved = Player.trashItem;
                Player.trashItem = new Item();
                Player.QuickSpawnItem(Player.GetSource_Misc("Aurikia"), saved, saved.stack);
            }
        }

        public override bool CanSellItem(NPC vendor, Item[] shopInventory, Item item) => item.type != ModContent.ItemType<Aurikia5220>();

        public override void SaveData(TagCompound tag) => tag["aurikiaVisited"] = Visited.ToList();

        public override void LoadData(TagCompound tag) => Visited.UnionWith(tag.GetList<string>("aurikiaVisited"));
    }
}
