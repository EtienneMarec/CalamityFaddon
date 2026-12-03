using System;
using CalamityFandom.Content.NPCs.Profusion;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.MirageMallah
{
    public abstract class MallahProjectile : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        protected static NPC Boss(float index)
        {
            int i = (int)index;
            return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && Main.npc[i].ModNPC is MirageMallah ? Main.npc[i] : null;
        }

        /// <summary>Tornade de sable : tranches de la tornade de Terraria empilées.</summary>
        public static void DrawTornado(Vector2 bottom, float height, float width, Color color, float seed)
        {
            Main.instance.LoadProjectile(ProjectileID.SandnadoHostile);
            Texture2D tex = TextureAssets.Projectile[ProjectileID.SandnadoHostile].Value;
            int slices = (int)(height / 14f);
            for (int i = 0; i < slices; i++)
            {
                float k = i / (float)slices;
                float t = Main.GlobalTimeWrappedHourly * 3f + seed + k * 6f;
                Vector2 at = bottom + new Vector2((float)Math.Sin(t) * 10f * k, -i * 14f);
                float scale = MathHelper.Lerp(0.35f, 1f, k) * width / tex.Width;
                Main.EntitySpriteDraw(tex, at - Main.screenPosition, null, color * (0.55f + 0.25f * k), (float)Math.Sin(t * 0.7f) * 0.15f,
                    tex.Size() / 2f, new Vector2(scale, scale * 0.6f), SpriteEffects.None);
            }
        }
    }

    /// <summary>
    /// Tornade qui borne l'arène (ai0 : boss, ai1 : côté). Dedans : dégâts sur la durée [choix : Holy Flames, Hellfire,
    /// Bleeding]. Phase 3 : la tempête remplit l'arène ; en sortir repousse et inflige Dazed.
    /// </summary>
    public class MallahBorder : MallahProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            NPC boss = Boss(Projectile.ai[0]);
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 60;
            var m = (MirageMallah)boss.ModNPC;
            Projectile.Center = new Vector2(m.arena.X + Projectile.ai[1] * MirageMallah.ArenaHalf, Main.LocalPlayer.Center.Y);
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.Center + new Vector2(-MirageMallah.StormWidth / 2f, Main.rand.NextFloat(-600f, 600f)), (int)MirageMallah.StormWidth, 4,
                    DustID.Sand, Projectile.ai[1] * -2f, Main.rand.NextFloat(-6f, -2f), 0, default, 1.4f).noGravity = true;

            Player me = Main.LocalPlayer;
            if (Main.netMode == NetmodeID.Server || me.dead || !me.active)
                return;
            float dx = (me.Center.X - m.arena.X) * Projectile.ai[1];
            if (m.phase >= 3)
            {
                if (dx > MirageMallah.ArenaHalf - 40f && Math.Abs(me.Center.Y - m.arena.Y) < 4000f)
                {
                    me.velocity.X = -Projectile.ai[1] * 14f;
                    me.AddBuff(BuffID.Dazed, 120);
                }
                return;
            }
            if (Math.Abs(dx - MirageMallah.ArenaHalf) < MirageMallah.StormWidth / 2f)
            {
                me.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
                me.AddBuff(BuffID.OnFire3, 120);
                me.AddBuff(BuffID.Bleeding, 120);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC boss = Boss(Projectile.ai[0]);
            if (boss == null)
                return false;
            Vector2 bottom = new(Projectile.Center.X, Main.screenPosition.Y + Main.screenHeight + 200f);
            float width = boss.ModNPC is MirageMallah { phase: >= 3 } ? MirageMallah.StormWidth * 4f : MirageMallah.StormWidth * 2f;
            DrawTornado(bottom, Main.screenHeight + 400f, width, new Color(220, 180, 110), Projectile.ai[1]);
            return false;
        }
    }

    /// <summary>Greater Sandnado : tornade qui avance vers le joueur, tire des blocs de grès et lâche des Sand Sharks.</summary>
    public class MallahSandnado : MallahProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 520;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 380;
        }

        public override void AI()
        {
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            float ground = ProfusionUtils.GroundBelow(new Vector2(Projectile.Center.X, p.Center.Y - 200f), 60);
            Projectile.Bottom = new Vector2(Projectile.Center.X, ground);
            Projectile.velocity = new Vector2(Math.Sign(p.Center.X - Projectile.Center.X) * 1.2f, 0f);
            if (++Projectile.localAI[0] % 45 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 from = Projectile.Top + new Vector2(0f, 60f);
                Vector2 v = new Vector2((p.Center.X - from.X) / 50f, -9f);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), from, v, ModContent.ProjectileType<MallahSandstone>(), Projectile.damage, 0f, Main.myPlayer);
            }
            if (Projectile.localAI[0] % 120 == 60 && Main.netMode != NetmodeID.MultiplayerClient && NPC.CountNPCS(NPCID.SandShark) < 4)
                NPC.NewNPC(Projectile.GetSource_FromAI(), (int)Projectile.Center.X, (int)Projectile.Bottom.Y - 40, NPCID.SandShark);
            if (Main.rand.NextBool(2))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0f, -3f, 0, default, 1.3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawTornado(Projectile.Bottom + new Vector2(0f, 20f), Projectile.height + 40f, Projectile.width * 1.6f, new Color(230, 190, 120), Projectile.whoAmI);
            return false;
        }
    }

    /// <summary>Gros bloc de grès lancé en arc.</summary>
    public class MallahSandstone : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
            Projectile.rotation += Projectile.velocity.X * 0.03f;
            if (Projectile.timeLeft < 260)
                Projectile.tileCollide = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 12; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Sand);
        }
    }

    /// <summary>Mallah Shock : éclair violet en zigzag vers le point visé (ai0, ai1).</summary>
    public class MallahLightning : MallahProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 14;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            float speed = Projectile.velocity.Length();
            Vector2 aim = new(Projectile.ai[0], Projectile.ai[1]);
            // Arc faible vers la position visée, zigzag régulier (identique sur chaque machine)
            Vector2 dir = Projectile.localAI[1] == 0f ? Projectile.DirectionTo(aim) : Projectile.velocity.SafeNormalize(Vector2.UnitX);
            if (Projectile.Distance(aim) < 30f)
                Projectile.localAI[1] = 1f;
            float zig = (float)Math.Sin(++Projectile.localAI[0] * 0.8f) * 0.7f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity.SafeNormalize(dir), dir.RotatedBy(zig), 0.3f).SafeNormalize(dir) * speed;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 120);

        public override bool PreDraw(ref Color lightColor)
        {
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    break;
                Vector2 a = Projectile.oldPos[i - 1] + Projectile.Size / 2f, b = Projectile.oldPos[i] + Projectile.Size / 2f;
                float w = MathHelper.Lerp(6f, 1f, i / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(190, 110, 255, 0),
                    (b - a).ToRotation(), new Vector2(0f, 0.5f), new Vector2(Vector2.Distance(a, b), w), SpriteEffects.None);
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 230, 255, 0),
                    (b - a).ToRotation(), new Vector2(0f, 0.5f), new Vector2(Vector2.Distance(a, b), w * 0.4f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>
    /// Sand Pillar : alerte au sol, le pilier sort, puis bascule du côté où se trouve le joueur quand il commence à tomber.
    /// ai0 : minuteur, ai1 : sens de la chute.
    /// </summary>
    public class MallahPillar : MallahProjectile
    {
        public const float Height = 18 * 16f, Width = 48f;
        private const int Warn = 40, Rise = 60, Stand = 90, Fall = 130, End = 160;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = End + 5;
        }

        private float Grown => MathHelper.Clamp((Projectile.ai[0] - Warn) / (Rise - Warn), 0f, 1f);
        private float Angle => Projectile.ai[1] * MathHelper.PiOver2 * (float)Math.Pow(MathHelper.Clamp((Projectile.ai[0] - Stand) / (Fall - Stand), 0f, 1f), 2);
        private Vector2 Tip => Projectile.Center + new Vector2(0f, -Height * Grown).RotatedBy(Angle);

        public override void AI()
        {
            if (Projectile.ai[0] == 0f)
                Projectile.Center = new Vector2(Projectile.Center.X, ProfusionUtils.GroundBelow(Projectile.Center + new Vector2(0f, -40f), 60));
            Projectile.ai[0]++;
            if (Projectile.ai[0] < Warn && Main.rand.NextBool(2))
                Dust.NewDust(Projectile.Center + new Vector2(-Width / 2f, -6f), (int)Width, 6, DustID.Sand, 0f, -3f);
            if (Projectile.ai[0] == Warn)
                SoundEngine.PlaySound(SoundID.Item69, Projectile.Center);
            if (Projectile.ai[0] == Stand && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                Projectile.ai[1] = p.Center.X < Projectile.Center.X ? -1f : 1f;
                Projectile.netUpdate = true;
            }
            if (Projectile.ai[0] == Fall)
            {
                SoundEngine.PlaySound(SoundID.Item14, Tip);
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(Vector2.Lerp(Projectile.Center, Tip, Main.rand.NextFloat()) - new Vector2(16f), 32, 32, DustID.Sand, 0f, -2f, 0, default, 1.5f);
            }
            if (Projectile.ai[0] >= End)
                Projectile.Kill();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.ai[0] < Warn || Projectile.ai[0] > Fall + 4)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Tip, Width, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[0] < Warn)
                return false;
            Main.instance.LoadTiles(TileID.Sandstone);
            Texture2D tex = TextureAssets.Tile[TileID.Sandstone].Value;
            int rows = (int)(Height * Grown / 16f);
            float alpha = Projectile.ai[0] > Fall ? 1f - (Projectile.ai[0] - Fall) / (End - Fall) : 1f;
            for (int r = 0; r < rows; r++)
                for (int c = -1; c <= 1; c++)
                {
                    Vector2 at = Projectile.Center + new Vector2(c * 16f, -r * 16f - 8f).RotatedBy(Angle);
                    Rectangle frame = new(18 * (1 + (r + c + 3) % 3), r == rows - 1 ? 0 : 18, 16, 16);
                    Main.EntitySpriteDraw(tex, at - Main.screenPosition, frame, Lighting.GetColor(at.ToTileCoordinates()) * alpha, Angle, new Vector2(8f), 1f, SpriteEffects.None);
                }
            return false;
        }
    }

    /// <summary>Masque doré : s'envole au début de la phase 2 (ai0 = 0) ; revient sur le joueur à la fin du temps (ai0 = 1).</summary>
    public class MallahMask : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/MirageMallah/MirageMallahMask";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 0f)
            {
                Projectile.velocity.Y += 0.25f;
                Projectile.rotation += 0.12f;
                Projectile.alpha = Math.Max(Projectile.alpha, 255 - Projectile.timeLeft * 2);
                return;
            }
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (p.Center + new Vector2(0f, -40f) - Projectile.Center) * 0.1f, 0.2f);
            Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Color c = Projectile.ai[0] == 1f ? Color.White : lightColor;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c * Projectile.Opacity, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Shadow Cloning : clone qui tire des éclairs (ai0 : durée, ai1 : cadence, ai2 : boss).</summary>
    public class MallahClone : MallahProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 200;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
                Projectile.timeLeft = (int)Math.Max(60f, Projectile.ai[0]);
            if (Boss(Projectile.ai[2]) is null)
            {
                Projectile.Kill();
                return;
            }
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            int rate = (int)Math.Max(10f, Projectile.ai[1]);
            if (Projectile.localAI[0] % rate == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(0f, -60f), Projectile.DirectionTo(p.Center) * 10f,
                    ModContent.ProjectileType<MallahLightning>(), Projectile.damage, 0f, Main.myPlayer, p.Center.X, p.Center.Y);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int type = ModContent.NPCType<MirageMallah>();
            Main.instance.LoadNPC(type);
            Texture2D tex = TextureAssets.Npc[type].Value;
            Rectangle frame = new(0, tex.Height / 2, tex.Width, tex.Height / 2);
            float fade = Math.Min(1f, Projectile.timeLeft / 30f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, new Color(120, 70, 200, 60) * 0.7f * fade, 0f, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Criquet d'ombre de la nuée (phase 3) : décor qui tourne autour du joueur et cache le criquet possédé.</summary>
    public class MallahSwarmLocust : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/MirageMallah/MirageMallahLocust";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            int i = (int)Projectile.ai[0];
            if (i < 0 || i >= Main.maxNPCs || Main.npc[i].ModNPC is not MirageMallah { state: MirageMallah.State.Swarm } boss)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 60;
            Player p = Main.player[Main.npc[i].target];
            float t = Main.GlobalTimeWrappedHourly * 1.3f + Projectile.ai[1] * 0.61f;
            float radius = 180f + 260f * (0.5f + 0.5f * (float)Math.Sin(Projectile.ai[1] * 1.7f + t * 0.4f));
            Vector2 to = p.Center + new Vector2((float)Math.Cos(t), (float)Math.Sin(t * 1.3f) * 0.6f) * radius;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (to - Projectile.Center) * 0.08f, 0.2f);
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame ^= 1;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = new(0, Projectile.frame * 14, 22, 14);
            // Œil terne : seul le possédé a les yeux rouges vifs
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, new Color(150, 120, 170), 0f, frame.Size() / 2f, 1.4f,
                Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    /// <summary>
    /// Débris de la tempête (ai0) : 1 squelette de Great Sand Shark (dégâts à la défense), 2 palmier (lâche parfois un
    /// fruit), 3 caisse (éclate en trésors), 4 gros grès, 5 baril de bombes fumigènes (Darkness).
    /// </summary>
    public class MallahDebris : MallahProjectile
    {
        private int Kind => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
            {
                if (Kind == 1)
                {
                    Projectile.Resize(200, 70);
                    Projectile.Calamity().DealsDefenseDamage = true;
                }
                else if (Kind == 2)
                    Projectile.Resize(44, 70);
                else if (Kind == 4)
                    Projectile.Resize(56, 56);
            }
            Projectile.rotation += Kind == 1 ? 0f : Projectile.velocity.X * 0.02f;
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
            if (Kind == 2 && Projectile.localAI[1] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                if (Math.Abs(p.Center.X - Projectile.Center.X) < 60f)
                {
                    Projectile.localAI[1] = 1f;
                    if (Main.rand.NextBool(3))
                        Item.NewItem(Projectile.GetSource_FromAI(), Projectile.Center, Main.rand.Next(new[] { ItemID.Coconut, ItemID.Banana, ItemID.Mango }));
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Kind == 3)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                if (Main.netMode != NetmodeID.MultiplayerClient || Projectile.owner == Main.myPlayer)
                    for (int i = 0; i < 6; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 8f,
                            ModContent.ProjectileType<MallahTreasure>(), Projectile.damage / 2, 0f, Main.myPlayer,
                            Main.rand.Next(new[] { ItemID.GoldCoin, ItemID.Topaz, ItemID.Ruby, ItemID.Amber, ItemID.GoldBar }));
                Projectile.Kill();
            }
            else if (Kind == 5)
            {
                target.AddBuff(BuffID.Darkness, 300);
                for (int i = 0; i < 60; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-6f, 6f), 100, Color.Gray, 2.5f).noGravity = true;
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex;
            Rectangle? frame = null;
            float scale = 1f;
            Color color = lightColor;
            switch (Kind)
            {
                case 1:
                    int shark = ModContent.NPCType<CalamityMod.NPCs.GreatSandShark.GreatSandShark>();
                    Main.instance.LoadNPC(shark);
                    tex = TextureAssets.Npc[shark].Value;
                    frame = new Rectangle(0, 0, tex.Width, tex.Height / Math.Max(1, Main.npcFrameCount[shark]));
                    color = lightColor.MultiplyRGB(new Color(230, 225, 210)) * 0.9f;
                    scale = 0.8f;
                    break;
                case 2:
                    tex = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/MirageMallah/MallahPalm").Value;
                    break;
                case 3:
                    Main.instance.LoadItem(ItemID.OasisCrate);
                    tex = TextureAssets.Item[ItemID.OasisCrate].Value;
                    scale = 1.4f;
                    break;
                case 5:
                    Main.instance.LoadItem(ItemID.Barrel);
                    tex = TextureAssets.Item[ItemID.Barrel].Value;
                    scale = 1.3f;
                    break;
                default:
                    tex = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/MirageMallah/MallahSandstone").Value;
                    scale = 2f;
                    break;
            }
            Rectangle f = frame ?? tex.Bounds;
            if (Kind == 1)
            {
                // Squelette : silhouette blanchie, sans couleur
                for (int i = 0; i < 2; i++)
                    Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, f, new Color(255, 250, 235, 0) * 0.35f, Projectile.rotation, f.Size() / 2f, scale,
                        Projectile.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            }
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, f, color, Projectile.rotation, f.Size() / 2f, scale,
                Projectile.spriteDirection > 0 && Kind == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Trésor d'une caisse éclatée (ai0 : objet dessiné).</summary>
    public class MallahTreasure : MallahProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            Projectile.velocity *= 0.99f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int item = (int)Projectile.ai[0];
            if (item <= 0)
                return false;
            Main.instance.LoadItem(item);
            Texture2D tex = TextureAssets.Item[item].Value;
            Rectangle frame = Main.itemAnimations[item]?.GetFrame(tex) ?? tex.Bounds;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Rune égyptienne des Medjed : Holy Flames.</summary>
    public class MallahRune : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.7f, 0.55f, 0.2f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0f, 0f, 0, default, 0.9f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<HolyFlames>(), MirageMallah.HolyTime);

        public override Color? GetAlpha(Color lightColor) => new Color(255, 230, 160, 200);
    }
}
