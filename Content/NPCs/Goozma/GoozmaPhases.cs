using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Goozma, phases 2 et 3 (04/12) : Servants of Goozma, Goozma Neurons, lasers, Homing Blobs, ruée, éclats, rayon de la mort.
// Choix : docs/decisions.md, « Goozma : phases 2 et 3 ».

namespace CalamityFandom.Content.NPCs.Goozma
{
    /// <summary>Invocation de Goozma : lit sa version (ai[0] : Goozma).</summary>
    public abstract class GoozmaMinion : ModNPC
    {
        protected int Flags;
        protected bool Godseeker => (Flags & GoozmaBoss.FlagGodseeker) != 0;
        protected bool Unfulfilled => (Flags & GoozmaBoss.FlagUnfulfilled) != 0;
        private bool initialized;
        protected static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        protected NPC Owner
        {
            get
            {
                NPC g = Main.npc[Math.Clamp((int)NPC.ai[0], 0, Main.maxNPCs - 1)];
                return g.active && g.ModNPC is GoozmaBoss ? g : null;
            }
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });
        }

        protected abstract void Init();

        /// <summary>Dégâts d'un tir : valeur de la page en Godseeker Mode, au dixième en Pre-Hardmode.</summary>
        protected int Shot(int godseekerNormal)
        {
            int n = Godseeker ? godseekerNormal : Math.Max(1, godseekerNormal / 10);
            return (int)(Dv.ProjDamage(n, n * 2, n * 2, n * 2) * GoozmaBoss.Bonus(Flags));
        }

        public override void AI()
        {
            NPC g = Owner;
            if (g == null)
            {
                if (Server)
                {
                    NPC.life = 0;
                    NPC.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }
                return;
            }
            if (!initialized)
            {
                initialized = true;
                Flags = ((GoozmaBoss)g.ModNPC).Flags;
                Init();
            }
            NPC.target = g.target;
            Behave(g, Main.player[NPC.target]);
        }

        protected abstract void Behave(NPC goozma, Player p);

        public override bool PreKill() => false;

        protected void DrawTier(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, float scale)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Unfulfilled ? Texture + "_Unfulfilled" : Godseeker ? Texture + "_Godseeker" : Texture).Value;
            SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.4f)), NPC.rotation, tex.Size() / 2f, scale, fx, 0f);
        }
    }

    /// <summary>
    /// Servant of Goozma : fonce sur le joueur. ai[1] : 0 simple, 1 éclate en Entropic Shards, 2 en Chromatic Shards
    /// (près du joueur ou au bout de 5 s).
    /// </summary>
    public class ServantOfGoozma : GoozmaMinion
    {
        public const int Plain = 0, Entropic = 1, Chromatic = 2;
        private int Kind => (int)NPC.ai[1];

        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 30;
            NPC.lifeMax = 10;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0f;
            NPC.npcSlots = 0f;
        }

        protected override void Init()
        {
            Vector2 c = NPC.Center;
            NPC.width = Godseeker ? 44 : 26;
            NPC.height = Godseeker ? 56 : 30;
            NPC.Center = c;
            NPC.lifeMax = (int)((Godseeker ? Dv.Dv(5000, 7500, 10000, 10000) : Dv.Dv(10, 15, 20, 20)) * GoozmaBoss.Bonus(Flags));
            NPC.life = NPC.lifeMax;
            int contact = Godseeker ? 75 : 7;
            NPC.damage = NPC.defDamage = (int)(Dv.Dv(contact, contact * 2, contact * 2, contact * 2) * GoozmaBoss.Bonus(Flags));
        }

        protected override void Behave(NPC goozma, Player p)
        {
            float speed = Godseeker ? 9f : 6f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(p.Center) * speed, 0.05f);
            NPC.rotation = NPC.velocity.X * 0.05f;
            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
            if (Kind != Plain && Server && (++NPC.localAI[0] >= 300 || NPC.Distance(p.Center) < 90f))
                Explode();
        }

        private void Explode()
        {
            int type = Kind == Entropic ? ModContent.ProjectileType<EntropicShard>() : ModContent.ProjectileType<ChromaticShard>();
            for (int i = 0; i < 8; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 7f, type, Shot(50), 0f, Main.myPlayer, Flags);
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            NPC.life = 0;
            NPC.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            DrawTier(spriteBatch, screenPos, drawColor, 1f);
            return false;
        }
    }

    /// <summary>
    /// Goozma Neuron : accroché à Goozma (ai[2] : angle sur l'anneau), tire de temps en temps un laser signalé vers le
    /// joueur. ai[1] = 1 : neurone de l'anneau de la phase 3 (Goozma est invulnérable tant qu'il en reste).
    /// </summary>
    public class GoozmaNeuron : GoozmaMinion
    {
        public bool Ring => NPC.ai[1] == 1f;

        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 24;
            NPC.lifeMax = 200;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.Item14;
            NPC.value = 0f;
            NPC.npcSlots = 0f;
        }

        protected override void Init()
        {
            Vector2 c = NPC.Center;
            NPC.width = Godseeker ? 34 : 26;
            NPC.height = Godseeker ? 32 : 24;
            NPC.Center = c;
            NPC.lifeMax = (int)((Godseeker ? Dv.Dv(20000, 30000, 40000, 40000) : Dv.Dv(200, 300, 400, 400)) * GoozmaBoss.Bonus(Flags));
            NPC.life = NPC.lifeMax;
            NPC.Calamity().DR = 0.25f;
            NPC.localAI[1] = Main.rand.Next(180);
        }

        public static float RingRadius(bool godseeker) => godseeker ? 330f : 170f;

        protected override void Behave(NPC goozma, Player p)
        {
            NPC.ai[2] += 0.006f;
            Vector2 want = goozma.Center + NPC.ai[2].ToRotationVector2() * RingRadius(Godseeker);
            NPC.velocity = (want - NPC.Center) * 0.3f;
            NPC.rotation = NPC.ai[2];
            if (Server && ++NPC.localAI[1] >= 240)
            {
                NPC.localAI[1] = Main.rand.Next(60);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GoozmaLaser>(),
                    Shot(250), 0f, Main.myPlayer, (p.Center - NPC.Center).ToRotation(), Flags, NPC.whoAmI + 1);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPC g = Owner;
            if (g != null)
            {
                // Le fil qui le relie à Goozma
                Vector2 d = g.Center - NPC.Center;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, NPC.Center - screenPos, new Rectangle(0, 0, 1, 1), GoozmaBoss.Tint(Flags) * 0.5f,
                    d.ToRotation(), new Vector2(0f, 0.5f), new Vector2(d.Length(), 2f), SpriteEffects.None);
            }
            DrawTier(spriteBatch, screenPos, drawColor, 1f);
            return false;
        }
    }

    /// <summary>
    /// Laser signalé : une ligne fine pendant 45 ticks, puis le rayon pendant 25 ticks (ai[0] : angle, ai[1] : version,
    /// ai[2] : 1 + PNJ qui le porte, 0 : Goozma le plus proche).
    /// </summary>
    public class GoozmaLaser : ModProjectile
    {
        public const int Warn = 45, Fire = 25;
        public const float Length = 2400f, Width = 26f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Warn + Fire;
        }

        private bool Firing => Projectile.timeLeft <= Fire;

        public override void AI()
        {
            int holder = (int)Projectile.ai[2] - 1;
            if (holder >= 0 && Main.npc[holder].active)
                Projectile.Center = Main.npc[holder].Center;
            if (Projectile.timeLeft == Fire)
                SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Firing)
                return false;
            float _ = 0f;
            Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Length;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, Width, ref _);
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Color tint = GoozmaBoss.Tint((int)Projectile.ai[1]);
            float rot = Projectile.ai[0];
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            if (!Firing)
            {
                float a = 0.25f + 0.5f * (1f - (Projectile.timeLeft - Fire) / (float)Warn);
                Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), tint * a, rot, new Vector2(0f, 0.5f), new Vector2(Length, 2f), SpriteEffects.None);
                return false;
            }
            float fade = Math.Min(1f, Projectile.timeLeft / 8f);
            Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), tint * 0.6f * fade, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width), SpriteEffects.None);
            Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), Color.White * fade, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.35f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Homing Blob : suit le joueur 2 s.</summary>
    public class GoozmaHomingBlob : GoozmaOrb
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] < 120)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 10f, 0.04f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawOrb(GoozmaBoss.Tint((int)Projectile.ai[0]), 24f);
            return false;
        }
    }

    /// <summary>Éclat (Chromatic / Entropic Shard) : éclat de cristal teinté, en ligne droite.</summary>
    public abstract class GoozmaShard : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalStorm;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
    }

    public class ChromaticShard : GoozmaShard
    {
        public override Color? GetAlpha(Color lightColor) => Main.hslToRgb((Main.GlobalTimeWrappedHourly + Projectile.identity * 0.1f) % 1f, 1f, 0.65f);
    }

    public class EntropicShard : GoozmaShard
    {
        public override Color? GetAlpha(Color lightColor) => new Color(120, 60, 200);
    }

    /// <summary>
    /// Rayon de la mort (comme celui de la Moon Lord) : part vers le joueur et balaie ; au bout de 5 s il s'élargit en cône ;
    /// peut repartir dans l'autre sens à mi-chemin. ai[0] : Goozma, ai[1] : angle, ai[2] : sens (±1 ; ±2 = demi-tour).
    /// </summary>
    public class GoozmaDeathray : ModProjectile
    {
        public const int Duration = 600, Widen = 300;
        public const float Length = 3200f, BeamWidth = 50f, ConeAngle = 0.32f, Sweep = 0.007f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Duration;
        }

        private float Age => Duration - Projectile.timeLeft;
        private float Cone => Age < Widen ? 0f : Math.Min(1f, (Age - Widen) / 60f) * ConeAngle;

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            NPC g = Main.npc[Math.Clamp((int)Projectile.ai[0], 0, Main.maxNPCs - 1)];
            if (!g.active || g.ModNPC is not GoozmaBoss)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = g.Center;
            float dir = Math.Sign(Projectile.ai[2]);
            if (Math.Abs(Projectile.ai[2]) == 2f && Age >= Duration / 2)
                dir = -dir;
            Projectile.ai[1] += dir * Sweep;
            if (Age == 1)
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
            if (Age == Widen)
                SoundEngine.PlaySound(SoundID.Zombie104 with { Pitch = -0.4f }, Projectile.Center);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 to = targetHitbox.Center.ToVector2() - Projectile.Center;
            float dist = to.Length();
            if (dist > Length)
                return false;
            if (Cone <= 0f)
            {
                float _ = 0f;
                return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                    Projectile.Center + Projectile.ai[1].ToRotationVector2() * Length, BeamWidth, ref _);
            }
            float diff = Math.Abs(MathHelper.WrapAngle(to.ToRotation() - Projectile.ai[1]));
            return diff < Cone + (float)Math.Atan2(targetHitbox.Width / 2f, Math.Max(dist, 1f));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC g = Main.npc[Math.Clamp((int)Projectile.ai[0], 0, Main.maxNPCs - 1)];
            int flags = g.ModNPC is GoozmaBoss boss ? boss.Flags : 0;
            Color tint = GoozmaBoss.Tint(flags);
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            float fade = Math.Min(1f, Math.Min(Age / 20f, Projectile.timeLeft / 20f));
            if (Cone <= 0f)
            {
                Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), tint * 0.6f * fade, Projectile.ai[1], new Vector2(0f, 0.5f), new Vector2(Length, BeamWidth * 1.6f), SpriteEffects.None);
                Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), Color.White * fade, Projectile.ai[1], new Vector2(0f, 0.5f), new Vector2(Length, BeamWidth * 0.5f), SpriteEffects.None);
                return false;
            }
            // Cône : éventail de rayons
            const int rays = 28;
            for (int i = 0; i <= rays; i++)
            {
                float a = Projectile.ai[1] - Cone + 2f * Cone * i / rays;
                Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), tint * 0.35f * fade, a, new Vector2(0f, 0.5f), new Vector2(Length, 40f), SpriteEffects.None);
            }
            Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), Color.White * fade, Projectile.ai[1], new Vector2(0f, 0.5f), new Vector2(Length, BeamWidth * 0.5f), SpriteEffects.None);
            return false;
        }
    }
}
