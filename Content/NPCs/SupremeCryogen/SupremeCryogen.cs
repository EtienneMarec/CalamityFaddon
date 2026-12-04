using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.World;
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

namespace CalamityFandom.Content.NPCs.SupremeCryogen
{
    /// <summary>
    /// Wiki : Supreme Cryogen.txt — « le dieu des Cryogen », boss final optionnel de la route élémentaire (Endings, après le
    /// Genesis event), après le Moon Lord et avant Providence (Challenges) : l'ancien Cryogen (image 1.1.5) entouré d'éclats,
    /// {{dv|110 000|130 000|140 880}} PV. Il fait venir deux clones de Cryogen à la fois, Pathogen et Scramodogen (Challenges) ;
    /// une fois les deux morts, on l'affronte : chaque éclat a 25 000 PV, et quand ils sont tous détruits il vole très vite.
    /// Butin : Soul of Cryogen, Cryogenic Staff, 150 pièces d'or, succès « Its Freezing ».
    /// [choix] Invocation : Cryo Key utilisée dans la neige la nuit une fois l'Elemental Ending atteint (le Genesis event fini) ;
    /// 4 éclats qui tournent autour de lui (il est invulnérable tant qu'un éclat ou un clone vit) ; les clones gardent leur IA ;
    /// tirs d'éclats de glace (Frostburn) ; 50 de défense, 150 au contact ; « succès » = message à l'écran (Calamity n'a pas de
    /// succès de ce nom). Taming (absent de la page) : le mener dans l'Underworld (3 s cumulées).
    /// </summary>
    [AutoloadBossHead]
    public class SupremeCryogen : ModNPC
    {
        public const string TamingKey = "Supreme Cryogen";
        public const int Shards = 4;

        // ai[0] : stade (0 = invocation, 1 = clones, 2 = éclats, 3 = sans éclats) ; ai[1] : minuteur ; ai[2] : compteur
        private ref float Stage => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float Counter => ref NPC.ai[2];

        private float orbit;
        private Player Target => Main.player[NPC.target];
        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        private static int ShardDamage => Dv.ProjDamage(90, 110, 125, 140);

