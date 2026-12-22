using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.TheCauldron
{
    /// <summary>
    /// Enemies of The Cauldron (The Cauldron.txt, "Summons"; none has a page). They only exist during the fight: ai0 = the boss.
    /// They go out with it and give neither loot nor money. [choix] Life and damage of the Meltwyrm and of the Burner (no
    /// infobox); images of the Meltwyrm (Bone Serpent tinted) and of the Beating Flame (Angry Nimbus tinted).
    /// </summary>
    public abstract class MeltEnemy : ModNPC
    {
        protected static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        protected NPC Boss => (int)NPC.ai[0] >= 0 && (int)NPC.ai[0] < Main.maxNPCs && Main.npc[(int)NPC.ai[0]].active
            && Main.npc[(int)NPC.ai[0]].type == ModContent.NPCType<TheCauldron>() ? Main.npc[(int)NPC.ai[0]] : null;

        protected abstract void Stats();
        /// <summary>Contact damage and life by difficulty.</summary>
        protected abstract (int damage, int life) Scaled();
        protected abstract void Behave(Player p);

        public override void SetStaticDefaults()
        {
            foreach (int buff in new[] { BuffID.Confused, BuffID.OnFire, BuffID.OnFire3, ModContent.BuffType<Infernal>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.npcSlots = 0.2f;
            Stats();
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            (int damage, int life) = Scaled();
            NPC.damage = damage;
            NPC.lifeMax = (int)(life * balance);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) => bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
            new FlavorTextBestiaryInfoElement($"Mods.CalamityFandom.NPCs.{Name}.Bestiary"),
        });

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player p = Main.player[NPC.target];
            NPC.SpawnedFromStatue = true;
            if (!p.active || p.dead || Boss == null)
            {
                NPC.velocity *= 0.95f;
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                {
                    NPC.active = false;
                    NPC.netUpdate = true;
                }
                return;
            }
            Lighting.AddLight(NPC.Center, 0.6f, 0.3f, 0.08f);
            Behave(p);
        }

        protected void Fly(Vector2 goal, float speed, float turn)
            => NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center).SafeNormalize(Vector2.Zero) * speed, turn);

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 18 : 2); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, hit.HitDirection, -1f, 0, default, 1.4f);
        }
    }

    /// <summary>Stays around the boss (ai1: rank) and fires a Burning Blob every 6 s, except at a player within 5 blocks.</summary>
    public class MeltBlob : MeltEnemy
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[Type] = 4;
        }

        protected override void Stats()
        {
            NPC.width = NPC.height = 26;
            NPC.lifeMax = 100;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0.1f;
            NPC.scale = 0.7f;
        }

        protected override (int, int) Scaled() => (0, 100);

        protected override void Behave(Player p)
        {
            NPC boss = Boss;
            float angle = NPC.ai[1] * 2.4f + Main.GameUpdateCount * 0.012f;
            Vector2 home = boss.Center + new Vector2(MathF.Cos(angle) * 150f, MathF.Sin(angle * 1.3f) * 80f - 20f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (home - NPC.Center) * 0.06f, 0.1f);
            if (NPC.velocity.Length() > 14f)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 14f;
            // Not all at the same time
            if (++NPC.ai[2] < 360f + NPC.ai[1] * 17f % 90f)
                return;
            NPC.ai[2] = 0f;
            if (NPC.Distance(p.Center) <= 5 * 16f || boss.alpha > 140)
                return;
            SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 7.5f, ModContent.ProjectileType<BurningBlob>(), Dv.ProjDamage(30, 48, 60, 68), 0f, Main.myPlayer);
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter < 7)
                return;
            NPC.frameCounter = 0;
            NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * 4);
        }

        public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.6f) * NPC.Opacity;
    }

    /// <summary>Slowly accelerates toward the player. In Expert, it leaves a Magma Spray when killed.</summary>
    public class MoltenCreeper : MeltEnemy
    {
        protected override void Stats()
        {
            NPC.width = NPC.height = 40;
            NPC.lifeMax = 90;
            NPC.damage = 25;
            NPC.defense = 6;
            NPC.knockBackResist = 0.3f;
        }

        protected override (int, int) Scaled() => (Dv.Dv(25, 50, 62, 68), Main.expertMode ? 180 : 90);

        protected override void Behave(Player p)
        {
            NPC.ai[2] = Math.Min(NPC.ai[2] + 1f, 600f);
            float top = 3f + 5f * NPC.ai[2] / 600f;
            NPC.velocity += NPC.SafeDirectionTo(p.Center) * 0.09f;
            if (NPC.velocity.Length() > top)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * top;
            NPC.rotation += NPC.velocity.X * 0.02f;
        }

        public override void OnKill()
        {
            if (Main.expertMode && Boss != null)
                Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<MagmaSpray>(), TheCauldron.SprayDamage, 0f, Main.myPlayer);
        }

        public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.6f) * NPC.Opacity;
    }

    /// <summary>"Angry Nimbus AI": floats above the player, rains magma every 0.5 s when it is above them.</summary>
    public class BeatingFlame : MeltEnemy
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.AngryNimbus;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.AngryNimbus];
        }

        protected override void Stats()
        {
            NPC.width = 28;
            NPC.height = 24;
            NPC.lifeMax = 150;
            NPC.damage = 0;
            NPC.defense = 2;
            NPC.knockBackResist = 0.4f;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath21;
        }

        protected override (int, int) Scaled() => (0, 150);

        protected override void Behave(Player p)
        {
            Fly(p.Center + new Vector2(0f, -230f), Math.Min(7f, NPC.Distance(p.Center + new Vector2(0f, -230f)) * 0.05f), 0.05f);
            bool above = Math.Abs(p.Center.X - NPC.Center.X) < 60f && NPC.Center.Y < p.Center.Y;
            if (++NPC.ai[2] < 30f || !above)
                return;
            NPC.ai[2] = 0f;
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, new Vector2(0f, 5f), ModContent.ProjectileType<MoltenSpray>(), TheCauldron.SprayDamage, 0f, Main.myPlayer);
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter < 8)
                return;
            NPC.frameCounter = 0;
            NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
        }

        public override Color? GetAlpha(Color drawColor) => new Color(255, 150, 60) * NPC.Opacity;
    }

    /// <summary>Wiki: Burner.txt — [choix] 60 HP, contact {{dv|22|44|52|58}}, 8 defense: flies at the player like an Eater of Souls.</summary>
    public class Burner : MeltEnemy
    {
        protected override void Stats()
        {
            NPC.width = 30;
            NPC.height = 44;
            NPC.lifeMax = 60;
            NPC.damage = 22;
            NPC.defense = 8;
            NPC.knockBackResist = 0.5f;
            NPC.scale = 0.85f;
        }

        protected override (int, int) Scaled() => (Dv.Dv(22, 44, 52, 58), Main.expertMode ? 100 : 60);

        protected override void Behave(Player p)
        {
            // Keeps its momentum: passes beside a player who dodges
            Fly(p.Center + new Vector2(0f, MathF.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 60f), 6.5f, 0.025f);
            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.06f, -0.6f, 0.6f);
            if (!Main.dedServ && Main.rand.NextBool(4))
                Dust.NewDustPerfect(NPC.Center + new Vector2(0f, 8f), DustID.Torch, new Vector2(0f, 1f), 0, default, 1.2f).noGravity = true;
        }

        public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.5f) * NPC.Opacity;
    }

    /// <summary>
    /// Wiki: Meltwyrm.txt — [choix] 150 HP, contact {{dv|30|50|60|66}}, 2 defense. [technique] A single NPC: only its head hits and is hit, the
    /// body is drawn along the path of the head.
    /// </summary>
    public class Meltwyrm : MeltEnemy
    {
        private const int Segments = 9;
        private const float Spacing = 22f;
        private readonly List<Vector2> path = new();

        public override string Texture => "Terraria/Images/NPC_" + NPCID.BoneSerpentHead;

        protected override void Stats()
        {
            NPC.width = NPC.height = 30;
            NPC.lifeMax = 150;
            NPC.damage = 30;
            NPC.defense = 2;
            NPC.knockBackResist = 0f;
        }

        protected override (int, int) Scaled() => (Dv.Dv(30, 50, 60, 66), Main.expertMode ? 250 : 150);

        protected override void Behave(Player p)
        {
            float speed = CalamityWorld.death ? 11f : 9f;
            // Wide turns: it goes past the player, then comes back
            float turn = NPC.Distance(p.Center) < 200f ? 0.012f : 0.045f;
            float angle = NPC.velocity.ToRotation().AngleTowards(NPC.AngleTo(p.Center), turn);
            NPC.velocity = angle.ToRotationVector2() * MathHelper.Lerp(Math.Max(NPC.velocity.Length(), 1f), speed, 0.05f);
            NPC.rotation = angle + MathHelper.PiOver2;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Color color = Color.Lerp(drawColor, Color.White, 0.6f).MultiplyRGB(new Color(255, 170, 90)) * NPC.Opacity;
            if (path.Count == 0 || path[0] != NPC.Center)
                path.Insert(0, NPC.Center);
            if (path.Count > 240)
                path.RemoveAt(path.Count - 1);
            var spots = new List<Vector2> { NPC.Center };
            float walked = 0f;
            for (int i = 1; i < path.Count && spots.Count <= Segments; i++)
            {
                Vector2 step = path[i] - path[i - 1];
                float length = step.Length();
                while (length > 0f && walked + length >= Spacing * spots.Count && spots.Count <= Segments)
                    spots.Add(path[i - 1] + step * ((Spacing * spots.Count - walked) / length));
                walked += length;
            }
            for (int i = spots.Count - 1; i >= 0; i--)
            {
                int type = i == 0 ? NPCID.BoneSerpentHead : i == Segments ? NPCID.BoneSerpentTail : NPCID.BoneSerpentBody;
                Main.instance.LoadNPC(type);
                Texture2D tex = TextureAssets.Npc[type].Value;
                Rectangle src = tex.Frame(1, Main.npcFrameCount[type]);
                float rotation = i == 0 ? NPC.rotation : (spots[i - 1] - spots[i]).ToRotation() + MathHelper.PiOver2;
                spriteBatch.Draw(tex, spots[i] - screenPos, src, color, rotation, src.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            }
            return false;
        }
    }
}
