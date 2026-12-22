using System;
using CalamityFandom.Common;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Puffs
{
    /// <summary>
    /// Wiki: Puff enemies.txt — rare, shown by the Lifeform Analyzer; float slowly towards the player, swell quickly until
    /// they burst into 8 projectiles, one in each direction.
    /// [choix] Swells within 15 tiles, for 1.5 s, up to 3 times its size; a Puff killed in time does not burst, one that
    /// bursts drops nothing. Speeds and spawn weights are ours; the projectiles are Terraria's.
    /// </summary>
    public abstract class Puff : ModNPC
    {
        private const int SwellTime = 90;

        private ref float Swell => ref NPC.ai[0];

        protected abstract PuffShot.Kind Shot { get; }
        /// <summary>Projectile damage in Normal, Expert and Revengeance.</summary>
        protected abstract (int normal, int expert, int rev) ShotDamage { get; }
        protected abstract IBestiaryInfoElement Biome { get; }
        protected abstract bool Home(Player player);
        protected virtual float Weight => 0.03f;
        /// <summary>Does it die when it bursts?</summary>
        protected virtual bool DiesInBurst => true;

        public override void SetStaticDefaults() => NPCID.Sets.MPAllowedEnemies[Type] = true;

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 14;
            NPC.lifeMax = 30;
            NPC.damage = 1;
            NPC.defense = 30;
            NPC.knockBackResist = 1f;
            NPC.value = Item.buyPrice(copper: 25);
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.rarity = 1;
            NPC.HitSound = SoundID.Dig;
            NPC.DeathSound = SoundID.Dig;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = 30;
            NPC.damage = CalamityMod.World.CalamityWorld.revenge ? 3 : 2;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new[] { Biome, new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Puff.Bestiary") });

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            spawnInfo.PlayerSafe || spawnInfo.Invasion || !Home(spawnInfo.Player) || NPC.AnyNPCs(Type) ? 0f : Weight;

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];
            if (player.dead || !player.active)
            {
                NPC.velocity.Y -= 0.05f;
                return;
            }
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(player.Center) * (Swell > 0f ? 2.2f : 1.4f), 0.04f);
            NPC.velocity.Y += (float)Math.Sin(Main.GameUpdateCount * 0.06f + NPC.whoAmI) * 0.04f;
            NPC.rotation = NPC.velocity.X * 0.06f;

            if (Swell == 0f && NPC.Distance(player.Center) > 240f)
                return;
            Swell++;
            float scale = 1f + 2f * Swell / SwellTime;
            Vector2 center = NPC.Center;
            NPC.scale = scale;
            NPC.width = NPC.height = (int)(14f * scale);
            NPC.Center = center;
            if (Swell >= SwellTime)
                Burst();
        }

        private void Burst()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                var (normal, expert, rev) = ShotDamage;
                for (int i = 0; i < 8; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 7f,
                        ModContent.ProjectileType<PuffShot>(), Dv.ProjDamage(normal, expert, rev, rev), 1f, Main.myPlayer, (int)Shot);
            }
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            for (int i = 0; i < 20 && !Main.dedServ; i++)
                Dust.NewDustPerfect(NPC.Center, PuffShot.Dusts[(int)Shot], Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.4f).noGravity = true;
            Swell = 0f;
            if (!DiesInBurst)
                Shrink();
            else if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.life = 0;
                NPC.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            }
        }

        private void Shrink()
        {
            Vector2 center = NPC.Center;
            NPC.scale = 1f;
            NPC.width = NPC.height = 14;
            NPC.Center = center;
            NPC.velocity = -NPC.SafeDirectionTo(Main.player[NPC.target].Center) * 9f;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < (NPC.life <= 0 ? 15 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, PuffShot.Dusts[(int)Shot], hit.HitDirection, -1f);
        }
    }

    public class DirtPuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Dirt;
        protected override (int, int, int) ShotDamage => (46, 92, 128);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground;
        protected override bool Home(Player p) => p.ZoneDirtLayerHeight && !p.ZoneDesert && !p.ZoneJungle && !p.ZoneSnow;
    }

    public class SandPuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Sand;
        protected override (int, int, int) ShotDamage => (48, 96, 144);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundDesert;
        protected override bool Home(Player p) => p.ZoneUndergroundDesert;
    }

    public class SporePuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Spore;
        protected override (int, int, int) ShotDamage => (50, 100, 150);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundJungle;
        protected override bool Home(Player p) => p.ZoneJungle && (p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight);
    }

    public class IcePuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Ice;
        protected override (int, int, int) ShotDamage => (50, 100, 150);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow;
        protected override bool Home(Player p) => p.ZoneSnow;
    }

    public class WaterPuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Water;
        protected override (int, int, int) ShotDamage => (50, 100, 150);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean;
        protected override bool Home(Player p) => p.ZoneBeach && !p.Calamity().ZoneSulphur;
    }

    public class HellPuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Fire;
        protected override (int, int, int) ShotDamage => (80, 160, 240);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld;
        protected override bool Home(Player p) => p.ZoneUnderworldHeight && !p.Calamity().ZoneCalamity;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lavaImmune = true;
        }
    }

    /// <summary>After Moon Lord, near the planetoids. [choix] With its huge life, it shrinks back after each burst instead of dying.</summary>
    public class CheesePuff : Puff
    {
        protected override PuffShot.Kind Shot => PuffShot.Kind.Cheese;
        protected override (int, int, int) ShotDamage => (150, 273, 340);
        protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky;
        protected override bool Home(Player p) => p.ZoneSkyHeight && NPC.downedMoonlord;
        protected override float Weight => 0.01f;
        protected override bool DiesInBurst => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 940_000;
            NPC.damage = 50;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(silver: 50, copper: 25);
            NPC.HitSound = CalamityMod.NPCs.Yharon.Yharon.ShortRoarSound with { Volume = 0.3f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
            NPC.DeathSound = new SoundStyle("CalamityMod/Sounds/NPCKilled/ExoDeath");
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = CalamityMod.World.CalamityWorld.revenge ? 94_000_000 : 9_400_000;
            NPC.damage = CalamityMod.World.CalamityWorld.revenge ? 150 : 100;
        }
    }

    /// <summary>Piece of a burst Puff; ai[0] = its kind.</summary>
    public class PuffShot : ModProjectile
    {
        public enum Kind { Dirt, Sand, Spore, Ice, Water, Fire, Cheese }

        public static readonly int[] Dusts = { DustID.Dirt, DustID.Sand, DustID.JungleSpore, DustID.Ice, DustID.DungeonWater, DustID.Torch, DustID.Gold };
        private static readonly int[] Pictures = { ProjectileID.DirtBall, ProjectileID.SandBallFalling, ProjectileID.SporeCloud, ProjectileID.FrostShard, 0, ProjectileID.Fireball, 0 };

        private int Look => Math.Clamp((int)Projectile.ai[0], 0, Pictures.Length - 1);

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Kind kind = (Kind)Look;
            if (kind == Kind.Spore)
            {
                Projectile.velocity *= 0.96f; // a cloud that stays
                Projectile.tileCollide = false;
            }
            else if (kind is Kind.Dirt or Kind.Sand or Kind.Cheese)
                Projectile.velocity.Y += 0.12f;
            Projectile.rotation = kind == Kind.Ice ? Projectile.velocity.ToRotation() + MathHelper.PiOver2 : Projectile.rotation + 0.15f * Math.Sign(Projectile.velocity.X + 0.01f);
            if (!Main.dedServ && (kind == Kind.Water || Main.rand.NextBool(3)))
                for (int i = 0; i < (kind == Kind.Water ? 3 : 1); i++)
                    Dust.NewDustPerfect(Projectile.Center, Dusts[Look], Projectile.velocity * 0.2f + Main.rand.NextVector2Circular(0.6f, 0.6f), 0, default, 1.3f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex;
            int frames = 1;
            if (Look == (int)Kind.Cheese)
                tex = ModContent.Request<Texture2D>("CalamityFandom/Assets/WikiItems/Cheese").Value;
            else if (Pictures[Look] == 0)
                return false;
            else
            {
                Main.instance.LoadProjectile(Pictures[Look]);
                tex = TextureAssets.Projectile[Pictures[Look]].Value;
                frames = Math.Max(1, Main.projFrames[Pictures[Look]]);
            }
            Rectangle frame = tex.Frame(1, frames, 0, (int)(Main.GameUpdateCount / 6 % frames));
            float scale = Math.Min(1f, 24f / Math.Max(frame.Width, frame.Height));
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.Lerp(lightColor, Color.White, 0.5f), Projectile.rotation, frame.Size() / 2f, scale, SpriteEffects.None);
            return false;
        }
    }
}
