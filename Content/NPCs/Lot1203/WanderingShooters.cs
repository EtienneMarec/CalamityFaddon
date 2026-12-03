using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityFandom.Content.NPCs.Lot1130;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Ennemis du 03/12 : Mega Flocko et Green Phantom. Leurs pages disent la même chose : « moves slowly in random patterns,
// launching X at players if it spots them ». Butin et éléments : données du wiki (WikiLoot, système d'éléments).

namespace CalamityFandom.Content.NPCs.Lot1203
{
    /// <summary>
    /// Ennemi volant qui erre lentement au hasard et tire sur le joueur quand il le voit.
    /// [choix] Nouveau cap au hasard toutes les 2 à 4 s (vitesse lente), il reste à moins de 40 blocs du joueur ; tir quand
    /// le joueur est en vue (Collision.CanHit) à moins de 50 blocs, toutes les 2 s ; projectile à la moitié des dégâts de
    /// contact du wiki.
    /// </summary>
    public abstract class WanderingShooter : ModNPC
    {
        protected abstract float Speed { get; }
        protected abstract int Shot { get; }
        protected abstract float ShotSpeed { get; }
        protected abstract SoundStyle ShotSound { get; }
        protected abstract int ContactDamage(bool projectile);
        protected virtual int ShotsPerVolley => 1;
        protected virtual float DrawScale => 1f;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (--NPC.ai[0] <= 0f || NPC.Distance(target.Center) > 40 * 16f)
            {
                NPC.ai[0] = Main.rand.Next(120, 241);
                Vector2 heading = NPC.Distance(target.Center) > 40 * 16f ? NPC.DirectionTo(target.Center) : Main.rand.NextVector2Unit();
                NPC.ai[1] = heading.X;
                NPC.ai[2] = heading.Y;
                NPC.netUpdate = true;
            }
            NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(NPC.ai[1], NPC.ai[2]) * Speed, 0.03f);
            if (NPC.velocity.X != 0f)
                NPC.spriteDirection = NPC.direction = Math.Sign(NPC.velocity.X);
            NPC.rotation = NPC.velocity.X * 0.03f;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (++NPC.localAI[0] >= 120f && NPC.Distance(target.Center) < 50 * 16f && !target.dead
                && Collision.CanHit(NPC.Center, 1, 1, target.Center, 1, 1))
            {
                NPC.localAI[0] = 0f;
                for (int i = 0; i < ShotsPerVolley; i++)
                {
                    Vector2 vel = NPC.DirectionTo(target.Center).RotatedBy((i - (ShotsPerVolley - 1) / 2f) * 0.18f) * ShotSpeed;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel, Shot, ContactDamage(true), 0f, Main.myPlayer);
                }
                SoundEngine.PlaySound(ShotSound, NPC.Center);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, tex.Size() / 2f, DrawScale,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Mega Flocko.txt — Ice Biome pendant la Frost Moon : 800 / 1600 PV, 1 défense, 1000 / 2000 dégâts (Cold),
    /// immunisé à Frozen, Frostburn et Kami Flu ; lance des éclats de glace. 10 or 5 argent. Bannière : « yes ».
    /// [choix] Éclats de l'Ice Queen (FrostShard) par 3 ; apparition : 1 chance sur 10 du tirage de la Frost Moon dans la neige.
    /// </summary>
    public class MegaFlocko : WanderingShooter
    {
        protected override float Speed => 2f;
        protected override int Shot => ProjectileID.FrostShard;
        protected override float ShotSpeed => 9f;
        protected override SoundStyle ShotSound => SoundID.Item28;
        protected override int ShotsPerVolley => 3;
        protected override int ContactDamage(bool projectile) => projectile ? Dv.ProjDamage(500, 1000, 1000, 1000) : Dv.Dv(1000, 2000, 2000, 2000);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frozen] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 260;
            NPC.height = 220;
            NPC.lifeMax = 800;
            NPC.damage = 1000;
            NPC.defense = 1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 10, silver: 5);
            NPC.HitSound = SoundID.NPCHit12;
            NPC.DeathSound = SoundID.NPCDeath13;
            NPC.coldDamage = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(800, 1600, 1600, 1600);
            NPC.damage = ContactDamage(false);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions.FrostMoon,
            });

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => Main.snowMoon && spawnInfo.Player.ZoneSnow && !spawnInfo.PlayerSafe ? 0.1f : 0f;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 6); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Snow, hit.HitDirection * 2f, -2f, 0, default, 1.5f);
        }
    }

    /// <summary>
    /// Wiki : Green Phantom.txt — Donjon : apparaît quand on tue un Gilded Spirit né d'un Phantom Spirit ; 1200 / 1400 PV,
    /// 23 défense, 200 / 300 dégâts (Dark), immunisé à Kami Flu ; lance des crânes fantômes. 15 or. Bannière : « yes ».
    /// [choix] Crânes = âmes perdues du Ragged Caster (LostSoulHostile) ; la page dit aussi « Phantom Spirit né d'un
    /// Dungeon Spirit », ce qui n'arrive jamais dans Calamity (le Dungeon Spirit n'en fait pas naître) : non exigé.
    /// </summary>
    public class GreenPhantom : WanderingShooter
    {
        protected override float Speed => 1.6f;
        protected override int Shot => ProjectileID.LostSoulHostile;
        protected override float ShotSpeed => 7f;
        protected override SoundStyle ShotSound => SoundID.Item8;
        protected override int ContactDamage(bool projectile) => projectile ? Dv.ProjDamage(100, 150, 150, 150) : Dv.Dv(200, 300, 300, 300);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 90;
            NPC.lifeMax = 1200;
            NPC.damage = 200;
            NPC.defense = 23;
            NPC.knockBackResist = 0.3f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.alpha = 40;
            NPC.value = Item.buyPrice(gold: 15);
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath22;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(1200, 1400, 1400, 1400);
            NPC.damage = ContactDamage(false);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon);

        public override void AI()
        {
            base.AI();
            Lighting.AddLight(NPC.Center, 0.2f, 0.6f, 0.2f);
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GreenTorch, 0f, -1f, 100, default, 1.2f).noGravity = true;
        }

        public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.LightGreen, 0.4f) * NPC.Opacity;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 40 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GreenTorch, hit.HitDirection * 2f, -2f, 100, default, 1.3f);
        }
    }

    /// <summary>Green Phantom : à la mort d'un Gilded / Glistening Spirit né d'un Phantom Spirit (ai[3] = 1).</summary>
    public class GreenPhantomSpawn : GlobalNPC
    {
        public static bool IsPhantomSpirit(NPC npc)
            => npc.ModNPC is { Mod.Name: "CalamityMod" } m && m.Name.StartsWith("PhantomSpirit");

        public override void OnKill(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.ai[3] != 1f)
                return;
            if (npc.type == ModContent.NPCType<GildedSpirit>() || npc.type == ModContent.NPCType<GlisteningSpirit>())
                NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<GreenPhantom>());
        }
    }
}
