using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Créatures du 03/12 (2) : Catfish (Sulphurous Sea) et Godslayerling (ciel). Butin et éléments : données du wiki.

namespace CalamityFandom.Content.NPCs.Lot1203
{
    /// <summary>
    /// Wiki : Catfish (enemy).txt — Sulphurous Sea, avant le Hardmode : 120 / 240 PV, 12 défense, 30 / 60 dégâts (Poison),
    /// Irradiated 3 s ; nage paisiblement jusqu'à ce que le joueur approche ou le frappe, puis fonce sur lui. 12 argent.
    /// [choix] « Knockback 20 % / 28 % » lu comme la part de recul subie (0,2 / 0,28) ; il remarque le joueur à 15 blocs
    /// (s'il le voit) ; apparition : eau de la Sulphurous Sea, poids 0,15. Hors de l'eau : il retombe et se débat.
    /// </summary>
    public class Catfish : ModNPC
    {
        private bool Angry { get => NPC.ai[0] == 1f; set => NPC.ai[0] = value ? 1f : 0f; }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Irradiated>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<SulphuricPoisoning>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Legacy.Buffs.StatDebuffs.KamiFlu>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 30;
            NPC.lifeMax = 120;
            NPC.damage = 30;
            NPC.defense = 12;
            NPC.knockBackResist = 0.2f;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(silver: 12);
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath40;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(120, 240, 240, 240);
            NPC.damage = Dv.Dv(30, 60, 60, 60);
            NPC.knockBackResist = Main.expertMode ? 0.28f : 0.2f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => spawnInfo.Player.Calamity().ZoneSulphur && spawnInfo.Water && !spawnInfo.PlayerSafe ? 0.15f : 0f;

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (!NPC.wet)
            {
                // Hors de l'eau : retombe et se débat
                NPC.noGravity = false;
                NPC.velocity.X *= 0.95f;
                if (NPC.collideY && Main.rand.NextBool(30))
                    NPC.velocity = new Vector2(Main.rand.NextFloat(-2f, 2f), -4f);
                NPC.rotation += NPC.velocity.X * 0.05f;
                return;
            }
            NPC.noGravity = true;
            NPC.rotation = 0f;
            if (!Angry && !target.dead && NPC.Distance(target.Center) < 15 * 16f && Collision.CanHit(NPC.Center, 1, 1, target.Center, 1, 1))
            {
                Angry = true;
                NPC.netUpdate = true;
            }
            if (Angry && !target.dead)
            {
                // Fonce sur le joueur (même hors de l'eau, il ne quitte pas l'eau : il reste sous la surface)
                Vector2 goal = target.Center;
                if (!target.wet)
                    goal.Y = Math.Max(goal.Y, NPC.Center.Y);
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * 6f, 0.05f);
            }
            else
            {
                // Nage paisible : va-et-vient
                if (NPC.collideX || ++NPC.ai[1] > 300f)
                {
                    NPC.ai[1] = 0f;
                    NPC.direction = NPC.direction == 0 ? 1 : -NPC.direction;
                }
                NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(NPC.direction * 1.5f, (float)Math.Sin(NPC.ai[1] * 0.05f) * 0.3f), 0.05f);
            }
            if (NPC.velocity.X != 0f)
                NPC.spriteDirection = NPC.direction = Math.Sign(NPC.velocity.X);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (!Angry)
            {
                Angry = true;
                NPC.netUpdate = true;
            }
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.HitDirection * 2f, -1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Irradiated>(), 180);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            // Sprite du wiki tourné vers la gauche
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, tex.Size() / 2f, 1f,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Godslayerling.txt — créature rare du ciel, post-Moon Lord (« Godseeker Mode ») : 100 PV, 20 défense, immunisé
    /// à God Slayer Inferno ; vole au hasard sans s'occuper du joueur. Tuée, elle laisse un petit orbe violet immobile qui,
    /// quelques secondes après, crache très vite des boules de feu dans toutes les directions (200 / 300 / 400 / 500).
    /// [choix] Apparition : 1 % du tirage dans le ciel après la Moon Lord ; orbe : 3 s d'attente puis 2 s de tir, 2 boules
    /// toutes les 3 images, vitesse 9, God Slayer Inferno 2 s ; pas attrapable au filet (la page n'en parle pas).
    /// </summary>
    public class Godslayerling : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<GodSlayerInferno>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 36;
            NPC.lifeMax = 100;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.aiStyle = -1;
            NPC.friendly = false;
            NPC.chaseable = false;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath7;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => NPC.downedMoonlord && spawnInfo.Player.ZoneSkyHeight && !spawnInfo.PlayerSafe ? 0.01f : 0f;

        public override void AI()
        {
            // Vol au hasard, sans s'occuper du joueur
            if (--NPC.ai[0] <= 0f || NPC.collideX || NPC.collideY)
            {
                NPC.ai[0] = Main.rand.Next(90, 200);
                Vector2 heading = Main.rand.NextVector2Unit() * Main.rand.NextFloat(0.8f, 1.8f);
                NPC.ai[1] = heading.X;
                NPC.ai[2] = heading.Y;
                NPC.netUpdate = true;
            }
            NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(NPC.ai[1], NPC.ai[2]), 0.04f);
            NPC.rotation = (float)Math.Sin(Main.GameUpdateCount * 0.08f + NPC.whoAmI) * 0.15f;
            Lighting.AddLight(NPC.Center, 0.4f, 0.2f, 0.5f);
        }

        public override void OnKill()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GodslayerlingOrb>(),
                    Dv.ProjDamage(200, 300, 400, 500), 0f, Main.myPlayer);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch, hit.HitDirection, -1f);
        }
    }

    /// <summary>Orbe de la Godslayerling morte : attend 3 s, puis crache des boules de feu dans toutes les directions pendant 2 s.</summary>
    public class GodslayerlingOrb : ModProjectile
    {
        public const int Wait = 180, Spray = 120;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowBeamFriendly;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Wait + Spray;
            Projectile.penetrate = -1;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.ai[0]++;
            float charge = Math.Min(1f, Projectile.ai[0] / Wait);
            Lighting.AddLight(Projectile.Center, 0.6f * charge, 0.2f * charge, 0.8f * charge);
            if (Main.rand.NextFloat() < 0.3f + charge)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f + 16f * charge, 8f + 16f * charge), DustID.PurpleTorch,
                    Vector2.Zero, 100, default, 1f + charge).noGravity = true;
            if (Projectile.ai[0] == Wait)
                SoundEngine.PlaySound(SoundID.Item119, Projectile.Center);
            if (Projectile.ai[0] < Wait || Projectile.ai[0] % 3 != 0 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 9f,
                    ModContent.ProjectileType<EssenceFireball>(), Projectile.damage, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float charge = Math.Min(1f, Projectile.ai[0] / Wait);
            Texture2D glow = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, new Color(180, 80, 255, 0) * (0.5f + 0.5f * charge),
                Main.GameUpdateCount * 0.1f, glow.Size() / 2f, 0.4f + 0.6f * charge, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Boule de feu de God Slayer (sprite du wiki, 6 images) : God Slayer Inferno 2 s.</summary>
    public class EssenceFireball : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.6f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            // Sprite du wiki : la boule en haut, la traînée en dessous
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation,
                new Vector2(frame.Width / 2f, frame.Width / 2f), 0.8f, SpriteEffects.None);
            return false;
        }
    }
}
