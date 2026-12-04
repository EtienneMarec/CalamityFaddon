using System;
using System.IO;
using CalamityFandom.Content.NPCs.ForbiddenLantern;
using CalamityFandom.Content.NPCs.Lot1203Town;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.WetRat
{
    /// <summary>
    /// Wiki : Wet Rat.txt — PNJ vendeur de Hardmode (30 000 PV, 5 de défense) toujours nommé Wednesday : se trouve dans la 4e
    /// couche de l'Abyss après The Forbidden Lantern, puis s'installe dans une maison libre ; se défend avec The Watered Pew
    /// Pew ; ne prend aucun dégât dans l'Abyss. Boutique : The Watered Pew Pew (« {{value|0|0|0|0|1}} » = 1 cuivre, comme le
    /// Keelhaul d'Arc). Répliques de la page (« rat noises »).
    /// [choix] Apparition : poids 0,05 dans la 4e couche tant qu'il n'a pas été trouvé ; « trouvé » = apparu une fois (le
    /// monde s'en souvient, il revient ensuite comme un PNJ de ville). « Dans l'Abyss » = le joueur le plus proche (à moins
    /// de 60 blocs) est dans l'Abyss. Pas de logement partagé « comme un animal de compagnie » (règles de Terraria), et les
    /// répliques de bonheur deviennent des répliques selon l'endroit (Abyss / Enfers). Tirs de 32 dégâts (ceux de l'arme).
    /// </summary>
    [AutoloadHead]
    public class WetRat : WikiVendor
    {
        protected override string FixedName => "Wednesday";

        protected override (string name, int price, Func<bool> cond)[] Stock => new (string, int, Func<bool>)[]
        {
            ("The Watered Pew Pew", 1, null),
        };

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.HatOffsetY[Type] = 18;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 26;
            NPC.height = 18;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 5;
            NPC.lifeMax = 30000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
            NPC.knockBackResist = 0.2f;
            AnimationType = NPCID.Guide;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (WetRatSystem.Found || !LanternSystem.Downed || NPC.AnyNPCs(Type) || !spawnInfo.Player.Calamity().ZoneAbyssLayer4)
                return 0f;
            return 0.05f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || WetRatSystem.Found)
                return;
            WetRatSystem.Found = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => WetRatSystem.Found;

        public bool InAbyss()
        {
            Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
            return p.active && p.Calamity().ZoneAbyss && p.Distance(NPC.Center) < 60 * 16f;
        }

        public override void AI() => NPC.dontTakeDamage = InAbyss();

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            if (NPC.homeless)
                return Line("Homeless");
            if (InAbyss())
                chat.Add(Line("Abyss"), 2.0);
            else if (NPC.Center.Y > Main.UnderworldLayer * 16f)
                chat.Add(Line("Underworld"), 2.0);
            chat.Add(Line("Any0"));
            chat.Add(Line("Any1"));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 32;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20;
            randExtraCooldown = 10;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<Projectiles.WikiBG.WateredPopPop>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 13f;
            randomOffset = 0.35f;
        }
    }

    /// <summary>Le Wet Rat a-t-il été trouvé dans ce monde (il revient ensuite comme un PNJ de ville) ?</summary>
    public class WetRatSystem : ModSystem
    {
        public static bool Found;

        public override void ClearWorld() => Found = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Found)
                tag["wetRatFound"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Found = tag.ContainsKey("wetRatFound");

        public override void NetSend(BinaryWriter writer) => writer.Write(Found);

        public override void NetReceive(BinaryReader reader) => Found = reader.ReadBoolean();
    }
}
