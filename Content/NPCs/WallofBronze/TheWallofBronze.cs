using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Lot BH (29/11) : The Wall of Bronze, boss Godseeker (page The Wall of Bronze), ses armes, ses sbires et ses projectiles.

namespace CalamityFandom.Content.NPCs.WallofBronze
{
    /// <summary>
    /// Wiki : The Wall of Bronze.txt — version mécanique du Wall of Flesh, après Yharon : invoqué en mettant une Bloody Vein
    /// dans l'Ancient Console (Brimstone Crag). Couvre l'écran de haut en bas et traverse le monde d'un bord à l'autre (il
    /// disparaît au bout). On frappe son visage ; des armes apparaissent toutes les 30 s ({{Expert|25}}, {{Malice|20}}) :
    /// Bronze Claw (ruée prédictive), Bronze Laser (charge puis rayon en glissant vers le visage), Bronze Turret ({{dv|5|6|8|10}}
    /// Plasma Lasers). Avec 4 armes ({{Revengeance|3}}, {{Malice|2}}) le visage a un bouclier. Le visage tire {{dv|2|3|4|5}}
    /// salves de Plasma Lasers et fait sortir des Mechanical Leeches et des Metal Maws ; Expert : son propre rayon.
    /// Revengeance : phase 2 à 10 % (plus de tourelles ni de lasers, +30 % de vitesse, rayons plus fréquents et en arc,
    /// griffes invulnérables et plus rapides). Notes : un joueur derrière le mur à moins de 300 blocs est ramené devant ;
    /// sans joueur proche pendant 10 s, il accélère. Une pioche qui le frappe donne de l'Abandoned Bronze Plating ; la
    /// Spikecrag Staff le tue d'un coup, sans butin.
    /// [choix] Chiffres que la page ne donne pas : docs/decisions.md (lot BH).
    /// </summary>
    [AutoloadBossHead]
    public class TheWallofBronze : ModNPC
    {
        public const string TamingKey = "The Wall of Bronze";

        private ref float Dir => ref NPC.ai[0];
        private ref float WeaponTimer => ref NPC.ai[1];
        private ref float AttackTimer => ref NPC.ai[2];
        private ref float RayTimer => ref NPC.ai[3];

        private int phase = 1, minionTimer, lonely, plateCooldown;
        private bool enraged;

