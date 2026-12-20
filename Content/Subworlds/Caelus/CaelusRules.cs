using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Caelus wildlife (Caelus page, "monsters"): nothing else spawns there. Each wiki name is resolved in game
    /// (<see cref="WikiNames.FindNPCs"/>); those that don't exist yet (Wulfrum Scouter, Rust Slime, Exo Scouter,
    /// Cosmilite Slime) are ignored. Altitudes from the Notes table (0 at the bottom, 1 at the top):
    /// Harpy, Wyvern, Sunskater and Cloud Elemental below 7.5%, Aero Slime below 10%, Wulfrum Pylon and Side Mollusk below
    /// 45%, Cosmic Elemental, Astral Probe, Astral Slime, Asura, Shockstorm Shuttle and Exo Obelisk below 90%, Elemental
    /// Spawns above 80%, La Ruga at the top (above 90%, after the Mechanical Horde and a defeated La Ruga).
    /// Primordial Rainbow Slime: "can rarely spawn around Pitchblende planetoids" ([choix] spawn point within 30 tiles of
    /// Pitchblende or Primordial Ore, weight 0.1).
    /// [choix] Relative weights.
    /// </summary>
    public class CaelusGlobalNPC : GlobalNPC
    {
        private static readonly (string name, string[] aliases, float weight, Func<bool> unlocked, float low, float high)[] Fauna =
        {
            ("Cosmic Elemental", null, 1f, () => true, 0f, 0.9f),
            ("Harpy", null, 1f, () => true, 0f, 0.075f),
            ("Meteor Head", null, 0.6f, () => true, 0f, 1f),
            ("Wulfrum Pylon", new[] { "Wulfrum Amplifier" }, 0.4f, () => true, 0f, 0.45f),
            ("Aero Slime", null, 0.8f, CaelusGen.EvilBoss, 0f, 0.10f),
            ("Astral Probe", null, 0.5f, () => Main.hardMode, 0f, 0.9f),
            ("Astral Slime", null, 0.6f, () => Main.hardMode, 0f, 0.9f),
            ("Aether Valkyrie", new[] { "Cloud Elemental" }, 0.4f, () => Main.hardMode, 0f, 0.075f),
            ("Shockstorm Shuttle", null, 0.5f, () => Main.hardMode, 0f, 0.9f),
            ("Sunskater", null, 0.6f, () => Main.hardMode, 0f, 0.075f),
            ("Asura", null, 0.4f, () => NPC.downedMoonlord, 0f, 0.9f),
            ("Primordial Hell Spawn", null, 0.15f, () => NPC.downedMoonlord, 0.8f, 1f),
            ("Primordial Ice Spawn", null, 0.15f, () => NPC.downedMoonlord, 0.8f, 1f),
            ("Primordial Impact Spawn", null, 0.15f, () => NPC.downedMoonlord, 0.8f, 1f),
            ("Primordial Light Spawn", null, 0.15f, () => NPC.downedMoonlord, 0.8f, 1f),
            ("Primordial Wither Spawn", null, 0.15f, () => NPC.downedMoonlord, 0.8f, 1f),
            ("Side Mollusk", null, 0.4f, () => NPC.downedMoonlord, 0f, 0.45f),
            ("Exo Obelisk", null, 0.4f, () => DownedBossSystem.downedExoMechs, 0f, 0.9f),
            // "After defeating the Mechanical Horde and La Ruga from The Exosphere": at the top of the world (14/12, [choix] rare)
            ("La Ruga", null, 0.03f, () => Common.Events.MechanicalHorde.Done && NPCs.LaRuga.LaRugaSystem.Defeats > 0, 0.9f, 1f),
        };

        private static Dictionary<string, int> resolved;

        private static int TypeOf(string name, string[] aliases)
        {
            resolved ??= new();
            if (!resolved.TryGetValue(name, out int type))
                resolved[name] = type = WikiNames.FindNPCs(name, aliases).FirstOrDefault(t => t > 0 && !ContentSamples.NpcsByNetId[t].dontCountMe, -1);
            return type;
        }

        public override void Unload() => resolved = null;

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!Caelus.Active)
                return;
            pool.Clear();
            // Martian Madness (shared with the main world): its enemies replace the wildlife
            if (CaelusMartians.InCaelus)
            {
                CaelusMartians.FillPool(pool);
                return;
            }
            float altitude = Caelus.Altitude(spawnInfo.SpawnTileY);
            foreach (var (name, aliases, weight, unlocked, low, high) in Fauna)
            {
                if (!unlocked() || altitude < low || altitude > high)
                    continue;
                int type = TypeOf(name, aliases);
                if (type > 0)
                    pool[type] = weight;
            }
            if (NearPitchblende(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY))
            {
                int slime = TypeOf("Primordial Rainbow Slime", null);
                if (slime > 0 && !NPC.AnyNPCs(slime))
                    pool[slime] = 0.1f;
            }
            // Wyvern: the head only (the segments have the same name)
            if (Main.hardMode && altitude <= 0.075f)
                pool[NPCID.WyvernHead] = 0.15f;
            // [choix] Martian Probe (as in Terraria's space layer: after Golem, no invasion), so that the Martian Madness
            // can also start in Caelus
            if (NPC.downedGolemBoss && Main.invasionType == 0 && !NPC.AnyNPCs(NPCID.MartianProbe))
                pool[NPCID.MartianProbe] = 0.05f;
        }

        /// <summary>[choix] Martian Madness in Caelus: spawn rate of Terraria's invasions.</summary>
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (CaelusMartians.InCaelus)
            {
                spawnRate = Math.Min(spawnRate, 20);
                maxSpawns = Math.Max(maxSpawns, 10);
            }
        }

        /// <summary>Pitchblende or Primordial Ore within 30 tiles (one tile in two is looked at).</summary>
        public static bool NearPitchblende(int x0, int y0)
        {
            int ore = ModContent.TileType<Tiles.Caelus.PrimordialOreTile>(), crust = ModContent.TileType<Tiles.Caelus.PitchblendeTile>();
            for (int x = x0 - 30; x <= x0 + 30; x += 2)
                for (int y = y0 - 30; y <= y0 + 30; y += 2)
                {
                    if (!WorldGen.InWorld(x, y))
                        continue;
                    Tile t = Main.tile[x, y];
                    if (t.HasTile && (t.TileType == ore || t.TileType == crust))
                        return true;
                }
            return false;
        }

        /// <summary>Effects with no effect in Caelus: enemies too.</summary>
        public override void PostAI(NPC npc)
        {
            if (Caelus.Active)
                foreach (int buff in CaelusPlayer.NullBuffs)
                    npc.buffImmune[buff] = true;
        }
    }

    public class CaelusPlayer : ModPlayer
    {
        private static int[] nullBuffs;
        private int air = -1, roomCheck;
        private bool inRoom;

        /// <summary>"Enemies and the player will receive no effects from": Distorted, Effigy of Decay, Frozen Lungs,
        /// Gills, Gravity Normalizer (Gills: the effect is removed, the others are not applied).</summary>
        public static int[] NullBuffs => nullBuffs ??= new[] { BuffID.VortexDebuff, Buff("EffigyOfDecayBuff"), Buff("FrozenLungs"), Buff("GravityNormalizerBuff") }
            .Where(b => b > 0).ToArray();

        private static int Buff(string name) => ModContent.TryFind<ModBuff>("CalamityMod/" + name, out var b) ? b.Type : -1;

        public override void Unload() => nullBuffs = null;

        public override void OnEnterWorld() => air = -1;

        public override void PostUpdateBuffs()
        {
            if (!Caelus.Active)
                return;
            foreach (int buff in NullBuffs)
                Player.buffImmune[buff] = true;
            Player.gills = false;
        }

        public override void PostUpdate()
        {
            if (!Caelus.Active)
                return;
            // "Touching the bottom border of the subworld ... will bring you back to the main world"
            if (Player.whoAmI == Main.myPlayer && Player.position.Y > (Main.maxTilesY - 60) * 16f)
            {
                Player.velocity = Vector2.Zero;
                SubworldSystem.Exit();
                return;
            }
            // "The player is granted unlimited flight"
            Player.wingTime = Player.wingTimeMax;
            Player.rocketTime = Player.rocketTimeMax;
            Breath();
            // Security Chest still locked: it closes again
            if (Player.whoAmI == Main.myPlayer && Player.chest >= 0)
            {
                int tier = CaelusSecurity.LockedTier(Player.chest);
                if (tier >= 0)
                {
                    Player.chest = -1;
                    Recipe.FindRecipes();
                    Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Caelus.Locked", CaelusSecurity.Tiers[tier].stage), 120, 200, 255);
                }
            }
        }

        /// <summary>
        /// Breath: above 7.5% altitude, Caelus drains it "as if you were in Water", despite Gills;
        /// in a closed, fully walled room it comes back. [choix] One bubble every 7 frames, plus the
        /// frames of the page's "Breath loss rate" table (<see cref="BreathBonus"/>); at zero, -2 HP per loss like drowning.
        /// Room: same test as NPC housing (60 to 750 tiles), redone every 30 frames.
        /// </summary>
        private void Breath()
        {
            if (Player.dead || Player.wet)
            {
                air = -1;
                return;
            }
            if (air < 0)
                air = Player.breath;
            if (++roomCheck >= 30)
            {
                roomCheck = 0;
                Point p = Player.Center.ToTileCoordinates();
                inRoom = WorldGen.InWorld(p.X, p.Y, 10) && Main.tile[p.X, p.Y].WallType > 0 && WorldGen.StartRoomCheck(p.X, p.Y);
            }
            if (Caelus.Altitude(Player.Center.Y / 16f) <= 0.075f || inRoom)
            {
                air = Math.Min(Player.breathMax, air + 3);
                Player.breath = air;
                return;
            }
            int interval = 7 + BreathBonus(Player);
            if (++Player.breathCD >= interval)
            {
                Player.breathCD = 0;
                air--;
                if (air == 0)
                    SoundEngine.PlaySound(SoundID.Drown, Player.position);
                if (air <= 0)
                {
                    air = 0;
                    Player.lifeRegenTime = 0;
                    Player.statLife -= 2;
                    if (Player.statLife <= 0 && Player.whoAmI == Main.myPlayer)
                    {
                        Player.statLife = 0;
                        Player.KillMe(PlayerDeathReason.ByOther(1), 10.0, 0);
                    }
                }
            }
            Player.breath = air;
        }

        /// <summary>
        /// Frames added between two breath losses in Caelus (page, "Breath loss rate"; second value in Death Mode). [choix] The
        /// bonuses add up, except the diving gear (the best one counts: Abyssal Diving Suit 39, Arctic or Abyssal Diving Gear
        /// 20, Diving Helmet / Diving Gear / Jellyfish Diving Gear 10) and the two scrolls (Alien Carbon Fiber Fabric 30,
        /// otherwise any scroll with the Abzu effect 14) and the armor sets (only the best one: Auric Tesla sets the flags of
        /// the sets it is made from). Reaver: any of its three set bonuses.
        /// </summary>
        public static int BreathBonus(Player player)
        {
            var cal = player.Calamity();
            bool death = CalamityMod.World.CalamityWorld.death;
            int bonus = cal.abyssalDivingSuit ? 39 : player.arcticDivingGear ? 20 : player.accDivingHelm ? 10 : 0;
            // One armor set only: Auric Tesla also turns on the God Slayer, Silva, Bloodflare and Tarragon flags
            if (cal.auricSet)
                bonus += death ? 65 : 75;
            else if (cal.godSlayer || cal.silvaSet)
                bonus += death ? 40 : 55;
            else if (cal.bloodflareSet)
                bonus += death ? 37 : 50;
            else if (cal.tarraSet)
                bonus += death ? 30 : 40;
            else if (cal.reaverDefense || cal.reaverSpeed || cal.reaverExplore)
                bonus += death ? 20 : 25;
            else if (cal.victideSet)
                bonus += death ? 3 : 5;
            if (cal.amidiasBlessing)
                bonus += death ? 2 : 7;
            if (cal.absorber)
                bonus += 15;
            if (cal.sponge)
                bonus += 25;
            var scrolls = player.GetModPlayer<Items.Scrolls.ScrollPlayer>();
            if (scrolls.Active.Contains(ModContent.ItemType<Items.Scrolls.CarbonFiberFabric>()))
                bonus += 30;
            else if (scrolls.Has(Items.Scrolls.ScrollEffect.Abzu))
                bonus += 14;
            return bonus;
        }

        /// <summary>Fishing (Caelus page, "From Fishing"): [choix] one catch in three is an Enchanted Starfish, and
        /// after the Moon Lord one in six is a Side Gar, in water only.</summary>
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!Caelus.Active || attempt.inLava || attempt.inHoney || npcSpawn > 0)
                return;
            if (NPC.downedMoonlord && Main.rand.NextBool(6))
            {
                int gar = WikiRecipes.ResolveItem("Side Gar");
                if (gar > 0)
                {
                    itemDrop = gar;
                    return;
                }
            }
            if (Main.rand.NextBool(3))
            {
                int starfish = WikiRecipes.ResolveItem("Enchanted Starfish");
                if (starfish > 0)
                    itemDrop = starfish;
            }
        }
    }

    /// <summary>
    /// Q.C.S.T.T.: tool that opens the addon's dimensions (Caelus for now); used in Caelus, it brings you back to the
    /// main world. Wiki recipe (Iron Anvil: Bygone Chassis, Meteorite Bar, Mana Crystal, Mana Screen Unit and
    /// the five Q.C.S.T.T. parts). "Cannot be sold": no value.
    /// TODO: placeable with its Blueprints, upgrade interface, storage of Lore items and Schematics.
    /// Wiki: Q.C.S.T.T..txt
    /// </summary>
    public class QCSTT : ModItem
    {
        public override string Texture => "CalamityFandom/Assets/Caelus/QCSTT";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 46;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = Item.useAnimation = 30;
            Item.UseSound = SoundID.Item6;
            Item.rare = ItemRarityID.Expert;
            Item.value = 0;
            Item.maxStack = 1;
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            if (SubworldSystem.AnyActive(Mod))
            {
                TheVoid.VoidSystem.ReturnToEntrance = false;
                SubworldSystem.Exit();
            }
            else
                SubworldSystem.Enter<Caelus>();
            return true;
        }
    }

    /// <summary>
    /// Bygone Chassis, Mana Screen Unit and the five Q.C.S.T.T. parts: ingredients of its recipe, with no source on the
    /// wiki. [choix] Dropped by Calamity's Wulfrum enemies (Drone, Gyrator, Hovercraft, Rover, Amplifier): one
    /// chance in three per enemy for one of the seven parts at random. Placeholders (docs/SPRITES.md) except the Bygone Chassis.
    /// Wiki: Bygone Chassis.txt
    /// </summary>
    [Autoload(false)]
    public class QCSTTPart : ModItem
    {
        public static readonly string[] Parts = { "Bygone Chassis", "Mana Screen Unit", "Q.C.S.T.T. Cooling Unit", "Q.C.S.T.T. Mana Data Reclaimer",
            "Q.C.S.T.T. Mana Supply Reclaimer", "Q.C.S.T.T. Power Supply", "Q.C.S.T.T. Processor Reclaimer" };

        private readonly string title;

        public QCSTTPart(string title) => this.title = title;

        public static string Ident(string title) => new(title.Where(char.IsLetterOrDigit).ToArray());

        public override string Name => Ident(title);
        public override string Texture => "CalamityFandom/Assets/Caelus/" + Ident(title);
        protected override bool CloneNewInstances => true;

        public static void LoadAll(Mod mod)
        {
            foreach (string part in Parts)
                mod.AddContent(new QCSTTPart(part));
        }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 3;

        public override void SetDefaults()
        {
            Item.width = Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 20);
        }
    }

    public class QCSTTPartDrops : GlobalNPC
    {
        private static readonly string[] Wulfrum = { "WulfrumDrone", "WulfrumGyrator", "WulfrumHovercraft", "WulfrumRover", "WulfrumAmplifier" };

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.ModNPC?.Mod.Name != "CalamityMod" || Array.IndexOf(Wulfrum, npc.ModNPC.Name) < 0)
                return;
            var parts = QCSTTPart.Parts.Select(p => Mod.TryFind<ModItem>(QCSTTPart.Ident(p), out var item) ? item.Type : -1).Where(t => t > 0).ToArray();
            if (parts.Length == 0)
                return;
            // Loot from a page other than the enemy's: never removed by Full Fandom (WikiLoot.Keep)
            var rule = ItemDropRule.OneFromOptions(3, parts);
            WikiLoot.Keep.Add(rule);
            npcLoot.Add(rule);
        }
    }

    /// <summary>[technique] Test: /wikicaelus [structures N | pitchblende]: enters or leaves Caelus; in Caelus, "structures N"
    /// places N more, "pitchblende" a Pitchblende planetoid 25 tiles in front of the player (single player).</summary>
    public class CaelusCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikicaelus";
        public override string Usage => "/wikicaelus [structures N | pitchblende | martians]";
        public override string Description => "Enters or leaves Caelus; inside, adds N structures or a Pitchblende planetoid; martians starts the Martian Madness (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (Caelus.Active && args.Length >= 1 && args[0] == "structures")
            {
                int n = args.Length > 1 && int.TryParse(args[1], out int v) ? v : 10;
                caller.Reply($"{CaelusGen.AddStructures(new UnifiedRandom(), n)} structures added.");
                return;
            }
            if (Caelus.Active && args.Length >= 1 && args[0] == "pitchblende" && caller.Player != null)
            {
                Point at = caller.Player.Center.ToTileCoordinates() + new Point(caller.Player.direction * 25, 0);
                CaelusGen.PitchblendePlanetoid(at, new UnifiedRandom());
                caller.Reply("Pitchblende planetoid placed.");
                return;
            }
            if (args.Length >= 1 && args[0] == "martians")
            {
                if (Main.netMode == NetmodeID.SinglePlayer && Main.invasionType == 0)
                {
                    Main.invasionDelay = 0;
                    Main.StartInvasion(InvasionID.MartianMadness);
                }
                caller.Reply(Main.invasionType == InvasionID.MartianMadness ? "Martian Madness in progress." : "Single player only, with no other invasion.");
                return;
            }
            if (Caelus.Active)
                SubworldSystem.Exit();
            else
                SubworldSystem.Enter<Caelus>();
        }
    }
}
