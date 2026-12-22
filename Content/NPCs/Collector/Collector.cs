using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Items.Weapons.Melee;
using CalamityFandom.Content.Items.Weapons.Summon;
using CalamityMod;
using CalamityMod.Items.Placeables.FurnitureCosmilite;
using CalamityMod.NPCs.ProfanedGuardians;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Collector
{
    /// <summary>
    /// Wiki: Collector.txt — vendor who sells six items, each one after its Blueprint has been brought to him (taken from the inventory
    /// when "Shop" is chosen). Arrives after Skeletron, once a player has been in the depths of the Dungeon. Spinning attack; drinks a
    /// flask to heal fully. [choix] in docs/decisions.md: single picture of the wiki (no walking frames), depth, heal threshold.
    /// </summary>
    [AutoloadHead]
    public class Collector : ModNPC
    {
        public const string ShopName = "Shop";
        private int flask;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.DangerDetectRange[Type] = 300;
            NPCID.Sets.AttackType[Type] = 3;
            NPCID.Sets.AttackTime[Type] = 40;
            NPCID.Sets.AttackAverageChance[Type] = 10;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) => bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
            new FlavorTextBestiaryInfoElement(this.GetLocalizationKey("Bestiary")),
        });

        public override bool CanTownNPCSpawn(int numTownNPCs) => NPC.downedBoss3 && CollectorSystem.DeepDungeon;

        /// <summary>"The Collector lacks a name prefix".</summary>
        public override List<string> SetNPCNameList() => new() { "" };

        private static string Line(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Collector.Dialogue." + key, args);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            if (NPC.homeless)
            {
                chat.Add(Line("Homeless0"));
                chat.Add(Line("Homeless1"));
                return chat;
            }
            if (Main.bloodMoon)
            {
                for (int i = 0; i < 4; i++)
                    chat.Add(Line("BloodMoon" + i));
                return chat;
            }
            for (int i = 0; i < 5; i++)
                chat.Add(Line("Any" + i));
            if (CollectorSystem.AllUnlocked)
                chat.Add(Line("Complete"), 2.0);
            if (Main.LocalPlayer.ZoneSkyHeight)
                chat.Add(Line("Space"), 2.0);
            if (Polyphemalus.PolyphemalusSystem.Downed)
                chat.Add(Line("Polyphemalus"));
            if (NPC.AnyNPCs(NPCID.Wizard))
                chat.Add(Line("Wizard"));
            if (NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>()))
                chat.Add(Line("Witch"));
            bool slime = NPC.AnyNPCs(ModContent.NPCType<Sloome.Sloome>());
            bool townSlime = false;
            foreach (NPC npc in Main.ActiveNPCs)
                townSlime |= NPCID.Sets.IsTownSlime[npc.type];
            if (townSlime && NPC.AnyNPCs(ModContent.NPCType<Goozmarie.Goozmarie>()))
                chat.Add(Line("Goozmarie"));
            else if (slime || townSlime)
                chat.Add(Line("Slimes"));
            string agent = NPC.GetFirstNPCNameOrNull(ModContent.NPCType<Agent.Agent>());
            if (agent != null)
                chat.Add(Line("Agent", agent));
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2) => button = Language.GetTextValue("LegacyInterface.28");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (!firstButton)
                return;
            if (CollectorSystem.TurnIn(Main.LocalPlayer))
            {
                // His answer first: the new item is in the shop at the next click
                Main.npcChatText = Line("Delivered");
                SoundEngine.PlaySound(SoundID.Item37);
                return;
            }
            shopName = ShopName;
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            int slot = 0;
            for (int i = 0; i < CollectorSystem.Stock.Length; i++)
            {
                if (!CollectorSystem.Unlocked[i])
                    continue;
                while (slot < items.Length && items[slot] is { IsAir: false })
                    slot++;
                if (slot >= items.Length)
                    return;
                items[slot] = new Item(CollectorSystem.Stock[i].item()) { shopCustomPrice = Item.buyPrice(0, CollectorSystem.Stock[i].gold) };
            }
        }

        public override void PostAI()
        {
            if (flask > 0)
                flask--;
            if (flask > 0 || NPC.life <= 0 || NPC.life > NPC.lifeMax / 2 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // "he can heal himself to full health by drinking a flask" — [choix] under half his life, once every 30 seconds
            flask = 1800;
            int healed = NPC.lifeMax - NPC.life;
            NPC.life = NPC.lifeMax;
            NPC.HealEffect(healed);
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item3, NPC.Center);
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 30;
            knockback = 6f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight) => itemWidth = itemHeight = 90;

        /// <summary>The attack is the Collector himself spinning: no weapon to draw.</summary>
        public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
        {
            item = TextureAssets.MagicPixel.Value;
            itemFrame = new Rectangle(0, 0, 1, 1);
            scale = 0f;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            bool spinning = NPC.ai[0] == 15f;
            float turn = spinning ? MathF.Cos((float)Main.timeForVisualEffects * 0.55f) : 1f;
            float sway = NPC.velocity.Y == 0f && NPC.velocity.X != 0f ? MathF.Sin(NPC.position.X * 0.15f) * 0.05f : 0f;
            // The picture faces left
            bool flip = NPC.direction == 1 ^ turn < 0f;
            var scale = new Vector2(Math.Max(0.15f, Math.Abs(turn)), 1f) * NPC.scale;
            spriteBatch.Draw(texture, NPC.Bottom + new Vector2(0f, NPC.gfxOffY + 2f) - screenPos, null, NPC.GetAlpha(drawColor), sway,
                new Vector2(texture.Width / 2f, texture.Height), scale, flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Blueprints turned in (saved in the world) and the condition of his arrival.</summary>
    public class CollectorSystem : ModSystem
    {
        /// <summary>Order of the page. The same index is used by the Blueprints and saved: only add at the end.</summary>
        public static readonly (Func<int> item, int gold)[] Stock =
        {
            (() => ModContent.ItemType<SwiftSword>(), 40),
            (() => ModContent.ItemType<WrenchingWhip>(), 25),
            (() => ModContent.ItemType<HandHook>(), 15),
            (() => ModContent.ItemType<WreckingBall>(), 75),
            (() => ModContent.ItemType<EmergencyDoor>(), 30),
            (() => ModContent.ItemType<Flint>(), 50),
        };

        public static readonly bool[] Unlocked = new bool[6];
        public static bool DeepDungeon;
        public static bool AllUnlocked => Unlocked.All(u => u);

        /// <summary>Takes the player's Blueprints and unlocks their items. Client side in multiplayer.</summary>
        public static bool TurnIn(Player player)
        {
            byte given = 0;
            foreach (Item item in player.inventory)
                if (item is { IsAir: false } && item.ModItem is Blueprint blueprint)
                {
                    // One already known is taken too: it has no other use
                    if (!Unlocked[blueprint.Index])
                        given |= (byte)(1 << blueprint.Index);
                    item.TurnToAir();
                }
            if (given == 0)
                return false;
            Unlock(given);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
                packet.Write((byte)CalamityFandom.ExtraPacket.CollectorBlueprint);
                packet.Write(given);
                packet.Send();
            }
            return true;
        }

        private static void Unlock(byte given)
        {
            for (int i = 0; i < Unlocked.Length; i++)
                Unlocked[i] |= (given & 1 << i) != 0;
        }

        public static void Receive(BinaryReader reader)
        {
            byte given = reader.ReadByte();
            if (Main.netMode != NetmodeID.Server)
                return;
            Unlock(given);
            NetMessage.SendData(MessageID.WorldData);
        }

        public override void PostSetupContent() =>
            // Emergency Door.txt: "obtained by shimmering a cosmilite door"
            ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<CosmiliteDoor>()] = ModContent.ItemType<EmergencyDoorBlueprint>();

        public override void PostUpdateWorld()
        {
            if (DeepDungeon || Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 60 != 0)
                return;
            foreach (Player player in Main.ActivePlayers)
                if (player.ZoneDungeon && player.position.Y > Main.rockLayer * 16.0)
                {
                    DeepDungeon = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                    return;
                }
        }

        public override void ClearWorld()
        {
            Array.Clear(Unlocked);
            DeepDungeon = false;
        }

        private static byte Flags
        {
            get
            {
                byte flags = 0;
                for (int i = 0; i < Unlocked.Length; i++)
                    if (Unlocked[i])
                        flags |= (byte)(1 << i);
                return flags;
            }
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Flags != 0)
                tag["collectorBlueprints"] = Flags;
            if (DeepDungeon)
                tag["deepDungeon"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Unlock(tag.GetByte("collectorBlueprints"));
            DeepDungeon = tag.GetBool("deepDungeon");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Flags);
            writer.Write(DeepDungeon);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Array.Clear(Unlocked);
            Unlock(reader.ReadByte());
            DeepDungeon = reader.ReadBoolean();
        }

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            ClearWorld();
            var shop = new Item[40];
            var collector = ModContent.GetInstance<Collector>();
            collector.ModifyActiveShop(Collector.ShopName, shop);
            test.Expect(shop.All(i => i == null || i.IsAir), "Collector: empty shop without a Blueprint");
            var player = new Player();
            foreach (Blueprint blueprint in ModContent.GetContent<Blueprint>())
                player.inventory[10 + blueprint.Index] = new Item(blueprint.Type);
            bool turned = TurnIn(player);
            collector.ModifyActiveShop(Collector.ShopName, shop);
            test.Expect(turned && AllUnlocked && !TurnIn(player) && player.inventory.All(i => i.IsAir), "Collector: takes the six Blueprints once");
            test.Expect(Enumerable.Range(0, 6).All(i => shop[i]?.type == Stock[i].item() && shop[i].shopCustomPrice == Item.buyPrice(0, Stock[i].gold)),
                "Collector: sells the six items at the prices of the page");
            test.Expect(WikiNames.FindNPCs("Collector").Contains(collector.Type), "Collector: town NPC of the wiki");
            test.Expect(TileID.Sets.OpenDoorID[ModContent.TileType<EmergencyDoorClosed>()] == ModContent.TileType<EmergencyDoorOpen>(), "Emergency Door: opens");
            ClearWorld();
        });
    }
}
