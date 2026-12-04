using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.Config;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki : Ravager.txt (Special Attacks) — Full Fandom : une attaque spéciale à la fois, après chaque coup compté ou 30 s
    /// après la précédente. Phase 1 : longs os verticaux à trou qui arrivent de côté (10 trous à passer) ; boîte avec une
    /// mer d'os, une petite plateforme qui va et vient et trois os qui montent et descendent ; boîte avec des os par le bas
    /// depuis la gauche et de grands os par le haut depuis la droite (15 s). Phase 2 : boîte entourée de Gaster Blasters
    /// qui tournent (5 tours) ; blackouts suivis d'une attaque spéciale de phase 1 (5 s chacune, pendant 1 min) ; lancer en
    /// BDSM vers le haut puis de côté, et 30 s d'os qui arrivent de face. Choix : docs/decisions.md, « Meatmetal Sans :
    /// attaques spéciales ».
    /// </summary>
    public class MeatmetalSansSpecials : GlobalNPC
    {
        private const int None = 0, Gaps = 1, Sea = 2, TopBottom = 3, Circle = 4, Blackouts = 5, Fall = 6, Climb = 7, Seven = 8, Lanes = 9, Rows = 10;
        public const int BoxW = 560, BoxH = 360;

        public override bool InstancePerEntity => true;

        private int special, timer, sinceLast, lastHits = -1, inner, innerTimer, side = 1, box = -1;
        private Vector2 center;
        /// <summary>Images de noir restantes (dessinées par SansBlackoutUI).</summary>
        public int Blackout;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && MeatmetalSans.IsSans(entity);

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write((short)Blackout);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => Blackout = binaryReader.ReadInt16();

        public override bool PreAI(NPC npc)
        {
            if (Blackout > 0)
                Blackout--;
            if (!FandomMode.IsFull || Main.netMode == NetmodeID.MultiplayerClient)
                return true;
            var talk = npc.GetGlobalNPC<MeatmetalSansTalk>();
            int hits = MeatmetalSansTalk.Hits(npc);
            Player p = Main.player[npc.target];
            if (talk.Paused(npc) || !p.active || p.dead)
            {
                special = None;
                lastHits = hits;
                return true;
            }
            sinceLast++;
            bool hit = lastHits >= 0 && hits != lastHits;
            lastHits = hits;
            // « only triggered after a player attempts to attack Meatmetal Sans or 30 seconds after the last Special Attack »
            if (special == None && (hit || sinceLast >= 1800))
            {
                bool two = !MeatmetalSans.InPhaseOne(npc);
                Start(npc, p, two ? Main.rand.Next(Circle, Fall + 1) : PhaseOneSpecial());
            }
            if (special != None)
                Run(npc, p);
            return true;
        }

        private static int PhaseOneSpecial() => Main.rand.Next(new[] { Gaps, Sea, TopBottom, Climb, Seven, Lanes, Rows });

        private void Start(NPC npc, Player p, int which)
        {
            special = which;
            timer = 0;
            sinceLast = 0;
            center = p.Center;
            side = Main.rand.NextBool() ? 1 : -1;
            if (which == Blackouts)
            {
                inner = None;
                innerTimer = 0;
            }
        }

        private void Run(NPC npc, Player p)
        {
            timer++;
            switch (special)
            {
                case Blackouts:
                    // 1 min : toutes les 5 s, un instant de noir, puis une attaque spéciale de phase 1 autour du joueur
                    if ((timer - 1) % 300 == 0)
                    {
                        Blackout = 24;
                        npc.netUpdate = true;
                        inner = PhaseOneSpecial();
                        innerTimer = 0;
                        center = p.Center;
                        side = Main.rand.NextBool() ? 1 : -1;
                    }
                    if (timer % 300 > 24)
                        Phase1(npc, p, inner, ++innerTimer, 276);
                    if (timer >= 3600)
                        special = None;
                    break;
                case Circle:
                    if (timer == 1)
                        OpenBox(npc, p, 640);
                    // 5 tours de 8 Gaster Blasters, un toutes les 15 images, visant le centre de la boîte
                    if (timer % 15 == 0 && timer <= 600)
                    {
                        float a = timer / 15 * MathHelper.TwoPi / 8f;
                        Projectile.NewProjectile(npc.GetSource_FromAI(), center + a.ToRotationVector2() * 330f, Vector2.Zero,
                            ModContent.ProjectileType<SansBlaster>(), 1, 0f, Main.myPlayer, 2f, p.whoAmI);
                    }
                    if (timer >= 660)
                        special = None;
                    break;
                case Fall:
                    // Lancé vers le haut, puis de côté ; 30 s d'os qui arrivent de face, sans vol
                    if (timer == 1)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), p.Center, Vector2.Zero, ModContent.ProjectileType<SansThrow>(), 1, 0f, Main.myPlayer, p.whoAmI, 1);
                    if (timer == 50)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), p.Center, Vector2.Zero, ModContent.ProjectileType<SansThrow>(), 1, 0f, Main.myPlayer, p.whoAmI, side > 0 ? 3 : 2);
                    if (timer > 90 && timer % 45 == 0)
                        GapBone(npc, p.Center + new Vector2(side * 900f, Main.rand.NextFloat(-60f, 60f)), -side * 10f, 260);
                    if (timer > 90 && timer % 70 == 35)
                        Bone(npc, p.Center + new Vector2(side * 900f, Main.rand.NextFloat(-200f, 200f)), new Vector2(-side * 12f, 0f), 140f, 0f, 200);
                    if (timer % 20 == 0)
                        p.AddBuff(ModContent.BuffType<BlueDyedSoul>(), 30);
                    if (timer >= 1800 + 90)
                        special = None;
                    break;
                default:
                    if (!Phase1(npc, p, special, timer, -1))
                        special = None;
                    break;
            }
        }

        /// <summary>Une attaque spéciale de phase 1 ; length = -1 : durée normale. Renvoie false quand elle est finie.</summary>
        private bool Phase1(NPC npc, Player p, int which, int t, int length)
        {
            switch (which)
            {
                case Gaps:
                    // 10 longs os verticaux, un trou au hasard dans chacun, qui arrivent du côté choisi
                    if (t == 1)
                        for (int i = 0; i < 10; i++)
                            GapBone(npc, p.Center + new Vector2(side * (700f + i * 260f), Main.rand.NextFloat(-120f, 120f)), -side * 6f, length > 0 ? length : 620);
                    return t < (length > 0 ? length : 640);
                case Sea:
                {
                    int dur = length > 0 ? length : 600;
                    if (t == 1)
                    {
                        OpenBox(npc, p, dur);
                        float bottom = center.Y + BoxH / 2f;
                        for (float x = -BoxW / 2f + 10f; x < BoxW / 2f; x += 20f)
                            Bone(npc, new Vector2(center.X + x, bottom), Vector2.Zero, 46f, -MathHelper.PiOver2, dur);
                        Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(center.X, bottom - 90f), new Vector2(2.5f, 0f),
                            ModContent.ProjectileType<SansPlatform>(), 0, 0f, Main.myPlayer, center.X - BoxW / 2f + 50f, center.X + BoxW / 2f - 50f, dur);
                        // Trois os suspendus : celui du milieu descend, les deux autres montent
                        for (int k = -1; k <= 1; k++)
                            Bone(npc, new Vector2(center.X + k * 130f, center.Y + (k == 0 ? -170f : 20f)), new Vector2(0f, k == 0 ? 0.35f : -0.35f), 110f, MathHelper.PiOver2, dur);
                    }
                    return t < dur;
                }
                case TopBottom:
                {
                    int dur = length > 0 ? length : 900;
                    if (t == 1)
                        OpenBox(npc, p, dur);
                    float left = center.X - BoxW / 2f, right = center.X + BoxW / 2f;
                    // Petits os par le bas depuis la gauche, grands os par le haut depuis la droite
                    if (t % 32 == 0 && t < dur - 60)
                        Bone(npc, new Vector2(left, center.Y + BoxH / 2f), new Vector2(5f, 0f), 60f, -MathHelper.PiOver2, (int)(BoxW / 5f));
                    if (t % 75 == 20 && t < dur - 60)
                        Bone(npc, new Vector2(right, center.Y - BoxH / 2f), new Vector2(-4f, 0f), 220f, MathHelper.PiOver2, (int)(BoxW / 4f));
                    return t < dur;
                }
                case Climb:
                {
                    // Depuis la gauche : 3 plateformes au-dessus d'une mer d'os, 3 os près du haut de la 3e, un long os par le haut
                    int dur = length > 0 ? length : 560;
                    float left = center.X - BoxW / 2f - 60f, bottom = center.Y + BoxH / 2f;
                    if (t == 1)
                    {
                        OpenBox(npc, p, dur);
                        SeaOfBones(npc, dur);
                    }
                    for (int k = 0; k < 3; k++)
                        if (t == 1 + k * 55)
                        {
                            float y = bottom - 80f - k * 50f;
                            Platform(npc, new Vector2(left, y), 2.5f, 100, 320);
                            if (k == 2)
                                for (int b = 0; b < 3; b++)
                                    Bone(npc, new Vector2(left - 30f + b * 30f, center.Y - BoxH / 2f), new Vector2(2.5f, 0f), 70f, MathHelper.PiOver2, 320);
                        }
                    if (t == 200)
                        Bone(npc, new Vector2(left, center.Y - BoxH / 2f), new Vector2(2.5f, 0f), 250f, MathHelper.PiOver2, 320);
                    return t < dur;
                }
                case Seven:
                {
                    // Depuis la droite : 7 plateformes ; un os au-dessus des 4e, 5e et 6e ; longs os en haut à gauche et en bas à droite de la dernière
                    int dur = length > 0 ? length : 760;
                    float right = center.X + BoxW / 2f + 60f, bottom = center.Y + BoxH / 2f, top = center.Y - BoxH / 2f;
                    if (t == 1)
                    {
                        OpenBox(npc, p, dur);
                        SeaOfBones(npc, dur);
                    }
                    for (int k = 0; k < 7; k++)
                        if (t == 1 + k * 60)
                        {
                            float y = bottom - 90f - (k % 3) * 45f;
                            Platform(npc, new Vector2(right, y), -2.5f, 100, 320);
                            if (k >= 3 && k <= 5)
                                Bone(npc, new Vector2(right + 50f, top), new Vector2(-2.5f, 0f), y - top - 70f, MathHelper.PiOver2, 320);
                            if (k == 6)
                            {
                                Bone(npc, new Vector2(right - 20f, top), new Vector2(-2.5f, 0f), 200f, MathHelper.PiOver2, 320);
                                Bone(npc, new Vector2(right + 120f, bottom), new Vector2(-2.5f, 0f), 170f, -MathHelper.PiOver2, 320);
                            }
                        }
                    return t < dur;
                }
                case Lanes:
                {
                    // Longues plateformes mobiles : en bas depuis la droite, en haut depuis la gauche ; des os barrent le chemin
                    int dur = length > 0 ? length : 600;
                    float left = center.X - BoxW / 2f - 230f, right = center.X + BoxW / 2f + 10f, bottom = center.Y + BoxH / 2f;
                    if (t == 1)
                    {
                        OpenBox(npc, p, dur);
                        SeaOfBones(npc, dur);
                    }
                    if (t % 100 == 1 && t < dur - 100)
                    {
                        Platform(npc, new Vector2(right, bottom - 80f), -2f, 220, 400);
                        Bone(npc, new Vector2(right + 200f, bottom - 80f), new Vector2(-2f, 0f), 90f, -MathHelper.PiOver2, 400);
                    }
                    if (t % 100 == 51 && t < dur - 100)
                    {
                        Platform(npc, new Vector2(left, bottom - 190f), 2f, 220, 400);
                        Bone(npc, new Vector2(left + 20f, center.Y - BoxH / 2f), new Vector2(2f, 0f), 120f, MathHelper.PiOver2, 400);
                    }
                    return t < dur;
                }
                case Rows:
                {
                    // 3 rangées de plateformes qui défilent (avec des trous) ; Gaster Blasters horizontaux entre les rangées, 10 au total
                    int dur = length > 0 ? length : 760;
                    float left = center.X - BoxW / 2f - 120f, right = center.X + BoxW / 2f, bottom = center.Y + BoxH / 2f;
                    if (t == 1)
                        OpenBox(npc, p, dur);
                    for (int row = 0; row < 3; row++)
                        if (t % 48 == row * 16 + 1 && Main.rand.NextFloat() > 0.3f)
                        {
                            bool fromLeft = row % 2 == 0;
                            Platform(npc, new Vector2(fromLeft ? left : right, bottom - 90f * (row + 1)), fromLeft ? 2.5f : -2.5f, 120, 290);
                        }
                    if (t % 70 == 40 && t <= 70 * 10)
                    {
                        int lane = Main.rand.Next(3);
                        bool fromLeft = Main.rand.NextBool();
                        Vector2 at = new(fromLeft ? center.X - BoxW / 2f - 70f : center.X + BoxW / 2f + 70f, bottom - 45f - 90f * lane);
                        Projectile.NewProjectile(npc.GetSource_FromAI(), at, new Vector2(fromLeft ? 1f : -1f, 0f), ModContent.ProjectileType<SansBlaster>(), 1, 0f, Main.myPlayer, 3f, p.whoAmI);
                    }
                    return t < dur;
                }
            }
            return false;
        }

        /// <summary>Mer d'os en bas de la boîte.</summary>
        private void SeaOfBones(NPC npc, int dur)
        {
            float bottom = center.Y + BoxH / 2f;
            for (float x = -BoxW / 2f + 10f; x < BoxW / 2f; x += 20f)
                Bone(npc, new Vector2(center.X + x, bottom), Vector2.Zero, 46f, -MathHelper.PiOver2, dur);
        }

        /// <summary>Plateforme qui défile (sans aller-retour : ai[0] = ai[1] = 0), coin haut-gauche donné.</summary>
        private static void Platform(NPC npc, Vector2 topLeft, float speed, int width, int life)
        {
            int type = width > 150 ? ModContent.ProjectileType<SansLongPlatform>() : width > 110 ? ModContent.ProjectileType<SansRowPlatform>() : ModContent.ProjectileType<SansPlatform>();
            Projectile.NewProjectile(npc.GetSource_FromAI(), topLeft + new Vector2(width / 2f, 4f), new Vector2(speed, 0f), type, 0, 0f, Main.myPlayer, 0f, 0f, life);
        }

        private void OpenBox(NPC npc, Player p, int duration)
        {
            center = p.Center;
            box = Projectile.NewProjectile(npc.GetSource_FromAI(), center, Vector2.Zero, ModContent.ProjectileType<SansBox>(), 0, 0f, Main.myPlayer, p.whoAmI, 0f, duration);
        }

        private static void Bone(NPC npc, Vector2 at, Vector2 velocity, float length, float angle, int life)
            => Projectile.NewProjectile(npc.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<SansBone>(), 1, 0f, Main.myPlayer, length, angle, life);

        /// <summary>Long os vertical (1 200 px) avec un trou de 100 px centré sur la hauteur donnée.</summary>
        private static void GapBone(NPC npc, Vector2 gapCenter, float speedX, int life)
        {
            Vector2 v = new(speedX, 0f);
            Bone(npc, gapCenter - new Vector2(0f, 50f), v, 600f, -MathHelper.PiOver2, life);
            Bone(npc, gapCenter + new Vector2(0f, 50f), v, 600f, MathHelper.PiOver2, life);
        }
    }

    /// <summary>Os droit : part de sa position dans la direction ai[1] sur ai[0] px, se déplace, vit ai[2] images.</summary>
    public class SansBone : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3600;
        }

        private Vector2 End => Projectile.Center + Projectile.ai[1].ToRotationVector2() * Projectile.ai[0];

        public override void AI()
        {
            if (++Projectile.localAI[0] >= Projectile.ai[2])
                Projectile.Kill();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 10f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBone(Projectile.Center, End, 9f, Color.White);
            return false;
        }
    }

    /// <summary>Boîte autour du joueur ai[0] (560 x 360 px) pendant ai[2] images : on ne peut pas en sortir.</summary>
    public class SansBox : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3600;
        }

        public override bool ShouldUpdatePosition() => false;

        public Rectangle Area => new((int)Projectile.Center.X - MeatmetalSansSpecials.BoxW / 2, (int)Projectile.Center.Y - MeatmetalSansSpecials.BoxH / 2,
            MeatmetalSansSpecials.BoxW, MeatmetalSansSpecials.BoxH);

        public override void AI()
        {
            if (++Projectile.localAI[0] >= Projectile.ai[2])
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Rectangle r = Area;
            r.Offset((-Main.screenPosition).ToPoint());
            foreach (Rectangle edge in new[] { new Rectangle(r.X - 4, r.Y - 4, r.Width + 8, 4), new Rectangle(r.X - 4, r.Bottom, r.Width + 8, 4),
                new Rectangle(r.X - 4, r.Y, 4, r.Height), new Rectangle(r.Right, r.Y, 4, r.Height) })
                Main.EntitySpriteDraw(px, edge.TopLeft(), new Rectangle(0, 0, 1, 1), Color.White, 0f, Vector2.Zero, edge.Size(), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Petite plateforme qui va et vient entre ai[0] et ai[1] (x) pendant ai[2] images ; on peut se tenir dessus.</summary>
    public class SansPlatform : SansProjectile
    {
        public virtual int Width => 100;

        public override void SetDefaults()
        {
            Projectile.width = Width;
            Projectile.height = 8;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3600;
        }

        public override void AI()
        {
            bool bounds = Projectile.ai[0] != 0f || Projectile.ai[1] != 0f;
            if (bounds && (Projectile.Center.X < Projectile.ai[0] && Projectile.velocity.X < 0f || Projectile.Center.X > Projectile.ai[1] && Projectile.velocity.X > 0f))
                Projectile.velocity.X = -Projectile.velocity.X;
            if (++Projectile.localAI[0] >= Projectile.ai[2])
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Main.EntitySpriteDraw(px, Projectile.position - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(0, 200, 0), 0f, Vector2.Zero, new Vector2(Width, 8f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Longue plateforme (220 px) des attaques à plateformes mobiles.</summary>
    public class SansLongPlatform : SansPlatform
    {
        public override int Width => 220;
    }

    /// <summary>Plateforme des rangées qui défilent (120 px).</summary>
    public class SansRowPlatform : SansPlatform
    {
        public override int Width => 120;
    }

    /// <summary>Le joueur dans une boîte de Sans ne peut pas en sortir ; il peut se tenir sur les plateformes de Sans.</summary>
    public class SansBoxPlayer : ModPlayer
    {
        public override void PreUpdateMovement()
        {
            int boxType = ModContent.ProjectileType<SansBox>(), platType = ModContent.ProjectileType<SansPlatform>();
            int longType = ModContent.ProjectileType<SansLongPlatform>(), rowType = ModContent.ProjectileType<SansRowPlatform>();
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if ((proj.type == platType || proj.type == longType || proj.type == rowType) && Player.velocity.Y >= 0f)
                {
                    // Pieds au niveau du dessus de la plateforme (ou sur le point de le traverser)
                    float feet = Player.Bottom.Y, top = proj.position.Y;
                    if (Player.Right.X > proj.position.X && Player.Left.X < proj.position.X + proj.width
                        && feet <= top + 2f && feet + Player.velocity.Y >= top - 2f && !Player.controlDown)
                    {
                        Player.position.Y = top - Player.height;
                        Player.position.X += proj.velocity.X;
                        Player.velocity.Y = 0f;
                        Player.fallStart = (int)(Player.position.Y / 16f);
                    }
                }
                if (proj.type != boxType || (int)proj.ai[0] != Player.whoAmI || proj.ModProjectile is not SansBox box)
                    continue;
                Rectangle a = box.Area;
                Vector2 next = Player.position + Player.velocity;
                if (next.X < a.Left || next.X + Player.width > a.Right)
                {
                    Player.velocity.X = 0f;
                    Player.position.X = MathHelper.Clamp(Player.position.X, a.Left, a.Right - Player.width);
                }
                if (next.Y < a.Top || next.Y + Player.height > a.Bottom)
                {
                    bool floor = next.Y + Player.height > a.Bottom;
                    Player.velocity.Y = 0f;
                    Player.position.Y = MathHelper.Clamp(Player.position.Y, a.Top, a.Bottom - Player.height);
                    if (floor)
                        Player.fallStart = (int)(Player.position.Y / 16f);
                }
                Player.grappling[0] = -1;
                Player.grapCount = 0;
            }
        }
    }

    /// <summary>Blackouts de Sans : écran noir.</summary>
    public class SansBlackoutUI : ModSystem
    {
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int at = layers.FindIndex(l => l.Name == "Vanilla: Interface Logic 1");
            layers.Insert(Math.Max(0, at), new LegacyGameInterfaceLayer("CalamityFandom: Sans Blackout", () =>
            {
                foreach (NPC n in Main.ActiveNPCs)
                    if (MeatmetalSans.IsSans(n) && n.GetGlobalNPC<MeatmetalSansSpecials>().Blackout > 0)
                    {
                        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black);
                        break;
                    }
                return true;
            }, InterfaceScaleType.None));
        }
    }
}