        public int Phase => phase;
        public int Direction => Dir >= 0 ? 1 : -1;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Buffs.EmbersofCivilization>()] = true;
            NPCID.Sets.TrailCacheLength[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 72;
            NPC.height = 140;
            NPC.lifeMax = 1500300;
            NPC.damage = 130;
            NPC.defense = 70;
            NPC.Calamity().DR = 0.2f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 30);
            NPC.npcSlots = 15f;
            NPC.netAlways = true;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(1500300, 2200000, 2880090, 2880090) * balance);
            NPC.damage = Dv.Dv(130, 160, 200, 250);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)phase);
            writer.Write(enraged);
            writer.Write(minionTimer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            phase = reader.ReadByte();
            enraged = reader.ReadBoolean();
            minionTimer = reader.ReadInt32();
        }

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private static bool Rev => CalamityWorld.revenge;
        private static bool Death => CalamityWorld.death;
        public static int Proj(int n, int e, int r, int d) => Dv.ProjDamage(n, e, r, d);

        public static int Weapons(int wall) => Main.npc.Count(n => n.active && n.ModNPC is BronzeWeapon w && (int)n.ai[0] == wall);

        public bool Shielded => Weapons(NPC.whoAmI) >= (Death ? 2 : Rev ? 3 : 4);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (Dir == 0f)
                Start();
            if (Target.dead || !Target.active)
            {
                NPC.velocity.X = Direction * 12f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            if (plateCooldown > 0)
                plateCooldown--;

            // Phase 2 (Revengeance, 10 %)
            if (phase == 1 && Rev && NPC.life < NPC.lifeMax / 10)
            {
                phase = 2;
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.5f }, NPC.Center);
                NPC.netUpdate = true;
            }

            // Seul pendant 10 s : il accélère jusqu'au retour d'un joueur
            bool near = Main.player.Any(p => p.active && !p.dead && p.Distance(NPC.Center) < 2400f);
            lonely = near ? 0 : lonely + 1;
            bool wasEnraged = enraged;
            enraged = lonely > 600;
            if (enraged != wasEnraged)
                NPC.netUpdate = true;

            float speed = (phase == 2 ? 3.9f : 3f) * (enraged ? 3f : 1f);
            NPC.velocity.X = Direction * speed;
            NPC.velocity.Y = MathHelper.Clamp((Target.Center.Y - NPC.Center.Y) * 0.05f, -8f, 8f);
            NPC.direction = NPC.spriteDirection = Direction;
            NPC.dontTakeDamage = Shielded;

            // Au bout du monde, il disparaît
            float edge = Direction > 0 ? Main.maxTilesX * 16f - 640f : 640f;
            if ((NPC.Center.X - edge) * Direction > 0f)
            {
                if (Server)
                {
                    NPC.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
                }
                return;
            }

            if (!Server)
                return;
            Weapons();
            EyeLasers();
            Minions();
            if (Main.expertMode)
                Deathray();
        }

        /// <summary>Premier tick : sens de la traversée (vers le côté le plus loin du joueur), départ derrière lui.</summary>
        private void Start()
        {
            NPC.TargetClosest(false);
            Dir = Target.Center.X < Main.maxTilesX * 8f ? 1f : -1f;
            NPC.Center = new Vector2(Target.Center.X - Dir * 1200f, Target.Center.Y);
            WeaponTimer = 0f;
            NPC.netUpdate = true;
        }

        private void Weapons()
        {
            int every = (Death ? 20 : Main.expertMode ? 25 : 30) * 60;
            if (++WeaponTimer < every)
                return;
            WeaponTimer = 0f;
            int[] types = phase == 2
                ? new[] { ModContent.NPCType<BronzeClaw>() }
                : new[] { ModContent.NPCType<BronzeClaw>(), ModContent.NPCType<BronzeLaser>(), ModContent.NPCType<BronzeTurret>() };
            int count = phase == 2 ? 1 : 3;
            for (int i = 0; i < count; i++)
            {
                float offset = Main.rand.NextFloat(-420f, 420f);
                if (Math.Abs(offset) < 100f)
                    offset = Math.Sign(offset + 0.01f) * 100f;
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)(NPC.Center.Y + offset), types[i % types.Length], NPC.whoAmI, NPC.whoAmI, offset);
            }
        }

        private void EyeLasers()
        {
            int every = phase == 2 ? 150 : 240;
            int spreads = Dv.Dv(2, 3, 4, 5);
            AttackTimer++;
            if (AttackTimer >= every && (AttackTimer - every) % 12 == 0)
            {
                Vector2 eye = NPC.Center + new Vector2(Direction * 20f, -30f);
                Vector2 dir = (Target.Center - eye).SafeNormalize(Vector2.UnitX * Direction);
                for (int i = -2; i <= 2; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), eye, dir.RotatedBy(i * 0.15f) * 9f, ModContent.ProjectileType<PlasmaLaser>(),
                        Proj(200, 300, 350, 400), 0f);
                SoundEngine.PlaySound(SoundID.Item12, eye);
                if ((AttackTimer - every) / 12 >= spreads - 1)
                    AttackTimer = 0f;
            }
        }

        private void Minions()
        {
            int every = Rev ? 360 : 600;
            if (++minionTimer < every)
                return;
            minionTimer = 0;
            int leech = ModContent.NPCType<MechanicalLeech>(), maw = ModContent.NPCType<MetalMaw>();
            if (Main.npc.Count(n => n.active && (n.type == leech || n.type == maw)) >= 6)
                return;
            Vector2 mouth = NPC.Center + new Vector2(Direction * 30f, 30f);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)mouth.X, (int)mouth.Y, Main.rand.NextBool() ? leech : maw);
        }

        private void Deathray()
        {
            int every = phase == 2 ? 300 : 900;
            if (++RayTimer < every)
                return;
            if (RayTimer == every)
            {
                SoundEngine.PlaySound(SoundID.Zombie104, NPC.Center);
                float spin = phase == 2 ? (Main.rand.NextBool() ? 0.006f : -0.006f) : 0f;
                float start = Direction > 0 ? 0f : MathHelper.Pi;
                if (spin != 0f)
                    start -= spin * 60f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<BronzeRay>(), Proj(550, 600, 650, 800), 0f,
                    Main.myPlayer, NPC.whoAmI, start, spin);
            }
            if (RayTimer > every + 180)
                RayTimer = 0f;
        }

        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            // « The Spikecrag Staff instantly kills the boss » : sans butin ni Frozen Hell
            if (ModContent.TryFind<ModProjectile>("CalamityMod", "SpikecragSpike", out var spike) && projectile.type == spike.Type
                || ModContent.TryFind<ModProjectile>("CalamityMod", "Spikecrag", out var crag) && projectile.type == crag.Type)
                SpikecragKill = true;
        }

        public bool SpikecragKill;

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (!SpikecragKill)
                return;
            for (int i = 0; i < 60; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Copper, Main.rand.NextFloat(-8f, 8f), Main.rand.NextFloat(-8f, 8f), 0, default, 1.6f);
            SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.Center);
            if (Server)
            {
                NPC.life = 0;
                NPC.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
            }
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            // « Hitting the boss with any pickaxe will give the player Abandoned Bronze Plating »
            if (item.pick <= 0 || plateCooldown > 0 || player.whoAmI != Main.myPlayer)
                return;
            plateCooldown = 20;
            int plating = Common.WikiData.WikiRecipes.ResolveItem("Abandoned Bronze Plating");
            if (plating > 0)
                player.QuickSpawnItem(player.GetSource_OnHit(NPC), plating);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            cooldownSlot = ImmunityCooldownID.Bosses;
            return true;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
            {
                WallofBronzeSystem.Downed = true;
                // Aftermath : le Frozen Hell (600 × 600 autour du point de mort) et un carré de briques de glace de 8 × 8
                // (pas avec le Spikecrag Staff, qui ne passe pas par ici : NPC.active = false, sans OnKill)
                Biomes.FrozenHellSystem.Generate(NPC.Center);
                Biomes.FrozenHellSystem.IceBox(NPC.Center);
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.None;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 3; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Copper, hit.HitDirection * 2f, -1f);
        }

        public override void FindFrame(int frameHeight) => NPC.frame = new Rectangle(0, 0, NPC.width, NPC.height);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            // Le mur, répété de haut en bas de l'écran, derrière le visage
            Texture2D body = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/WallofBronze/" + (phase == 2 ? "WallBodyP2" : "WallBody")).Value;
            var fx = Direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float x = NPC.Center.X - Direction * (body.Width / 2f - 40f) - body.Width / 2f;
            float top = (float)Math.Floor((screenPos.Y - body.Height) / body.Height) * body.Height;
            for (float y = top; y < screenPos.Y + Main.screenHeight + body.Height; y += body.Height)
            {
                Color c = Lighting.GetColor((int)((x + body.Width / 2f) / 16f), (int)((y + body.Height / 2f) / 16f));
                spriteBatch.Draw(body, new Vector2(x, y) - screenPos, null, c, 0f, Vector2.Zero, 1f, fx, 0f);
            }
            Texture2D face = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/WallofBronze/" + (phase == 2 ? "TheWallofBronzeP2" : "TheWallofBronze")).Value;
            spriteBatch.Draw(face, NPC.Center - screenPos, null, drawColor, 0f, face.Size() / 2f, 1f, fx, 0f);
            if (NPC.dontTakeDamage)
            {
                Texture2D px = TextureAssets.MagicPixel.Value;
                for (int i = 0; i < 48; i++)
                {
                    Vector2 p = NPC.Center + (i / 48f * MathHelper.TwoPi + Main.GlobalTimeWrappedHourly).ToRotationVector2() * new Vector2(60f, 90f) - screenPos;
                    spriteBatch.Draw(px, p, new Rectangle(0, 0, 1, 1), new Color(120, 220, 255, 0), 0f, new Vector2(0.5f), 4f, SpriteEffects.None, 0f);
                }
            }
            return false;
        }
    }

    /// <summary>Arme du mur : ai[0] = mur, ai[1] = décalage vertical ; suit le mur et meurt avec lui.</summary>
    public abstract class BronzeWeapon : ModNPC
    {
        protected NPC Wall => Main.npc[(int)NPC.ai[0]];
        protected TheWallofBronze WallBoss => Wall.ModNPC as TheWallofBronze;
        protected int Dir => WallBoss?.Direction ?? 1;
        protected ref float Offset => ref NPC.ai[1];
        protected ref float Timer => ref NPC.ai[2];
        protected Player Target => Main.player[NPC.target];
        protected Vector2 Anchor => Wall.Center + new Vector2(Dir * 60f, Offset);

        protected abstract int Life { get; }

        public override void SetStaticDefaults() => NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

        public override void SetDefaults()
        {
            NPC.width = 70;
            NPC.height = 50;
            NPC.lifeMax = 1800;
            NPC.damage = 300;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Life * balance);
            NPC.damage = Dv.Dv(300, 330, 400, 500);
        }

        public override bool CheckActive() => false;

        public override void AI()
        {
            if (!Wall.active || Wall.type != ModContent.NPCType<TheWallofBronze>())
            {
                NPC.active = false;
                return;
            }
            NPC.TargetClosest(false);
            NPC.spriteDirection = Dir;
            Behave();
        }

        protected abstract void Behave();

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, drawColor, NPC.rotation, tex.Size() / 2f, NPC.scale, Dir > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Bronze Claw : ruée prédictive, retour au mur après un bloc ou 700 px. [choix] 2 s de repos, vitesse 18 ;
    /// phase 2 : invulnérable, vitesse 27 et 1 s de repos.
    /// </summary>
    public class BronzeClaw : BronzeWeapon
    {
        protected override int Life => Dv.Dv(1800, 2000, 2500, 3000);

        private ref float State => ref NPC.ai[3];

        protected override void Behave()
        {
            bool p2 = WallBoss.Phase == 2;
            NPC.dontTakeDamage = p2;
            float speed = p2 ? 27f : 18f;
            switch ((int)State)
            {
                case 0:
                    NPC.Center = Vector2.Lerp(NPC.Center, Anchor, 0.3f);
                    NPC.rotation = (Target.Center - NPC.Center).ToRotation() + (Dir > 0 ? 0f : MathHelper.Pi);
                    if (++Timer >= (p2 ? 60 : 120))
                    {
                        Timer = 0f;
                        State = 1f;
                        Vector2 aim = Target.Center + Target.velocity * 20f;
                        NPC.velocity = (aim - NPC.Center).SafeNormalize(Vector2.UnitX * Dir) * speed;
                        SoundEngine.PlaySound(SoundID.Item22, NPC.Center);
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    NPC.position += Wall.velocity;
                    if (NPC.Distance(Anchor) > 700f || Collision.SolidCollision(NPC.position, NPC.width, NPC.height) || ++Timer > 90)
                    {
                        State = 2f;
                        Timer = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                default:
                    NPC.velocity = (Anchor - NPC.Center).SafeNormalize(Vector2.Zero) * 14f + Wall.velocity;
                    if (NPC.Distance(Anchor) < 20f)
                    {
                        NPC.velocity = Vector2.Zero;
                        State = 0f;
                    }
                    break;
            }
            if (State == 0f)
                NPC.velocity = Vector2.Zero;
        }
    }

    /// <summary>
    /// Bronze Laser : charge 3 s ({{Expert|1,5 s}}) puis un rayon droit devant le mur, en glissant vers la hauteur du
    /// visage ; arrivé, il recommence plus loin. [choix] Glisse à 1 px par image ({{Expert|1,5}}).
    /// </summary>
    public class BronzeLaser : BronzeWeapon
    {
        protected override int Life => Dv.Dv(2000, 2700, 3000, 4000);

        private ref float Firing => ref NPC.ai[3];

        protected override void Behave()
        {
            NPC.Center = Anchor;
            NPC.velocity = Wall.velocity;
            int charge = Main.expertMode ? 90 : 180;
            if (Firing == 0f)
            {
                if (++Timer >= charge)
                {
                    Timer = 0f;
                    Firing = 1f;
                    SoundEngine.PlaySound(SoundID.Zombie104, NPC.Center);
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<BronzeRay>(),
                            TheWallofBronze.Proj(550, 600, 650, 800), 0f, Main.myPlayer, NPC.whoAmI, Dir > 0 ? 0f : MathHelper.Pi, 0f);
                    NPC.netUpdate = true;
                }
                else if (Main.rand.NextFloat() < Timer / charge)
                    Dust.NewDustPerfect(NPC.Center + new Vector2(Dir * 40f, 0f), DustID.Electric, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.2f).noGravity = true;
                return;
            }
            float slide = Main.expertMode ? 1.5f : 1f;
            Offset -= Math.Sign(Offset) * slide;
            if (Math.Abs(Offset) <= slide * 2f)
            {
                Firing = 0f;
                Timer = 0f;
                Offset = Main.rand.NextBool() ? Main.rand.NextFloat(150f, 420f) : -Main.rand.NextFloat(150f, 420f);
                NPC.netUpdate = true;
            }
        }
    }

    /// <summary>Bronze Turret : {{dv|5|6|8|10}} Plasma Lasers vers le joueur. [choix] Toutes les 2,5 s, gerbe de ±0,3 rad.</summary>
    public class BronzeTurret : BronzeWeapon
    {
        protected override int Life => Dv.Dv(1800, 2000, 2500, 3000);

        protected override void Behave()
        {
            NPC.Center = Anchor;
            NPC.velocity = Wall.velocity;
            NPC.rotation = (Target.Center - NPC.Center).ToRotation() + (Dir > 0 ? 0f : MathHelper.Pi);
            if (++Timer < 150 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Timer = 0f;
            int n = Dv.Dv(5, 6, 8, 10);
            Vector2 dir = (Target.Center - NPC.Center).SafeNormalize(Vector2.UnitX * Dir);
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, dir.RotatedBy(MathHelper.Lerp(-0.3f, 0.3f, i / (float)(n - 1))) * 8f,
                    ModContent.ProjectileType<PlasmaLaser>(), TheWallofBronze.Proj(200, 300, 350, 400), 0f);
            SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
        }
    }

    /// <summary>
    /// Wiki : Mechanical Leech.txt — ver mécanique (un seul segment dessiné avec sa traîne), rapide ; Expert : Plasma Lasers.
    /// Lâche toujours au moins un cœur. [choix] Laser toutes les 2 s, vitesse 14.
    /// </summary>
    public class MechanicalLeech : ModNPC
    {
        public override void SetStaticDefaults() => NPCID.Sets.TrailCacheLength[Type] = 8;

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 18;
            NPC.lifeMax = 1200;
            NPC.damage = 160;
            NPC.defense = 50;
            NPC.Calamity().DR = 0.14f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(1200, 2000, 3500, 3500) * balance);
            NPC.damage = Dv.Dv(160, 200, 250, 330);
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player t = Main.player[NPC.target];
            Vector2 want = NPC.SafeDirectionTo(t.Center) * 14f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.04f);
            if (NPC.velocity.Length() < 6f)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitX) * 6f;
            NPC.rotation = NPC.velocity.ToRotation();
            if (Main.expertMode && Main.netMode != NetmodeID.MultiplayerClient && ++NPC.ai[0] >= 120)
            {
                NPC.ai[0] = 0f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(t.Center) * 9f, ModContent.ProjectileType<PlasmaLaser>(),
                    TheWallofBronze.Proj(100, 120, 150, 200), 0f);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ItemID.Heart, 1, 1, 2));

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            for (int i = NPC.oldPos.Length - 1; i >= 1; i -= 2)
                if (NPC.oldPos[i] != Vector2.Zero)
                    spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2f - screenPos, null, drawColor * 0.5f, NPC.rotation, tex.Size() / 2f, 1f, SpriteEffects.FlipHorizontally, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, drawColor, NPC.rotation, tex.Size() / 2f, 1f, SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }

    /// <summary>Wiki : Metal Maw.txt — vole vers le joueur ; Expert : Plasma Fireballs qui tombent et rebondissent. Toujours un cœur. [choix] Boule toutes les 2,5 s.</summary>
    public class MetalMaw : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 22;
            NPC.lifeMax = 1200;
            NPC.damage = 140;
            NPC.defense = 35;
            NPC.Calamity().DR = 0.25f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.scale = 1.5f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(1200, 2000, 3500, 3500) * balance);
            NPC.damage = Dv.Dv(140, 180, 230, 300);
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player t = Main.player[NPC.target];
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(t.Center) * 10f, 0.05f);
            NPC.spriteDirection = NPC.direction = NPC.velocity.X > 0 ? 1 : -1;
            NPC.rotation = NPC.velocity.X * 0.05f;
            if (Main.expertMode && Main.netMode != NetmodeID.MultiplayerClient && ++NPC.ai[0] >= 150)
            {
                NPC.ai[0] = 0f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(NPC.direction * 5f, -6f), ModContent.ProjectileType<PlasmaFireball>(),
                    TheWallofBronze.Proj(120, 140, 180, 230), 0f);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ItemID.Heart, 1, 1, 2));
    }

    /// <summary>Plasma Laser : Embers of Civilization 3 s.</summary>
    public class PlasmaLaser : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 3;
            }
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.8f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Buffs.EmbersofCivilization>(), 180);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Plasma Fireball (Metal Maw) : gravité, rebondit 3 fois ; Embers of Civilization 3 s.</summary>
    public class PlasmaFireball : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (++Projectile.ai[0] > 3)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.8f;
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Buffs.EmbersofCivilization>(), 180);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>
    /// Rayon : ai[0] = PNJ source (visage ou Bronze Laser), ai[1] = angle, ai[2] = rotation par image (arc de la phase 2).
    /// Visage : Brimstone Flames 6 s ; Bronze Laser : Embers of Civilization 10 s (« Plasma Ray »). 3 s, 3000 px.
    /// </summary>
    public class BronzeRay : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private const float Length = 3000f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
        }

        private NPC Source => Main.npc[(int)Projectile.ai[0]];
        private bool FromFace => Source.type == ModContent.NPCType<TheWallofBronze>();

        public override void AI()
        {
            NPC src = Source;
            if (!src.active || !(src.ModNPC is TheWallofBronze || src.ModNPC is BronzeLaser) || (src.ModNPC is BronzeLaser && src.ai[3] == 0f))
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = src.Center;
            Projectile.ai[1] += Projectile.ai[2];
            Projectile.localAI[0]++;
            // Le rayon d'un Bronze Laser dure tant que l'arme glisse vers le visage
            if (src.ModNPC is BronzeLaser)
                Projectile.timeLeft = Math.Max(Projectile.timeLeft, 30);
        }

        private bool Warming => Projectile.localAI[0] < 10f;
        private float Width => Warming ? 10f : 60f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Warming)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.ai[1].ToRotationVector2() * Length, Width, ref _);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (FromFace)
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.BrimstoneFlames>(), 360);
            else
                target.AddBuff(ModContent.BuffType<Buffs.EmbersofCivilization>(), 600);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 start = Projectile.Center - Main.screenPosition;
            float rot = Projectile.ai[1];
            Color outer = FromFace ? new Color(255, 90, 40, 0) : new Color(190, 80, 255, 0);
            float fade = Math.Min(1f, Projectile.timeLeft / 20f);
            Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), outer * fade, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width), SpriteEffects.None);
            Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(255, 255, 255, 0) * fade, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.35f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>« If a player is within a range of 300 blocks behind the Wall of Bronze, they will be brought back in front of it ».</summary>
    public class WallofBronzePlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            int type = ModContent.NPCType<TheWallofBronze>();
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.type != type || n.ModNPC is not TheWallofBronze w)
                    continue;
                float behind = (n.Center.X - Player.Center.X) * w.Direction;
                if (behind > 40f && behind < 4800f)
                {
                    Player.velocity.X = w.Direction * 18f;
                    if (behind > 600f)
                        Player.Center = new Vector2(n.Center.X + w.Direction * 120f, Player.Center.Y);
                }
            }
        }
    }

    public class WallofBronzeSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedWallofBronze"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedWallofBronze");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
