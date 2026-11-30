using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Carcinogen
{
    /// <summary>
    /// Wiki : Carcinogen.txt — boss Hardmode des Cavernes (route élémentaire). Tout le combat sous Blackout, sans vol et avec
    /// des armes un peu plus lentes. 1) le cœur se cache, souffle de la fumée et se repère au sifflement et à la lueur des
    /// cigarettes ; 2 s après avoir été touché, il s'enfonce dans le sol et réapparaît ailleurs ; 2) il appelle aussi des
    /// Possessed Armors, Wraiths et Ghosts ; 3) l'écran devient gris et ondule : 2 minutes pour le vaincre, sinon le joueur
    /// meurt. Expert : la fumée donne Cursed. Invocation : casser les murs des maisons souterraines des Cavernes (10 % par
    /// mur, plus avec l'armure en plomb). Choix : `docs/decisions.md`, lot du 30/11 (11).
    /// </summary>
    [AutoloadBossHead]
    public class Carcinogen : ModNPC
    {
        public const string TamingKey = "Carcinogen";
        public const int Phase3Limit = 2 * 60 * 60;

        private ref float Phase => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        /// <summary>Images avant de s'enfoncer (-1 : pas touché).</summary>
        private ref float SinkTimer => ref NPC.ai[2];
        private ref float Phase3Timer => ref NPC.ai[3];

        private Vector2 hideSpot;

        private Player Target => Main.player[NPC.target];

        public static int Alive => NPC.FindFirstNPC(ModContent.NPCType<Carcinogen>());

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<PearlAura>(), ModContent.BuffType<Buffs.ExoFreeze>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = NPC.height = 120;
            NPC.lifeMax = 100000;
            NPC.damage = 200;
            NPC.defense = 24;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 20) / 5;
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 0.2f;
            SinkTimer = -1f;
            if (!Main.dedServ)
                Music = MusicID.Eerie;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(100000, 125000, 175600, 175600) * balance);
            NPC.damage = Dv.Dv(200, 320, 440, 460);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Carcinogen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer) => writer.WriteVector2(hideSpot);

        public override void ReceiveExtraAI(BinaryReader reader) => hideSpot = reader.ReadVector2();

        private float Speed => (CalamityWorld.revenge ? 1.2f : 1f) * (CalamityWorld.death ? 1.1f : 1f);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y += 0.3f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            float share = NPC.life / (float)NPC.lifeMax;
            float newPhase = share > 2f / 3f ? 1f : share > 1f / 3f ? 2f : 3f;
            if (newPhase != Phase)
            {
                Phase = newPhase;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item28 with { Pitch = -0.4f }, NPC.Center);
            }
            if (hideSpot == Vector2.Zero)
                Relocate();
            Timer++;

            // Lueur des cigarettes et sifflement
            Lighting.AddLight(NPC.Center, 0.7f, 0.35f, 0.1f);
            if (Timer % 90 == 0)
                SoundEngine.PlaySound(SoundID.Item13 with { Volume = 0.6f, Pitch = -0.3f }, NPC.Center);
            Vector2 to = hideSpot - NPC.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * Math.Min(5f * Speed, to.Length() / 15f), 0.08f);

            // Touché : il s'enfonce 2 s plus tard (Death : moins souvent)
            if (SinkTimer > 0f && --SinkTimer <= 0f)
            {
                SinkTimer = -1f;
                if (!CalamityWorld.death || Main.rand.NextBool(2))
                    Relocate();
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (Timer % (int)(50 / Speed) == 0)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(3f, 3f), ModContent.ProjectileType<CarcinogenSmoke>(), 0, 0f, Main.myPlayer);
                if (Timer % (int)(100 / Speed) == 0)
                    for (int i = -1; i <= 1; i++)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(Target.Center).RotatedBy(0.25f * i) * 9f * Speed,
                            ModContent.ProjectileType<CarcinogenCigarette>(), Dv.ProjDamage(100, 150, 170, 200), 0f, Main.myPlayer);
                if (Phase >= 2f && Timer % 360 == 0)
                    SummonGhosts();
            }
            if (Phase >= 3f && ++Phase3Timer >= Phase3Limit)
            {
                // 2 minutes : le joueur meurt
                foreach (var player in Main.ActivePlayers)
                    if (player.whoAmI == Main.myPlayer && player.Distance(NPC.Center) < 4000f)
                        player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.Carcinogen.Death", player.name)), 9999, 0);
                Phase3Timer = 0f;
            }
        }

        /// <summary>S'enfonce dans le sol et ressort ailleurs, à 20-35 blocs du joueur, de préférence dans la roche.</summary>
        private void Relocate()
        {
            for (int i = 0; i < 25; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0f, 2f, 100, default, 1.6f);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Vector2 spot = Target.Center + Main.rand.NextVector2CircularEdge(450f, 350f);
            for (int i = 0; i < 20; i++)
            {
                Vector2 tryAt = Target.Center + Main.rand.NextVector2CircularEdge(Main.rand.NextFloat(320f, 560f), 350f);
                if (Collision.SolidCollision(tryAt - new Vector2(30f), 60, 60))
                {
                    spot = tryAt;
                    break;
                }
            }
            hideSpot = spot;
            NPC.Center = spot + new Vector2(0f, 200f);
            NPC.netUpdate = true;
        }

        private void SummonGhosts()
        {
            int[] types = { NPCID.PossessedArmor, NPCID.Wraith, NPCID.Ghost };
            for (int i = 0; i < 2; i++)
            {
                Vector2 at = Target.Center + Main.rand.NextVector2CircularEdge(500f, 300f);
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, types[Main.rand.Next(types.Length)]);
            }
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => Struck();

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => Struck();

        private void Struck()
        {
            if (SinkTimer < 0f)
                SinkTimer = 120f;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                CarcinogenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, hit.HitDirection * 2f, -2f, 100, default, 1.5f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, new Color(255, 160, 90), 0.25f), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    public class CarcinogenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedCarcinogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedCarcinogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        /// <summary>Phase 3 : écran gris foncé qui ondule légèrement ([technique] voile dessiné, pas de vrai shader).</summary>
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            int boss = Carcinogen.Alive;
            if (boss < 0 || Main.npc[boss].ai[0] < 3f)
                return;
            float wave = 0.25f + 0.05f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), new Color(60, 60, 60) * wave);
            int left = (Carcinogen.Phase3Limit - (int)Main.npc[boss].ai[3]) / 60;
            Utils.DrawBorderString(spriteBatch, $"{left / 60}:{left % 60:00}", new Vector2(Main.screenWidth / 2f, 80f), Color.LightGray, 1.3f, 0.5f);
        }
    }

    /// <summary>Joueur pendant le combat : Blackout, pas de vol, armes plus lentes ; Cursed dans la fumée (Expert).</summary>
    public class CarcinogenPlayer : ModPlayer
    {
        private bool InFight => Carcinogen.Alive >= 0 && Main.npc[Carcinogen.Alive].Distance(Player.Center) < 4000f;

        public override void PostUpdateEquips()
        {
            if (!InFight)
                return;
            Player.AddBuff(BuffID.Blackout, 2);
            Player.wingTimeMax = 0;
            Player.wingTime = 0;
            Player.rocketTimeMax = 0;
        }

        /// <summary>« UseTime of their held items increased by 2 » : 2 images de plus par utilisation.</summary>
        public override float UseSpeedMultiplier(Item item) =>
            InFight && item.useTime > 0 ? item.useTime / (float)(item.useTime + 2) : 1f;
    }

    /// <summary>Invocation : casser un mur de maison souterraine dans les Cavernes (10 %, 20 % avec l'armure en plomb).</summary>
    public class CarcinogenWalls : GlobalWall
    {
        public override void KillWall(int i, int j, int type, ref bool fail)
        {
            if (fail || Main.netMode == NetmodeID.MultiplayerClient || !Main.hardMode || Carcinogen.Alive >= 0)
                return;
            if (type != WallID.Planked && type != WallID.Wood)
                return;
            int closest = Player.FindClosest(new Vector2(i * 16, j * 16), 16, 16);
            if (closest < 0)
                return;
            Player player = Main.player[closest];
            if (!player.ZoneRockLayerHeight || player.Distance(new Vector2(i * 16, j * 16)) > 40 * 16f)
                return;
            bool lead = player.armor[0].type == ItemID.LeadHelmet && player.armor[1].type == ItemID.LeadChainmail && player.armor[2].type == ItemID.LeadGreaves;
            if (Main.rand.NextFloat() < (lead ? 0.2f : 0.1f))
                NPC.SpawnOnPlayer(closest, ModContent.NPCType<Carcinogen>());
        }
    }

    /// <summary>Fumée : nuage lent qui assombrit ; Cursed 2 s en Expert (sans dégâts).</summary>
    public class CarcinogenSmoke : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override bool CanHitPlayer(Player target)
        {
            if (Main.expertMode && target.Hitbox.Intersects(Projectile.Hitbox))
                target.AddBuff(BuffID.Cursed, 120);
            return false;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.98f;
            if (Main.rand.NextBool(2))
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, -0.3f, 150, new Color(90, 90, 90), 2f);
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Cigarette lancée : petite braise qui file vers le joueur, On Fire! 3 s.</summary>
    public class CarcinogenCigarette : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.1f);
            Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 0, default, 1.3f).noGravity = true;
            Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.6f, DustID.Smoke, Vector2.Zero, 120, default, 1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 180);
    }
}
