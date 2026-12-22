using System;
using CalamityFandom.Content.Biomes;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.NPCs.PlaguebringerGoliath;
using CalamityMod.Projectiles.Boss;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Elemental Spawns (Deimos addon): five flying Godseeker enemies (post-Moon Lord), one per pair of elements. Loot and
// elements: wiki data (variant infoboxes, WikiLoot and the element system).

namespace CalamityFandom.Content.NPCs.ElementalSpawns
{
    /// <summary>
    /// Wiki: Elemental Spawns.txt — shared base: 7,500 / 15,000 HP, 35 defense, 10% DR, 75 / 125 damage (Impact:
    /// 85 / 140), 1 gold, immune to knockback, Confused immunity, contact debuffs for 2 s (3 s in Death).
    /// [choix] Flight: it hovers ~15 blocks from the player on a point that slowly turns around them; attacks every
    /// 2 to 4 s depending on the variant, only if the player is within 60 blocks; projectiles at half the contact
    /// damage. Spawn: 1 chance in 25 of its biome's roll after the Moon Lord, outside safe zones.
    /// </summary>
    public abstract class ElementalSpawn : ModNPC
    {
        protected abstract int[] Immunities { get; }
        protected abstract (int buff, int chance)[] ContactDebuffs { get; }
        protected abstract int AttackDelay { get; }
        protected abstract bool InBiome(Player player);
        protected abstract void Attack(Player target);
        protected virtual (int normal, int expert) Damage => (75, 125);
        protected abstract Color Light { get; }

        protected int ProjDamage => Dv.ProjDamage(Damage.normal / 2, Damage.expert / 2, Damage.expert / 2, Damage.expert / 2);
        protected static int DebuffTime => CalamityWorld.death ? 180 : 120;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            foreach (int b in Immunities)
                NPCID.Sets.SpecificDebuffImmunity[Type][b] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 20;
            NPC.height = 28;
            NPC.lifeMax = 7500;
            NPC.damage = Damage.normal;
            NPC.defense = 35;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 1);
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.Calamity().DR = 0.1f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(7500, 15000, 15000, 15000);
            NPC.damage = Dv.Dv(Damage.normal, Damage.expert, Damage.expert, Damage.expert);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            NPC.downedMoonlord && !spawnInfo.PlayerSafe && !spawnInfo.Invasion && InBiome(spawnInfo.Player) ? 0.04f : 0f;

        /// <summary>Flight point around the player (ai[1] = angle that turns slowly).</summary>
        protected void Hover(Player target, float speed, float inertia)
        {
            NPC.ai[1] += 0.008f;
            Vector2 goal = target.Center + new Vector2(0f, -240f).RotatedBy(Math.Sin(NPC.ai[1]) * 1.1f);
            Vector2 want = (goal - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(goal) / 10f);
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            Lighting.AddLight(NPC.Center, Light.ToVector3() * 0.5f);
            NPC.rotation = NPC.velocity.X * 0.04f;
            NPC.spriteDirection = NPC.direction = target.Center.X > NPC.Center.X ? 1 : -1;
            if (target.dead || !target.active)
            {
                NPC.velocity.Y -= 0.2f;
                NPC.EncourageDespawn(60);
                return;
            }
            Move(target);
            if (++NPC.ai[0] >= AttackDelay && NPC.Distance(target.Center) < 60 * 16f)
            {
                NPC.ai[0] = 0f;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Attack(target);
                NPC.netUpdate = true;
            }
        }

