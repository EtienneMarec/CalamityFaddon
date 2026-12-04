using System;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.NPCs.SunkenSea;
using CalamityMod.Projectiles.Boss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Lot du 04/12 (125) : Clamitas, mini-boss rare du Brimstone Crag. Butin et éléments : WikiLoot et ElementData, par le nom.

namespace CalamityFandom.Content.NPCs.Clamitas
{
    /// <summary>
    /// Wiki : Clamitas.txt — 5 000 / 10 000 PV (30 000 / 60 000 en Hardmode), contact 70 (120 en Hardmode, +20 % par
    /// difficulté), projectiles 80 / 120 / 160 / 200, défense 9 999 fermé, 15 ouvert (40 en Hardmode), 35 % de DR, 5 or
    /// (20 or en Hardmode). Passif et fermé ; au 5e coup, il s'ouvre, devient agressif et donne au joueur le debuff Clamity
    /// (celui de Calamity : les Clams deviennent agressifs) tant qu'il vit. Toutes les 4 s : téléportation au-dessus du
    /// joueur puis chute, avec 8 / 10 / 12 / 14 fléchettes de soufre en éventail à l'impact (le plus souvent), ou il se
    /// referme un moment puis appelle un mur de Brimstone Hellblasts depuis le bord de l'écran. En Hardmode, toutes les
    /// 3 s en plus : une Brimstone Gigablast tombe d'en haut et éclate en fléchettes vers le bas, ou deux Brimstone
    /// Fireblasts partent à l'horizontale des deux côtés ; l'écrasement est plus rapide.
    /// [choix] Apparition : Brimstone Crag, poids 0,01, un seul à la fois. Écrasement 2 fois sur 3 ; téléportation à
    /// 20 blocs au-dessus du joueur, 1 s de vol puis chute (0,5 s en Hardmode). Mur : 1,5 s fermé puis 9 Hellblasts
    /// espacées de 4 blocs, d'un côté au hasard à 60 blocs, avec un trou de deux places pour passer. Clamity : tant qu'il
    /// est agressif, aux joueurs à moins de 150 blocs ; seuls des Clams apparaissent alors autour d'eux (GlobalNPC). Il se
    /// referme et redevient passif si le joueur meurt ou s'éloigne à plus de 250 blocs. Rancor Burn (immunité) n'existe pas.
    /// [technique] Pas d'image fermée : coquille assombrie et un peu tassée.
    /// </summary>
    public class Clamitas : ModNPC
    {
        // ai[0] : 0 passif, 1 agressif ; ai[1] : minuteur des attaques ; ai[2] : attaque en cours ; ai[3] : minuteur Hardmode
        private int hits;

        public bool Aggressive => NPC.ai[0] == 1f;

        private const int Idle = 0, Hover = 1, Fall = 2, Closed = 3;

        public static int ProjDamage => Dv.ProjDamage(80, 120, 160, 200);

        public bool IsClosed => !Aggressive || NPC.ai[2] == Closed;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            foreach (int buff in new[] { BuffID.Confused, BuffID.Slow, ModContent.BuffType<PearlAura>(), ModContent.BuffType<BrimstoneFlames>(),
                ModContent.BuffType<AbyssalFlames>(), ModContent.BuffType<VulnerabilityHex>(), ModContent.BuffType<WeakBrimstoneFlames>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 150;
            NPC.height = 190;
            NPC.lifeMax = Main.hardMode ? 30000 : 5000;
            NPC.damage = Main.hardMode ? 120 : 70;
            NPC.defense = 9999;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.value = Main.hardMode ? Item.buyPrice(gold: 20) : Item.buyPrice(gold: 5);
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.rarity = 4;
            NPC.npcSlots = 5f;
            NPC.lavaImmune = true;
            NPC.Calamity().DR = 0.35f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Main.hardMode ? Dv.Dv(30000, 60000, 60000, 60000) : Dv.Dv(5000, 10000, 10000, 10000);
            NPC.damage = Main.hardMode ? Dv.Dv(120, 144, 168, 192) : Dv.Dv(70, 84, 98, 112);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => spawnInfo.Player.Calamity().ZoneCalamity && !spawnInfo.PlayerSafe && !NPC.AnyNPCs(Type) ? 0.01f : 0f;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (!Aggressive && ++hits >= 5 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.ai[0] = 1f;
                NPC.ai[1] = 0f;
                NPC.ai[2] = Idle;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(GiantClam.SlamSound, NPC.Center);
            }
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 5); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, hit.HitDirection * 2f, -2f);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Aggressive;

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            bool hardmode = Main.hardMode;
            NPC.defense = IsClosed ? 9999 : (hardmode ? 40 : 15);
            NPC.chaseable = Aggressive;

