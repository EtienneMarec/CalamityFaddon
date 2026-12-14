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
    /// Faune de Caelus (page Caelus, « monsters ») : rien d'autre n'y apparaît. Chaque nom du wiki est résolu en jeu
    /// (<see cref="WikiNames.FindNPCs"/>) ; ceux qui n'existent pas encore (Wulfrum Scouter, Rust Slime, Exo Scouter,
    /// Cosmilite Slime, Primordial Rainbow Slime) sont ignorés. Altitudes du tableau des Notes (0 en bas, 1 en haut) :
    /// Harpy, Wyvern, Sunskater et Cloud Elemental sous 7,5 %, Aero Slime sous 10 %, Wulfrum Pylon et Side Mollusk sous
    /// 45 %, Cosmic Elemental, Astral Probe, Astral Slime, Asura, Shockstorm Shuttle et Exo Obelisk sous 90 %, Elemental
    /// Spawns au-dessus de 80 %, La Ruga en haut (au-dessus de 90 %, après la Mechanical Horde et une La Ruga vaincue).
    /// [choix] Poids relatifs.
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
            // « After defeating the Mechanical Horde and La Ruga from The Exosphere » : en haut du monde (14/12, [choix] rare)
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
            float altitude = Caelus.Altitude(spawnInfo.SpawnTileY);
            foreach (var (name, aliases, weight, unlocked, low, high) in Fauna)
            {
                if (!unlocked() || altitude < low || altitude > high)
                    continue;
                int type = TypeOf(name, aliases);
                if (type > 0)
                    pool[type] = weight;
            }
            // Wyvern : la tête seulement (les segments portent le même nom)
            if (Main.hardMode && altitude <= 0.075f)
                pool[NPCID.WyvernHead] = 0.15f;
        }

        /// <summary>Effets sans effet dans Caelus : les ennemis aussi.</summary>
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

        /// <summary>« Enemies and the player will receive no effects from » : Distorted, Effigy of Decay, Frozen Lungs,
        /// Gills, Gravity Normalizer (Gills : l'effet est retiré, les autres ne s'appliquent pas).</summary>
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
            // « Touching the bottom border of the subworld ... will bring you back to the main world »
            if (Player.whoAmI == Main.myPlayer && Player.position.Y > (Main.maxTilesY - 60) * 16f)
            {
                Player.velocity = Vector2.Zero;
                SubworldSystem.Exit();
                return;
            }
            // « The player is granted unlimited flight »
            Player.wingTime = Player.wingTimeMax;
            Player.rocketTime = Player.rocketTimeMax;
            Breath();
            // Security Chest encore verrouillé : il se referme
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
        /// Souffle : au-dessus de 7,5 % d'altitude, Caelus le fait perdre « as if you were in Water », malgré les Gills ;
        /// dans une pièce fermée et entièrement murée on le reprend. [choix] Une bulle toutes les 7 images, plus les
        /// bonus du tableau que le mod sait lire (Diving Helmet / Diving Gear / Jellyfish Diving Gear +10, Arctic et Abyssal
        /// Diving Gear +20) ; à zéro, -2 PV par perte comme la noyade. Pièce : même test que le logement des PNJ (60 à 750
        /// cases), refait toutes les 30 images.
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
            int interval = 7 + (Player.arcticDivingGear ? 20 : Player.accDivingHelm ? 10 : 0);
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

        /// <summary>Pêche (page Caelus, « From Fishing ») : [choix] une prise sur trois est une Enchanted Starfish, et
        /// après le Moon Lord une sur six un Side Gar, dans l'eau seulement.</summary>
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
    /// Q.C.S.T.T. : outil qui ouvre les dimensions de l'addon (Caelus pour l'instant) ; utilisé dans Caelus, il ramène au
    /// monde principal. Recette du wiki (Iron Anvil : Bygone Chassis, Meteorite Bar, Mana Crystal, Mana Screen Unit et
    /// les cinq pièces Q.C.S.T.T.). « Cannot be sold » : sans valeur.
    /// TODO : posable avec ses plans (Blueprints), interface d'améliorations, rangement des Lore items et Schematics.
    /// Wiki : Q.C.S.T.T..txt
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
    /// Bygone Chassis, Mana Screen Unit et les cinq pièces du Q.C.S.T.T. : ingrédients de sa recette, sans source sur le
    /// wiki. [choix] Lâchés par les ennemis Wulfrum de Calamity (Drone, Gyrator, Hovercraft, Rover, Amplifier) : une
    /// chance sur trois par ennemi d'une des sept pièces au hasard. Provisoires (docs/SPRITES.md) sauf le Bygone Chassis.
    /// Wiki : Bygone Chassis.txt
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
            // Butin d'après une autre page que celle de l'ennemi : jamais retiré par le Full Fandom (WikiLoot.Keep)
            var rule = ItemDropRule.OneFromOptions(3, parts);
            WikiLoot.Keep.Add(rule);
            npcLoot.Add(rule);
        }
    }

    /// <summary>[technique] Test : /wikicaelus [structures N] : entre dans Caelus ou en sort ; dans Caelus, « structures N »
    /// en pose N de plus.</summary>
    public class CaelusCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikicaelus";
        public override string Usage => "/wikicaelus [structures N]";
        public override string Description => "Enters or leaves Caelus; inside, adds N structures (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (Caelus.Active && args.Length >= 1 && args[0] == "structures")
            {
                int n = args.Length > 1 && int.TryParse(args[1], out int v) ? v : 10;
                caller.Reply($"{CaelusGen.AddStructures(new UnifiedRandom(), n)} structures added.");
                return;
            }
            if (Caelus.Active)
                SubworldSystem.Exit();
            else
                SubworldSystem.Enter<Caelus>();
        }
    }
}
