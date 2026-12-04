using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.StarbornMoth
{
    /// <summary>
    /// Wiki : The Starborn Moth.txt — boss Godseeker (après les Sentinelles), appelé par la Celestial Geode dans le Hallow de
    /// jour ou dans l'espace. 419 690 / 641 880 / 775 000 PV, 50 défense, 30 % DR ; immunisée à Confused, Pearl Aura, God
    /// Slayer Inferno, Holy Flames, Moon Burnt (Nightwither), Embers of Duality. Attaques de la page, dans les deux phases :
    /// oreilles dressées (elle écoute : pas d'attaque, défense très basse), souffle de ses ailes qui repousse le joueur puis
    /// charge aux cornes (seuls dégâts de contact en phase 1 : Holy Flames 4 s de jour, Moon Burnt 4 s de nuit), joueur trop
    /// loin attiré vers elle, immobilité puis ailes déployées qui lâchent de la Fae Dust (God Slayer Inferno 2 s). Phase finale
    /// (« Final Phase ») : dégâts de contact permanents, plus forts pendant la charge, Embers of Duality 2 s. Répliques de la
    /// page. À sa mort, elle se brise et la Starborn Princess en sort (elle emménage).
    /// [choix] Phase finale à 50 %, rythme et vitesses, dégâts (contact 360, Fae Dust 200), défense 10 pendant l'écoute,
    /// distance d'attraction 100 blocs ; musique Boss 3 ; Supreme Healing Potion. Taming [choix, à valider] (absent de la page
    /// Taming) : « half fae » : elle absorbe les fées (critters) relâchées à moins de 10 blocs d'elle ; 5 au total.
    /// </summary>
    [AutoloadBossHead]
    public class StarbornMoth : ModNPC
    {
        public const string TamingKey = "The Starborn Moth";
        public const int TamingFairies = 5;
        public const float DrawScale = 0.75f;
        private const float PullDistance = 1600f;

        private enum State { Hover, Listen, Gust, Charge, Idle, Burst, Pull }

        private State state;
        private int timer, step;
        private Vector2 aim;
        private bool final, quote75;
        private int contactDamage;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        public static int DustDamage => Dv.ProjDamage(200, 260, 300, 340);
        private float Speed => final ? 1.35f : 1f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<PearlAura>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<GodSlayerInferno>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<HolyFlames>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Nightwither>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<EmbersOfDuality>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 300;
            NPC.height = 190;
            NPC.lifeMax = 419690;
            NPC.damage = 0;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.DD2_WinScene;
            NPC.value = 1; // « {{value|||||1}} » : une pièce de cuivre
            NPC.npcSlots = 15f;
            NPC.Calamity().DR = 0.3f;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(419690, 641880, 775000, 775000) * balance);
            contactDamage = Dv.Dv(360, 480, 560, 640);
            NPC.damage = 0;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.StarbornMoth.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(step);
            writer.WriteVector2(aim);
            writer.Write(final);
            writer.Write(quote75);
            writer.Write(contactDamage);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            step = reader.ReadInt32();
            aim = reader.ReadVector2();
            final = reader.ReadBoolean();
            quote75 = reader.ReadBoolean();
            contactDamage = reader.ReadInt32();
        }

        private static void Say(string key)
        {
            Color c = new(255, 170, 230);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.StarbornMoth." + key), c);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.NPCs.StarbornMoth." + key), c);
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CalamityMod.NPCs.Providence.Providence.HolyRaySound, NPC.Center);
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
                    return;
                }
            }
            Player p = Target;
            Lighting.AddLight(NPC.Center, Main.dayTime ? new Vector3(1f, 0.8f, 0.6f) : new Vector3(0.5f, 0.8f, 1f));
            AbsorbFairies();
            NPC.defense = state == State.Listen ? 10 : 50;
            NPC.damage = final ? (state == State.Charge ? (int)(contactDamage * 1.5f) : contactDamage) : state == State.Charge ? contactDamage : 0;

            if (Server)
                CheckPhase();
            if (state != State.Pull && NPC.Distance(p.Center) > PullDistance)
                Switch(State.Pull);

            timer++;
            switch (state)
            {
                case State.Hover:
                    MoveTo(p.Center + new Vector2(0f, -300f), 14f * Speed, 0.06f);
                    if (timer >= 70 / Speed)
                        Next();
                    break;
                case State.Listen:
                    NPC.velocity *= 0.9f;
                    if (timer >= 120)
                        Switch(State.Hover);
                    break;
                case State.Gust:
                    Gust(p);
                    break;
                case State.Charge:
                    if (timer == 1)
                    {
                        NPC.velocity = NPC.SafeDirectionTo(p.Center) * 26f * Speed;
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                    }
                    if (timer >= 45)
                    {
                        NPC.velocity *= 0.9f;
                        if (timer >= 65)
                            Switch(State.Hover);
                    }
                    break;
                case State.Idle:
                    NPC.velocity *= 0.92f;
                    if (timer >= 50 / Speed)
                        Switch(State.Burst);
                    break;
                case State.Burst:
                    Burst();
                    break;
                case State.Pull:
                    Pull(p);
                    break;
            }
            NPC.spriteDirection = NPC.direction = p.Center.X < NPC.Center.X ? -1 : 1;
            NPC.rotation = NPC.velocity.X * 0.015f;
        }

        private void CheckPhase()
        {
            if (!quote75 && NPC.life < NPC.lifeMax * 0.75f)
            {
                quote75 = true;
                if (DownedBossSystem.downedProvidence)
                    Say("Quote75");
                NPC.netUpdate = true;
            }
            if (!final && NPC.life < NPC.lifeMax * 0.5f)
            {
                final = true;
                Say("QuoteFinal");
                SoundEngine.PlaySound(CalamityMod.NPCs.Providence.Providence.HolyRaySound, NPC.Center);
                Switch(State.Hover);
            }
        }

        private void MoveTo(Vector2 where, float speed, float inertia)
        {
            Vector2 want = (where - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(where) / 10f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, inertia);
        }

        private void Switch(State s)
        {
            state = s;
            timer = 0;
            step = 0;
            NPC.netUpdate = true;
        }

        private void Next()
        {
            if (!Server)
                return;
            State[] choices = { State.Listen, State.Gust, State.Idle, State.Gust, State.Idle };
            State s;
            do
                s = choices[Main.rand.Next(choices.Length)];
            while (s == State.Listen && step > 0);
            Switch(s);
        }

        /// <summary>S'approche, recule en battant des ailes (le joueur est repoussé), puis charge.</summary>
        private void Gust(Player p)
        {
            if (timer < 40)
            {
                MoveTo(p.Center + new Vector2(p.Center.X < NPC.Center.X ? 380f : -380f, -40f), 16f * Speed, 0.1f);
                return;
            }
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionFrom(p.Center) * 4f, 0.1f);
            if (p.whoAmI == Main.myPlayer && p.Distance(NPC.Center) < 1100f)
            {
                p.velocity += p.DirectionFrom(NPC.Center) * 0.55f;
                if (p.velocity.Length() > 18f)
                    p.velocity = Vector2.Normalize(p.velocity) * 18f;
            }
            if (!Main.dedServ && Main.rand.NextBool())
            {
                Vector2 at = NPC.Center + Main.rand.NextVector2Circular(NPC.width / 2f, NPC.height / 2f);
                Dust d = Dust.NewDustPerfect(at, DustID.Cloud, NPC.DirectionTo(p.Center) * 10f, 150, default, 1.4f);
                d.noGravity = true;
            }
            if (timer >= 40 + 70 / Speed)
                Switch(State.Charge);
        }

        /// <summary>Ailes déployées : Fae Dust lâchée par les deux ailes.</summary>
        private void Burst()
        {
            NPC.velocity *= 0.9f;
            int every = final ? 6 : 9;
            if (timer % every == 0 && Server)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 wing = NPC.Center + new Vector2(side * 110f, -30f);
                    float baseAngle = side < 0 ? MathHelper.Pi : 0f;
                    for (int i = 0; i < 3; i++)
                    {
                        float angle = baseAngle + Main.rand.NextFloat(-0.9f, 0.9f);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), wing, angle.ToRotationVector2() * Main.rand.NextFloat(5f, 9f) * Speed,
                            ModContent.ProjectileType<FaeDustShot>(), DustDamage, 0f, Main.myPlayer);
                    }
                }
                SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
            }
            if (timer >= 100)
                Switch(State.Hover);
        }

        /// <summary>Joueur trop loin : il est freiné et attiré vers elle jusqu'à ce qu'elle soit de nouveau à sa portée.</summary>
        private void Pull(Player p)
        {
            NPC.velocity *= 0.9f;
            if (p.whoAmI == Main.myPlayer)
            {
                p.velocity *= 0.9f;
                p.velocity += p.DirectionTo(NPC.Center) * 1.2f;
            }
            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Vector2 at = p.Center + Main.rand.NextVector2CircularEdge(60f, 60f);
                Dust d = Dust.NewDustPerfect(at, DustID.RainbowMk2, (p.Center - at) * 0.05f, 0, EmbersOfDuality.Flame, 1.2f);
                d.noGravity = true;
            }
            if (NPC.Distance(p.Center) < 600f || timer > 600)
                Switch(State.Hover);
        }

        /// <summary>Taming : fées relâchées à moins de 10 blocs, absorbées.</summary>
        private void AbsorbFairies()
        {
            if (!Server || Main.GameUpdateCount % 10 != 0)
                return;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (!n.active || (n.type != NPCID.FairyCritterPink && n.type != NPCID.FairyCritterGreen && n.type != NPCID.FairyCritterBlue)
                    || n.Distance(NPC.Center) > 10 * 16f)
                    continue;
                TamingSystem.AddProgress(TamingKey, 1);
                n.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: i);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (final)
                target.AddBuff(ModContent.BuffType<EmbersOfDuality>(), 120);
            else
                target.AddBuff(Main.dayTime ? ModContent.BuffType<HolyFlames>() : ModContent.BuffType<Nightwither>(), 240);
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                StarbornMothSystem.Downed = true;
            // « the Starborn Princess will drop out of her »
            int princess = ModContent.NPCType<StarbornPrincess.StarbornPrincess>();
            if (Server && !NPC.AnyNPCs(princess))
            {
                int n = NPC.NewNPC(NPC.GetSource_Death(), (int)NPC.Center.X, (int)NPC.Center.Y, princess);
                if (n < Main.maxNPCs)
                {
                    Main.npc[n].homeless = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: n);
                }
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            static int Find(string name) => ModContent.TryFind("CalamityFandom", name, out ModItem m) ? m.Type : 0;
            void Ranged(int type, int min, int max, int emin, int emax)
            {
                if (type <= 0)
                    return;
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), type, 1, min, max));
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsExpert(), type, 1, emin, emax));
            }
            Ranged(ModContent.ItemType<CalamityMod.Items.Materials.UnholyEssence>(), 25, 40, 40, 60);
            Ranged(Find("CosmiliteSlag"), 25, 40, 40, 60);
            Ranged(Find("FaeDust"), 15, 30, 20, 45);
            // « At least one of the following 4 weapons will always drop » : 1/3 chacune (1/2 en Expert), une au moins
            int[] weapons = { ModContent.ItemType<Items.Weapons.Melee.GammaRayBurst>(), ModContent.ItemType<Items.Weapons.Magic.Chrononimbus>(),
                ModContent.ItemType<Items.Weapons.Magic.Prominence>(), ModContent.ItemType<Items.Weapons.Ranged.BolideLauncher>() };
            var normal = new LeadingConditionRule(new Conditions.NotExpert());
            normal.OnSuccess(DropHelper.CalamityStyle(new Fraction(1, 3), weapons));
            npcLoot.Add(normal);
            var expert = new LeadingConditionRule(new Conditions.IsExpert());
            expert.OnSuccess(DropHelper.CalamityStyle(new Fraction(1, 2), weapons));
            npcLoot.Add(expert);
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Potions.SupremeStrangeBrew>(), 1, 5, 15));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarbornPrincess.DeimosPlushie>(), 10));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Pets.Lot1130.CelestialClump>(), 10));
            if (Find("StarbornMothTrophy") > 0)
                npcLoot.Add(ItemDropRule.Common(Find("StarbornMothTrophy"), 10));
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 90 : 4); i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, NPC.life <= 0 ? DustID.Stone : DustID.RainbowMk2,
                    hit.HitDirection * 3f, -2f, 0, NPC.life <= 0 ? default : EmbersOfDuality.Flame, 1.5f);
                d.noGravity = NPC.life > 0;
            }
            if (NPC.life <= 0)
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.CrystalSerpent_Pink, Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-6f, 6f), 0, default, 1.6f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = final ? ModContent.Request<Texture2D>(Texture + "_Final").Value : TextureAssets.Npc[Type].Value;
            Vector2 origin = tex.Size() / 2f;
            SpriteEffects fx = NPC.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Color c = NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.5f));
            if (state == State.Charge)
                for (int i = 1; i <= 4; i++)
                    spriteBatch.Draw(tex, NPC.Center - NPC.velocity * i * 1.5f - screenPos, null, c * (0.4f - i * 0.08f), NPC.rotation, origin, DrawScale, fx, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, NPC.rotation, origin, DrawScale, fx, 0f);
            return false;
        }
    }

    /// <summary>Fae Dust des ailes : lente, ralentit encore, God Slayer Inferno 2 s.</summary>
    public class FaeDustShot : ModProjectile
    {
        public override string Texture => "CalamityFandom/Assets/WikiItems/FaeDust";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.99f;
            Projectile.rotation += 0.1f;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.7f);
            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Vector2.Zero, 0, EmbersOfDuality.Flame, 0.9f);
                d.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
    }

    /// <summary>
    /// Wiki : Embers of Duality.txt (infobox Celestial Spirit) — esprit sorti d'un Celestial Portal : IA du Dungeon Spirit,
    /// 2 500 PV (3 000 en Death), 80 / 105 dégâts, 0 défense ; Holy Flames 1,5 s de jour, Moon Burnt 1,5 s de nuit, et God
    /// Slayer Inferno 1 s. Sprite de nuit.
    /// </summary>
    public class CelestialSpirit : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 16;
            NPC.height = 26;
            NPC.lifeMax = 2500;
            NPC.damage = 80;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = NPCAIStyleID.Spell;
            AIType = NPCID.DungeonSpirit;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(2500, 2500, 2500, 3000);
            NPC.damage = Dv.Dv(80, 105, 105, 105);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(Main.dayTime ? ModContent.BuffType<HolyFlames>() : ModContent.BuffType<Nightwither>(), 90);
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 60);
        }

        public override void AI() => EmbersOfDuality.Flames(NPC);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = Main.dayTime ? TextureAssets.Npc[Type].Value : ModContent.Request<Texture2D>(Texture + "_Night").Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.White * NPC.Opacity, NPC.rotation, tex.Size() / 2f, 1f,
                NPC.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    public class StarbornMothSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedStarbornMoth"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedStarbornMoth");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