            if (Aggressive && (!target.active || target.dead || target.Distance(NPC.Center) > 4000f))
            {
                NPC.ai[0] = 0f;
                NPC.ai[2] = Idle;
                hits = 0;
                NPC.noGravity = false;
                NPC.noTileCollide = false;
                NPC.netUpdate = true;
            }
            if (!Aggressive)
            {
                NPC.velocity.X *= 0.8f;
                NPC.noGravity = false;
                return;
            }

            // Clamity tant qu'il est agressif
            foreach (Player player in Main.ActivePlayers)
                if (!player.dead && player.Distance(NPC.Center) < 2400f)
                    player.AddBuff(ModContent.BuffType<Clamity>(), 2);

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            switch ((int)NPC.ai[2])
            {
                case Idle:
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;
                    NPC.velocity.X *= 0.8f;
                    if (++NPC.ai[1] >= 240f)
                    {
                        NPC.ai[1] = 0f;
                        if (Main.rand.Next(3) < 2)
                        {
                            Teleport(target.Center - new Vector2(NPC.width / 2f, 320f + NPC.height));
                            NPC.ai[2] = Hover;
                        }
                        else
                            NPC.ai[2] = Closed;
                        NPC.netUpdate = true;
                    }
                    break;
                case Hover:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;
                    NPC.velocity = new Vector2((target.Center.X - NPC.Center.X) * 0.05f, 0f);
                    if (++NPC.ai[1] >= (hardmode ? 30f : 60f))
                    {
                        NPC.ai[1] = 0f;
                        NPC.ai[2] = Fall;
                        NPC.velocity = new Vector2(0f, hardmode ? 18f : 12f);
                        NPC.netUpdate = true;
                    }
                    break;
                case Fall:
                    NPC.noGravity = true;
                    NPC.velocity.X = 0f;
                    NPC.velocity.Y = Math.Max(NPC.velocity.Y, hardmode ? 18f : 12f);
                    // traverse les blocs tant qu'il est au-dessus du joueur
                    NPC.noTileCollide = NPC.Bottom.Y < target.Top.Y;
                    ++NPC.ai[1];
                    if ((!NPC.noTileCollide && NPC.collideY) || NPC.ai[1] > 180f)
                        Land();
                    break;
                case Closed:
                    NPC.velocity.X *= 0.8f;
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;
                    if (++NPC.ai[1] == 90f)
                        HellblastWall(target);
                    if (NPC.ai[1] >= 150f)
                    {
                        NPC.ai[1] = 0f;
                        NPC.ai[2] = Idle;
                        NPC.netUpdate = true;
                    }
                    break;
            }

