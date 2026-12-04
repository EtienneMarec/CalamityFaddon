using System;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Lot du 30/11 (7) : ennemis du wiki à comportement propre (pages à plusieurs variantes, que le générateur d'ennemis ne
// traite pas). Valeurs des infobox ({{dv|normal|expert}}) ; butin des infobox des variantes (ajouté ici : gen_loot ne lit
// que la première infobox d'une page).

namespace CalamityFandom.Content.NPCs.Lot1130
{
    /// <summary>Cryocore (deux tailles) : vole et accélère vers le joueur ; Frostburn 1,5 s et Chilled 1 s au contact.</summary>
    public abstract class Cryocore : ModNPC
    {
        protected abstract int Life { get; }
        protected abstract int Damage { get; }
        protected abstract int Defense { get; }
        protected abstract float Knockback { get; }
        protected abstract int Copper { get; }
        protected abstract int EleumDenominator { get; }

        public override void SetStaticDefaults()
        {
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<Legacy.Buffs.StatDebuffs.GlacialState>(), ModContent.BuffType<Buffs.ExoFreeze>(), BuffID.Frostburn })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.lifeMax = Life;
            NPC.damage = Damage;
            NPC.defense = Defense;
            NPC.knockBackResist = Knockback;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = Copper;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.coldDamage = true;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow);

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            // Accélère vers le joueur, sans freiner (il dépasse et revient)
            NPC.velocity += NPC.DirectionTo(target.Center) * 0.18f;
            if (NPC.velocity.Length() > 9f)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 9f;
            NPC.rotation += NPC.velocity.X * 0.04f;
            Lighting.AddLight(NPC.Center, 0.2f, 0.5f, 0.8f);
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.IceTorch, 0f, 0f, 100).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Frostburn, 90);
            target.AddBuff(BuffID.Chilled, 60);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            Main.hardMode && spawnInfo.Player.ZoneSnow && !spawnInfo.PlayerInTown ? SpawnCondition.Overworld.Chance * 0.08f + SpawnCondition.Cavern.Chance * 0.05f : 0f;

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EssenceofEleum>(), EleumDenominator));
    }

    /// <summary>Wiki : Cryocore.txt — petit Cryocore (220 PV, 35 dégâts, 6 défense, Essence of Eleum 33 %).</summary>
    public class CryocoreSmall : Cryocore
    {
        protected override int Life => 220;
        protected override int Damage => 35;
        protected override int Defense => 6;
        protected override float Knockback => 0.25f;
        protected override int Copper => 350;
        protected override int EleumDenominator => 3;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 34;
            NPC.height = 30;
        }
    }

    /// <summary>Grand Cryocore (300 PV, 40 dégâts, 10 défense, Essence of Eleum 50 %).</summary>
    public class CryocoreLarge : Cryocore
    {
        protected override int Life => 300;
        protected override int Damage => 40;
        protected override int Defense => 10;
        protected override float Knockback => 0.5f;
        protected override int Copper => 500;
        protected override int EleumDenominator => 2;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 50;
            NPC.height = 50;
        }
    }

    /// <summary>
    /// Wiki : Gilded Spirit.txt — après Polterghast, dans le Donjon : chaque ennemi tué a 0,25 % (1 % en Expert) de chances
    /// d'en faire apparaître un ; il fuit le joueur pour disparaître hors de l'écran et lâche énormément de pièces et des
    /// Phantoplasm. 10 % de Glistening Spirits, deux fois plus rapides et plus riches.
    /// </summary>
    public class GildedSpirit : ModNPC
    {
        protected virtual float Speed => 6f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 56;
            NPC.lifeMax = 500;
            NPC.damage = 100;
            NPC.defense = 0;
            NPC.knockBackResist = 1f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            // {{value|10-15|40-50|25|10}} : [choix] le milieu des fourchettes
            NPC.value = Item.buyPrice(platinum: 12, gold: 45, silver: 25, copper: 10);
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
            NPC.alpha = 60;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(500, 3000, 3000, 3000);
            NPC.damage = Dv.Dv(100, 175, 175, 175);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon);

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            // Fuit le joueur ; disparaît une fois loin hors de l'écran
            Vector2 away = (NPC.Center - target.Center).SafeNormalize(-Vector2.UnitY);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (away + new Vector2(0f, -0.2f)).SafeNormalize(away) * Speed, 0.05f);
            NPC.spriteDirection = NPC.direction = NPC.velocity.X > 0f ? 1 : -1;
            if (NPC.Distance(target.Center) > 1800f)
                NPC.active = false;
            Lighting.AddLight(NPC.Center, 0.8f, 0.7f, 0.2f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GoldCoin, 0f, 0f, 100).noGravity = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Necroplasm>() /* Phantoplasm du wiki */, 1, 13, 17));

        public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.5f) * NPC.Opacity;
    }

    /// <summary>Wiki : Gilded Spirit.txt (Glistening Spirit) — 2000 PV (4000 en Expert), deux fois plus rapide, plus riche.</summary>
    public class GlisteningSpirit : GildedSpirit
    {
        protected override float Speed => 12f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 40;
            NPC.height = 76;
            NPC.value = Item.buyPrice(platinum: 62, gold: 80);
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(2000, 4000, 4000, 4000);
            NPC.damage = Dv.Dv(150, 250, 250, 250);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Necroplasm>() /* Phantoplasm du wiki */, 1, 25, 35));
    }

    /// <summary>Apparition des Gilded Spirits : à la mort d'un ennemi dans le Donjon, après Polterghast.</summary>
    public class GildedSpiritSpawn : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.friendly || npc.lifeMax <= 5 || npc.boss || NPCID.Sets.CountsAsCritter[npc.type]
                || npc.type == ModContent.NPCType<GildedSpirit>() || npc.type == ModContent.NPCType<GlisteningSpirit>() || !DownedBossSystem.downedPolterghast)
                return;
            int player = npc.FindClosestPlayer();
            if (player < 0 || !Main.player[player].ZoneDungeon || Main.rand.NextFloat() >= (Main.expertMode ? 0.01f : 0.0025f))
                return;
            int type = Main.rand.NextBool(10) ? ModContent.NPCType<GlisteningSpirit>() : ModContent.NPCType<GildedSpirit>();
            // Né d'un Phantom Spirit : ai[3] = 1 (sa mort libère un Green Phantom, Content/NPCs/Lot1203/WanderingShooters.cs)
            NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Center.Y, type, 0, 0f, 0f, 0f,
                Lot1203.GreenPhantomSpawn.IsPhantomSpirit(npc) ? 1f : 0f);
        }
    }

    /// <summary>
    /// Wiki : Aquatic Parasite.txt — Sulphurous Sea : nage vers le joueur et saute très haut hors de l'eau pour l'attraper ;
    /// Irradiated 2 s. 30 PV / 15 dégâts avant le Hardmode, 200 / 35 en Hardmode (doublés en Expert).
    /// </summary>
    public class AquaticParasite : ModNPC
    {
        public override void SetStaticDefaults()
        {
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<Irradiated>(), ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.SulphuricPoisoning>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            global::CalamityFandom.Content.Items.WikiBannerItem.Apply(this, "Aquatic Parasite");
            NPC.width = 30;
            NPC.height = 24;
            NPC.lifeMax = 30;
            NPC.damage = 15;
            NPC.defense = 5;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.value = 60;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Main.hardMode ? Dv.Dv(200, 400, 400, 400) : Dv.Dv(30, 60, 60, 60);
            NPC.damage = Main.hardMode ? Dv.Dv(35, 70, 70, 70) : Dv.Dv(15, 30, 30, 30);
            NPC.knockBackResist = Main.expertMode ? 0.1f : 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (NPC.wet)
            {
                NPC.noGravity = true;
                Vector2 to = target.Center - NPC.Center;
                NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * 6f, 0.06f);
                // Le joueur au-dessus de l'eau : grand saut
                if (!target.wet && to.Y < -40f && Math.Abs(to.X) < 260f && NPC.ai[0] <= 0f && !Collision.WetCollision(NPC.position - new Vector2(0f, 24f), NPC.width, NPC.height))
                {
                    NPC.velocity = new Vector2(Math.Sign(to.X) * 4f, -14f);
                    NPC.ai[0] = 90f;
                }
            }
            else
            {
                // Hors de l'eau : retombe
                NPC.noGravity = false;
                NPC.velocity.X *= 0.98f;
            }
            if (NPC.ai[0] > 0f)
                NPC.ai[0]--;
            NPC.rotation = NPC.velocity.ToRotation() + (NPC.velocity.X < 0f ? MathHelper.Pi : 0f);
            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Irradiated>(), 120);

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            spawnInfo.Player.Calamity().ZoneSulphur && spawnInfo.Water ? 0.3f : 0f;
    }

    /// <summary>
    /// Wiki : Lava Squid.txt — Abysse, près de la Scoria Ore : nage lentement au hasard (comme un calmar), lance des boules de
    /// feu quand il voit un joueur ; bioluminescent. Butin par WikiLoot (infobox).
    /// </summary>
    public class LavaSquid : ModNPC
    {
        public override void SetStaticDefaults()
        {
            foreach (int buff in new[] { ModContent.BuffType<CrushDepth>(), BuffID.Confused })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 90;
            NPC.lifeMax = 800;
            NPC.damage = 100;
            NPC.defense = 18;
            NPC.knockBackResist = 0.15f;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 10, silver: 5) / 5;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(800, 1600, 1600, 1600);
            NPC.damage = Dv.Dv(100, 200, 200, 200);
            NPC.knockBackResist = Main.expertMode ? 0.235f : 0.15f;
        }

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 0.9f, 0.3f, 0.1f);
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            // Nage lente au hasard : une poussée toutes les 2 s
            if (++NPC.ai[0] >= 120f)
            {
                NPC.ai[0] = 0f;
                NPC.velocity = Main.rand.NextVector2Unit() * 3f;
                NPC.netUpdate = true;
            }
            NPC.velocity *= 0.985f;
            if (!NPC.wet)
                NPC.velocity.Y += 0.2f;
            NPC.rotation = NPC.velocity.X * 0.05f;
            // Boule de feu sur un joueur en vue
            bool sees = NPC.Distance(target.Center) < 600f && Collision.CanHitLine(NPC.Center, 1, 1, target.Center, 1, 1);
            if (sees && ++NPC.ai[1] >= 90f)
            {
                NPC.ai[1] = 0f;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(target.Center) * 9f, ProjectileID.Fireball,
                        Dv.ProjDamage(40, 60, 60, 60), 0f, Main.myPlayer);
                SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
            }
        }

        // [choix] Près de la Scoria Ore : simplifié en « dans l'Abysse, en Hardmode »
        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            Main.hardMode && spawnInfo.Player.Calamity().ZoneAbyss && spawnInfo.Water ? 0.08f : 0f;
    }

    public class Enemies1130Checks : ModSystem
    {
        public override void Load()
        {
            Common.Debug.SelfTest.ExtraChecks.Add(t =>
            {
                foreach (var name in new[] { "Cryocore", "Gilded Spirit", "Glistening Spirit", "Aquatic Parasite", "Lava Squid" })
                    t.Expect(WikiNames.FindNPCs(name).Count > 0, $"{name} trouvé par son nom");
            });
        }
    }
}
