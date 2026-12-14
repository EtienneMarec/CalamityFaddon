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
    /// objet de la pile. Pièces : PV max permanents (<see cref="SanguinePlayer"/>, 14/12). TODO : entités (la page n'en
    /// donne aucune transformation).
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
            // Pièces : PV max permanents pour le joueur qui les a jetées
            if (SanguinePlayer.IsSanguineCoin(item))
            {
                SanguinePlayer.Sanguinate(item);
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

    /// <summary>
    /// « Coin sanguinations » (page, 14/12) : des pièces jetées dans la Sanguine Shimmer donnent des PV max permanents au
    /// joueur qui les a jetées. Prix d'1 PV, par palier de PV déjà gagnés : jusqu'à 20 : 5 or ; 40 : 50 or ; 60 : 1 platine ;
    /// 80 : 15 platine ; 100 : 75 platine ; 200 : 1 Cosmilite Coin ; 350 : 50 Cosmilite Coins ; 500 : 1 Klepticoin. Ensuite,
    /// les pièces ne sont plus touchées. [choix] Les pièces de Terraria paient les paliers jusqu'à 100, les Cosmilite Coins
    /// de 100 à 350, les Klepticoins de 350 à 500 (chaque palier a sa monnaie) ; ce qui reste d'une pile est rendu (la
    /// monnaie en pièces de Terraria) ; une pile qui ne peut rien payer n'est pas touchée. Joueur : celui à qui l'objet est
    /// réservé (le lanceur), sinon le plus proche.
    /// </summary>
    public class SanguinePlayer : ModPlayer
    {
        public const int Max = 500;
        /// <summary>(PV atteints à la fin du palier, prix d'1 PV en pièces de cuivre) pour les pièces de Terraria.</summary>
        private static readonly (int upTo, long price)[] CoinTiers =
        {
            (20, 5 * 10000L), (40, 50 * 10000L), (60, 1000000L), (80, 15 * 1000000L), (100, 75 * 1000000L),
        };

        public int Bonus;

        private static int Cosmilite => ModContent.TryFind("CalamityFandom", "CosmiliteCoin", out ModItem i) ? i.Type : -1;
        private static int Klepticoin => ModContent.TryFind("CalamityFandom", "Klepticoin", out ModItem i) ? i.Type : -1;

        public static bool IsSanguineCoin(Item item) => item.type is ItemID.CopperCoin or ItemID.SilverCoin or ItemID.GoldCoin or ItemID.PlatinumCoin
            || item.type == Cosmilite || item.type == Klepticoin;

        private static long CopperOf(int type) => type switch
        {
            ItemID.CopperCoin => 1, ItemID.SilverCoin => 100, ItemID.GoldCoin => 10000, ItemID.PlatinumCoin => 1000000, _ => 0,
        };

        /// <summary>PV que paie <paramref name="amount"/> d'une monnaie, à partir de <paramref name="bonus"/> ; renvoie le reste.</summary>
        public static long Pay(int type, long amount, ref int bonus)
        {
            if (CopperOf(type) > 0)
            {
                long copper = amount * CopperOf(type);
                foreach (var (upTo, price) in CoinTiers)
                    while (bonus < upTo && copper >= price)
                    {
                        copper -= price;
                        bonus++;
                    }
                return copper;
            }
            if (type == Cosmilite)
            {
                while (bonus >= 100 && bonus < 200 && amount >= 1) { amount--; bonus++; }
                while (bonus >= 200 && bonus < 350 && amount >= 50) { amount -= 50; bonus++; }
                return amount;
            }
            if (type == Klepticoin)
                while (bonus >= 350 && bonus < Max && amount >= 1) { amount--; bonus++; }
            return amount;
        }

        /// <summary>Serveur ou solo : la pile touche la Sanguine Shimmer.</summary>
        public static void Sanguinate(Item item)
        {
            int owner = item.playerIndexTheItemIsReservedFor;
            Player p = owner >= 0 && owner < Main.maxPlayers && Main.player[owner].active ? Main.player[owner]
                : Main.player[Player.FindClosest(item.position, item.width, item.height)];
            if (!p.active)
                return;
            var sp = p.GetModPlayer<SanguinePlayer>();
            int bonus = sp.Bonus;
            long rest = Pay(item.type, item.stack, ref bonus);
            if (bonus == sp.Bonus)
                return;
            int gained = bonus - sp.Bonus;
            sp.Bonus = bonus;
            Vector2 center = item.Center;
            int type = item.type;
            item.TurnToAir();
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItem, number: item.whoAmI);
            // Rendu de la monnaie
            if (CopperOf(type) > 0)
                foreach (var (coin, unit) in new[] { (ItemID.PlatinumCoin, 1000000L), (ItemID.GoldCoin, 10000L), (ItemID.SilverCoin, 100L), (ItemID.CopperCoin, 1L) })
                {
                    long n = rest / unit;
                    rest %= unit;
                    if (n > 0)
                        Main.item[Item.NewItem(item.GetSource_Misc("SanguineShimmer"), center, coin, (int)n)].shimmered = true;
                }
            else if (rest > 0)
                Main.item[Item.NewItem(item.GetSource_Misc("SanguineShimmer"), center, type, (int)rest)].shimmered = true;
            CombatText.NewText(p.Hitbox, new Color(220, 40, 70), $"+{gained} max HP");
            for (int i = 0; i < 20; i++)
                Dust.NewDust(center - new Vector2(10f), 20, 20, DustID.Blood, 0f, -2f);
            SoundEngine.PlaySound(SoundID.Item4, center);
            if (Main.netMode == NetmodeID.Server)
                sp.SyncPlayer(-1, -1, false);
        }

        public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
        {
            health = StatModifier.Default;
            health.Base = Bonus;
            mana = StatModifier.Default;
        }

        public override void SaveData(Terraria.ModLoader.IO.TagCompound tag)
        {
            if (Bonus > 0)
                tag["sanguineHP"] = Bonus;
        }

        public override void LoadData(Terraria.ModLoader.IO.TagCompound tag) => Bonus = Math.Min(Max, tag.GetInt("sanguineHP"));

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.SanguineHealth);
            packet.Write((byte)Player.whoAmI);
            packet.Write((short)Bonus);
            packet.Send(toWho, fromWho);
        }

        public override void CopyClientState(ModPlayer targetCopy) => ((SanguinePlayer)targetCopy).Bonus = Bonus;

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            if (((SanguinePlayer)clientPlayer).Bonus != Bonus)
                SyncPlayer(-1, Main.myPlayer, false);
        }

        /// <summary>Paquet reçu : serveur -> clients (gain), ou client -> serveur (à l'arrivée).</summary>
        public static void Receive(BinaryReader reader, int whoAmI)
        {
            int who = reader.ReadByte();
            int bonus = reader.ReadInt16();
            if (Main.netMode == NetmodeID.Server)
            {
                who = whoAmI;
                Main.player[who].GetModPlayer<SanguinePlayer>().Bonus = bonus;
                Main.player[who].GetModPlayer<SanguinePlayer>().SyncPlayer(-1, whoAmI, false);
            }
            else
                Main.player[who].GetModPlayer<SanguinePlayer>().Bonus = bonus;
        }
    }
}