            if (hardmode && ++NPC.ai[3] >= 180f)
            {
                NPC.ai[3] = 0f;
                if (Main.rand.NextBool())
                {
                    Vector2 from = target.Center - new Vector2(Main.rand.NextFloat(-160f, 160f), 640f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), from, new Vector2(0f, 9f), ModContent.ProjectileType<ClamitasGigablast>(), ProjDamage, 0f, Main.myPlayer, target.Center.Y);
                    SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/SCalSounds/BrimstoneBigShoot"), from);
                }
                else
                {
                    for (int dir = -1; dir <= 1; dir += 2)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(dir * 10f, 0f), ModContent.ProjectileType<ClamitasFireblast>(), ProjDamage, 0f, Main.myPlayer);
                    SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/SCalSounds/BrimstoneShoot"), NPC.Center);
                }
            }
        }

        private void Teleport(Vector2 position)
        {
            for (int i = 0; i < 30; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, -3f);
            NPC.position = position;
            NPC.velocity = Vector2.Zero;
            for (int i = 0; i < 30; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 3f);
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
        }

        private void Land()
        {
            NPC.velocity = Vector2.Zero;
            NPC.ai[1] = 0f;
            NPC.ai[2] = Idle;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(GiantClam.SlamSound, NPC.Center);
            int darts = Dv.Dv(8, 10, 12, 14);
            for (int i = 0; i < darts; i++)
            {
                // éventail vers le haut, d'un côté à l'autre
                float angle = MathHelper.Pi + MathHelper.Pi * (i + 0.5f) / darts;
                Vector2 velocity = angle.ToRotationVector2() * 4f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<BrimstoneBarrage>(), ProjDamage, 0f, Main.myPlayer, 0f, 0f, 10f);
            }
        }

        private void HellblastWall(Player target)
        {
            int side = Main.rand.NextBool() ? 1 : -1;
            int gap = Main.rand.Next(0, 8);
            for (int i = 0; i < 9; i++)
            {
                if (i == gap || i == gap + 1)
                    continue;
                Vector2 from = target.Center + new Vector2(side * 960f, (i - 4) * 64f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, new Vector2(-side * 9f, 0f), ModContent.ProjectileType<BrimstoneHellblast>(), ProjDamage, 0f, Main.myPlayer);
            }
            SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/SCalSounds/BrimstoneHellblastSound"), target.Center);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color color = NPC.GetAlpha(drawColor);
            Vector2 scale = Vector2.One;
            if (IsClosed)
            {
                color = color.MultiplyRGB(new Color(150, 130, 130));
                scale = new Vector2(1.02f, 0.92f);
            }
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, 4f), null, color, 0f,
                new Vector2(tex.Width / 2f, tex.Height), scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Brimstone Gigablast de Clamitas : tombe d'en haut et éclate en fléchettes vers le bas à la hauteur du joueur.</summary>
    public class ClamitasGigablast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/SCalBrimstoneGigablast";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.9f, 0f, 0f);
            // ai[0] = hauteur du joueur au tir
            if (Projectile.Center.Y >= Projectile.ai[0])
                Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/SCalSounds/BrimstoneGigablastImpact"), Projectile.Center);
            if (Main.myPlayer != Projectile.owner)
                return;
            for (int i = 0; i < 7; i++)
            {
                Vector2 velocity = new Vector2(0f, 5f).RotatedBy(MathHelper.ToRadians(-60f + 20f * i));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<BrimstoneBarrage>(), Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 12f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int h = tex.Height / Main.projFrames[Type];
            Rectangle frame = new(0, h * Projectile.frame, tex.Width, h);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Brimstone Fireblast de Clamitas : part à l'horizontale et éclate en fléchettes en fin de course.</summary>
    public class ClamitasFireblast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/SCalBrimstoneFireblast";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 5;

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.8f, 0f, 0f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/SCalSounds/BrimstoneFireblastImpact"), Projectile.Center);
            if (Main.myPlayer != Projectile.owner)
                return;
            for (int i = 0; i < 4; i++)
            {
                Vector2 velocity = new Vector2(0f, -4f).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<BrimstoneBarrage>(), Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 9f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int h = tex.Height / Main.projFrames[Type];
            Rectangle frame = new(0, h * Projectile.frame, tex.Width, h);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Clamity venu de Clamitas : seuls des Clams apparaissent autour du joueur tant qu'un Clamitas vit.</summary>
    public class ClamitasSpawns : GlobalNPC
    {
        public override void EditSpawnPool(System.Collections.Generic.IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Player.HasBuff(ModContent.BuffType<Clamity>()) || !NPC.AnyNPCs(ModContent.NPCType<Clamitas>()))
                return;
            pool.Clear();
            pool[ModContent.NPCType<Clam>()] = 1f;
        }
    }
}
