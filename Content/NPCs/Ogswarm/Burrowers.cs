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

// Burrowers de l'Ogswarm (03/12) : classes dédiées (sortis de WikiData/enemies.json). Butin et éléments : par le nom.

namespace CalamityFandom.Content.NPCs.Ogswarm
{
    /// <summary>Valeurs communes des Burrowers : 5 % de DR, immunités de leurs pages, sprite tourné vers le haut.</summary>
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
    /// Wiki : Ogsculian Burrower.txt — ennemi peu commun du Désert (avant le Hardmode), en masse pendant l'Ogswarm. Dans le
    /// désert, caché sous la forme d'un trou à peine visible ; quand on s'approche, il sort et tire vers le haut un rayon rouge
    /// qui traverse les blocs et tourne à l'opposé du joueur. Pendant l'Ogswarm, toujours visible et tire quelle que soit la
    /// distance. 70 / 140 PV, 10 défense, 5 % DR, 25 / 50 dégâts (Unholy), Vulnerability Hex 2 s, 1 argent.
    /// [choix] Sort à 15 blocs ; caché, on ne peut ni le toucher ni être touché ; un rayon toutes les 5 s (2 s de rotation,
    /// 0,012 rad/image, 75 blocs de long) ; poids d'apparition 0,05 dans le Désert en surface.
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
                // Seul le trou du bas du sprite
                Rectangle hole = new Rectangle(0, tex.Height - 14, tex.Width, 14);
                DrawSprite(spriteBatch, screenPos, drawColor * 0.6f, NPC.Bottom - new Vector2(0f, 7f), 0f, hole);
                return false;
            }
            DrawSprite(spriteBatch, screenPos, drawColor, NPC.Bottom - new Vector2(0f, tex.Height / 2f - 2f), 0f);
            return false;
        }
    }

    /// <summary>Rayon de l'Ogsculian Burrower : part vers le haut et tourne à l'opposé du joueur (ai0 : PNJ, ai1 : sens, ai2 : angle).</summary>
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
    /// Wiki : Nightmare Burrower.txt — Ogswarm d'un monde Corruption (avant le Hardmode) : creuse vers le joueur à travers les
    /// blocs en faisant du bruit, comme le Giant Worm ; en l'air, crache des Vile Spits (Weak 10 s, 25 %). 100 / 180 PV,
    /// 15 défense, 5 % DR, 30 / 60 dégâts (Unholy), Weak 10 s (25 %), 1 argent.
    /// [choix] Une seule pièce (le sprite n'a pas de corps) : vitesse 7 dans les blocs, chute en l'air ; crachat 1 chance sur
    /// 60 par image en l'air, 15 / 30 dégâts.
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
                NPC.velocity += NPC.DirectionTo(p.Center) * 0.15f;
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
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 7f, ModContent.ProjectileType<NightmareSpit>(),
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

    /// <summary>Vile Spit du Nightmare Burrower (image du Vile Spit de Terraria, qui y est un PNJ) : Weak 10 s (25 %).</summary>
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
    /// Wiki : Bloody Burrower.txt — Ogswarm d'un monde Crimson (avant le Hardmode) : flotte lentement vers le joueur et se
    /// téléporte au hasard, comme le Brain of Cthulhu ; tire parfois un laser lent. 100 / 180 PV, 15 défense, 5 % DR,
    /// 30 / 60 dégâts (Unholy), Slow 10 s (25 %), 1 argent.
    /// [choix] 1,5 px/image ; téléportation toutes les 3 à 5 s à 8-20 blocs du joueur ; laser 1 chance sur 90 par image,
    /// 3 px/image, 15 / 30 dégâts.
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
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(p.Center) * 1.5f, 0.05f);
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
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                    break;
                }
            }
            if (Main.rand.NextBool(90))
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 3f, ModContent.ProjectileType<BloodyLaser>(),
                    Dv.ProjDamage(15, 30, 30, 30), 0f, Main.myPlayer);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            DrawSprite(spriteBatch, screenPos, drawColor, NPC.Center, 0f);
            return false;
        }
    }

    /// <summary>Laser lent du Bloody Burrower.</summary>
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
