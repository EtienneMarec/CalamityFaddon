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
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Faune de Caelus (page Caelus, « monsters ») : rien d'autre n'y apparaît. Chaque nom du wiki est résolu en jeu
    /// (<see cref="WikiNames.FindNPCs"/>) ; ceux qui n'existent pas encore (Wulfrum Scouter, Rust Slime, Exo Scouter,
    /// Cosmilite Slime, Primordial Rainbow Slime) sont ignorés. [choix] Poids relatifs.
    /// </summary>
    public class CaelusGlobalNPC : GlobalNPC
    {
        private static readonly (string name, string[] aliases, float weight, Func<bool> unlocked)[] Fauna =
        {
            ("Cosmic Elemental", null, 1f, () => true),
            ("Harpy", null, 1f, () => true),
            ("Meteor Head", null, 0.6f, () => true),
            ("Wulfrum Pylon", new[] { "Wulfrum Amplifier" }, 0.4f, () => true),
            ("Aero Slime", null, 0.8f, () => DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator),
            ("Astral Probe", null, 0.5f, () => Main.hardMode),
            ("Astral Slime", null, 0.6f, () => Main.hardMode),
            ("Aether Valkyrie", new[] { "Cloud Elemental" }, 0.4f, () => Main.hardMode),
            ("Shockstorm Shuttle", null, 0.5f, () => Main.hardMode),
            ("Sunskater", null, 0.6f, () => Main.hardMode),
            ("Asura", null, 0.4f, () => NPC.downedMoonlord),
            ("Primordial Hell Spawn", null, 0.15f, () => NPC.downedMoonlord),
            ("Primordial Ice Spawn", null, 0.15f, () => NPC.downedMoonlord),
            ("Primordial Impact Spawn", null, 0.15f, () => NPC.downedMoonlord),
            ("Primordial Light Spawn", null, 0.15f, () => NPC.downedMoonlord),
            ("Primordial Wither Spawn", null, 0.15f, () => NPC.downedMoonlord),
            ("Side Mollusk", null, 0.4f, () => NPC.downedMoonlord),
            ("Exo Obelisk", null, 0.4f, () => DownedBossSystem.downedExoMechs),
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
            foreach (var (name, aliases, weight, unlocked) in Fauna)
            {
                if (!unlocked())
                    continue;
                int type = TypeOf(name, aliases);
                if (type > 0)
                    pool[type] = weight;
            }
            // Wyvern : la tête seulement (les segments portent le même nom)
            if (Main.hardMode)
                pool[NPCID.WyvernHead] = 0.15f;
        }
    }

    public class CaelusPlayer : ModPlayer
    {
        /// <summary>« Touching the bottom border of the subworld ... will bring you back to the main world ».</summary>
        public override void PostUpdate()
        {
            if (Caelus.Active && Player.whoAmI == Main.myPlayer && Player.position.Y > (Main.maxTilesY - 60) * 16f)
            {
                Player.velocity = Vector2.Zero;
                SubworldSystem.Exit();
            }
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
    /// [choix] Pas encore posable (les plans « Blueprints » ne sont pas faits), ni l'interface d'améliorations.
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
