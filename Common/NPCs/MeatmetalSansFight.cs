using System;
using System.IO;
using CalamityFandom.Common.Config;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki : Ravager.txt (Attacks, attaques régulières) — Full Fandom : Meatmetal Sans ne fait plus les sauts et piliers du
    /// Ravager de Calamity. Il reste sur place et : fait jaillir des os du sol sous des « ! » (parfois après avoir jeté le
    /// joueur contre un mur, le sol ou le plafond en BDSM : les os sortent de cette surface), invoque des Gaster Blasters
    /// (toutes les 20 s, 10 s en phase 2 ; grands : 6,25 %, 50 % en phase 2), crache des Metal Cogs qui rebondissent 4 fois
    /// (qui se divisent en deux en phase 2), tire des lasers colorés lents (bleu : touche si on bouge ; orange : si on ne
    /// bouge pas ; bordeaux : peut-être si on bouge ; vert forêt : peut-être pas si on bouge ; marron : règles mélangées ;
    /// phase 2 : effet tiré au hasard) ou des boules de feu (On Fire). Phase 2 : os géant qui tourne 3 fois au centre de
    /// l'écran, téléportation toutes les 10 s, os de métal explosifs. Toutes les attaques : 1 dégât, Poisoned, et elles
    /// passent presque à travers l'invincibilité. Choix : docs/decisions.md, « Meatmetal Sans : attaques ».
    /// </summary>
    public class MeatmetalSansFight : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int timer;
        private int nextBlaster = 300;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && MeatmetalSans.IsSans(entity);

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write(timer);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => timer = binaryReader.ReadInt32();

        public override bool PreAI(NPC npc)
        {
            if (!FandomMode.IsFull)
                return true;
            // « Meatmetal Sans will stand in place » : plus d'IA du Ravager
            npc.noGravity = false;
            npc.noTileCollide = false;
            npc.velocity.X = 0f;
            npc.TargetClosest(false);
            Player p = Main.player[npc.target];
            if (!p.active || p.dead || p.Distance(npc.Center) > 6000f)
            {
                npc.EncourageDespawn(10);
                return false;
            }
            npc.timeLeft = 1800;
            // Phase 1.5 (discours) et trahison : plus d'attaques régulières (MeatmetalSansTalk)
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.GetGlobalNPC<MeatmetalSansTalk>().Paused(npc))
                return false;
            timer++;
            bool two = !MeatmetalSans.InPhaseOne(npc);
            var src = npc.GetSource_FromAI();
            Vector2 eyes = npc.Top + new Vector2(0f, two ? 60f : 14f);

            // Os du sol : une marque « ! » sous le joueur, puis les os ; parfois après un lancer en BDSM
            if (timer % Every(npc, two ? 100 : 180) == 0)
            {
                if (Main.rand.NextFloat() < (two ? 0.5f : 0.2f))
                    Projectile.NewProjectile(src, p.Center, Vector2.Zero, ModContent.ProjectileType<SansThrow>(), 1, 0f, Main.myPlayer, p.whoAmI, Main.rand.Next(4));
                else
                    SansWarning.Spawn(src, Ground(p.Center) , -Vector2.UnitY);
            }
            // Gaster Blasters : toutes les 20 s (10 s en phase 2), 2 s de charge, 5 s de rayon ; grands : 4 s et 4 s
            if (--nextBlaster <= 0)
            {
                nextBlaster = Every(npc, two ? 600 : 1200);
                bool big = Main.rand.NextFloat() < (two ? 0.5f : 0.0625f);
                Vector2 at = p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * (big ? 520f : 380f);
                Projectile.NewProjectile(src, at, Vector2.Zero, ModContent.ProjectileType<SansBlaster>(), 1, 0f, Main.myPlayer, big ? 1f : 0f, p.whoAmI);
            }
            // Metal Cog craché par la bouche
            if ((timer + 60) % Every(npc, two ? 150 : 240) == 0)
                Projectile.NewProjectile(src, eyes, npc.SafeDirectionTo(p.Center).RotatedByRandom(0.3) * 8f, ModContent.ProjectileType<SansCog>(), 1, 0f, Main.myPlayer, two ? 1f : 0f);
            // Lasers des yeux, ou boules de feu
            if ((timer + 30) % Every(npc, two ? 110 : 160, true) == 0)
            {
                Vector2 v = npc.SafeDirectionTo(p.Center) * 3.5f;
                if (Main.rand.NextBool(3))
                    Projectile.NewProjectile(src, eyes, v * 1.6f, ModContent.ProjectileType<SansFireball>(), 1, 0f, Main.myPlayer);
                else
                {
                    int color = Main.rand.Next(5);
                    Projectile.NewProjectile(src, eyes, v, ModContent.ProjectileType<SansLaser>(), 1, 0f, Main.myPlayer, color, SansLaser.RuleFor(two ? Main.rand.Next(5) : color));
                }
            }
            if (two)
            {
                // Os géant qui tourne 3 fois au centre de l'écran (celui du joueur)
                if ((timer + 450) % Every(npc, 900) == 0)
                    Projectile.NewProjectile(src, p.Center, Vector2.Zero, ModContent.ProjectileType<SansSpinBone>(), 1, 0f, Main.myPlayer);
                // Os de métal explosifs lancés en l'air
                if ((timer + 100) % Every(npc, 200) == 0)
                    for (int i = 0; i < 3; i++)
                        Projectile.NewProjectile(src, eyes, new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-12f, -8f)), ModContent.ProjectileType<SansMetalBone>(), 1, 0f, Main.myPlayer);
                // Téléportation toutes les 10 s, n'importe où autour du joueur
                // Revengeance : « teleports more frequently » (7,5 s)
                if (timer % (CalamityMod.World.CalamityWorld.revenge ? 450 : 600) == 0)
                {
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(npc.position, npc.width, npc.height, DustID.BlueTorch, 0f, 0f, 100, default, 2f);
                    npc.Bottom = Ground(p.Center + new Vector2(Main.rand.NextFloat(-900f, 900f), -200f));
                    npc.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                }
            }
            return false;
        }

        /// <summary>
        /// Intervalle d'une attaque selon le mode : Expert, phase 2 « plus rapide » (x1,2) ; Death, phase 2 à moitié faite
        /// (18 coups) : +25 % ; lasers et boules de feu en Expert : cadence x1,3.
        /// </summary>
        public static int Every(NPC npc, int ticks, bool lasers = false)
        {
            float rate = 1f;
            bool two = !MeatmetalSans.InPhaseOne(npc);
            if (Main.expertMode && two)
                rate *= 1.2f;
            if (CalamityMod.World.CalamityWorld.death && MeatmetalSansTalk.Hits(npc) >= MeatmetalSans.PhaseOneHits + 6)
                rate *= 1.25f;
            if (lasers && Main.expertMode)
                rate *= 1.3f;
            return Math.Max(1, (int)(ticks / rate));
        }

        /// <summary>Sol sous un point (60 cases au plus), sinon le point.</summary>
        public static Vector2 Ground(Vector2 from)
        {
            Point t = from.ToTileCoordinates();
            for (int y = Math.Max(10, t.Y); y < t.Y + 60 && y < Main.maxTilesY - 10; y++)
                if (WorldGen.SolidTile(t.X, y))
                    return new Vector2(from.X, y * 16f);
            return from + new Vector2(0f, 200f);
        }
    }

    /// <summary>Base des attaques de Sans : 1 dégât, Poisoned 5 s, et l'invincibilité réduite à 1/10 s après le coup.</summary>
    public abstract class SansProjectile : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) => MeatmetalSansAttack.OneDamage(ref modifiers);

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 300);
            // « ignore the player's invulnerability frames » : [choix] 6 images seulement
            target.immuneTime = Math.Min(target.immuneTime, 6);
            for (int i = 0; i < target.hurtCooldowns.Length; i++)
                target.hurtCooldowns[i] = Math.Min(target.hurtCooldowns[i], 6);
            ExtraHit(target);
        }

        protected virtual void ExtraHit(Player target) { }

        protected static void DrawBone(Vector2 a, Vector2 b, float width, Color color)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 d = b - a;
            float rot = d.ToRotation();
            Main.EntitySpriteDraw(px, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, rot, new Vector2(0f, 0.5f), new Vector2(d.Length(), width), SpriteEffects.None);
            // Bouts arrondis de l'os (deux bosses à chaque extrémité)
            Vector2 n = d.SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2) * width * 0.45f;
            foreach (Vector2 end in new[] { a, b })
                foreach (int s in new[] { -1, 1 })
                    Main.EntitySpriteDraw(px, end + n * s - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, rot, new Vector2(0.5f, 0.5f), new Vector2(width * 0.9f, width * 0.9f), SpriteEffects.None);
        }
    }

    /// <summary>« ! » au sol pendant 1 s (ai[0], ai[1] = direction des os), puis une rangée d'os qui en jaillit.</summary>
    public class SansWarning : SansProjectile
    {
        public static void Spawn(IEntitySource src, Vector2 at, Vector2 up)
            => Projectile.NewProjectile(src, at, up, ModContent.ProjectileType<SansWarning>(), 1, 0f, Main.myPlayer);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            Vector2 along = up.RotatedBy(MathHelper.PiOver2);
            for (int i = -4; i <= 4; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + along * i * 22f, up, ModContent.ProjectileType<SansGroundBone>(), 1, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            Vector2 along = up.RotatedBy(MathHelper.PiOver2);
            if (Projectile.timeLeft / 6 % 2 == 0)
                for (int i = -4; i <= 4; i += 2)
                {
                    Vector2 at = Projectile.Center + along * i * 22f + up * 18f - Main.screenPosition;
                    Utils.DrawBorderString(Main.spriteBatch, "!", at, Color.Red, 1.4f, 0.5f, 0.5f);
                }
            return false;
        }
    }

    /// <summary>Os qui sort du sol (direction = velocity), reste 1/2 s puis rentre.</summary>
    public class SansGroundBone : SansProjectile
    {
        private const float Length = 110f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override bool ShouldUpdatePosition() => false;

        private float Out => Projectile.timeLeft > 50 ? (60 - Projectile.timeLeft) / 10f : Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + up * Length * Out, 12f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            DrawBone(Projectile.Center, Projectile.Center + up * Length * Out, 10f, Color.White);
            return false;
        }
    }

    /// <summary>BDSM : le joueur (ai[0]) est jeté dans une direction (ai[1] : 0 bas, 1 haut, 2 gauche, 3 droite), sans vol ;
    /// contre la surface touchée, des os jaillissent.</summary>
    public class SansThrow : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }

        private Vector2 Dir => (int)Projectile.ai[1] switch { 0 => Vector2.UnitY, 1 => -Vector2.UnitY, 2 => -Vector2.UnitX, _ => Vector2.UnitX };

        public override void AI()
        {
            Player p = Main.player[(int)Projectile.ai[0]];
            if (!p.active || p.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = p.Center;
            p.AddBuff(ModContent.BuffType<BlueDyedSoul>(), 30);
            if (p.whoAmI == Main.myPlayer)
                p.velocity = Dir * 18f;
            // Contre une surface : les os en sortent (vers le joueur)
            Vector2 probe = p.Center + Dir * (Dir.X != 0 ? p.width / 2f + 6f : p.height / 2f + 6f);
            if (Projectile.localAI[0] == 0 && WorldGen.SolidTile(probe.ToTileCoordinates()) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.localAI[0] = 1;
                Vector2 surface = probe - Dir * 6f;
                SansWarning.Spawn(Projectile.GetSource_FromThis(), surface, -Dir);
                Projectile.timeLeft = 2;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Blue Dyed Soul Mode : âme bleue, pas de vol ni d'ailes.</summary>
    public class BlueDyedSoul : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Slow;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.wingTime = 0;
            player.rocketTime = 0;
            player.mount.Dismount(player);
            player.gravity *= 1.5f;
        }
    }

    /// <summary>Gaster Blaster (ai[0] = 1 : grand, 2 : rapide, 3 : rapide et horizontal) : vise le joueur (ai[1]) en chargeant (2 s / 4 s), puis tire un rayon (5 s / 4 s).</summary>
    public class SansBlaster : SansProjectile
    {
        private bool Big => Projectile.ai[0] == 1f;
        /// <summary>ai[0] = 2 : Gaster Blaster rapide du cercle (attaque spéciale de la phase 2).</summary>
        private bool Quick => Projectile.ai[0] >= 2f;
        /// <summary>ai[0] = 3 : rapide et fixe, tourné dans le sens de sa vitesse (rangées de plateformes).</summary>
        private bool Fixed => Projectile.ai[0] == 3f;
        private int Charge => Quick ? 40 : Big ? 240 : 120;
        private int Fire => Quick ? 30 : Big ? 240 : 300;
        private bool Firing => Projectile.localAI[0] >= Charge;
        private float Width => Big ? 70f : 34f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2000;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Firing;

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Fixed)
                Projectile.rotation = Projectile.velocity.ToRotation();
            else if (!Firing)
            {
                Player p = Main.player[(int)Projectile.ai[1]];
                if (p.active)
                    Projectile.rotation = Projectile.rotation.AngleLerp((p.Center - Projectile.Center).ToRotation(), 0.08f);
            }
            if (Projectile.localAI[0] == Charge)
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.7f, Pitch = Big ? -0.4f : 0f }, Projectile.Center);
            if (Projectile.localAI[0] >= Charge + Fire)
                Projectile.Kill();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.rotation.ToRotationVector2() * 3000f, Width, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Image provisoire : la tête de Skeletron (docs/SPRITES.md), bouche vers la cible
            Main.instance.LoadNPC(NPCID.SkeletronHead);
            Texture2D skull = TextureAssets.Npc[NPCID.SkeletronHead].Value;
            Rectangle frame = new(0, 0, skull.Width, skull.Height / 2);
            float scale = Big ? 1.6f : 1f;
            float charge = Math.Min(1f, Projectile.localAI[0] / Charge);
            Main.EntitySpriteDraw(skull, Projectile.Center - Main.screenPosition, frame, Color.White * Math.Min(1f, charge * 3f),
                Projectile.rotation - MathHelper.PiOver2, frame.Size() / 2f, scale, SpriteEffects.None);
            if (Firing)
            {
                float left = 1f - (Projectile.localAI[0] - Charge) / Fire;
                Texture2D px = TextureAssets.MagicPixel.Value;
                float w = Width * (0.7f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 30f)) * Math.Min(1f, left * 4f);
                Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.White, Projectile.rotation,
                    new Vector2(0f, 0.5f), new Vector2(3000f, w), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Metal Cog : rebondit 4 fois sur les blocs ; ai[0] = 1 (phase 2) : se divise en deux petits au premier rebond.</summary>
    public class SansCog : SansProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Cog;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.15f;
            Projectile.rotation += Projectile.velocity.X * 0.05f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (++Projectile.localAI[0] > 4)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.9f;
            SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.5f }, Projectile.Center);
            if (Projectile.ai[0] == 1f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.ai[0] = 0f;
                Projectile.scale = 0.7f;
                Projectile.netUpdate = true;
                int c = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedBy(0.6), Type, 1, 0f, Main.myPlayer);
                if (c < Main.maxProjectiles)
                {
                    Main.projectile[c].scale = 0.7f;
                    Main.projectile[c].localAI[0] = Projectile.localAI[0];
                }
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, Projectile.scale * 1.4f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Laser lent des yeux (ai[0] = couleur : 0 orange, 1 bleu, 2 bordeaux, 3 vert forêt, 4 marron ; ai[1] = règle tirée à
    /// la création : 0 touche si on bouge, 1 si on ne bouge pas, 2 jamais, 3 toujours).
    /// </summary>
    public class SansLaser : SansProjectile
    {
        private static readonly Color[] Colors = { new(255, 150, 30), new(40, 160, 255), new(128, 0, 32), new(34, 110, 34), new(130, 80, 40) };

        /// <summary>Règle d'une couleur (bordeaux / vert forêt : « might », 1 chance sur 2 ; marron : une des règles au hasard).</summary>
        public static float RuleFor(int color) => color switch
        {
            0 => 1f,
            1 => 0f,
            2 => Main.rand.NextBool() ? 0f : 2f,
            3 => Main.rand.NextBool() ? 3f : 1f,
            _ => Main.rand.Next(4),
        };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 360;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

        public override bool CanHitPlayer(Player target)
        {
            bool moving = target.velocity.Length() > 0.5f;
            return (int)Projectile.ai[1] switch { 0 => moving, 1 => !moving, 2 => false, _ => true };
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Color c = Colors[(int)Projectile.ai[0] % Colors.Length];
            Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, Projectile.rotation, new Vector2(0.5f, 0.5f), new Vector2(48f, 8f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Boule de feu des yeux : On Fire 3 s.</summary>
    public class SansFireball : SansProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Fireball;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            Lighting.AddLight(Projectile.Center, 1f, 0.5f, 0.1f);
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch).noGravity = true;
        }

        protected override void ExtraHit(Player target) => target.AddBuff(BuffID.OnFire, 180);
    }

    /// <summary>Phase 2 : os géant au centre de l'écran qui fait 3 tours (6 s) puis disparaît.</summary>
    public class SansSpinBone : SansProjectile
    {
        private const float Half = 420f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 420;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= 360;

        public override void AI()
        {
            // 1 s d'apparition immobile, puis 3 tours en 6 s
            if (Projectile.timeLeft <= 360)
                Projectile.rotation += MathHelper.TwoPi * 3f / 360f;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 d = Projectile.rotation.ToRotationVector2() * Half;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - d, Projectile.Center + d, 18f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 d = Projectile.rotation.ToRotationVector2() * Half;
            DrawBone(Projectile.Center - d, Projectile.Center + d, 16f, Color.White * (Projectile.timeLeft > 360 ? 0.4f : 1f));
            return false;
        }
    }

    /// <summary>Phase 2 : os de métal lancé en l'air ; posé au sol, il explose 5 s plus tard.</summary>
    public class SansMetalBone : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 900;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] > 0)
            {
                Projectile.velocity = Vector2.Zero;
                // Les 4 dernières images : explosion de 6 cases (les joueurs testent eux-mêmes le contact)
                if (Projectile.localAI[0] == 4)
                {
                    Projectile.Resize(96, 96);
                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(Projectile.position, 96, 96, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
                }
                if (--Projectile.localAI[0] <= 0)
                    Projectile.Kill();
                if (Projectile.localAI[0] < 60 && Main.rand.NextBool(3))
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
                return;
            }
            Projectile.velocity.Y += 0.3f;
            Projectile.rotation += 0.2f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[0] <= 0)
                Projectile.localAI[0] = 300;
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 d = Projectile.rotation.ToRotationVector2() * 16f;
            Color c = Projectile.localAI[0] > 0 && Projectile.localAI[0] < 60 && Projectile.localAI[0] / 5 % 2 == 0 ? Color.OrangeRed : Color.Silver;
            DrawBone(Projectile.Center - d, Projectile.Center + d, 8f, c);
            return false;
        }
    }
}
