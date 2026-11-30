using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Phytogen
{
    /// <summary>
    /// Wiki : Phytogen.txt — boss Hardmode de la Jungle souterraine (route élémentaire). Neutre envers le joueur (il chasse les
    /// ennemis de la peste) tant qu'il n'est pas touché. 1) enraciné par des bras de lianes accrochés aux blocs : il faut frapper
    /// les racines ; pétales et brume (plus d'ennemis de la Jungle), boules de sève (Oozed 5 s, Poisoned) ; 2) libre, il
    /// poursuit le joueur derrière un bouclier à briser (le frapper fait venir Derplings et Jungle Bats ; frapper le cœur :
    /// plus de sève) ; 3) bouclier plus fin, il creuse le sol comme un Giant Worm ; 4) le bouclier forme une arène autour du
    /// joueur et de lui, il reste enterré et se soigne entouré d'abeilles. Furieux à la surface ; toutes les 20 s à la surface,
    /// 0,1 % de chances que Yharon l'avale. Choix : `docs/decisions.md`, lot du 30/11 (12).
    /// </summary>
    [AutoloadBossHead]
    public class Phytogen : ModNPC
    {
        public const string TamingKey = "Phytogen";
        public const int RootCount = 4;
        public const float ArenaRadius = 30 * 16f;

        private ref float Phase => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        /// <summary>1 tant que le joueur ne l'a pas touché (neutre).</summary>
        private ref float Calm => ref NPC.ai[2];

        private int shield;
        private Vector2 arenaCenter;

        private Player Target => Main.player[NPC.target];

        public static int Alive => NPC.FindFirstNPC(ModContent.NPCType<Phytogen>());

        public int ShieldMax => NPC.lifeMax / 6;

        public bool Enraged => Target.ZoneOverworldHeight || Target.ZoneSkyHeight;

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
            NPC.width = NPC.height = 130;
            NPC.lifeMax = 50000;
            NPC.damage = 100;
            NPC.defense = 24;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 20) / 5;
            NPC.npcSlots = 10f;
            NPC.ai[2] = 1f;
            if (!Main.dedServ)
                Music = MusicID.JungleUnderground;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(50000, 60000, 65600, 65600) * balance);
            NPC.damage = Dv.Dv(100, 120, 140, 160);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundJungle,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Phytogen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(shield);
            writer.WriteVector2(arenaCenter);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            shield = reader.ReadInt32();
            arenaCenter = reader.ReadVector2();
        }

        private float Speed => (CalamityWorld.revenge ? 1.15f : 1f) * (Enraged ? 2f : 1f);

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            Phase = 1f;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < RootCount; i++)
            {
                int root = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<PhytogenRoot>(), NPC.whoAmI, NPC.whoAmI, i);
                Main.npc[root].realLife = NPC.whoAmI;
            }
        }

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
            Lighting.AddLight(NPC.Center, 0.3f, 0.7f, 0.2f);
            Timer++;
            float share = NPC.life / (float)NPC.lifeMax;
            float newPhase = share > 0.75f ? 1f : share > 0.5f ? 2f : share > 0.25f ? 3f : 4f;
            // Phase 1 : tant qu'une racine tient
            bool rooted = Main.npc.Any(n => n.active && n.type == ModContent.NPCType<PhytogenRoot>() && n.ai[0] == NPC.whoAmI);
            if (Phase == 1f && rooted && newPhase > 1f)
                newPhase = 1f;
            if (newPhase != Phase)
            {
                if (newPhase == 2f && Phase == 1f)
                    shield = ShieldMax;
                if (newPhase == 4f)
                    arenaCenter = (NPC.Center + Target.Center) / 2f;
                Phase = newPhase;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item76, NPC.Center);
            }
            NPC.dontTakeDamage = Phase == 1f && rooted;

            // Neutre : il chasse les ennemis de la peste
            if (Calm == 1f)
            {
                HuntPlague();
                return;
            }

            switch ((int)Phase)
            {
                case 1:
                    NPC.velocity *= 0.9f;
                    Petals();
                    if (Timer % (int)(110 / Speed) == 0)
                        Sap(3);
                    break;
                case 2:
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(Target.Center) * 5f * Speed, 0.04f);
                    if (Timer % (int)(140 / Speed) == 0)
                        Sap(3);
                    break;
                case 3:
                    Burrow(10f);
                    if (Timer % (int)(160 / Speed) == 0)
                        Sap(4);
                    break;
                default:
                    Burrow(4f);
                    Arena();
                    // Enterré, il se soigne entouré d'abeilles ([choix] 0,4 % de sa vie par seconde)
                    if (Collision.SolidCollision(NPC.position, NPC.width, NPC.height) && Timer % 60 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int heal = NPC.lifeMax / 250;
                        NPC.life = Math.Min(NPC.lifeMax, NPC.life + heal);
                        NPC.HealEffect(heal);
                        NPC.netUpdate = true;
                    }
                    if (Timer % (int)(50 / Speed) == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(5f, 5f), ModContent.ProjectileType<PhytogenBee>(),
                            Dv.ProjDamage(30, 60, 90, 120), 0f, Main.myPlayer);
                    break;
            }
            if (CalamityWorld.death && Timer % 600 == 0)
            {
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.JungleGrass, 0f, 0f, 0, default, 1.5f);
                NPC.Center = Target.Center + Main.rand.NextVector2CircularEdge(420f, 300f);
                NPC.netUpdate = true;
            }
            YharonSnack();
        }

        /// <summary>Neutre : file vers l'ennemi de la peste le plus proche et le dévore au contact.</summary>
        private void HuntPlague()
        {
            NPC prey = Main.npc.Where(n => n.active && PhytogenSpawn.IsPlague(n.type) && n.Distance(NPC.Center) < 1600f)
                .OrderBy(n => n.Distance(NPC.Center)).FirstOrDefault();
            if (prey == null)
            {
                NPC.velocity *= 0.95f;
                return;
            }
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(prey.Center) * 6f, 0.05f);
            if (NPC.Hitbox.Intersects(prey.Hitbox) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                prey.StrikeInstantKill();
                TamingSystem.AddProgress(TamingKey, 1f);
            }
        }

        private void Petals()
        {
            for (int i = 0; i < 2; i++)
            {
                float angle = Timer * 0.04f + MathHelper.Pi * i;
                Dust.NewDustPerfect(NPC.Center + angle.ToRotationVector2() * 110f, DustID.PinkTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
            }
        }

        private void Sap(int count)
        {
            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < count; i++)
            {
                Vector2 dir = NPC.DirectionTo(Target.Center).RotatedBy(MathHelper.ToRadians(-15f + 30f * i / Math.Max(1, count - 1)));
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, dir * 9f * Speed, ModContent.ProjectileType<PhytogenSap>(),
                    Dv.ProjDamage(50, 80, 90, 180), 0f, Main.myPlayer);
            }
        }

        /// <summary>Comme un Giant Worm : vite dans la terre, retombe hors de la terre.</summary>
        private void Burrow(float speed)
        {
            bool inside = Collision.SolidCollision(NPC.position, NPC.width, NPC.height);
            if (inside)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(Target.Center) * speed * Speed, 0.06f);
                if (Main.rand.NextBool(3))
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Mud, 0f, 0f, 0, default, 1.2f);
            }
            else
            {
                NPC.velocity.X *= 0.99f;
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.25f, 12f);
            }
        }

        /// <summary>Phase 4 : l'arène de bouclier ; le joueur qui en sort est repoussé et blessé.</summary>
        private void Arena()
        {
            for (int i = 0; i < 6; i++)
            {
                float angle = Timer * 0.01f + MathHelper.TwoPi * i / 6f;
                Dust.NewDustPerfect(arenaCenter + angle.ToRotationVector2() * ArenaRadius, DustID.JungleSpore, Vector2.Zero, 0, default, 1.4f).noGravity = true;
            }
            foreach (var player in Main.ActivePlayers)
            {
                if (player.whoAmI != Main.myPlayer || player.Distance(arenaCenter) < ArenaRadius)
                    continue;
                player.velocity = player.DirectionTo(arenaCenter) * 10f;
                player.Hurt(Terraria.DataStructures.PlayerDeathReason.ByNPC(NPC.whoAmI), Dv.Dv(200, 400, 600, 800) / (Main.expertMode ? 2 : 1), 0);
            }
        }

        /// <summary>À la surface, toutes les 20 s : 0,1 % de chances que Yharon l'avale (fin du combat, sans butin).</summary>
        private void YharonSnack()
        {
            if (!Enraged || Timer % 1200 != 0 || Main.netMode == NetmodeID.MultiplayerClient || !Main.rand.NextBool(1000))
                return;
            ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.Phytogen.Eaten"), new Color(255, 140, 50));
            NPC.active = false;
            NPC.netUpdate = true;
        }

        /// <summary>Bouclier (phases 2 et 3) : les dégâts vont au bouclier ; le frapper fait venir Derplings et Jungle Bats.</summary>
        private void HitShield(int damage)
        {
            if (Phase < 2f || Phase > 3f || shield <= 0)
                return;
            NPC.life = Math.Min(NPC.lifeMax, NPC.life + damage);
            shield -= Phase == 3f ? damage * 2 : damage;
            if (Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(12))
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, Main.rand.NextBool() ? NPCID.Derpling : NPCID.JungleBat);
            if (shield <= 0)
                SoundEngine.PlaySound(SoundID.Shatter, NPC.Center);
            NPC.netUpdate = true;
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => OnStruck(damageDone);

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => OnStruck(damageDone);

        public void OnStruck(int damageDone)
        {
            Calm = 0f;
            if (shield > 0 && Phase is 2f or 3f)
                HitShield(damageDone);
            else if (Phase == 2f && Main.rand.NextBool(4))
                Sap(2);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Poisoned, 20 * 60);
            if (Main.expertMode)
            {
                target.AddBuff(BuffID.Venom, 180);
                target.AddBuff(ModContent.BuffType<ArmorCrunch>(), 180);
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Calm == 0f;

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                PhytogenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, shield > 0 ? DustID.Grass : DustID.JungleGrass, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            if (shield > 0 && Phase is 2f or 3f)
            {
                float alpha = Phase == 3f ? 0.35f : 0.6f;
                spriteBatch.Draw(TextureAssets.Projectile[ProjectileID.Bubble].Value, NPC.Center - screenPos, null, new Color(90, 200, 90) * alpha, 0f,
                    TextureAssets.Projectile[ProjectileID.Bubble].Size() / 2f, NPC.width * 1.6f / TextureAssets.Projectile[ProjectileID.Bubble].Width(), SpriteEffects.None, 0f);
            }
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, drawColor, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    public class PhytogenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedPhytogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedPhytogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// Racine de Phytogen (phase 1) : bras de liane accroché au bloc le plus proche dans sa direction ; ses dégâts vont à
    /// Phytogen (même vie) ; contact : dégâts des lianes. ai[0] = Phytogen, ai[1] = numéro de la racine.
    /// </summary>
    public class PhytogenRoot : ModNPC
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.VilethornBase;

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 34;
            NPC.lifeMax = 50000;
            NPC.damage = 50;
            NPC.defense = 10;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = Dv.Dv(50, 80, 90, 180);

        public override void AI()
        {
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (!boss.active || boss.type != ModContent.NPCType<Phytogen>() || boss.ai[0] != 1f)
            {
                NPC.active = false;
                return;
            }
            // Accroché : le premier bloc solide dans sa direction, à 25 blocs au plus
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                Vector2 dir = (MathHelper.TwoPi * NPC.ai[1] / Phytogen.RootCount + MathHelper.PiOver4).ToRotationVector2();
                Vector2 at = boss.Center;
                for (int step = 0; step < 25; step++)
                {
                    at += dir * 16f;
                    if (WorldGen.SolidTile((int)(at.X / 16f), (int)(at.Y / 16f)))
                        break;
                }
                NPC.localAI[1] = at.X;
                NPC.localAI[2] = at.Y;
            }
            NPC.Center = Vector2.Lerp(boss.Center, new Vector2(NPC.localAI[1], NPC.localAI[2]), 0.85f);
            // Une racine perd sa prise sous 75 % de la vie du boss : à 4 racines, elles lâchent une à une
            if (boss.life < boss.lifeMax * (0.75f + 0.05f * NPC.ai[1]) && boss.life < boss.lifeMax * 0.95f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.active = false;
                NPC.netUpdate = true;
            }
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => Struck();

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => Struck();

        private void Struck()
        {
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (boss.active && boss.ModNPC is Phytogen)
                boss.ai[2] = 0f;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPC boss = Main.npc[(int)NPC.ai[0]];
            Texture2D vine = TextureAssets.Npc[Type].Value;
            Vector2 from = boss.Center, to = NPC.Center;
            float rotation = (to - from).ToRotation() + MathHelper.PiOver2;
            int links = (int)(Vector2.Distance(from, to) / vine.Height);
            for (int i = 0; i <= links; i++)
            {
                Vector2 at = Vector2.Lerp(from, to, i / (float)Math.Max(1, links));
                spriteBatch.Draw(vine, at - screenPos, null, Lighting.GetColor(at.ToTileCoordinates()), rotation, vine.Size() / 2f, 1f, SpriteEffects.None, 0f);
            }
            return false;
        }
    }

    /// <summary>Invocation : secouer un arbre de la Jungle souterraine, ou trois ennemis de la peste à l'écran.</summary>
    public class PhytogenSpawn : GlobalTile
    {
        private static HashSet<int> plague;

        public static bool IsPlague(int type)
        {
            plague ??= new HashSet<int>(ModContent.GetContent<ModNPC>().Where(n => n.GetType().Namespace == "CalamityMod.NPCs.PlagueEnemies").Select(n => n.Type));
            return plague.Contains(type);
        }

        /// <summary>[choix] « shaking trees » : chaque coup de hache sur un arbre de la Jungle souterraine, 2 %.</summary>
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail || type != TileID.Trees || !Main.hardMode || Main.netMode == NetmodeID.MultiplayerClient || Phytogen.Alive >= 0)
                return;
            int closest = Player.FindClosest(new Vector2(i * 16, j * 16), 16, 16);
            if (closest < 0 || !Main.player[closest].ZoneJungle || !Main.player[closest].ZoneDirtLayerHeight && !Main.player[closest].ZoneRockLayerHeight)
                return;
            if (Main.rand.NextBool(50))
                NPC.SpawnOnPlayer(closest, ModContent.NPCType<Phytogen>());
        }

        public override void Unload() => plague = null;
    }

    /// <summary>Apparition naturelle : 3 ennemis de la peste à l'écran dans la Jungle ([choix] une chance sur 6 toutes les 5 s).</summary>
    public class PhytogenNaturalSpawn : ModSystem
    {
        public override void PostUpdateWorld()
        {
            if (!Main.hardMode || Main.GameUpdateCount % 300 != 0 || Phytogen.Alive >= 0 || !Main.rand.NextBool(6))
                return;
            foreach (var player in Main.ActivePlayers)
            {
                if (!player.ZoneJungle)
                    continue;
                int count = Main.npc.Count(n => n.active && PhytogenSpawn.IsPlague(n.type) && Math.Abs(n.Center.X - player.Center.X) < 1000f
                    && Math.Abs(n.Center.Y - player.Center.Y) < 600f);
                if (count >= 3)
                {
                    NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Phytogen>());
                    return;
                }
            }
        }
    }

    /// <summary>Phase 1 : brume des pétales, plus d'ennemis de la Jungle.</summary>
    public class PhytogenMist : GlobalNPC
    {
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            int boss = Phytogen.Alive;
            if (boss < 0 || Main.npc[boss].ai[0] != 1f || !player.ZoneJungle)
                return;
            spawnRate = (int)(spawnRate * 0.3f);
            maxSpawns = (int)(maxSpawns * 2f);
        }
    }

    /// <summary>Boule de sève : Oozed 5 s et Poisoned (Expert : Venom et Armor Crunch).</summary>
    public class PhytogenSap : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
            Projectile.scale = 0.8f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.08f, 10f);
            if (Main.rand.NextBool(3))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Honey);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 160, 60, 200);

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Oozed (nom de BuffID.OgreSpit dans Terraria)
            target.AddBuff(BuffID.OgreSpit, 300);
            target.AddBuff(BuffID.Poisoned, 300);
            if (Main.expertMode)
            {
                target.AddBuff(BuffID.Venom, 180);
                target.AddBuff(ModContent.BuffType<ArmorCrunch>(), 180);
            }
        }
    }

    /// <summary>Abeille de Phytogen (phase 4) : vole vers le joueur.</summary>
    public class PhytogenBee : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bee;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Player target = Main.player[Player.FindClosest(Projectile.position, 10, 10)];
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 7f, 0.04f);
            Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 3;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Poisoned, 180);
    }
}