        protected virtual void Move(Player target) => Hover(target, 9f, 25f);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            foreach (var (buff, chance) in ContactDebuffs)
                if (Main.rand.Next(100) < chance)
                    target.AddBuff(buff, DebuffTime);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++)
                Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(10f, 14f), DustID.RainbowMk2,
                    Main.rand.NextVector2Circular(3f, 3f), 0, Light, 1.1f).noGravity = true;
        }
    }

    /// <summary>
    /// Wiki: Elemental Spawns.txt — Primordial Ice Spawn (Cold, Water): cross of 4 Ice Blasts (6 in Death); Ocean, Snow
    /// biome, Sunken Sea, Frozen Hell; Crush Depth and Glacial State at 50% each; immune to Frostbite, Frostburn,
    /// Glacial State, Crush Depth, Eutrophication. [choix] One cross every 3 s, straight Ice Blasts (not Cryogen's
    /// homing return).
    /// </summary>
    public class PrimordialIceSpawn : ElementalSpawn
    {
        protected override int[] Immunities => new[] { BuffID.Frostburn2, BuffID.Frostburn, BuffID.Frozen,
            ModContent.BuffType<GlacialState>(), ModContent.BuffType<CrushDepth>(), ModContent.BuffType<Eutrophication>() };
        protected override (int, int)[] ContactDebuffs => new[] { (ModContent.BuffType<CrushDepth>(), 50), (ModContent.BuffType<GlacialState>(), 50) };
        protected override int AttackDelay => 180;
        protected override Color Light => new(90, 170, 255);
        protected override bool InBiome(Player p) => p.ZoneBeach || p.ZoneSnow || p.Calamity().ZoneSunkenSea || p.InModBiome<FrozenHellBiome>();

        protected override void Attack(Player target)
        {
            int count = CalamityWorld.death ? 6 : 4;
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * 7f,
                    ModContent.ProjectileType<IceBlast>(), ProjDamage, 0f, Main.myPlayer);
            SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean });
    }

    /// <summary>
    /// Wiki: Elemental Spawns.txt — Primordial Hell Spawn (Fire, Unholy): shoots Brimstone Hellblasts at the player;
    /// The Underworld, Crimson, Corruption, Brimstone Crag; Brimstone Flames at 100%; immune to On Fire!, Hellfire,
    /// Brimstone Flames, Vulnerability Hex, Hell Judgement. [choix] One Hellblast every 2 s (3 in a row in Death).
    /// </summary>
    public class PrimordialHellSpawn : ElementalSpawn
    {
        protected override int[] Immunities => new[] { BuffID.OnFire, BuffID.OnFire3, ModContent.BuffType<BrimstoneFlames>(),
            ModContent.BuffType<VulnerabilityHex>(), ModContent.BuffType<HellJudgement>() };
        protected override (int, int)[] ContactDebuffs => new[] { (ModContent.BuffType<BrimstoneFlames>(), 100) };
        protected override int AttackDelay => 120;
        protected override Color Light => new(255, 90, 40);
        protected override bool InBiome(Player p) => p.ZoneUnderworldHeight || p.ZoneCrimson || p.ZoneCorrupt || p.Calamity().ZoneCalamity;

        protected override void Attack(Player target)
        {
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(target.Center) * 6f,
                ModContent.ProjectileType<BrimstoneHellblast>(), ProjDamage, 0f, Main.myPlayer);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld });
    }

    /// <summary>
    /// Wiki: Elemental Spawns.txt — Primordial Wither Spawn (Poison, Dark): 2 Plague Nuke Missiles (3 in Death) at the
    /// player; Jungle, Sulphurous Sea, Abyss; Plague and Irradiated at 50% each; immune to Acid Venom, Plague,
    /// Poisoned, Irradiated. [choix] Missiles = the Plaguebringer Goliath's Plague Homing Missiles, every 4 s, at most 6
    /// in flight.
    /// </summary>
    public class PrimordialWitherSpawn : ElementalSpawn
    {
        protected override int[] Immunities => new[] { BuffID.Venom, BuffID.Poisoned, ModContent.BuffType<Plague>(), ModContent.BuffType<Irradiated>() };
        protected override (int, int)[] ContactDebuffs => new[] { (ModContent.BuffType<Plague>(), 50), (ModContent.BuffType<Irradiated>(), 50) };
        protected override int AttackDelay => 240;
        protected override Color Light => new(120, 220, 80);
        protected override bool InBiome(Player p) => p.ZoneJungle || p.Calamity().ZoneSulphur || p.Calamity().ZoneAbyss;

        protected override void Attack(Player target)
        {
            int missile = ModContent.NPCType<PlagueHomingMissile>();
            if (NPC.CountNPCS(missile) >= 6)
                return;
            int count = CalamityWorld.death ? 3 : 2;
            for (int i = 0; i < count; i++)
            {
                int n = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, missile);
                if (n < Main.maxNPCs)
                {
                    Main.npc[n].velocity = NPC.SafeDirectionTo(target.Center).RotatedBy((i - (count - 1) / 2f) * 0.5f) * 6f;
                    Main.npc[n].netUpdate = true;
                }
            }
            SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle });
    }

    /// <summary>
    /// Wiki: Elemental Spawns.txt — Primordial Impact Spawn (Stab, Slash): aggressive approach and charges; Dungeon,
    /// Desert (The Exosphere does not exist); 85 / 140 damage; Armor Crunch at 100%; immune to Armor Crunch, Broken Armor.
    /// [choix] Fast pursuit (14), charge at 22 every 2.5 s for 0.6 s.
    /// </summary>
    public class PrimordialImpactSpawn : ElementalSpawn
    {
        protected override (int, int) Damage => (85, 140);
        protected override int[] Immunities => new[] { ModContent.BuffType<ArmorCrunch>(), BuffID.BrokenArmor };
        protected override (int, int)[] ContactDebuffs => new[] { (ModContent.BuffType<ArmorCrunch>(), 100) };
        protected override int AttackDelay => 150;
        protected override Color Light => new(255, 120, 120);
        protected override bool InBiome(Player p) => p.ZoneDungeon || p.ZoneDesert || p.ZoneUndergroundDesert;

        protected override void Move(Player target)
        {
            if (NPC.ai[2] > 0f)
            {
                NPC.ai[2]--;
                return;
            }
            Vector2 want = NPC.SafeDirectionTo(target.Center) * 14f;
            NPC.velocity = (NPC.velocity * 19f + want) / 20f;
        }

        protected override void Attack(Player target)
        {
            NPC.velocity = NPC.SafeDirectionTo(target.Center) * 22f;
            NPC.ai[2] = 36f;
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.6f }, NPC.Center);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert });
    }

    /// <summary>
    /// Wiki: Elemental Spawns.txt — Primordial Light Spawn (Magic, Holy): homing Holy Flames; Hallow, Space,
    /// Astral Infection; Holy Flames and Astral Infection at 50% each; immune to Holy Flames, Moon Burnt (Nightwither),
    /// Astral Infection, Ancient Astral Blight. [choix] 3 flames in a fan every 2.5 s (Providence's HolyFire2
    /// projectile, which follows the player).
    /// </summary>
    public class PrimordialLightSpawn : ElementalSpawn
    {
        protected override int[] Immunities => new[] { ModContent.BuffType<HolyFlames>(), ModContent.BuffType<Nightwither>(),
            ModContent.BuffType<AstralInfectionDebuff>(), ModContent.BuffType<AncientAstralBlight>() };
        protected override (int, int)[] ContactDebuffs => new[] { (ModContent.BuffType<HolyFlames>(), 50), (ModContent.BuffType<AstralInfectionDebuff>(), 50) };
        protected override int AttackDelay => 150;
        protected override Color Light => new(255, 220, 110);
        protected override bool InBiome(Player p) => p.ZoneHallow || p.ZoneSkyHeight || p.Calamity().ZoneAstral;

        protected override void Attack(Player target)
        {
            for (int i = -1; i <= 1; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(target.Center).RotatedBy(i * 0.4f) * 5f,
                    ModContent.ProjectileType<HolyFire2>(), ProjDamage, 0f, Main.myPlayer, 1f);
            SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky });
    }
}
