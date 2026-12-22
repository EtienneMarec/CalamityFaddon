// Adapted from Calamity Mod (items removed before 2.0.1.005), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.Items.Potions.Alcohol;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Legacy.NPCs.TownNPCs
{
    /// <summary>
    /// Wiki: Drunk Princess.txt — former Calamity NPC (20,000 HP, 15 defense). Arrives in Hardmode when a player
    /// wears Fluorescent Vodka (then always comes back, as in Calamity). Shop from the page (alcohols depending on
    /// progression, Heartreach / Lifeforce / Love Potion). "Death Count" button (the player's number of deaths).
    /// [choix] Name (Cirrus) and lines from Calamity's original code: the page is vandalized (hateful remarks,
    /// insinuations about minors, defamatory nickname aimed at a real person), deliberately excluded.
    /// </summary>
    [AutoloadHead]
    public class DrunkPrincess : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 400;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 60;
            NPCID.Sets.AttackAverageChance[Type] = 15;
            NPC.Happiness
                .SetBiomeAffection<HallowBiome>(AffectionLevel.Love)
                .SetBiomeAffection<OceanBiome>(AffectionLevel.Like)
                .SetBiomeAffection<DesertBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<UndergroundBiome>(AffectionLevel.Hate)
                .SetNPCAffection(NPCID.Stylist, AffectionLevel.Love)
                .SetNPCAffection(NPCID.BestiaryGirl, AffectionLevel.Love)
                .SetNPCAffection(NPCID.Truffle, AffectionLevel.Like)
                .SetNPCAffection(NPCID.PartyGirl, AffectionLevel.Like)
                .SetNPCAffection(NPCID.DD2Bartender, AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.TaxCollector, AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.GoblinTinkerer, AffectionLevel.Hate)
                .SetNPCAffection(NPCID.Angler, AffectionLevel.Hate);
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers() { Velocity = 1f });
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.lavaImmune = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 20000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.DrunkPrincess.Bestiary"),
            });
        }

        public override void AI()
        {
            if (!DrunkPrincessSystem.Spawned)
            {
                DrunkPrincessSystem.Spawned = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            if (DrunkPrincessSystem.Spawned)
                return true;
            if (!Main.hardMode)
                return false;
            int vodka = ModContent.ItemType<PurpleHaze>();
            foreach (Player player in Main.ActivePlayers)
                if (player.HasItem(vodka))
                    return true;
            return false;
        }

        public override List<string> SetNPCNameList() => new() { "Cirrus" };

        public override bool CanGoToStatue(bool toKingStatue) => !toKingStatue;

        private static string Line(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.DrunkPrincess.Dialogue." + key, args);

        public override string GetChat()
        {
            Player p = Main.LocalPlayer;
            if (CalamityUtils.AnyBossNPCS())
                return Line("Boss");
            if (NPC.homeless)
                return Line("Homeless" + Main.rand.Next(2));

            int wife = NPC.FindFirstNPC(NPCID.Stylist);
            bool wifeIsAround = wife != -1;
            string wifeName = wifeIsAround ? Main.npc[wife].GivenName : "";
            bool beLessDrunk = wifeIsAround && NPC.downedMoonlord;

            if (Main.bloodMoon)
            {
                int random = Main.rand.Next(4);
                if (random < 3)
                    return Line("BloodMoon" + random);
                // The slap from the original code: half of the current HP.
                p.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.NPCs.DrunkPrincess.Slapped", p.name)),
                    Math.Max(1, p.statLife / 2), -p.direction);
                return Line("BloodMoon3");
            }

            var dialogue = new List<string>();
            if (wifeIsAround)
                for (int i = 0; i < 3; i++)
                    dialogue.Add(Line("Wife" + i, wifeName));

            if (Main.dayTime)
            {
                dialogue.Add(beLessDrunk ? Line("DayWifeHealed", wifeName) : Line("DayForget"));
                for (int i = 0; i < 4; i++)
                    dialogue.Add(Line("Day" + i));
                dialogue.Add(beLessDrunk ? Line("DayJog", wifeName) : Line("DayPoison"));
            }
            else
            {
                for (int i = 0; i < 5; i++)
                    dialogue.Add(Line("Night" + i));
                if (wifeIsAround)
                    dialogue.Add(Line("NightMovies", wifeName));
            }

            for (int i = 0; i < 4; i++)
                dialogue.Add(Line("Any" + i));

            void If(bool cond, string key, params object[] args)
            {
                if (cond)
                    dialogue.Add(Line(key, args));
            }
            If(BirthdayParty.PartyIsUp, "Party");
            If(Main.invasionType == InvasionID.MartianMadness, "Martians");
            If(DownedBossSystem.downedCryogen, "Cryogen");
            If(DownedBossSystem.downedLeviathan, "Leviathan");
            If(NPC.downedMoonlord, "MoonLord");
            If(AcidRainEvent.AcidRainEventIsOngoing, "AcidRain");
            If(DownedBossSystem.downedPolterghast, "Polterghast");
            If(DownedBossSystem.downedDoG, "DoG");

            int tavernKeep = NPC.FindFirstNPC(NPCID.DD2Bartender);
            if (tavernKeep != -1)
            {
                dialogue.Add(Line("Tavern0"));
                dialogue.Add(Line("Tavern1", Main.npc[tavernKeep].GivenName));
                dialogue.Add(Line("Tavern2", Main.npc[tavernKeep].GivenName));
            }
            int archmage = NPC.FindFirstNPC(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.Archmage>());
            If(archmage != -1, "Archmage", archmage != -1 ? Main.npc[archmage].GivenName : "");
            int witch = NPC.FindFirstNPC(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>());
            If(witch != -1, "Witch", witch != -1 ? Main.npc[witch].GivenName : "");

            If(p.Calamity().chibii, "Chibii");
            If(p.Calamity().aquaticHeart, "AquaticHeart");
            If(p.Calamity().purpleHaze, "Vodka");
            int sigil = WikiRecipes.ResolveItem("Discordian Sigil");
            if (sigil > 0 && p.HasItem(sigil))
                for (int i = 0; i < 3; i++)
                    dialogue.Add(Line("Sigil" + i));

            return dialogue[Main.rand.Next(dialogue.Count)];
        }

        /// <summary>Text of the "Death Count" button (thresholds from the original code).</summary>
        public static string DeathText(int deaths)
        {
            string text = Language.GetTextValue("Mods.CalamityFandom.NPCs.DrunkPrincess.Deaths." + (deaths == 1 ? "One" : "Many"), deaths);
            int[] thresholds = { 10000, 5000, 2500, 1000, 500, 250, 100 };
            for (int i = 0; i < thresholds.Length; i++)
                if (deaths > thresholds[i])
                    return text + " " + Language.GetTextValue("Mods.CalamityFandom.NPCs.DrunkPrincess.Deaths.Over" + thresholds[i]);
            return text;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28");
            button2 = Language.GetTextValue("Mods.CalamityFandom.NPCs.DrunkPrincess.DeathButton");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = ShopName;
            else
                Main.npcChatText = DeathText(Main.LocalPlayer.GetModPlayer<DrunkPrincessPlayer>().Deaths);
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        /// <summary>Shop from the page, in order, with its conditions.</summary>
        public static List<(string name, int price)> Stock()
        {
            bool mechs = NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
            bool aureus = DownedBossSystem.downedAstrumAureus;
            var stock = new List<(string, int)>
            {
                ("Heartreach Potion", Item.buyPrice(gold: 2)),
                ("Lifeforce Potion", Item.buyPrice(gold: NPC.downedMoonlord ? 8 : 4)),
            };
            if (NPC.AnyNPCs(NPCID.Angler) || NPC.AnyNPCs(NPCID.Princess))
                stock.Add(("Love Potion", Item.buyPrice(gold: 1)));
            stock.Add(("Grape Beer", Item.buyPrice(silver: 30)));
            stock.Add(("Red Wine", Item.buyPrice(gold: 1)));
            stock.Add(("Whiskey", Item.buyPrice(gold: 2)));
            stock.Add(("Rum", Item.buyPrice(gold: 2)));
            stock.Add(("Tequila", Item.buyPrice(gold: 2)));
            stock.Add(("Fireball", Item.buyPrice(gold: 3)));
            stock.Add(("Fluorescent Vodka", Item.buyPrice(gold: 4)));
            if (mechs)
            {
                stock.Add(("Vodka", Item.buyPrice(gold: 2)));
                stock.Add(("Screwdriver", Item.buyPrice(gold: 6)));
                stock.Add(("White Wine", Item.buyPrice(gold: 6)));
            }
            if (NPC.downedPlantBoss)
            {
                stock.Add(("Evergreen Gin", Item.buyPrice(gold: 8)));
                stock.Add(("Caribbean Rum", Item.buyPrice(gold: 8)));
                stock.Add(("Margarita", Item.buyPrice(gold: 8)));
            }
            if (aureus)
            {
                stock.Add(("Everclear", Item.buyPrice(gold: 3)));
                if (Main.bloodMoon)
                    stock.Add(("Bloody Mary", Item.buyPrice(gold: 4)));
                if (!Main.dayTime)
                    stock.Add(("Star Beam Rye", Item.buyPrice(gold: 6)));
            }
            if (NPC.downedGolemBoss)
            {
                stock.Add(("Moonshine", Item.buyPrice(gold: 2)));
                stock.Add(("Moscow Mule", Item.buyPrice(gold: 8)));
                stock.Add(("Cinnamon Roll", Item.buyPrice(gold: 8)));
                stock.Add(("Tequila Sunrise", Item.buyPrice(gold: 10)));
            }
            foreach (string candle in new[] { "Weightless", "Vigorous", "Resilient", "Spiteful" })
                stock.Add((candle + " Candle", Item.buyPrice(gold: 50)));
            stock.Add(("Odd Mushroom", Item.buyPrice(platinum: 1)));
            return stock;
        }

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            int slot = 0;
            foreach (var (name, price) in Stock())
            {
                int type = WikiRecipes.ResolveItem(name);
                if (type <= 0)
                    continue;
                while (slot < items.Length && items[slot] != null && !items[slot].IsAir)
                    slot++;
                if (slot >= items.Length)
                    return;
                items[slot] = new Item(type) { shopCustomPrice = price };
            }
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 15;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 180;
            randExtraCooldown = 60;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<DrunkPrincessRay>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset) => multiplier = 11.5f;
    }

    /// <summary>
    /// Drunk Princess beam (FabRay from the original code): goes through enemies leaving a cyan and pink trail,
    /// and fires small lightning bolts at nearby enemies (every 40 updates, range 180).
    /// [technique] Trail drawn in segments (the original code used Calamity's primitives).
    /// </summary>
    public class DrunkPrincessRay : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/NPCs/TownNPCs/DrunkPrincess_Head";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 54;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 70;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 60 * 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            Projectile.Opacity = Utils.GetLerpValue(0f, 10f * Projectile.MaxUpdates, Projectile.timeLeft, true);
            if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.ai[0] % 40f == 0f)
            {
                NPC target = Projectile.Center.ClosestNPCAt(180f, false);
                if (target != null)
                {
                    Vector2 velocity = Projectile.SafeDirectionTo(target.Center) * 13f;
                    int bolt = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - velocity * 2.5f, velocity,
                        ModContent.ProjectileType<DrunkPrincessBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    if (bolt >= 0 && bolt < Main.maxProjectiles)
                        Main.projectile[bolt].npcProj = Projectile.npcProj;
                }
            }
            Lighting.AddLight(Projectile.Center, Vector3.One * Projectile.Opacity * 0.7f);
        }

        public static Color TrailColor(float completion, float opacity)
        {
            Color end = Color.Lerp(Color.Cyan, Color.HotPink, (float)Math.Sin(completion * MathHelper.Pi * 1.6f - Main.GlobalTimeWrappedHourly * 4f) * 0.5f + 0.5f);
            return Color.Lerp(Color.White, end, 0.8f) * Utils.GetLerpValue(1f, 0.64f, completion, true) * opacity;
        }

        public static void DrawTrail(Projectile proj, float width)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2[] pos = proj.oldPos;
            for (int i = 0; i < pos.Length - 1; i++)
            {
                if (pos[i] == Vector2.Zero || pos[i + 1] == Vector2.Zero)
                    break;
                Vector2 a = pos[i] + proj.Size / 2f - Main.screenPosition;
                Vector2 b = pos[i + 1] + proj.Size / 2f - Main.screenPosition;
                float completion = i / (float)pos.Length;
                float w = width * (1f - completion) * proj.Opacity;
                Vector2 d = b - a;
                Main.EntitySpriteDraw(pixel, a, new Rectangle(0, 0, 1, 1), TrailColor(completion, proj.Opacity) with { A = 0 },
                    d.ToRotation(), new Vector2(0f, 0.5f), new Vector2(d.Length() + 1f, Math.Max(1f, w)), SpriteEffects.None);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail(Projectile, 16f);
            return false;
        }
    }

    /// <summary>Small bolt fired by the beam (FabBolt in the original code): speeds up slightly, pierces 12 enemies.</summary>
    public class DrunkPrincessBolt : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/NPCs/TownNPCs/DrunkPrincess_Head";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 23;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 12;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 90 * 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity *= 1.004f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);
            Lighting.AddLight(Projectile.Center, Vector3.One * Projectile.Opacity * 0.45f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrunkPrincessRay.DrawTrail(Projectile, 6f);
            return false;
        }
    }

    /// <summary>Once she has come, the Drunk Princess always comes back (spawnedCirrus in the original code).</summary>
    public class DrunkPrincessSystem : ModSystem
    {
        public static bool Spawned;

        public override void ClearWorld() => Spawned = false;
        public override void SaveWorldData(TagCompound tag)
        {
            if (Spawned)
                tag["spawnedCirrus"] = true;
        }
        public override void LoadWorldData(TagCompound tag) => Spawned = tag.ContainsKey("spawnedCirrus");
        public override void NetSend(BinaryWriter writer) => writer.Write(Spawned);
        public override void NetReceive(BinaryReader reader) => Spawned = reader.ReadBoolean();
    }

    /// <summary>
    /// The player's death count, shown by the "Death Count" button.
    /// [technique] The mod's own counter (Calamity's no longer exists): it starts at 0 on an existing character.
    /// </summary>
    public class DrunkPrincessPlayer : ModPlayer
    {
        public int Deaths;

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) => Deaths++;
        public override void SaveData(TagCompound tag) => tag["deathCount"] = Deaths;
        public override void LoadData(TagCompound tag) => Deaths = tag.GetInt("deathCount");
    }
}
