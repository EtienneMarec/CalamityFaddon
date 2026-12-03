using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Items.Accessories.Lot1130;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Shimmer
{
    /// <summary>
    /// Wiki : Sanguine Shimmer.txt — une Catarachedrae jetée dans le Shimmer le rend sanguin (et devient Drained
    /// Catarachedrae, page de celle-ci) ; il redevient du Shimmer au bout de 10 minutes, ou tout de suite si l'on y jette
    /// une Drained Catarachedrae (rendue en Catarachedrae). Pendant ce temps, les objets jetés sont « sanguinés » :
    /// transmutations spéciales de `Recipes_Sanguine Shimmer_register` (Flower of Happiness → Deadflower, Catarachedrae →
    /// Sanguined Catarachedrae), sinon des Blood Orbs selon la rareté (tableau de la page) ; blocs et murs ne changent pas.
    /// [choix, à valider] « 10 in-game minutes » : 10 minutes réelles (10 minutes de l'horloge du jeu ne font que 10 s) ;
    /// tout le Shimmer du monde est sanguin à la fois (le mod ne peut pas ajouter de liquide) : gouttes de sang au-dessus du
    /// Shimmer visible ; messages de début et de fin écrits ici ; objets qui posent un bloc ou un mur : rien ; Blood Orbs par
    /// objet de la pile. TODO : pièces (PV max permanents, tableau de la page) et entités.
    /// </summary>
    public class SanguineShimmer : ModSystem
    {
        public const int Duration = 10 * 60 * 60;
        public static int Timer;
        public static bool Active => Timer > 0;

        /// <summary>Blood Orbs par rareté de Terraria (0 à 11), tableau de la page.</summary>
        private static readonly int[] VanillaOrbs = { 1, 5, 15, 30, 50, 100, 150, 250, 350, 500, 750, 1000 };

        public static void Start()
        {
            Timer = Duration;
            Announce("Start");
        }

        public static void End()
        {
            Timer = 0;
            Announce("End");
        }

        private static void Announce(string key)
        {
            key = "Mods.CalamityFandom.SanguineShimmer." + key;
            Color color = new Color(200, 30, 60);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        /// <summary>Blood Orbs donnés par un objet de cette rareté (0 : aucun).</summary>
        public static int Orbs(int rare)
        {
            if (rare >= 0 && rare < VanillaOrbs.Length)
                return VanillaOrbs[rare];
            if (rare == ModContent.RarityType<Turquoise>())
                return 1500;
            if (rare == ModContent.RarityType<PureGreen>())
                return 2000;
            if (rare == ModContent.RarityType<CosmicPurple>())
                return 3000;
            if (rare == ModContent.RarityType<BurnishedAuric>())
                return 5000;
            if (rare == ModContent.RarityType<HotPink>())
                return 7500;
            return 0; // -1 et moins, Draedon's Arsenal, Nightmare (Calamity Red), autres
        }

        /// <summary>Transmutations spéciales (Recipes_Sanguine Shimmer_register), résolues par nom.</summary>
        public static readonly Dictionary<int, int> Special = new();

        public override void PostAddRecipes()
        {
            Special.Clear();
            foreach (var (from, to) in WikiRecipes.SanguineShimmer())
            {
                int a = WikiRecipes.ResolveItem(from), b = WikiRecipes.ResolveItem(to);
                if (a > 0 && b > 0)
                    Special[a] = b;
            }
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Timer <= 0)
                return;
            if (--Timer == 0)
                End();
        }

        public override void PostUpdateEverything()
        {
            if (Main.dedServ || !Active)
                return;
            // Gouttes de sang au-dessus du Shimmer à l'écran
            for (int i = 0; i < 6; i++)
            {
                int x = (int)(Main.screenPosition.X / 16f) + Main.rand.Next(Main.screenWidth / 16 + 1);
                int y = (int)(Main.screenPosition.Y / 16f) + Main.rand.Next(Main.screenHeight / 16 + 1);
                if (!WorldGen.InWorld(x, y, 1))
                    continue;
                Tile tile = Main.tile[x, y];
                if (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Shimmer && Main.tile[x, y - 1].LiquidAmount == 0)
                {
                    Dust d = Dust.NewDustDirect(new Vector2(x * 16, y * 16 + 16 - tile.LiquidAmount / 16), 16, 4, DustID.Blood, 0f, -1f, 0, default, 1.3f);
                    d.noGravity = Main.rand.NextBool();
                }
            }
        }

        public override void ClearWorld() => Timer = 0;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Timer > 0)
                tag["sanguineShimmer"] = Timer;
        }

        public override void LoadWorldData(TagCompound tag) => Timer = tag.GetInt("sanguineShimmer");
        public override void NetSend(BinaryWriter writer) => writer.Write(Timer);
        public override void NetReceive(BinaryReader reader) => Timer = reader.ReadInt32();
    }

    /// <summary>
    /// Objets jetés dans le Shimmer pendant la Sanguine Shimmer (le serveur ou le solo transforme). [technique] tModLoader
    /// n'a pas de crochet de transmutation pour les GlobalItem : l'objet est changé dès qu'il touche le Shimmer, avant la
    /// transmutation de Terraria (qui attend un peu), et marqué « shimmered » pour qu'elle ne passe plus.
    /// </summary>
    public class SanguineShimmerItem : GlobalItem
    {
        public override void Update(Item item, ref float gravity, ref float maxFallSpeed)
        {
            if (!item.shimmerWet || item.shimmered || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int drained = ModContent.ItemType<DrainedCatarachedrae>(), catarachedrae = ModContent.ItemType<Catarachedrae>();
            if (!SanguineShimmer.Active)
            {
                // Elle se vide de son sang dans le Shimmer (page de la Drained Catarachedrae)
                if (item.type == catarachedrae)
                {
                    SanguineShimmer.Start();
                    Transform(item, drained, item.stack);
                }
                return;
            }
            if (item.type == drained)
            {
                SanguineShimmer.End();
                Transform(item, catarachedrae, item.stack);
                return;
            }
            if (SanguineShimmer.Special.TryGetValue(item.type, out int to))
            {
                Transform(item, to, item.stack);
                return;
            }
            // [choix] Les Blood Orbs ne se multiplient pas elles-mêmes
            int orbs = item.createTile >= TileID.Dirt || item.createWall > WallID.None || item.IsACoin || item.type == ModContent.ItemType<BloodOrb>()
                ? 0 : SanguineShimmer.Orbs(item.rare);
            if (orbs > 0)
                Transform(item, ModContent.ItemType<BloodOrb>(), (long)orbs * item.stack);
        }

        private static void Transform(Item item, int to, long count)
        {
            Vector2 center = item.Center;
            int max = ContentSamples.ItemsByType[to].maxStack;
            item.SetDefaults(to);
            item.stack = (int)Math.Min(count, max);
            item.Center = center;
            item.shimmered = true;
            item.velocity = new Vector2(0f, -2f);
            count -= item.stack;
            while (count > 0)
            {
                int n = (int)Math.Min(count, max);
                int i = Item.NewItem(item.GetSource_Misc("SanguineShimmer"), center, to, n);
                Main.item[i].shimmered = true;
                Main.item[i].velocity = new Vector2(Main.rand.NextFloat(-1f, 1f), -2f);
                count -= n;
            }
            for (int i = 0; i < 15; i++)
                Dust.NewDust(center - new Vector2(10f), 20, 20, DustID.Blood, 0f, -2f);
            SoundEngine.PlaySound(SoundID.NPCDeath13, center);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItemsWithShimmer, number: item.whoAmI, number2: 1f);
        }
    }
}
