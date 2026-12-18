using System;
using System.IO;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Enemies of 03/12 (3): Dragon (surface) and Giant Skeleton (rare underground event). Loot: WikiLoot.

namespace CalamityFandom.Content.NPCs.Lot1203
{
    /// <summary>
    /// Enemy that moves toward the player through blocks (no gravity or collision), sprite facing left.
    /// </summary>
    public abstract class PhasingWalker : ModNPC
    {
        protected abstract float Speed { get; }
        protected virtual float VerticalSpeed => Speed * 0.5f;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            Vector2 goal = new Vector2(Math.Sign(target.Center.X - NPC.Center.X) * Speed,
                MathHelper.Clamp((target.Center.Y - NPC.Center.Y) * 0.02f, -VerticalSpeed, VerticalSpeed));
            NPC.velocity = Vector2.Lerp(NPC.velocity, goal, 0.05f);
            if (NPC.velocity.X != 0f)
                NPC.spriteDirection = Math.Sign(NPC.velocity.X);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, tex.Size() / 2f, 1f,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Dragon.txt — surface enemy before Hardmode: 100 / 400 HP, 0 defense, 20 / 30 damage (Cold),
    /// immune to Kami Flu; walks toward the player through blocks; mostly serves to drop Auric Souls (WikiLoot).
    /// 1 silver 3 copper. [choix] 2 px/frame; spawn: surface, weight 0.05, day and night.
    /// </summary>
    public class Dragon : PhasingWalker
    {
        protected override float Speed => 2f;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 120;
            NPC.height = 46;
            NPC.lifeMax = 100;
            NPC.damage = 20;
            NPC.defense = 0;
            NPC.knockBackResist = 0.5f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(silver: 1, copper: 3);
            NPC.HitSound = SoundID.NPCHit14;
            NPC.DeathSound = SoundID.NPCDeath12;
            NPC.coldDamage = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(100, 400, 400, 400);
            NPC.damage = Dv.Dv(20, 30, 30, 30);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => !Main.hardMode && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.Player.ZoneSkyHeight && !spawnInfo.PlayerSafe
                && !spawnInfo.Water ? 0.05f : 0f;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 25 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Cloud, hit.HitDirection * 2f, -1f);
        }
    }

    /// <summary>
    /// Wiki: Giant Skeleton.txt — Hardmode, underground, only during a rare event ("A terrible chill runs up
    /// your spine!") where they swarm for 2 to 5 min: 2000 / 4000 HP, 20 defense, 200 / 300 damage (Poison), immune to
    /// Kami Flu; flies slowly toward the player through blocks. Bones and leather (WikiLoot). 5 copper.
    /// [choix] 1.5 px/frame; during the event: spawns x4 below the surface, Giant Skeleton at weight 1.
    /// </summary>
    public class GiantSkeleton : PhasingWalker
    {
        protected override float Speed => 1.5f;
        protected override float VerticalSpeed => 1.5f;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 200;
            NPC.lifeMax = 2000;
            NPC.damage = 200;
            NPC.defense = 20;
            NPC.knockBackResist = 0.1f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(copper: 5);
            NPC.HitSound = SoundID.NPCHit2;
            NPC.DeathSound = SoundID.NPCHit2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(2000, 4000, 4000, 4000);
            NPC.damage = Dv.Dv(200, 300, 300, 300);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => GiantSkeletonEvent.Active && (spawnInfo.Player.ZoneDirtLayerHeight || spawnInfo.Player.ZoneRockLayerHeight) && !spawnInfo.PlayerSafe ? 1f : 0f;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 40 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Bone, hit.HitDirection * 2f, -1f);
        }
    }

    /// <summary>Time spent below the surface (for the Giant Skeleton event).</summary>
    public class GiantSkeletonPlayer : ModPlayer
    {
        public int UndergroundTicks;

        public override void PostUpdate()
        {
            if (Player.ZoneDirtLayerHeight || Player.ZoneRockLayerHeight || Player.ZoneUnderworldHeight)
                UndergroundTicks++;
            else
                UndergroundTicks = 0;
        }
    }

    /// <summary>
    /// Giant Skeleton event. Each frame, for each player below the surface in Hardmode: 1 chance in 750,000,
    /// and 50,000 less every 5 min spent below the surface (1 in 50,000 at best) [choix on "the chance increasing
    /// by 50,000"]. Duration: 2 to 5 min.
    /// </summary>
    public class GiantSkeletonEvent : ModSystem
    {
        public static int Timer;
        public static bool Active => Timer > 0;

        public static int Odds(int undergroundTicks) => Math.Max(50_000, 750_000 - 50_000 * (undergroundTicks / (5 * 3600)));

        public static void Start()
        {
            Timer = Main.rand.Next(2 * 3600, 5 * 3600 + 1);
            Color color = new Color(175, 75, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.GiantSkeletonEvent.Start"), color);
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.GiantSkeletonEvent.Start"), color);
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (Timer > 0)
            {
                if (--Timer == 0 && Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
                return;
            }
            if (!Main.hardMode)
                return;
            foreach (Player player in Main.ActivePlayers)
            {
                int ticks = player.GetModPlayer<GiantSkeletonPlayer>().UndergroundTicks;
                if (ticks > 0 && Main.rand.NextBool(Odds(ticks)))
                {
                    Start();
                    return;
                }
            }
        }

        public override void ClearWorld() => Timer = 0;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Timer > 0)
                tag["giantSkeletonEvent"] = Timer;
        }

        public override void LoadWorldData(TagCompound tag) => Timer = tag.GetInt("giantSkeletonEvent");

        public override void NetSend(BinaryWriter writer) => writer.Write(Timer);

        public override void NetReceive(BinaryReader reader) => Timer = reader.ReadInt32();
    }

    /// <summary>More spawns below the surface during the Giant Skeleton event.</summary>
    public class GiantSkeletonSpawnRate : GlobalNPC
    {
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (GiantSkeletonEvent.Active && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight))
            {
                spawnRate /= 4;
                maxSpawns *= 2;
            }
        }
    }
}
