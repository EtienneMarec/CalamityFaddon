using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityFandom.Content.Biomes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.BronzeSerpent
{
    /// <summary>
    /// Wiki : Bronze Serpent.txt — ver du Frozen Hell (60 000 / 80 000 / 100 000 PV partagés, défense 15, 15 % de réduction) :
    /// creuse vers le joueur ; de temps en temps il s'arrête et chaque segment crache de la vapeur des deux côtés, puis
    /// repart. Expert : salves de lasers à plasma de la tête vers un joueur en vue. Immunisé à Kami Flu, On Fire!,
    /// Brimstone Flames. Butin de l'infobox (Demonic Bone Ash, Cog) par WikiLoot.
    /// [choix] 20 segments ; arrêt de 2 s toutes les 8 à 12 s ; un jet de vapeur par côté et par segment ; salve de 3 lasers
    /// toutes les 4 s ; apparition rare (0,02, un seul à la fois).
    /// </summary>
    public class BronzeSerpentHead : ModNPC
    {
        public const int Segments = 20;
        private ref float Timer => ref NPC.ai[0];
        private ref float StopTimer => ref NPC.ai[1];
        private ref float NextStop => ref NPC.ai[2];

        public bool Venting => StopTimer > 0f;

        public override void SetStaticDefaults()
        {
            foreach (int buff in new[] { BuffID.OnFire, ModContent.BuffType<BrimstoneFlames>(), ModContent.BuffType<Legacy.Buffs.StatDebuffs.KamiFlu>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 44;
            NPC.lifeMax = 60000;
            NPC.damage = 120;
            NPC.defense = 15;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(gold: 20) / 5;
            NPC.Calamity().DR = 0.15f;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(60000, 80000, 80000, 100000) * balance);
            NPC.damage = Dv.Dv(120, 180, 180, 180);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.BronzeSerpentHead.Bestiary"));

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            spawnInfo.Player.InModBiome<FrozenHellBiome>() && !spawnInfo.PlayerSafe && !NPC.AnyNPCs(Type) ? 0.02f : 0f;

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int previous = NPC.whoAmI;
            for (int i = 1; i <= Segments; i++)
            {
                int type = i == Segments ? ModContent.NPCType<BronzeSerpentTail>() : ModContent.NPCType<BronzeSerpentBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, previous, NPC.whoAmI, i);
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
            NextStop = Main.rand.Next(480, 721);
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            if (!p.active || p.dead)
            {
                NPC.velocity.Y += 0.3f;
                NPC.EncourageDespawn(60);
                return;
            }
            Timer++;
            // Arrêt : vapeur des segments (lus par BronzeSerpentBody)
            if (StopTimer > 0f)
            {
                NPC.velocity *= 0.85f;
                if (StopTimer == 100f)
                    SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/ExoMechs/ThanatosVent"), NPC.Center);
                if (--StopTimer <= 0f)
                {
                    NextStop = Timer + Main.rand.Next(480, 721);
                    NPC.netUpdate = true;
                }
                return;
            }
            if (Timer >= NextStop)
            {
                StopTimer = 120f;
                NPC.netUpdate = true;
            }

            // Creuse : vers le joueur dans les blocs, retombe hors des blocs
            bool inTiles = Collision.SolidCollision(NPC.position - new Vector2(8f), NPC.width + 16, NPC.height + 16);
            if (inTiles || NPC.Distance(p.Center) < 200f)
            {
                Vector2 want = NPC.DirectionTo(p.Center) * 11f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.05f);
            }
            else
            {
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.15f, 12f);
                NPC.velocity.X += Math.Sign(p.Center.X - NPC.Center.X) * 0.08f;
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -11f, 11f);
            }
            NPC.rotation = NPC.velocity.ToRotation();

            // Expert : salves de lasers à plasma vers un joueur en vue
            if (Main.expertMode && Main.netMode != NetmodeID.MultiplayerClient && Timer % 240 >= 200 && Timer % 12 == 0
                && Collision.CanHitLine(NPC.Center, 1, 1, p.Center, 1, 1))
            {
                SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 12f, ModContent.ProjectileType<BronzePlasmaLaser>(),
                    Dv.ProjDamage(100, 130, 130, 130), 0f, Main.myPlayer);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => BronzeSerpentBody.Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    /// <summary>Segment : suit le précédent (ai[1]), tête ai[2], rang ai[3] ; vapeur des deux côtés quand la tête s'arrête.</summary>
    public class BronzeSerpentBody : ModNPC
    {
        protected virtual float Spacing => 26f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            foreach (int buff in new[] { BuffID.OnFire, ModContent.BuffType<BrimstoneFlames>(), ModContent.BuffType<Legacy.Buffs.StatDebuffs.KamiFlu>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 26;
            NPC.lifeMax = 60000;
            NPC.damage = 90;
            NPC.defense = 15;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.dontCountMe = true;
            NPC.Calamity().DR = 0.15f;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = Dv.Dv(90, 120, 180, 180);

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not BronzeSerpentHead serpent || !previous.active)
            {
                NPC.life = 0;
                NPC.active = false;
                return;
            }
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation();
            float gap = previous.ModNPC is BronzeSerpentHead ? 54f : Spacing;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitX) * gap;
            NPC.velocity = Vector2.Zero;

            // Vapeur : un jet de chaque côté, une fois par arrêt (à mi-arrêt)
            if (serpent.Venting && head.ai[1] == 60f && Main.netMode != NetmodeID.MultiplayerClient && this is not BronzeSerpentTail)
                foreach (int side in new[] { -1, 1 })
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (NPC.rotation + MathHelper.PiOver2 * side).ToRotationVector2() * 6f,
                        ModContent.ProjectileType<BronzeSteam>(), Dv.ProjDamage(50, 80, 80, 80), 0f, Main.myPlayer);
        }

        public static bool Draw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[npc.type].Value;
            SpriteEffects fx = Math.Abs(MathHelper.WrapAngle(npc.rotation)) > MathHelper.PiOver2 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, npc.GetAlpha(drawColor), npc.rotation, tex.Size() / 2f, npc.scale, fx, 0f);
            return false;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    public class BronzeSerpentTail : BronzeSerpentBody
    {
        protected override float Spacing => 22f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = NPC.height = 20;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = Dv.Dv(50, 70, 180, 180);
    }

    /// <summary>Jet de vapeur d'un segment (dessiné en poussière).</summary>
    public class BronzeSteam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 40;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), DustID.Smoke, Projectile.velocity * 0.3f, 120, Color.WhiteSmoke, 1.6f).noGravity = true;
        }
    }

    /// <summary>Laser à plasma (Expert).</summary>
    public class BronzePlasmaLaser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }

        public override void AI() => Lighting.AddLight(Projectile.Center, 0.3f, 0.9f, 0.5f);

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(110, 255, 150),
                Projectile.velocity.ToRotation(), new Vector2(1f, 0.5f), new Vector2(40f, 5f), SpriteEffects.None);
            return false;
        }
    }
}
