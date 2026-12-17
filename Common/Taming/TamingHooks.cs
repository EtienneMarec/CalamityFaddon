using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CalamityMod;
using CalamityMod.NPCs.Abyss;
using CalamityMod.NPCs.Crabulon;
using CalamityMod.NPCs.Leviathan;
using CalamityMod.NPCs.Providence;
using CalamityFandom.Content.NPCs.Perforators;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Taming
{
    /// <summary>Projectiles of the (Taming) methods: counted only once, without hurting the boss.</summary>
    public class TamingGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Counted;
        /// <summary>Beach ball (Golem): contacts of the previous tick, delay before the next counted hit, stillness.</summary>
        public bool TouchedPlayer, TouchedGolem;
        public int HitCooldown, StillTicks;

        /// <summary>Golem alive and tamable (seen by clients too: the list of defeated bosses is synchronized).</summary>
        public static bool GolemTamable()
        {
            var e = TamingSystem.Get("Golem");
            return e != null && !TamingSystem.Untamable.Contains(e.Key) && TamingSystem.FindMain(e) != null;
        }

        // [validé 31/10] The ball must not get stuck: during an attempt, it does not disappear and, still for 3 s,
        // it is thrown back into the air (on the projectile owner's side, which simulates it)
        public override void PostAI(Projectile projectile)
        {
            if (projectile.type != ProjectileID.BeachBall || projectile.owner != Main.myPlayer || !GolemTamable())
                return;
            projectile.timeLeft = System.Math.Max(projectile.timeLeft, 600);
            if (projectile.velocity.Length() > 0.5f)
            {
                StillTicks = 0;
                return;
            }
            if (++StillTicks < 3 * 60)
                return;
            StillTicks = 0;
            projectile.velocity = new Vector2(Main.rand.NextFloat(-4f, 4f), -10f);
            projectile.netUpdate = true;
        }

        // Fights are only tracked by the server: here, only "the boss is tamable" (synchronized list)
        public override bool? CanHitNPC(Projectile projectile, NPC target) =>
            TamingSystem.EntryOf(target.type) is { } e && !TamingSystem.Untamable.Contains(e.Key) && TamingMethods.IsMethodProjectile(projectile.type, target.type)
                ? false : null;
    }

    public class TamingGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public const string LeviathanKey = "Leviathan and Anahita";
        public const string SlimeGodKey = "The Slime God";
        /// <summary>
        /// Growth (King Slime, Queen Slime), computed by the server and sent to the clients. [technique] Applied to the
        /// drawing (PreDraw/PostDraw) and to the hitbox after the AI, without touching NPC.scale: Calamity's King Slime AI
        /// recomputes scale on each tick in its PreAI, which runs before ours.
        /// </summary>
        private float grown = 1f;
        private float drawnScale;
        public const float MaxGrowth = 0.5f;

        // [validé 31/10] Tamed, not defeated: no "... has been defeated!" when its loot drops (the game announces it
        // when the loot drops), only "... has been tamed!"
        public override bool ModifyDeathMessage(NPC npc, ref Terraria.Localization.NetworkText customText, ref Color color) =>
            !TamingSystem.TamingNow;

        // "Killing a boss will make it untamable"
        public override void OnKill(NPC npc)
        {
            // "The Estranged Sons cannot be killed for the tame to work"
            if (npc.type == ModContent.NPCType<EstrangedSonHead>() && TamingSystem.Fights.TryGetValue("The Perforators", out var perf))
                perf.Harmed = true;
            if (TamingSystem.TamingNow || TamingLeave.IsLeaving(npc) || TamingSystem.EntryOf(npc.type) is not { } e || !TamingSystem.Untamable.Add(e.Key))
                return;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // "Summon Providence, the Profaned Goddess while the Profaned Guardians are alive"
            if (npc.type == ModContent.NPCType<Providence>())
                TamingSystem.AddProgress("Profaned Guardians", 1f);
            // "Spawn 50 worms during the fight. Each worm will transform into an Estranged Son after around 5 seconds"
            // (worm released, or out of a Worm Statue)
            if (npc.type == NPCID.Worm && TamingSystem.Active("The Perforators") != null)
                wormTransform = 5 * 60;
            // "Spawning a goldfish during the fight will cause Leviathan to awaken early": Anahita calls Leviathan
            // as at 40% life (Calamity's LeviathanSpawner projectile)
            if ((npc.type == NPCID.Goldfish || npc.type == NPCID.GoldfishWalker) && TamingSystem.Active(LeviathanKey) != null)
                foreach (var ana in Main.ActiveNPCs)
                    if (ana.ModNPC is Anahita anahita && !anahita.HasBegunSummoningLeviathan && !NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>()))
                    {
                        Projectile.NewProjectile(ana.GetSource_FromAI(), ana.Center, Vector2.Zero, ModContent.ProjectileType<CalamityMod.Projectiles.Boss.LeviathanSpawner>(), 0, 0f);
                        anahita.HasBegunSummoningLeviathan = true;
                        ana.netUpdate = true;
                    }
            // Colossal Squid spawned during the Moon Lord fight
            if (npc.type == ModContent.NPCType<ColossalSquid>() && TamingSystem.Active("Moon Lord") is { } ml)
                ml.Flag = true;
        }

        private int wormTransform;

        public override bool PreAI(NPC npc)
        {
            // [validé 31/10] Worms do not die during the Perforators fight (their attacks killed them before they
            // became Estranged Sons); checked everywhere, clients also hit NPCs
            if (npc.type == NPCID.Worm && NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.Perforator.PerforatorHive>()))
                npc.dontTakeDamage = true;
            if (wormTransform > 0 && --wormTransform == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (TamingSystem.Active("The Perforators") != null)
                {
                    int son = NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<EstrangedSonHead>());
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: son);
                    TamingSystem.AddProgress("The Perforators", 1f);
                }
                npc.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                return false;
            }
            return true;
        }

        // King Slime "will grow larger as he is sprayed, reaching a maximum size of 100% larger"; Queen Slime "will grow
        // 1% larger with each balloon". [validé 31/10] Capped at ×1.5: King Slime is already big (Calamity draws him
        // up to ×1.5 depending on his life), ×2 on top of that was far too big on screen.
        public override void PostAI(NPC npc)
        {
            if (npc.type != NPCID.KingSlime && npc.type != NPCID.QueenSlimeBoss)
                return;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                var e = TamingSystem.EntryOf(npc.type);
                float target = e != null && TamingSystem.Active(e.Key) is { } f ? 1f + MaxGrowth * System.Math.Clamp(f.Progress / e.Goal, 0f, 1f) : 1f;
                if (System.Math.Abs(target - grown) >= 0.01f || target == 1f && grown != 1f)
                {
                    grown = target;
                    npc.netUpdate = true;
                }
            }
            // King Slime's hitbox (Calamity's formula: 98 × 92 × scale), grown from the bottom, as its AI does
            if (npc.type == NPCID.KingSlime)
            {
                int width = (int)(98f * npc.scale * grown), height = (int)(92f * npc.scale * grown);
                if (width != npc.width || height != npc.height)
                {
                    npc.position.X += npc.width / 2 - width / 2;
                    npc.position.Y += npc.height - height;
                    npc.width = width;
                    npc.height = height;
                }
            }
        }

        public override bool PreDraw(NPC npc, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            drawnScale = npc.scale;
            if (grown != 1f)
                npc.scale *= grown;
            return true;
        }

        public override void PostDraw(NPC npc, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            npc.scale = drawnScale;

        public override void SendExtraAI(NPC npc, Terraria.ModLoader.IO.BitWriter bitWriter, System.IO.BinaryWriter binaryWriter)
        {
            if (npc.type == NPCID.KingSlime || npc.type == NPCID.QueenSlimeBoss)
                binaryWriter.Write(grown);
        }

        public override void ReceiveExtraAI(NPC npc, Terraria.ModLoader.IO.BitReader bitReader, System.IO.BinaryReader binaryReader)
        {
            if (npc.type == NPCID.KingSlime || npc.type == NPCID.QueenSlimeBoss)
                grown = binaryReader.ReadSingle();
        }

        // Colossal Squid (Moon Lord) and wyverns (Storm Weaver) "will ignore boss zen": Calamity's reduction is cancelled
        private static int ZenException(Player player)
        {
            if (TamingSystem.Active("Moon Lord") != null && (player.Calamity().ZoneAbyssLayer3 || player.Calamity().ZoneAbyssLayer4))
                return ModContent.NPCType<ColossalSquid>();
            if (TamingSystem.Active("Storm Weaver") != null && player.ZoneSkyHeight)
                return 0;
            // "Blight slimes will ignore boss zen while the Slime God is alive"
            if (TamingSystem.Active(SlimeGodKey) != null && (player.ZoneCorrupt || player.ZoneCrimson))
                return player.ZoneCorrupt ? ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.EbonianBlightSlime>()
                    : ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.CrimulanBlightSlime>();
            return -1;
        }

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (ZenException(player) < 0 || !player.Calamity().isNearbyBoss)
                return;
            spawnRate = System.Math.Max(1, spawnRate / 5);
            maxSpawns = System.Math.Max(maxSpawns, 3);
        }

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            int only = ZenException(spawnInfo.Player);
            if (only < 0 || !spawnInfo.Player.Calamity().isNearbyBoss)
                return;
            foreach (int key in pool.Keys.ToList())
                if (key != only)
                    pool.Remove(key);
        }

        // Zoologist: "Soothing" (one boss per day), after her shop
        public override void ModifyActiveShop(NPC npc, string shopName, Item[] items)
        {
            if (npc.type != NPCID.BestiaryGirl || TamingSystem.SoothedToday)
                return;
            int slot = 0;
            foreach (var e in TamingSystem.Entries.Where(e => TamingSystem.Untamable.Contains(e.Key)))
            {
                while (slot < items.Length && items[slot] != null && !items[slot].IsAir)
                    slot++;
                if (slot >= items.Length)
                    break;
                items[slot] = SoothingService.Create(e);
            }
        }
    }

    /// <summary>"Place 100 books during the fight" (Hive Mind); "Place 100 graves in the dungeon" (Polterghast).</summary>
    public class TamingGlobalTile : GlobalTile
    {
        public override void PlaceInWorld(int i, int j, int type, Item item)
        {
            if (type == TileID.Books && TamingSystem.Get("The Hive Mind") is { } hive && TamingSystem.FindMain(hive) != null)
                TamingSystem.Report(hive.Key, 1f);
            else if (type == TileID.Tombstones && Main.wallDungeon[Main.tile[i, j].WallType])
                TamingSystem.ReportGrave(Main.myPlayer);
        }
    }

    /// <summary>Food (Eater of Worlds) and Yharic Delight (Crabulon).</summary>
    public class TamingGlobalItem : GlobalItem
    {
        public override void OnConsumeItem(Item item, Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            // "Consume 3 Food items throughout the fight": the food counts when its Well Fed ends (TamingPlayer)
            if (TamingPlayer.IsWellFed(item.buffType) && TamingSystem.Get(TamingPlayer.EaterKey) is { } eow && TamingSystem.FindMain(eow) != null)
            {
                var taming = player.GetModPlayer<TamingPlayer>();
                taming.PendingFood = item.type;
                // [validé 31/10] Calamity++: notified as soon as it is eaten (and again at the end of Well Fed)
                if (TamingSystem.EaterDistinctFoods && taming.AlreadyEaten(item.type))
                    TamingPlayer.TellSameFood(item.type);
            }
            // "Consume a Yharic Delight while Crabulon is passive right after spawning": the 5 s window is
            // checked where the fight is tracked (TamingSystem.AddProgress)
            if (item.type == WikiData.WikiRecipes.ResolveItem("Yharic Delight") && NPC.AnyNPCs(ModContent.NPCType<Crabulon>()))
                TamingSystem.Report("Crabulon", 1f);
        }
    }

    public class TamingPlayer : ModPlayer
    {
        private bool dashCounted;

        public const string EaterKey = "Eater of Worlds";
        /// <summary>Last food eaten during the fight against the Eater of Worlds, waiting for its Well Fed to end.</summary>
        public int PendingFood;
        /// <summary>Well Fed time left on the previous tick (-1: no Well Fed).</summary>
        private int lastWellFedTime = -1;
        /// <summary>Foods already counted during this fight (Calamity++: 3 different ones).</summary>
        private readonly HashSet<int> eatenFoods = new();

        public static bool IsWellFed(int buff) => buff is BuffID.WellFed or BuffID.WellFed2 or BuffID.WellFed3;

        public bool AlreadyEaten(int food) => eatenFoods.Contains(food);

        public static void TellSameFood(int food) =>
            Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Taming.Food.Same", Lang.GetItemNameValue(food)), Color.LightPink);

        /// <summary>
        /// Eater of Worlds: "Consume 3 Food items throughout the fight. Note that the Well Fed buff must run out before
        /// another food item can be counted as eaten". [validé 31/10] A food eaten during the fight counts when its
        /// Well Fed ends by itself: removing it with a right click cancels it. Calamity++ (Balance/taming.json): 3
        /// different foods. [choix] If food is eaten again during a Well Fed, the last food counts.
        /// </summary>
        public override void PostUpdateBuffs()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            var eow = TamingSystem.Get(EaterKey);
            if (eow == null || TamingSystem.FindMain(eow) == null)
            {
                PendingFood = 0;
                eatenFoods.Clear();
            }
            int time = -1;
            for (int i = 0; i < Player.MaxBuffs; i++)
                if (IsWellFed(Player.buffType[i]) && Player.buffTime[i] > 0)
                    time = Player.buffTime[i];
            if (time < 0 && lastWellFedTime >= 0 && PendingFood > 0)
            {
                // The buff is gone: normal end (1 or 2 ticks were left), or removed with a right click
                if (lastWellFedTime > 2)
                    Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Taming.Food.Cancelled"), Color.LightPink);
                else if (TamingSystem.EaterDistinctFoods && !eatenFoods.Add(PendingFood))
                    TellSameFood(PendingFood);
                else
                {
                    eatenFoods.Add(PendingFood);
                    CombatText.NewText(Player.Hitbox, Color.HotPink, Language.GetTextValue("Mods.CalamityFandom.Taming.Food.Digested",
                        Lang.GetItemNameValue(PendingFood)));
                    TamingSystem.Report(EaterKey, 1f);
                }
                PendingFood = 0;
            }
            lastWellFedTime = time;
        }

        // "Dash directly into the Destroyers head segment with a dash 5 times. Note that the dash must not deal damage"
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Player.dashDelay >= 0)
            {
                dashCounted = false;
                return;
            }
            if (dashCounted)
                return;
            foreach (var head in Main.ActiveNPCs)
            {
                if (head.type == NPCID.TheDestroyer && head.Hitbox.Intersects(Player.Hitbox))
                {
                    dashCounted = true;
                    TamingSystem.Report("The Destroyer", 1f);
                    break;
                }
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.whoAmI == Main.myPlayer)
                TamingSystem.ReportHurt();
        }

        public override bool CanBuyItem(NPC vendor, Item[] shopInventory, Item item) =>
            item.ModItem is not SoothingService s || !TamingSystem.SoothedToday && TamingSystem.Untamable.Contains(s.Key);

        public override void PostBuyItem(NPC vendor, Item[] shopInventory, Item item)
        {
            if (item.ModItem is not SoothingService s)
                return;
            TamingSystem.ReportSoothe(s.Key);
            item.TurnToAir();
            if (Main.mouseItem.ModItem is SoothingService)
                Main.mouseItem.TurnToAir();
            // [validé 31/10] "Only one boss can be soothed per day": every offer disappears from the open shop
            // until the next day (the server then confirms through the world synchronization)
            TamingSystem.SoothedToday = true;
            for (int i = 0; i < shopInventory.Length; i++)
                if (shopInventory[i]?.ModItem is SoothingService)
                    shopInventory[i].TurnToAir();
        }
    }

    /// <summary>
    /// "Send 150 messages in chat" (The Devourer of Gods): the words "DoG", "sucks", "stupid", "bad boss" and
    /// "worm boss" each count one more point, "providence" counts 5 points. Read where messages are handled
    /// (server, or single player). "The word "providence" will enrage the Devourer of Gods": <see cref="DevourerEnrage"/>.
    /// </summary>
    public class TamingChat : ModSystem
    {
        private static readonly Regex Insults = new(@"\b(dog|sucks|stupid|bad boss|worm boss)\b", RegexOptions.IgnoreCase);
        private static readonly Regex Providence = new(@"\bprovidence\b", RegexOptions.IgnoreCase);

        public override void Load() => On_ChatCommandProcessor.ProcessIncomingMessage += OnMessage;

        private static void OnMessage(On_ChatCommandProcessor.orig_ProcessIncomingMessage orig, ChatCommandProcessor self, ChatMessage message, int clientId)
        {
            orig(self, message, clientId);
            HungaryDelight(message.Text, clientId);
            if (!string.IsNullOrWhiteSpace(message.Text) && Providence.IsMatch(message.Text))
                DevourerEnrage.Enrage();
            const string key = "The Devourer of Gods";
            if (string.IsNullOrWhiteSpace(message.Text) || TamingSystem.Active(key) == null)
                return;
            float points = Providence.IsMatch(message.Text) ? 5f : 1f;
            points += Insults.Matches(message.Text).Count;
            TamingSystem.AddProgress(key, points);
        }

        public const string HungaryLine = "Yo, I'm Hungary !!";
        /// <summary>Yharic Delight already given during the Traveling Merchant's current visit.</summary>
        private static bool served;

        /// <summary>
        /// [validé 31/10] Calamity++ (Balance/taming.json): type exactly "Yo, I'm Hungary !!" within 10 blocks of the
        /// Traveling Merchant; he answers and gives a Yharic Delight (Crabulon's Taming before the end of the game). [validé 31/10]
        /// Only one per visit to town (all players together). [choix] Typographic apostrophe accepted, surrounding spaces
        /// ignored, capitals required.
        /// </summary>
        private static void HungaryDelight(string text, int clientId)
        {
            if (!TamingSystem.HungaryDelight || text == null || text.Replace('’', '\'').Trim() != HungaryLine)
                return;
            int who = Main.netMode == NetmodeID.SinglePlayer ? Main.myPlayer : clientId;
            if (who < 0 || who >= Main.maxPlayers)
                return;
            Player player = Main.player[who];
            NPC merchant = null;
            foreach (var n in Main.ActiveNPCs)
                if (n.type == NPCID.TravellingMerchant && n.WithinRange(player.Center, 160f))
                    merchant = n;
            if (merchant == null || served)
                return;
            int delight = WikiData.WikiRecipes.ResolveItem("Yharic Delight");
            if (delight <= 0)
                return;
            served = true;
            player.QuickSpawnItem(new EntitySource_Gift(merchant), delight);
            var reply = NetworkText.FromKey("Mods.CalamityFandom.Taming.Hungary", player.name);
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(reply, Color.LightGreen);
            else
                Main.NewText(reply.ToString(), Color.LightGreen);
        }

        // The merchant has left: the next visit gives a right to a Yharic Delight again
        public override void PostUpdateNPCs()
        {
            if (served && !NPC.AnyNPCs(NPCID.TravellingMerchant))
                served = false;
        }

        public override void ClearWorld() => served = false;
    }

    /// <summary>Soothing of a boss sold by the Zoologist (Taming page, Soothing section): nothing stays in the inventory.</summary>
    public class SoothingService : ModItem
    {
        public string Key = "";

        public override string Texture => "Terraria/Images/Item_" + ItemID.LovePotion;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Pink;
        }

        // Bought with a right click or without the mouse: never stays in the inventory
        public override void UpdateInventory(Player player) => Item.TurnToAir();

        /// <summary>Chosen prices (the page gives none): 2 gold before Hardmode, 10 gold in Hardmode, 50 gold after the Moon Lord.</summary>
        public static readonly int[] Prices = { Item.buyPrice(gold: 2), Item.buyPrice(gold: 10), Item.buyPrice(gold: 50) };

        public static Item Create(TamingSystem.Entry e)
        {
            var item = new Item(ModContent.ItemType<SoothingService>());
            ((SoothingService)item.ModItem).Key = e.Key;
            item.shopCustomPrice = Prices[e.Tier];
            item.SetNameOverride(Language.GetTextValue("Mods.CalamityFandom.Taming.SootheName", e.Key));
            return item;
        }
    }
}

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// The Slime God: "blight slimes will ignore boss zen while the Slime God is alive". The Slime God's core counts
    /// as 10 enemies (npcSlots): Terraria's spawn cap was always reached and no Blight Slime
    /// came (feedback of 08/12). [technique] During an attempt, [validé 08/12] every 4 s, a Blight Slime spawns
    /// 35-55 blocks from a player who is in an evil biome, as long as there are fewer than 4 of that kind around them:
    /// the biome's own; in Calamity++, both kinds, one of each color in turn (TamingSystem.SlimeGodBothBlights).
    /// </summary>
    public class BlightSlimeSpawner : ModSystem
    {
        public const int MaxNearby = 4, EveryTicks = 240;
        /// <summary>Color of the next Blight Slime, per player, when both are possible (0 ebonian, 1 crimulan).</summary>
        private static readonly int[] next = new int[Main.maxPlayers];

        public override void PostUpdateNPCs()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % EveryTicks != 0
                || TamingSystem.Active(TamingGlobalNPC.SlimeGodKey) == null)
                return;
            int ebonian = ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.EbonianBlightSlime>();
            int crimulan = ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.CrimulanBlightSlime>();
            foreach (var player in Main.ActivePlayers)
            {
                if (player.dead || !player.ZoneCorrupt && !player.ZoneCrimson)
                    continue;
                bool ebon = player.ZoneCorrupt || TamingSystem.SlimeGodBothBlights;
                bool crim = player.ZoneCrimson || TamingSystem.SlimeGodBothBlights;
                int kind = ebon && crim ? next[player.whoAmI] : ebon ? 0 : 1;
                next[player.whoAmI] = 1 - kind;
                TrySpawn(player, kind == 0 ? ebonian : crimulan);
            }
        }

        private static void TrySpawn(Player player, int type)
        {
            if (Main.npc.Count(n => n.active && n.type == type && n.WithinRange(player.Center, 2400f)) >= MaxNearby)
                return;
            Point center = player.Center.ToTileCoordinates();
            for (int attempt = 0; attempt < 20; attempt++)
            {
                int x = center.X + (Main.rand.NextBool() ? 1 : -1) * Main.rand.Next(35, 56);
                for (int y = center.Y - 25; y <= center.Y + 25; y++)
                {
                    if (!WorldGen.InWorld(x, y - 2, 10) || !WorldGen.InWorld(x, y + 1, 10) || !WorldGen.SolidTile(x, y + 1))
                        continue;
                    bool free = true;
                    for (int dy = -2; dy <= 0 && free; dy++)
                    {
                        Tile t = Main.tile[x, y + dy];
                        free = !WorldGen.SolidTile(x, y + dy) && !(t.LiquidAmount > 0 && t.LiquidType == LiquidID.Lava);
                    }
                    if (!free)
                        continue;
                    int i = NPC.NewNPC(new EntitySource_WorldEvent(), x * 16 + 8, y * 16, type);
                    if (i < Main.maxNPCs && Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: i);
                    return;
                }
            }
        }
    }

    /// <summary>
    /// [choix 14/12] "providence" enrages The Devourer of Gods (Taming page): Calamity has no enrage to trigger, it
    /// is done here. 10 s (each new "providence" restarts the count): the head goes 35% faster, contact +25%, the whole
    /// worm is tinted red. In both modes, with or without a Taming attempt.
    /// </summary>
    public class DevourerEnrage : GlobalNPC
    {
        public const int Duration = 600;
        public const float ExtraSpeed = 0.35f, ExtraDamage = 1.25f;

        public override bool InstancePerEntity => true;
        public int Timer;

        private static bool IsDevourer(int type) => type == ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsHead>()
            || type == ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsBody>()
            || type == ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsTail>();

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => IsDevourer(entity.type);

        /// <summary>Server or single player: enrages the head.</summary>
        public static void Enrage()
        {
            int head = ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsHead>();
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.type == head)
                {
                    bool already = npc.GetGlobalNPC<DevourerEnrage>().Timer > 0;
                    npc.GetGlobalNPC<DevourerEnrage>().Timer = Duration;
                    npc.netUpdate = true;
                    if (!already)
                        Terraria.Audio.SoundEngine.PlaySound(SoundID.Roar, npc.Center);
                }
        }

        /// <summary>The worm is enraged (head, or segment whose head is).</summary>
        public static bool Enraged(NPC npc)
        {
            NPC head = npc.realLife >= 0 && npc.realLife < Main.maxNPCs ? Main.npc[npc.realLife] : npc;
            return head.active && head.TryGetGlobalNPC(out DevourerEnrage g) && g.Timer > 0;
        }

        public override void PostAI(NPC npc)
        {
            if (Timer <= 0)
                return;
            Timer--;
            if (npc.type == ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsHead>())
                npc.position += npc.velocity * ExtraSpeed;
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (Enraged(npc))
                modifiers.SourceDamage *= ExtraDamage;
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (Enraged(npc))
                drawColor = Color.Lerp(drawColor, new Color(255, 60, 60), 0.4f);
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, System.IO.BinaryWriter binaryWriter) => binaryWriter.Write((short)Timer);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, System.IO.BinaryReader binaryReader) => Timer = binaryReader.ReadInt16();
    }
}
