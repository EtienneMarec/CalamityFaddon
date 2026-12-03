using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Profusion
{
    /// <summary>
    /// Wiki : Profusion_ the Viral God.txt — boss Godseeker (après The Starborn Moth, avant The Devourer of Gods), appelé par
    /// l'Oddest Mushroom dans un biome de champignons lumineux. 777 000 / 888 360 / 1 300 000 PV, 40 défense, 25 % DR, pas de
    /// dégâts de contact, Spore Soul 200 / 300 / 400 / 1000 ; immunisé à Confused, Poisoned, Venom. Pendant le combat : effet
    /// de l'Odd Mushroom sans le bonus de dégâts, moitié du temps de vol (plus du tout en phase 2), pas de monture.
    /// Phase 1 : Virulent Assault (salves de champignons verts d'en haut, Plague), Shroom Tree Thorns (au-dessus du joueur
    /// puis s'écrase : piliers d'arbres-champignons épineux qui tirent de leur bulbe), Mycelian Stalactite (stalactites qui
    /// tombent et éclatent en spores), Agaric Laser (rayon rouge qui suit le joueur et laisse des champignons rouges ; plus
    /// lent en phase 2 sauf en Death), charges annoncées 2 / 3 fois (dégâts à la défense). Phase 2 à 50 % (65 % en
    /// Revengeance) : plateformes dans l'espace libre, sol couvert de pics ; Corrupted Blossom (fleur qui tire des graines
    /// en cercle 5 / 7 / 9 s, Moon Burnt = Nightwither), Mushroom Bomb Volley (4 / 5 champignons explosifs qui suivent).
    /// Expert : charges plus rapides et plus longues, fleurs plus rapides. Revengeance : second laser, Myocordical Wheel (roue
    /// qui rebondit 8 fois en lâchant des spores ; en Death, des fleurs à chaque rebond), Psychedelic Nuke (au-dessus d'une
    /// plateforme : seule celle-ci protège ; puis onde de choc). Butin de la page (WikiLoot).
    /// [choix] Rythme et vitesses (constantes et commentaires) ; tous les projectiles font les dégâts de Spore Soul (la nuke :
    /// le double, les pics du sol : la moitié) ; plateformes : de vraies plateformes Mushroom retirées à la fin du combat ;
    /// 50 pièces de platine (« {{pc|50}} ») ; musique Boss 2 de Terraria (Trivia : « Suliman »).
    /// Taming [choix, à valider] (absent de la page Taming) : « god of fungal beings » : il absorbe les Glowing Mushrooms
    /// posés au sol à moins de 10 blocs de lui ; 50 au total (30 en Calamity++).
    /// </summary>
    [AutoloadBossHead]
    public class Profusion : ModNPC
    {
        public const string TamingKey = "Profusion, the Viral God";

        private enum State { Virulent, Thorns, Stalactites, Laser, Charge, Blossom, Bombs, Wheel, Nuke }

        private static readonly State[] Phase1Order = { State.Virulent, State.Thorns, State.Stalactites, State.Laser, State.Charge };
        private static readonly State[] Phase2Order =
            { State.Virulent, State.Blossom, State.Thorns, State.Bombs, State.Stalactites, State.Laser, State.Charge, State.Wheel, State.Nuke };

        private State state;
        private int timer, step, orderIndex;
        private Vector2 aim;
        private int contactDamage;
        public bool Phase2;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        public static int ShotDamage => Dv.ProjDamage(200, 300, 400, 1000);

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Venom] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 150;
            NPC.height = 150;
            NPC.lifeMax = 777000;
            NPC.damage = 0;
            NPC.defense = 40;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath24;
            NPC.value = Item.buyPrice(platinum: 50);
            NPC.npcSlots = 15f;
            NPC.Calamity().DR = 0.25f;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(777000, 888360, 1300000, 1300000) * balance);
            contactDamage = Dv.Dv(200, 300, 400, 1000);
            NPC.damage = 0;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Profusion.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(step);
            writer.Write(orderIndex);
            writer.WriteVector2(aim);
            writer.Write(Phase2);
            writer.Write(contactDamage);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            step = reader.ReadInt32();
            orderIndex = reader.ReadInt32();
            aim = reader.ReadVector2();
            Phase2 = reader.ReadBoolean();
            contactDamage = reader.ReadInt32();
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 8)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
            }
        }

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if (Target.dead || !Target.active)
                {
                    NPC.velocity.Y -= 0.4f;
                    NPC.EncourageDespawn(10);
                    if (NPC.timeLeft <= 10)
                        ProfusionPlatforms.Clear();
                    return;
                }
            }
            Player p = Target;
            Lighting.AddLight(NPC.Center, 0.2f, 0.3f, 0.9f);
            NPC.damage = state == State.Charge && step % 3 == 1 ? contactDamage : 0;
            NPC.Calamity().canBreakPlayerDefense = state == State.Charge;

            float threshold = CalamityWorld.revenge ? 0.65f : 0.5f;
            if (!Phase2 && NPC.life < NPC.lifeMax * threshold)
            {
                Phase2 = true;
                orderIndex = 0;
                Next(Phase2Order[0]);
                SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.Center);
                for (int i = 0; i < 60; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, 0f, 0f, 0, default, 2f);
                if (Server)
                    ProfusionPlatforms.Build(p.Center);
            }
            if (Server)
                AbsorbMushrooms();

            timer++;
            switch (state)
            {
                case State.Virulent: Virulent(p); break;
                case State.Thorns: Thorns(p); break;
                case State.Stalactites: Stalactites(p); break;
                case State.Laser: Laser(p); break;
                case State.Charge: Charge(p); break;
                case State.Blossom: Blossom(p); break;
                case State.Bombs: Bombs(p); break;
                case State.Wheel: Wheel(p); break;
                case State.Nuke: Nuke(p); break;
            }
        }

        private void Next()
        {
            State[] order = Phase2 ? Phase2Order : Phase1Order;
            do
                orderIndex = (orderIndex + 1) % order.Length;
            while ((order[orderIndex] == State.Wheel || order[orderIndex] == State.Nuke) && !CalamityWorld.revenge);
            Next(order[orderIndex]);
        }

        private void Next(State s)
        {
            state = s;
            timer = step = 0;
            NPC.netUpdate = true;
        }

        private void Hover(Player p, Vector2 offset, float speed = 0.06f)
        {
            Vector2 spot = p.Center + offset;
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * speed, 0.15f);
        }

        private void Shoot(Vector2 from, Vector2 velocity, int type, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f, int damage = -1)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, type, damage < 0 ? ShotDamage : damage, 0f, Main.myPlayer, ai0, ai1, ai2);
        }

        // Virulent Assault : au-dessus du joueur, 4 salves de 5 champignons verts (Plague)
        private void Virulent(Player p)
        {
            Hover(p, new Vector2(0f, -360f));
            if (timer % 35 == 20)
            {
                SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                Vector2 dir = NPC.DirectionTo(p.Center);
                for (int i = -2; i <= 2; i++)
                    Shoot(NPC.Center, dir.RotatedBy(i * 0.16f) * 11f, ModContent.ProjectileType<ProfusionShot>());
            }
            if (timer >= 35 * 4 + 20)
                Next();
        }

        // Shroom Tree Thorns : se place au-dessus du joueur, s'écrase, piliers épineux de part et d'autre
        private void Thorns(Player p)
        {
            if (step == 0)
            {
                Hover(p, new Vector2(0f, -420f), 0.1f);
                if (timer >= 50)
                {
                    step = 1;
                    timer = 0;
                    aim = new Vector2(NPC.Center.X, ProfusionUtils.GroundBelow(NPC.Center, 80) - NPC.height / 2f);
                    NPC.velocity = new Vector2(0f, 4f);
                }
                return;
            }
            if (step == 1)
            {
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 1.2f, 28f);
                NPC.velocity.X = 0f;
                if (NPC.Center.Y >= aim.Y || timer > 60)
                {
                    step = 2;
                    timer = 0;
                    NPC.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.Item42, NPC.Center);
                    Collision.HitTiles(NPC.BottomLeft, Vector2.UnitY * 8f, NPC.width, 16);
                    for (int i = 1; i <= 4; i++)
                        foreach (int side in new[] { -1, 1 })
                        {
                            float x = NPC.Center.X + side * (i * 14 * 16f - 6 * 16f);
                            float ground = ProfusionUtils.GroundBelow(new Vector2(x, NPC.Center.Y - 20 * 16f), 60);
                            Shoot(new Vector2(x, ground), Vector2.Zero, ModContent.ProjectileType<ProfusionThorn>(), Main.rand.NextFloat(14f, 20f) * 16f, i * 6);
                        }
                }
                return;
            }
            NPC.velocity *= 0.9f;
            if (timer >= 90)
                Next();
        }

        // Mycelian Stalactite : 7 stalactites au-dessus du joueur, lâchées une à une
        private void Stalactites(Player p)
        {
            Hover(p, new Vector2(-300f * Math.Sign(p.Center.X - NPC.Center.X + 0.1f), -300f));
            if (timer == 20)
            {
                SoundEngine.PlaySound(SoundID.Item42, NPC.Center);
                for (int i = 0; i < 7; i++)
                    Shoot(p.Center + new Vector2((i - 3) * 150f, -520f + Main.rand.NextFloat(-40f, 40f)), Vector2.Zero,
                        ModContent.ProjectileType<ProfusionStalactite>(), 50 + i * 12);
            }
            if (timer >= 200)
                Next();
        }

        // Agaric Laser : 1 s d'alerte puis rayon qui tourne vers le joueur (deux de suite en Revengeance)
        private void Laser(Player p)
        {
            Hover(p, new Vector2(Math.Sign(NPC.Center.X - p.Center.X + 0.1f) * 420f, -200f), 0.04f);
            int lasers = CalamityWorld.revenge ? 2 : 1;
            int each = ProfusionLaser.Warning + ProfusionLaser.Firing + 20;
            if (timer % each == 1 && timer / each < lasers)
            {
                float turn = Phase2 && !CalamityWorld.death ? 0.012f : 0.024f;
                Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<ProfusionLaser>(), NPC.whoAmI, NPC.AngleTo(p.Center), turn);
            }
            if (timer >= each * lasers)
                Next();
        }

        // Charge : trait vers la position prévue du joueur, 2 / 3 ruées
        private void Charge(Player p)
        {
            int charges = Main.expertMode ? 3 : 2;
            int dash = Main.expertMode ? 45 : 35;
            float speed = Main.expertMode ? 32f : 26f;
            switch (step % 3)
            {
                case 0: // alerte
                    NPC.velocity *= 0.85f;
                    aim = p.Center + p.velocity * 20f;
                    if (timer >= 30)
                    {
                        step++;
                        timer = 0;
                        NPC.velocity = NPC.DirectionTo(aim) * speed;
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                        NPC.netUpdate = true;
                    }
                    break;
                case 1: // ruée
                    if (timer >= dash)
                    {
                        step++;
                        timer = 0;
                    }
                    break;
                default: // freinage
                    NPC.velocity *= 0.85f;
                    if (timer >= 15)
                    {
                        step++;
                        timer = 0;
                        if (step >= charges * 3)
                            Next();
                    }
                    break;
            }
        }

        // Corrupted Blossom : deux fleurs près du joueur
        private void Blossom(Player p)
        {
            Hover(p, new Vector2(0f, -380f));
            if (timer == 20)
                for (int i = -1; i <= 1; i += 2)
                    Shoot(p.Center + new Vector2(i * 260f, -120f), Vector2.Zero, ModContent.ProjectileType<ProfusionBlossom>());
            if (timer >= 120)
                Next();
        }

        // Mushroom Bomb Volley : 4 / 5 champignons explosifs qui suivent le joueur
        private void Bombs(Player p)
        {
            Hover(p, new Vector2(0f, -340f));
            if (timer == 20)
            {
                int n = CalamityWorld.revenge ? 5 : 4;
                SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                for (int i = 0; i < n; i++)
                    Shoot(NPC.Center, (MathHelper.TwoPi * i / n).ToRotationVector2() * 8f, ModContent.ProjectileType<ProfusionBomb>());
            }
            if (timer >= 200)
                Next();
        }

        // Myocordical Wheel (Revengeance) : roue qui rebondit 8 fois
        private void Wheel(Player p)
        {
            Hover(p, new Vector2(0f, -340f));
            if (timer == 25)
                Shoot(NPC.Center, NPC.DirectionTo(p.Center) * 12f, ModContent.ProjectileType<ProfusionWheel>(), CalamityWorld.death ? 1f : 0f);
            if (timer >= 160)
                Next();
        }

        // Psychedelic Nuke (Revengeance) : au-dessus d'une plateforme, nuke ; seule cette plateforme protège ; onde de choc
        private void Nuke(Player p)
        {
            if (step == 0)
            {
                if (!ProfusionPlatforms.TryPick(out Point plat))
                {
                    Next();
                    return;
                }
                aim = new Vector2(plat.X * 16 + ProfusionPlatforms.Width * 8, plat.Y * 16 - 110f);
                step = 1;
                NPC.netUpdate = true;
            }
            if (step == 1)
            {
                NPC.velocity = (aim - NPC.Center) * 0.12f;
                if (timer == 40)
                    Shoot(NPC.Center - new Vector2(0f, 160f), Vector2.Zero, ModContent.ProjectileType<ProfusionNuke>(), aim.X, aim.Y + 110f, 0f, ShotDamage * 2);
                if (timer >= 40 + ProfusionNuke.Fuse + 5)
                {
                    step = 2;
                    timer = 0;
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                    Player me = Main.LocalPlayer;
                    if (me.active && !me.dead && me.Distance(NPC.Center) < 1600f)
                        me.velocity += me.DirectionFrom(NPC.Center) * 14f;
                }
                return;
            }
            NPC.velocity *= 0.9f;
            if (timer >= 40)
                Next();
        }

        /// <summary>Taming : Glowing Mushrooms au sol à moins de 10 blocs, absorbés.</summary>
        private void AbsorbMushrooms()
        {
            if (Main.GameUpdateCount % 10 != 0)
                return;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (!item.active || item.type != ItemID.GlowingMushroom || item.Distance(NPC.Center) > 10 * 16f)
                    continue;
                TamingSystem.AddProgress(TamingKey, item.stack);
                for (int d = 0; d < 8; d++)
                    Dust.NewDust(item.position, item.width, item.height, DustID.GlowingMushroom);
                item.TurnToAir();
                item.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
            }
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (state != State.Charge)
                modifiers.Cancel();
        }

        public override void OnKill()
        {
            ProfusionPlatforms.Clear();
            if (!TamingSystem.TamingNow)
                ProfusionSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 80 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            if (state == State.Charge)
                for (int i = 1; i <= 4; i++)
                    spriteBatch.Draw(tex, NPC.Center - NPC.velocity * i * 1.5f - screenPos, NPC.frame, drawColor * (0.4f - i * 0.08f), 0f, origin, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.4f)), 0f, origin, 1f, SpriteEffects.None, 0f);
            // Alerte de la charge
            if (state == State.Charge && step % 3 == 0)
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, NPC.Center - screenPos, new Rectangle(0, 0, 1, 1), new Color(80, 120, 255, 0) * 0.6f,
                    (aim - NPC.Center).ToRotation(), new Vector2(0f, 0.5f), new Vector2(NPC.Distance(aim), 4f), SpriteEffects.None);
            if (Phase2)
                ProfusionUtils.DrawFloorSpikes(NPC);
            return false;
        }
    }

    public static class ProfusionUtils
    {
        /// <summary>Hauteur (en px) du premier sol plein sous un point, au plus <paramref name="maxTiles"/> blocs plus bas.</summary>
        public static float GroundBelow(Vector2 from, int maxTiles)
        {
            int x = (int)(from.X / 16f), y = (int)(from.Y / 16f);
            for (int i = 0; i < maxTiles; i++, y++)
                if (WorldGen.InWorld(x, y, 2) && WorldGen.SolidTile(x, y))
                    return y * 16f;
            return y * 16f;
        }

        /// <summary>Sol plein (pas une plateforme) sous les pieds du joueur.</summary>
        public static bool OnSpikyFloor(Player p)
        {
            if (p.velocity.Y != 0f)
                return false;
            int y = (int)((p.Bottom.Y + 4f) / 16f);
            for (int x = (int)(p.position.X / 16f); x <= (int)((p.position.X + p.width) / 16f); x++)
                if (WorldGen.InWorld(x, y, 2) && WorldGen.SolidTile(x, y) && !Main.tileSolidTop[Main.tile[x, y].TileType])
                    return true;
            return false;
        }

        /// <summary>Pics de champignon dessinés sur le sol autour du joueur local (phase 2).</summary>
        public static void DrawFloorSpikes(NPC boss)
        {
            Player me = Main.LocalPlayer;
            if (me.Distance(boss.Center) > 3000f)
                return;
            Texture2D tip = TextureAssets.Projectile[ProjectileID.VilethornTip].Value;
            int left = (int)(Main.screenPosition.X / 16f), right = left + Main.screenWidth / 16 + 1;
            int top = (int)(Main.screenPosition.Y / 16f);
            for (int x = left; x <= right; x++)
            {
                for (int y = top; y < top + Main.screenHeight / 16 + 1; y++)
                {
                    if (!WorldGen.InWorld(x, y, 2) || !WorldGen.SolidTile(x, y) || Main.tileSolidTop[Main.tile[x, y].TileType] || WorldGen.SolidTile(x, y - 1))
                        continue;
                    Vector2 at = new Vector2(x * 16 + 8, y * 16) - Main.screenPosition;
                    Main.EntitySpriteDraw(tip, at, null, Lighting.GetColor(x, y - 1).MultiplyRGB(new Color(120, 150, 255)), 0f,
                        new Vector2(tip.Width / 2f, tip.Height), 0.6f, SpriteEffects.None);
                }
            }
        }
    }

    /// <summary>
    /// Effets du combat sur les joueurs : Odd Mushroom (visuel), vol réduit de moitié puis supprimé en phase 2, pas de
    /// monture ; pics du sol en phase 2 (moitié des dégâts de Spore Soul, toutes les 30 images).
    /// </summary>
    public class ProfusionPlayer : ModPlayer
    {
        private int spikeCooldown;

        private static NPC Boss()
        {
            int type = ModContent.NPCType<Profusion>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type)
                    return n;
            return null;
        }

        public override void PostUpdateEquips()
        {
            NPC boss = Boss();
            if (boss == null || Player.Distance(boss.Center) > 5000f)
                return;
            Player.Calamity().trippy = true;
            bool phase2 = boss.ModNPC is Profusion { Phase2: true };
            if (phase2)
            {
                Player.wingTimeMax = 0;
                Player.wingTime = 0f;
            }
            else
            {
                Player.wingTimeMax /= 2;
                Player.wingTime = Math.Min(Player.wingTime, Player.wingTimeMax);
            }
            if (Player.mount.Active)
                Player.mount.Dismount(Player);
        }

        public override void PostUpdate()
        {
            if (spikeCooldown > 0)
                spikeCooldown--;
            if (Player.whoAmI != Main.myPlayer || Player.dead || spikeCooldown > 0)
                return;
            NPC boss = Boss();
            if (boss?.ModNPC is not Profusion { Phase2: true } || Player.Distance(boss.Center) > 3000f || !ProfusionUtils.OnSpikyFloor(Player))
                return;
            spikeCooldown = 30;
            Player.Hurt(PlayerDeathReason.ByNPC(boss.whoAmI), Dv.Dv(100, 150, 200, 500), 0);
        }
    }

    /// <summary>Plateformes de la phase 2 (vraies plateformes Mushroom, retirées à la fin du combat).</summary>
    public static class ProfusionPlatforms
    {
        public const int Width = 7;
        public static readonly List<Point> Placed = new();

        public static void Build(Vector2 center)
        {
            Clear();
            int cx = (int)(center.X / 16f), cy = (int)(center.Y / 16f);
            for (int gx = -4; gx <= 4; gx++)
                for (int gy = -3; gy <= 2; gy++)
                {
                    int x = cx + gx * 12 + Main.rand.Next(-2, 3) - Width / 2, y = cy + gy * 9 + Main.rand.Next(-1, 2);
                    if (!Free(x, y))
                        continue;
                    for (int i = 0; i < Width; i++)
                        WorldGen.PlaceTile(x + i, y, TileID.Platforms, true, false, -1, 18);
                    Placed.Add(new Point(x, y));
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendTileSquare(-1, x, y, Width, 1);
                }
        }

        private static bool Free(int x, int y)
        {
            for (int i = -1; i <= Width; i++)
                for (int j = -3; j <= 1; j++)
                {
                    if (!WorldGen.InWorld(x + i, y + j, 10))
                        return false;
                    Tile t = Main.tile[x + i, y + j];
                    if (t.HasTile || t.LiquidAmount > 0)
                        return false;
                }
            return true;
        }

        public static bool TryPick(out Point platform)
        {
            platform = Placed.Count > 0 ? Placed[Main.rand.Next(Placed.Count)] : default;
            return Placed.Count > 0;
        }

        public static void Clear()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Point p in Placed)
            {
                for (int i = 0; i < Width; i++)
                    if (Main.tile[p.X + i, p.Y].TileType == TileID.Platforms)
                        WorldGen.KillTile(p.X + i, p.Y, false, false, true);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, p.X, p.Y, Width, 1);
            }
            Placed.Clear();
        }
    }

    public class ProfusionSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld()
        {
            Downed = false;
            ProfusionPlatforms.Placed.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedProfusion"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedProfusion");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
