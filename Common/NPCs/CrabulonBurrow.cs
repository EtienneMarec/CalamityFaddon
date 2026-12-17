using System;
using System.IO;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.StatBuffs;
using CalamityMod.NPCs.Crabulon;
using CalamityMod.Projectiles.Boss;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: Crabulon.txt (Attacks) — Full Fandom: the page's second phase. Below a life threshold (10%; 20% in
    /// Expert, 35% in Revengeance, 50% then 25% in Death), Crabulon burrows while launching Fungal Blasts, the player
    /// gets Mushy, then: 5 Fungi Bombs in a circle around the player, 10 Mushroom Shots bursting from the ground, three dashes
    /// after coming out of the ground, 8 Fungi Bombs in a triangle, two volleys of 30 Falling Mushrooms; it finally comes out next
    /// to the player and resumes its attacks. At 1% life, it burrows for good: loot, and it counts as defeated.
    /// Choices: docs/decisions.md, "Crabulon : seconde phase".
    /// </summary>
    public class CrabulonBurrow : GlobalNPC
    {
        private const int Off = 0, Burrow = 1, Ring = 2, Geyser = 3, Dashes = 4, Triangle = 5, Rain = 6, Emerge = 7;

        public int Step;
        public int Timer;
        public int Done;
        private Vector2 dash;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<Crabulon>();

        /// <summary>The page's thresholds ("Enters phase 2 at ..."); Death: a second volley at 25%.</summary>
        private static float[] Thresholds => CalamityWorld.death ? new[] { 0.5f, 0.25f } : CalamityWorld.revenge ? new[] { 0.35f }
            : Main.expertMode ? new[] { 0.2f } : new[] { 0.1f };

        private static int Shot => Dv.ProjDamage(32, 48, 60, 68);

        public bool Underground => Step is Burrow or Ring or Geyser or Triangle or Rain;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write((byte)Step);
            binaryWriter.Write((short)Timer);
            binaryWriter.Write((byte)Done);
            binaryWriter.WriteVector2(dash);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Step = binaryReader.ReadByte();
            Timer = binaryReader.ReadInt16();
            Done = binaryReader.ReadByte();
            dash = binaryReader.ReadVector2();
        }

        public override bool PreAI(NPC npc)
        {
            if (!FandomMode.IsFull || npc.GetGlobalNPC<CrabulonPassive>().Passive || npc.GetGlobalNPC<CrabulonIntoxicated>().Intoxicated)
                return true;
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            // 1%: it burrows and leaves, dropping its loot (counts as defeated)
            if (server && npc.life < npc.lifeMax * 0.01f)
            {
                BurrowDust(npc, 40);
                npc.dontTakeDamage = false;
                npc.life = 0;
                npc.HitEffect();
                npc.checkDead();
                return false;
            }
            float[] t = Thresholds;
            if (Step == Off)
            {
                if (server && Done < t.Length && npc.life <= npc.lifeMax * t[Done])
                    Next(npc, Burrow);
                else
                    return true;
            }
            npc.TargetClosest(false);
            Player p = Main.player[npc.target];
            if (!p.active || p.dead)
                return true;
            Timer++;
            npc.timeLeft = 1800;
            npc.noGravity = true;
            npc.noTileCollide = true;
            npc.dontTakeDamage = Underground;
            // "The player is granted the Mushy buff once more"
            if (Main.netMode != NetmodeID.Server && !Main.LocalPlayer.dead && Main.LocalPlayer.Distance(npc.Center) < 1600f)
                Main.LocalPlayer.AddBuff(ModContent.BuffType<Mushy>(), 2);
            if (Underground && Step != Burrow)
            {
                // Underground, it follows the player from below
                Vector2 under = p.Center + new Vector2(0f, 420f);
                npc.velocity = (under - npc.Center) * 0.05f;
            }
            switch (Step)
            {
                case Burrow:
                    npc.velocity = new Vector2(0f, 2.5f);
                    BurrowDust(npc, 3);
                    if (server && Timer % 10 == 0)
                        Shoot(npc, ModContent.ProjectileType<MushBomb>(), npc.Top, npc.SafeDirectionTo(p.Center) * 11f + new Vector2(0f, -3f), p.Center.Y);
                    if (Timer >= 90)
                        Next(npc, Ring);
                    break;
                case Ring:
                    if (server && Timer == 1)
                        for (int i = 0; i < 5; i++)
                            Bomb(npc, p.Center + (MathHelper.TwoPi * i / 5f).ToRotationVector2() * 260f, 150);
                    if (Timer >= 190)
                        Next(npc, Geyser);
                    break;
                case Geyser:
                    if (server && Timer == 1)
                        for (int i = 0; i < 10; i++)
                            Shoot(npc, ModContent.ProjectileType<MushBomb>(), p.Center + new Vector2(Main.rand.NextFloat(-480f, 480f), 360f),
                                new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-15f, -10f)), p.Center.Y + 200f);
                    if (Timer >= 100)
                        Next(npc, Dashes);
                    break;
                case Dashes:
                    // Comes out of the ground next to the player, then three dashes
                    int d = Timer % 50;
                    if (Timer == 1)
                    {
                        npc.Center = p.Center + new Vector2((Main.rand.NextBool() ? -1 : 1) * 360f, 160f);
                        BurrowDust(npc, 30);
                        SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                    }
                    if (d == 20)
                    {
                        dash = npc.SafeDirectionTo(p.Center) * 16f;
                        SoundEngine.PlaySound(SoundID.Roar, npc.Center);
                    }
                    npc.velocity = d < 20 ? npc.velocity * 0.9f : d < 44 ? dash : npc.velocity * 0.8f;
                    if (Timer >= 150)
                        Next(npc, Triangle);
                    break;
                case Triangle:
                    if (Timer == 1)
                        BurrowDust(npc, 30);
                    if (server && Timer == 1)
                        for (int side = 0; side < 3; side++)
                        {
                            // Triangle around the player: 3 vertices and 5 points on the sides
                            Vector2 a = p.Center + (MathHelper.TwoPi * side / 3f - MathHelper.PiOver2).ToRotationVector2() * 300f;
                            Vector2 b = p.Center + (MathHelper.TwoPi * (side + 1) / 3f - MathHelper.PiOver2).ToRotationVector2() * 300f;
                            int points = side == 2 ? 2 : 3;
                            for (int k = 0; k < points; k++)
                                Bomb(npc, Vector2.Lerp(a, b, k / 3f), 60);
                        }
                    if (Timer >= 110)
                        Next(npc, Rain);
                    break;
                case Rain:
                    if (server && (Timer == 1 || Timer == 90))
                        for (int i = 0; i < 30; i++)
                        {
                            Vector2 at = p.Center + new Vector2(-900f + i * 62f + Main.rand.NextFloat(-12f, 12f), -720f);
                            Shoot(npc, ModContent.ProjectileType<MushBombFall>(), at, new Vector2(Main.rand.NextFloat(-1f, 1f), 1f), p.Center.Y - 100f);
                        }
                    if (Timer >= 200)
                        Next(npc, Emerge);
                    break;
                case Emerge:
                    if (Timer == 1)
                    {
                        npc.Bottom = Ground(p.Center + new Vector2((Main.rand.NextBool() ? -1 : 1) * 240f, 0f));
                        npc.velocity = Vector2.Zero;
                        BurrowDust(npc, 40);
                        SoundEngine.PlaySound(SoundID.Item14, npc.Center);
                    }
                    if (Timer >= 2)
                    {
                        npc.noGravity = false;
                        npc.noTileCollide = false;
                        npc.dontTakeDamage = false;
                        Step = Off;
                        Timer = 0;
                        Done++;
                        npc.netUpdate = true;
                    }
                    break;
            }
            return false;
        }

        private void Next(NPC npc, int step)
        {
            Step = step;
            Timer = 0;
            npc.netUpdate = true;
        }

        private static void Shoot(NPC npc, int type, Vector2 at, Vector2 velocity, float collideBelow)
            => Projectile.NewProjectile(npc.GetSource_FromAI(), at, velocity, type, Shot, 0f, Main.myPlayer, 0f, collideBelow);

        private static void Bomb(NPC npc, Vector2 at, int fuse)
            => Projectile.NewProjectile(npc.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<FungiBomb>(), Shot, 0f, Main.myPlayer, fuse);

        /// <summary>Ground below a point (50 tiles at most), otherwise the point itself.</summary>
        private static Vector2 Ground(Vector2 from)
        {
            Point t = from.ToTileCoordinates();
            for (int y = t.Y; y < t.Y + 50 && y < Main.maxTilesY - 10; y++)
                if (WorldGen.SolidTile(t.X, y))
                    return new Vector2(from.X, y * 16f);
            return from;
        }

        private static void BurrowDust(NPC npc, int amount)
        {
            if (Main.dedServ)
                return;
            for (int k = 0; k < amount; k++)
                Dust.NewDust(npc.BottomLeft - new Vector2(0f, 16f), npc.width, 16, Main.rand.NextBool() ? DustID.Dirt : DustID.GlowingMushroom,
                    Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-5f, -1f));
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
            => !(FandomMode.IsFull && Underground && Step != Burrow);

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !(FandomMode.IsFull && Underground);
    }

    /// <summary>Fungi Bomb: placed mushroom that blinks, then bursts into 3 Mushroom Shots (ai[0] = delay in frames).</summary>
    public class FungiBomb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/MushBomb";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override bool CanHitPlayer(Player target) => false;

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0 && Projectile.ai[0] > 0)
                Projectile.timeLeft = (int)Projectile.ai[0];
            if (++Projectile.frameCounter > 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            Lighting.AddLight(Projectile.Center, 0f, 0.2f, 0.4f);
            if (!Main.dedServ && Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BlueFairy, 0f, 0f, 100, default, 0.9f).noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
                    (MathHelper.TwoPi * i / 3f - MathHelper.PiOver2).ToRotationVector2() * 5f,
                    ModContent.ProjectileType<MushBomb>(), Projectile.damage, 0f, Main.myPlayer, 0f, Projectile.Center.Y + 100f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int h = tex.Height / 4;
            // Blinks faster and faster before bursting
            float blink = Projectile.timeLeft < 40 && Projectile.timeLeft / 4 % 2 == 0 ? 1.5f : 1f;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, new Rectangle(0, h * Projectile.frame, tex.Width, h),
                Color.White * Math.Min(1f, blink), 0f, new Vector2(tex.Width / 2f, h / 2f), 1.5f * blink, SpriteEffects.None);
            return false;
        }
    }
}
