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
    /// Wiki: Sanguine Shimmer.txt — a Catarachedrae thrown into Shimmer makes it sanguine (and becomes a Drained
    /// Catarachedrae, per that item's page); it turns back into Shimmer after 10 minutes, or right away if a
    /// Drained Catarachedrae is thrown in (given back as a Catarachedrae). Meanwhile, thrown items are "sanguined":
    /// special transmutations of `Recipes_Sanguine Shimmer_register` (Flower of Happiness → Deadflower, Catarachedrae →
    /// Sanguined Catarachedrae), otherwise Blood Orbs by rarity (the page's table); blocks and walls do not change.
    /// [choix, to be validated] "10 in-game minutes": 10 real minutes (10 minutes of the game clock are only 10 s);
    /// all Shimmer in the world is sanguine at once (the mod cannot add a liquid): blood drops above
    /// visible Shimmer; start and end messages written here; items that place a block or a wall: nothing; Blood Orbs per
    /// item of the stack. Coins: permanent max HP (<see cref="SanguinePlayer"/>, 14/12). TODO: entities (the page gives
    /// no transformation for them).
    /// </summary>
    public class SanguineShimmer : ModSystem
    {
        public const int Duration = 10 * 60 * 60;
        public static int Timer;
        public static bool Active => Timer > 0;

        /// <summary>Blood Orbs per Terraria rarity (0 to 11), the page's table.</summary>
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

        /// <summary>Blood Orbs given by an item of this rarity (0: none).</summary>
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
            return 0; // -1 and below, Draedon's Arsenal, Nightmare (Calamity Red), others
        }

        /// <summary>Special transmutations (Recipes_Sanguine Shimmer_register), resolved by name.</summary>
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
            // Blood drops above the Shimmer on screen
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
    /// Items thrown into Shimmer during the Sanguine Shimmer (the server or single player transforms them). [technique] tModLoader
    /// has no transmutation hook for GlobalItem: the item is changed as soon as it touches Shimmer, before
    /// Terraria's transmutation (which waits a little), and marked "shimmered" so that it no longer happens.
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
                // It drains its blood into the Shimmer (Drained Catarachedrae's page)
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
            // Coins: permanent max HP for the player who threw them
            if (SanguinePlayer.IsSanguineCoin(item))
            {
                SanguinePlayer.Sanguinate(item);
                return;
            }
            // [choix] Blood Orbs do not multiply themselves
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
    /// "Coin sanguinations" (page, 14/12): coins thrown into the Sanguine Shimmer give permanent max HP to the
    /// player who threw them. Price of 1 HP, by tier of HP already gained: up to 20: 5 gold; 40: 50 gold; 60: 1 platinum;
    /// 80: 15 platinum; 100: 75 platinum; 200: 1 Cosmilite Coin; 350: 50 Cosmilite Coins; 500: 1 Klepticoin. After that,
    /// coins are no longer affected. [choix] Terraria coins pay the tiers up to 100, Cosmilite Coins
    /// from 100 to 350, Klepticoins from 350 to 500 (each tier has its currency); what is left of a stack is given back (the
    /// change in Terraria coins); a stack that cannot pay anything is not affected. Player: the one the item is
    /// reserved for (the thrower), otherwise the closest.
    /// </summary>
    public class SanguinePlayer : ModPlayer
    {
        public const int Max = 500;
        /// <summary>(HP reached at the end of the tier, price of 1 HP in copper coins) for Terraria coins.</summary>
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

        /// <summary>HP paid by <paramref name="amount"/> of a currency, starting from <paramref name="bonus"/>; returns the rest.</summary>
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

        /// <summary>Server or single player: the stack touches the Sanguine Shimmer.</summary>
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
            // Giving back the change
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

        /// <summary>Packet received: server -> clients (gain), or client -> server (on arrival).</summary>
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