        public static int[] CloneTypes => new[] { ModContent.NPCType<Pathogen.Pathogen>(), ModContent.NPCType<Scramodogen.Scramodogen>() };

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.Confused, BuffID.Frostburn, BuffID.Frostburn2, BuffID.Chilled, BuffID.Frozen })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = NPC.height = 76;
            NPC.lifeMax = 110000;
            NPC.damage = 150;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 150);
            NPC.npcSlots = 10f;
            NPC.coldDamage = true;
            NPC.scale = 1.4f;
            NPC.Calamity().VulnerableToHeat = true;
            NPC.Calamity().VulnerableToCold = false;
            if (!Main.dedServ)
                Music = MusicID.FrostMoon;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(110000, 130000, 140880, 140880) * balance);
            NPC.damage = 150;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.SupremeCryogen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer) => writer.Write(orbit);

        public override void ReceiveExtraAI(BinaryReader reader) => orbit = reader.ReadSingle();

        private bool ClonesAlive()
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (Array.IndexOf(CloneTypes, n.type) >= 0)
                    return true;
            return false;
        }

        public int ShardsAlive()
        {
            int count = 0;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == ModContent.NPCType<SupremeCryogenShard>() && (int)n.ai[0] == NPC.whoAmI)
                    count++;
            return count;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead || NPC.Distance(Target.Center) > 7000f)
            {
                NPC.velocity.Y -= 0.4f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.3f, 0.6f, 1.2f);
            orbit += Stage == 3f ? 0.1f : 0.025f;
            Timer++;
            switch ((int)Stage)
            {
                case 0:
                    // Les deux clones arrivent ensemble
                    if (Server)
                    {
                        foreach (int type in CloneTypes)
                            if (!NPC.AnyNPCs(type))
                                NPC.SpawnOnPlayer(NPC.target, type);
                        for (int i = 0; i < Shards; i++)
                            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<SupremeCryogenShard>(), 0, NPC.whoAmI, MathHelper.TwoPi * i / Shards);
                    }
                    Say("Clones");
                    Stage = 1f;
                    Timer = 0f;
                    NPC.netUpdate = true;
                    break;
                case 1:
                    NPC.dontTakeDamage = true;
                    Fly(Target.Center + new Vector2(0f, -420f), 8f, 25f);
                    if (Timer % 120f == 0f)
                        Ring(8, 6f);
                    if (Timer > 60f && !ClonesAlive())
                    {
                        Say("Awaken");
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                        Stage = 2f;
                        Timer = Counter = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    NPC.dontTakeDamage = true;
                    Fly(Target.Center + new Vector2((float)Math.Sin(Timer / 70f) * 380f, -300f), 12f, 16f);
                    if (Timer % 90f == 0f)
                        Fan(5, 0.2f, 11f);
                    if (Timer % 240f == 120f)
                        Ring(16, 8f);
                    if (ShardsAlive() == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item27, NPC.Center);
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                        Stage = 3f;
                        Timer = Counter = 0f;
                        NPC.netUpdate = true;
                    }
                    break;
                default:
                    NPC.dontTakeDamage = false;
                    // « flying around really fast » : 5 ruées, éclats semés en travers, puis une courte pause
                    if (Counter < 5f)
                    {
                        if (Timer == 1f)
                        {
                            NPC.velocity = NPC.SafeDirectionTo(Target.Center + Target.velocity * 12f) * (CalamityWorld.revenge ? 30f : 26f);
                            SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                        }
                        else
                            NPC.velocity *= 0.98f;
                        if (Timer % 8f == 0f && Server)
                        {
                            Vector2 side = NPC.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 4f;
                            Shoot(side, 0f);
                            Shoot(-side, 0f);
                        }
                        if (Timer >= 36f)
                        {
                            Timer = 0f;
                            Counter++;
                            NPC.netUpdate = true;
                        }
                    }
                    else
                    {
                        Fly(Target.Center + new Vector2(0f, -280f), 18f, 8f);
                        if (Timer == 30f)
                            Ring(20, 9f);
                        if (Timer >= 70f)
                        {
                            Timer = Counter = 0f;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
            }
            NPC.rotation = NPC.velocity.X * 0.02f;
        }

        private void Fly(Vector2 destination, float speed, float inertia)
        {
            Vector2 want = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(destination) / 8f + 1f);
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        private void Shoot(Vector2 velocity, float accel)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<SupremeIceShard>(), ShardDamage, 0f, Main.myPlayer, accel);
        }

        private void Ring(int count, float speed)
        {
            SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
            float start = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < count; i++)
                Shoot((start + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, 0f);
        }

        private void Fan(int count, float spread, float speed)
        {
            SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
            Vector2 dir = NPC.SafeDirectionTo(Target.Center);
            for (int i = 0; i < count; i++)
                Shoot(dir.RotatedBy(spread * (i - (count - 1) / 2f)) * speed, 0.02f);
        }

        private static void Say(string key)
        {
            var color = new Color(120, 200, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.SupremeCryogen." + key), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.NPCs.SupremeCryogen." + key), color);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Frostburn2, 5 * 60);

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CalamityMod.Items.Accessories.Wings.SoulofCryogen>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CalamityMod.Items.Weapons.Summon.CryogenicStaff>()));
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
            {
                if (!SupremeCryogenSystem.Downed)
                    Say("Achievement");
                SupremeCryogenSystem.Downed = true;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.SuperHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 80 : 5); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.IceTorch, hit.HitDirection * 2f, -2f, 100, default, 1.6f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color color = Color.Lerp(drawColor, Color.White, 0.5f) * (NPC.dontTakeDamage ? 0.75f : 1f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Éclat de Supreme Cryogen (25 000 PV) : tourne autour de lui ; tant qu'il en reste un, Supreme Cryogen est invulnérable.</summary>
    public class SupremeCryogenShard : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 56;
            NPC.lifeMax = 25000;
            NPC.damage = 100;
            NPC.defense = 30;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.Item27;
            NPC.DeathSound = SoundID.Item27;
            NPC.npcSlots = 0f;
            NPC.scale = 2f;
            NPC.coldDamage = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.lifeMax = (int)(25000 * balance);

        public override void AI()
        {
            NPC owner = Main.npc[(int)NPC.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<SupremeCryogen>())
            {
                NPC.active = false;
                return;
            }
            NPC.ai[1] += owner.ai[0] == 1f ? 0.02f : 0.035f;
            float radius = owner.ai[0] == 1f ? 140f : 170f + 30f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f);
            NPC.Center = owner.Center + NPC.ai[1].ToRotationVector2() * radius;
            NPC.velocity = owner.velocity;
            NPC.rotation = NPC.ai[1] + MathHelper.PiOver2;
            // Les éclats ne se brisent pas tant que les clones sont là
            NPC.dontTakeDamage = owner.ai[0] < 2f;
        }

        public override bool CheckActive() => false;

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Frostburn2, 3 * 60);

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 30 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.IceTorch, 0f, 0f, 100, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.5f), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Éclat de glace tiré par Supreme Cryogen (Frostburn) ; ai[0] = accélération.</summary>
    public class SupremeIceShard : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/SupremeCryogen/SupremeCryogenShard";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.coldDamage = true;
        }

        public override void AI()
        {
            Projectile.velocity *= 1f + Projectile.ai[0];
            if (Projectile.velocity.Length() > 20f)
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * 20f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.8f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Frostburn2, 4 * 60);
    }

    /// <summary>Supreme Cryogen est-il vaincu dans ce monde (sauvegardé).</summary>
    public class SupremeCryogenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedSupremeCryogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedSupremeCryogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        /// <summary>Cryo Key dans la neige, la nuit, une fois l'Elemental Ending atteint (Genesis event fini).</summary>
        public static bool CanSummon(Player player) =>
            player.ZoneSnow && !Main.dayTime && Common.Events.GenesisEvent.Completed && NPC.downedMoonlord
            && !NPC.AnyNPCs(ModContent.NPCType<SupremeCryogen>());
    }
}
