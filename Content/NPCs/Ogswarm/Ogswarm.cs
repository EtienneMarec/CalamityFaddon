using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.NPCs.UnstableCalamity;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Ogswarm
{
    /// <summary>
    /// Wiki: Ogswarm.txt — event: Ogscules spawn in large numbers. Tiers: the 1st after a Blood Moon, the 2nd
    /// after the Pandemic Panic, the 3rd after Providence. Chances: 1 in 3 per day for a tier's first invasion,
    /// then 1 in 30 per day as long as the next tier is not unlocked. Message from the page ("The Gogscules are in
    /// full bloom!"). Enemies: those from the page that exist (Burrowers, Darkscule, Heavenly Ogsculite at the 3rd tier).
    /// [choix] The event lasts one day (from dawn to dusk), on the surface: spawns x5, maximum x3, only
    /// the Ogswarm enemies; Heavenly Ogsculite rare (weight 0.05, only one at a time). "after the Blood Moon has
    /// happened at least once": a Blood Moon seen in this world since the mod was installed. TODO: 2nd tier (Pandemic
    /// Panic missing: the 3rd unlocks with Providence alone), Ogbait (no page), music (Trivia: tracks by Jteoh).
    /// </summary>
    public class OgswarmEvent : ModSystem
    {
        public static bool Active;
        /// <summary>Tier of the current invasion.</summary>
        public static int Tier;
        /// <summary>Highest tier already invaded in this world (0: never).</summary>
        public static int TierDone;
        public static bool BloodMoonSeen;
        private static bool wasDay = true;

        /// <summary>Tier unlocked by progression (0: none).</summary>
        public static int Unlocked => DownedBossSystem.downedProvidence ? 3 : BloodMoonSeen ? 1 : 0;

        public static void Start(int tier)
        {
            Active = true;
            Tier = tier;
            Announce("Mods.CalamityFandom.Ogswarm.Start", new Color(175, 75, 255));
        }

        private static void End()
        {
            Active = false;
            TierDone = Math.Max(TierDone, Tier);
            Announce("Mods.CalamityFandom.Ogswarm.End", new Color(175, 75, 255));
        }

        private static void Announce(string key, Color color)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (Main.bloodMoon && !BloodMoonSeen)
            {
                BloodMoonSeen = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            bool dawn = Main.dayTime && !wasDay, dusk = !Main.dayTime && wasDay;
            wasDay = Main.dayTime;
            if (Active && dusk)
                End();
            else if (!Active && dawn && Unlocked > 0)
            {
                int tier = Unlocked;
                if (Main.rand.NextBool(tier > TierDone ? 3 : 30))
                    Start(tier);
            }
        }

        public override void OnWorldLoad() => wasDay = Main.dayTime;

        public override void ClearWorld()
        {
            Active = BloodMoonSeen = false;
            Tier = TierDone = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Active)
                tag["ogswarmTier"] = Tier;
            if (TierDone > 0)
                tag["ogswarmTierDone"] = TierDone;
            if (BloodMoonSeen)
                tag["ogswarmBloodMoon"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Tier = tag.GetInt("ogswarmTier");
            Active = Tier > 0;
            TierDone = tag.GetInt("ogswarmTierDone");
            BloodMoonSeen = tag.ContainsKey("ogswarmBloodMoon");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Active);
            writer.Write((byte)Tier);
            writer.Write((byte)TierDone);
            writer.Write(BloodMoonSeen);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Active = reader.ReadBoolean();
            Tier = reader.ReadByte();
            TierDone = reader.ReadByte();
            BloodMoonSeen = reader.ReadBoolean();
        }
    }

    /// <summary>During the Ogswarm, on the surface: only its enemies, in large numbers.</summary>
    public class OgswarmSpawns : GlobalNPC
    {
        private static bool InSwarm(Player p) => OgswarmEvent.Active && p.ZoneOverworldHeight;

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (InSwarm(player))
            {
                spawnRate /= 5;
                maxSpawns *= 3;
            }
        }

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!InSwarm(spawnInfo.Player) || spawnInfo.PlayerSafe || spawnInfo.Water)
                return;
            pool.Clear();
            pool[ModContent.NPCType<OgsculianBurrower>()] = 1f;
            // Nightmare Burrower: Corruption world; Bloody Burrower: Crimson world (pages)
            pool[WorldGen.crimson ? ModContent.NPCType<BloodyBurrower>() : ModContent.NPCType<NightmareBurrower>()] = 1f;
            pool[ModContent.NPCType<Darkscule>()] = 1f;
            if (OgswarmEvent.Tier >= 3)
                foreach (int type in WikiNames.FindNPCs("Heavenly Ogsculite"))
                    if (!NPC.AnyNPCs(type))
                        pool[type] = 0.05f;
        }
    }

    /// <summary>
    /// Wiki: Darkscule.txt — Ogswarm enemy (before Hardmode): floats toward the player like a Meteor Head; too
    /// close, it explodes into Calamity Lasers (killing it from afar prevents this). 50 / 80 HP, 0 defense, 30 / 60 damage (Dark),
    /// Darkness 10 s (25%), 1 copper. The Calamity also drops them in phase 2 (Unstable Calamity projectiles).
    /// [choix] "too close": 4 blocks; 8 lasers of 30 / 60 damage at 8 px/frame.
    /// </summary>
    public class Darkscule : ModNPC
    {
        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 44;
            NPC.lifeMax = 50;
            NPC.damage = 30;
            NPC.defense = 0;
            NPC.knockBackResist = 1f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = NPCAIStyleID.Flying;
            AIType = NPCID.MeteorHead;
            NPC.value = 1f;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath52;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(50, 80, 80, 80);
            NPC.damage = Dv.Dv(30, 60, 60, 60);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface);

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0f;

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 0.3f, 0f, 0f);
            NPC.spriteDirection = NPC.velocity.X > 0f ? -1 : 1;
            if (Main.netMode == NetmodeID.MultiplayerClient || !NPC.HasValidTarget || NPC.Distance(Main.player[NPC.target].Center) > 4 * 16f)
                return;
            int damage = Dv.ProjDamage(30, 60, 60, 60);
            for (int i = 0; i < 8; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 8f,
                    ModContent.ProjectileType<DarksculeLaser>(), damage, 0f, Main.myPlayer);
            SoundEngine.PlaySound(SoundID.NPCDeath52, NPC.Center);
            NPC.life = 0;
            NPC.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (Main.rand.NextBool(4))
                target.AddBuff(BuffID.Darkness, 10 * 60);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, hit.HitDirection * 2f, -1f, 150, Color.Black, 1.3f);
        }
    }

    /// <summary>Calamity Laser from an exploding Darkscule (normal damage, unlike those of the Unstable Calamity).</summary>
    public class DarksculeLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeathLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.05f, 0.05f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            UnstableLaser.DrawCalamityLaser(Projectile, Terraria.GameContent.TextureAssets.Projectile[Type].Value);
            return false;
        }
    }
}
