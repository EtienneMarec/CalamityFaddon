using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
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

// Ogswarm Burrowers (03/12): dedicated classes (taken out of WikiData/enemies.json). Loot and elements: by name.

namespace CalamityFandom.Content.NPCs.Ogswarm
{
    /// <summary>Shared Burrower values: 5% DR, immunities from their pages, sprite facing up.</summary>
    public abstract class Burrower : ModNPC
    {
        protected abstract int ContactBuff { get; }
        protected abstract int ContactBuffTicks { get; }
        protected virtual int ContactBuffChance => 4;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<VulnerabilityHex>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<BrimstoneFlames>()] = true;
        }

        protected void Base(int life, int damage, int defense)
        {
            NPC.width = 40;
            NPC.height = 80;
            NPC.lifeMax = life;
            NPC.damage = damage;
            NPC.defense = defense;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(silver: 1);
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.Calamity().DR = 0.05f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (Main.rand.NextBool(ContactBuffChance))
                target.AddBuff(ContactBuff, ContactBuffTicks);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.HitDirection * 2f, -1f);
        }

        protected void DrawSprite(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, Vector2 at, float rotation, Rectangle? source = null)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Rectangle src = source ?? tex.Bounds;
            spriteBatch.Draw(tex, at - screenPos, src, NPC.GetAlpha(drawColor), rotation, src.Size() / 2f, 1f, SpriteEffects.None, 0f);
        }
    }

    /// <summary>
    /// Wiki: Ogsculian Burrower.txt — uncommon Desert enemy (before Hardmode), in large numbers during the Ogswarm. In the
    /// desert, hidden as a barely visible hole; when approached, it comes out and shoots a red ray upward
    /// that goes through blocks and turns away from the player. During the Ogswarm, always visible and shoots regardless of
    /// distance. 70 / 140 HP, 10 defense, 5% DR, 25 / 50 damage (Unholy), Vulnerability Hex 2 s, 1 silver.
    /// [choix] Comes out at 15 blocks; hidden, it can neither be hit nor hurt; one ray every 5 s (2 s of rotation,
    /// 0.012 rad/frame, 75 blocks long); spawn weight 0.05 in the surface Desert.
    /// </summary>
    public class OgsculianBurrower : Burrower
    {
        protected override int ContactBuff => ModContent.BuffType<VulnerabilityHex>();
        protected override int ContactBuffTicks => 2 * 60;
        protected override int ContactBuffChance => 1;

        private bool Hidden => NPC.ai[1] == 0f;

        public override void SetDefaults()
        {
            Base(70, 25, 10);
            global::CalamityFandom.Content.Items.WikiBannerItem.Apply(this, "Ogsculian Burrower");
            NPC.HitSound = SoundID.NPCHit42;
            NPC.DeathSound = SoundID.NPCDeath27;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(70, 140, 140, 140);
            NPC.damage = Dv.Dv(25, 50, 50, 50);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => spawnInfo.Player.ZoneDesert && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.PlayerSafe && !spawnInfo.Water
               && !OgswarmEvent.Active ? 0.05f : 0f;

        public override void AI()
        {
            NPC.velocity.X = 0f;
            NPC.TargetClosest(false);
            Player p = Main.player[NPC.target];
            if (Main.netMode != NetmodeID.MultiplayerClient && Hidden && (OgswarmEvent.Active || NPC.HasValidTarget && NPC.Distance(p.Center) < 15 * 16f))
            {
                NPC.ai[1] = 1f;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                for (int i = 0; i < 15; i++)
                    Dust.NewDust(NPC.BottomLeft - new Vector2(0f, 8f), NPC.width, 8, DustID.Sand, 0f, -2f);
            }
            NPC.dontTakeDamage = Hidden;
            if (Hidden || !NPC.HasValidTarget)
                return;
            if (++NPC.ai[0] >= 300f)
            {
                NPC.ai[0] = 0f;
                SoundEngine.PlaySound(SoundID.Zombie104, NPC.Center);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    float away = p.Center.X > NPC.Center.X ? -1f : 1f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Top + new Vector2(0f, 12f), Vector2.Zero, ModContent.ProjectileType<OgsculianBurrowerRay>(),
                        Dv.ProjDamage(25, 50, 50, 50), 0f, Main.myPlayer, NPC.whoAmI, away, -MathHelper.PiOver2);
                }
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !Hidden;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            if (Hidden)
            {
                // Only the hole at the bottom of the sprite
                Rectangle hole = new Rectangle(0, tex.Height - 14, tex.Width, 14);
                DrawSprite(spriteBatch, screenPos, drawColor * 0.6f, NPC.Bottom - new Vector2(0f, 7f), 0f, hole);
                return false;
            }
            DrawSprite(spriteBatch, screenPos, drawColor, NPC.Bottom - new Vector2(0f, tex.Height / 2f - 2f), 0f);
            return false;
        }
    }

    /// <summary>Ogsculian Burrower ray: starts upward and turns away from the player (ai0: NPC, ai1: direction, ai2: angle).</summary>
    public class OgsculianBurrowerRay : ModProjectile
    {
        public const float Length = 75 * 16f, Width = 12f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.penetrate = -1;
        }

        private Vector2 End => Projectile.Center + Projectile.ai[2].ToRotationVector2() * Length;

        public override void AI()
        {
            NPC owner = Main.npc[(int)Projectile.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<OgsculianBurrower>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Top + new Vector2(0f, 12f);
            Projectile.ai[2] += Projectile.ai[1] * 0.012f;
            DelegateMethods.v3_1 = new Vector3(0.7f, 0.1f, 0.1f);
            Utils.PlotTileLine(Projectile.Center, End, Width, DelegateMethods.CastLight);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, Width, ref _);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), 2 * 60);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle src = new Rectangle(0, 0, 1, 1);
            float fade = Math.Min(1f, Projectile.timeLeft / 15f);
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 30, 30, 0) * fade, Projectile.ai[2], new Vector2(0f, 0.5f), new Vector2(Length, Width), SpriteEffects.None);
            Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 200, 200, 0) * fade, Projectile.ai[2], new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.35f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Nightmare Burrower.txt — Ogswarm of a Corruption world (before Hardmode): digs toward the player through
    /// blocks making noise, like the Giant Worm; in the air, spits Vile Spits (Weak 10 s, 25%). 100 / 180 HP,
    /// 15 defense, 5% DR, 30 / 60 damage (Unholy), Weak 10 s (25%), 1 silver.
    /// [choix] A single piece (the sprite has no body): speed 7 in blocks, falls in the air; spit 1 chance in
    /// 60 per frame in the air, 15 / 30 damage.
    /// </summary>
    public class NightmareBurrower : Burrower
    {
        protected override int ContactBuff => BuffID.Weak;
        protected override int ContactBuffTicks => 10 * 60;

        public override void SetDefaults()
        {
            Base(100, 30, 15);
            NPC.width = NPC.height = 40;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(100, 180, 180, 180);
            NPC.damage = Dv.Dv(30, 60, 60, 60);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0f;

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player p = Main.player[NPC.target];
            bool inTiles = Collision.SolidCollision(NPC.position, NPC.width, NPC.height);
            if (inTiles)
            {
                NPC.velocity += NPC.SafeDirectionTo(p.Center) * 0.15f;
                if (NPC.velocity.Length() > 7f)
                    NPC.velocity = Vector2.Normalize(NPC.velocity) * 7f;
                if (Main.GameUpdateCount % 24 == 0)
                    SoundEngine.PlaySound(SoundID.WormDig, NPC.Center);
            }
            else
            {
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.25f, 10f);
                NPC.velocity.X *= 0.99f;
                if (Main.netMode != NetmodeID.MultiplayerClient && NPC.HasValidTarget && Main.rand.NextBool(60))
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 7f, ModContent.ProjectileType<NightmareSpit>(),
                        Dv.ProjDamage(15, 30, 30, 30), 0f, Main.myPlayer);
            }
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            DrawSprite(spriteBatch, screenPos, drawColor, NPC.Center, NPC.rotation);
            return false;
        }
    }

    /// <summary>Nightmare Burrower's Vile Spit (image of Terraria's Vile Spit, which is an NPC there): Weak 10 s (25%).</summary>
    public class NightmareSpit : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.VileSpit;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame ^= 1;
            }
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Demonite, 0f, 0f, 100).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.rand.NextBool(4))
                target.AddBuff(BuffID.Weak, 10 * 60);
        }
    }

    /// <summary>
    /// Wiki: Bloody Burrower.txt — Ogswarm of a Crimson world (before Hardmode): floats slowly toward the player and
    /// teleports at random, like the Brain of Cthulhu; sometimes shoots a slow laser. 100 / 180 HP, 15 defense, 5% DR,
    /// 30 / 60 damage (Unholy), Slow 10 s (25%), 1 silver.
    /// [choix] 1.5 px/frame; teleportation every 3 to 5 s at 8-20 blocks from the player; laser 1 chance in 90 per frame,
    /// 3 px/frame, 15 / 30 damage.
    /// </summary>
    public class BloodyBurrower : Burrower
    {
        protected override int ContactBuff => BuffID.Slow;
        protected override int ContactBuffTicks => 10 * 60;

        public override void SetDefaults()
        {
            Base(100, 30, 15);
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(100, 180, 180, 180);
            NPC.damage = Dv.Dv(30, 60, 60, 60);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0f;

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player p = Main.player[NPC.target];
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(p.Center) * 1.5f, 0.05f);
            NPC.alpha = Math.Max(0, NPC.alpha - 15);
            if (Main.netMode == NetmodeID.MultiplayerClient || !NPC.HasValidTarget)
                return;
            if (NPC.ai[0] <= 0f)
                NPC.ai[0] = Main.rand.Next(180, 301);
            if (--NPC.ai[0] <= 0f)
            {
                for (int tries = 0; tries < 20; tries++)
                {
                    Vector2 to = p.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(8 * 16f, 20 * 16f);
                    if (Collision.SolidCollision(to - NPC.Size / 2f, NPC.width, NPC.height))
                        continue;
                    NPC.Center = to;
                    NPC.alpha = 255;
                    NPC.netUpdate = true;
                    ServerSound.Play(SoundID.Item8, NPC.Center);
                    break;
                }
            }
            if (Main.rand.NextBool(90))
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 3f, ModContent.ProjectileType<BloodyLaser>(),
                    Dv.ProjDamage(15, 30, 30, 30), 0f, Main.myPlayer);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            DrawSprite(spriteBatch, screenPos, drawColor, NPC.Center, 0f);
            return false;
        }
    }

    /// <summary>Bloody Burrower's slow laser.</summary>
    public class BloodyLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.EyeLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.1f, 0.1f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 80, 80, 0);
    }
}
