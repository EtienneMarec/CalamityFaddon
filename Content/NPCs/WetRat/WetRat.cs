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
    /// Wiki: Wet Rat.txt — Hardmode vendor NPC (30,000 HP, 5 defense) always named Wednesday: found in the 4th
    /// layer of the Abyss after The Forbidden Lantern, then moves into a free house; defends itself with The Watered Pew
    /// Pew; takes no damage in the Abyss. Shop: The Watered Pew Pew ("{{value|0|0|0|0|1}}" = 1 copper, like
    /// Arc's Keelhaul). Lines from the page ("rat noises").
    /// [choix] Spawn: weight 0.05 in the 4th layer as long as it has not been found; "found" = appeared once (the
    /// world remembers it, it then comes back like a town NPC). "In the Abyss" = the nearest player (within
    /// 60 blocks) is in the Abyss. No shared housing "like a pet" (Terraria's rules), and the
    /// happiness lines become location lines (Abyss / Underworld). 32 damage shots (those of the weapon).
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

    /// <summary>Has the Wet Rat been found in this world (it then comes back like a town NPC)?</summary>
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
