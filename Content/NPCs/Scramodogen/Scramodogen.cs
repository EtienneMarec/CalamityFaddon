using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Items.SummonItems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.NPCs.Scramodogen
{
    /// <summary>
    /// Wiki : Scramodogen.txt — Cryogen vert (aussi la variante « Modicum » de la page Cryogen, section Challenges) : 15 000 PV,
    /// 45 de défense, bouclier de 500 PV. Invoqué avec une Cryo Key dans la forêt en surface, une fois Cryogen, Pathogen et
    /// Pyrogen vaincus (<see cref="ScramodogenSummon"/>). Phase 1 : vole lentement, tire des scram shards (45). Phase 2, bouclier
    /// brisé : plus rapide, scramo flames (60, « fire debuff » = On Fire!). Phase 3 sous 5 000 PV : bien plus rapide, un peu
    /// plus petit, scam cards (100). Lâche le Scramodogen's Soul.
    /// [choix] Mêmes PV dans toutes les difficultés (« 15000 health to be exact ») ; 50 de dégâts au contact ; cadences et
    /// vitesses ; phase 3 au tiers de la vie (5 000 sur 15 000) ; cartes dessinées (pas d'image sur le wiki), flammes en
    /// poussière verte. Taming (absent de la page) : le mener dans la Jungle en surface (le Cryogen vert), 3 s cumulées.
    /// </summary>
    [AutoloadBossHead]
    public class Scramodogen : ModNPC
    {
        public const string TamingKey = "Scramodogen";

        private ref float Timer => ref NPC.ai[1];
        private ref float Counter => ref NPC.ai[2];

        /// <summary>Phase : 1 tant que le bouclier tient, 2 ensuite, 3 sous un tiers de la vie.</summary>
        public int Phase => !ShieldAlive ? (NPC.life <= NPC.lifeMax / 3 ? 3 : 2) : 1;

        private bool ShieldAlive
        {
            get
            {
                int shield = (int)NPC.ai[0] - 1;
                return shield >= 0 && Main.npc[shield].active && Main.npc[shield].type == ModContent.NPCType<ScramodogenShield>();
            }
        }

        private Player Target => Main.player[NPC.target];
        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private int lastPhase = 1;

        private static int Damage(int wiki) => Inventors.InventorBase.ProjDamage(wiki, wiki, wiki, wiki);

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
            NPC.lifeMax = 15000;
            NPC.damage = 50;
            NPC.defense = 45;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 10);
            NPC.npcSlots = 10f;
            NPC.coldDamage = true;
            NPC.Calamity().VulnerableToHeat = true;
            NPC.Calamity().VulnerableToCold = false;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(15000 * balance);
            NPC.damage = 50;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Scramodogen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer) => writer.Write(lastPhase);

        public override void ReceiveExtraAI(BinaryReader reader) => lastPhase = reader.ReadInt32();

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead || NPC.Distance(Target.Center) > 6000f)
            {
                NPC.velocity.Y -= 0.3f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.2f, 0.9f, 0.3f);
            if (NPC.ai[0] == 0f && Server)
            {
                int shield = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<ScramodogenShield>(), NPC.whoAmI, NPC.whoAmI);
                NPC.ai[0] = shield + 1;
                NPC.netUpdate = true;
            }
            NPC.dontTakeDamage = ShieldAlive;

            int phase = Phase;
            if (phase != lastPhase)
            {
                lastPhase = phase;
                Timer = Counter = 0f;
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NPC.netUpdate = true;
            }
            // Phase 3 : « grows slightly smaller »
            float targetScale = phase == 3 ? 0.8f : 1f;
            NPC.scale = MathHelper.Lerp(NPC.scale, targetScale, 0.05f);
            NPC.rotation += phase == 3 ? 0.12f : 0.03f;
            Timer++;
            switch (phase)
            {
                case 1:
                    PhaseOne();
                    break;
                case 2:
                    PhaseTwo();
                    break;
                default:
                    PhaseThree();
                    break;
            }
        }

        private void Fly(Vector2 destination, float speed, float inertia)
        {
            Vector2 want = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(destination) / 8f + 1f);
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        private void Shoot(Vector2 velocity, int type, int damage)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, type, damage, 0f, Main.myPlayer);
        }

        /// <summary>Phase 1 : vole lentement vers le joueur, trois scram shards en éventail toutes les 1,5 s.</summary>
        private void PhaseOne()
        {
            Fly(Target.Center + new Vector2(0f, -200f), 4f, 30f);
            if (Timer % 90f == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                Vector2 dir = NPC.SafeDirectionTo(Target.Center);
                for (int i = -1; i <= 1; i++)
                    Shoot(dir.RotatedBy(i * 0.25f) * 9f, ModContent.ProjectileType<ScramShard>(), Damage(45));
            }
        }

        /// <summary>Phase 2 : plus rapide ; cinq scramo flames toutes les secondes, anneau de 12 scram shards toutes les 3 s.</summary>
        private void PhaseTwo()
        {
            Fly(Target.Center + new Vector2((float)Math.Sin(Timer / 60f) * 300f, -220f), 9f, 18f);
            if (Timer % 60f == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                Vector2 dir = NPC.SafeDirectionTo(Target.Center);
                for (int i = -2; i <= 2; i++)
                    Shoot(dir.RotatedBy(i * 0.18f) * 8f, ModContent.ProjectileType<ScramoFlame>(), Damage(60));
            }
            if (Timer % 180f == 90f)
            {
                SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                for (int i = 0; i < 12; i++)
                    Shoot((MathHelper.TwoPi * i / 12f).ToRotationVector2() * 7f, ModContent.ProjectileType<ScramShard>(), Damage(45));
            }
        }

        /// <summary>Phase 3 : ruées vers le joueur (3 puis une pause), trois scam cards toutes les 50 images.</summary>
        private void PhaseThree()
        {
            if (Counter < 3f)
            {
                if (Timer == 1f)
                {
                    NPC.velocity = NPC.SafeDirectionTo(Target.Center + Target.velocity * 15f) * 20f;
                    SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                }
                else
                    NPC.velocity *= 0.975f;
                if (Timer >= 45f)
                {
                    Timer = 0f;
                    Counter++;
                    NPC.netUpdate = true;
                }
            }
            else
            {
                Fly(Target.Center + new Vector2(0f, -260f), 15f, 10f);
                if (Timer >= 90f)
                {
                    Timer = 0f;
                    Counter = 0f;
                    NPC.netUpdate = true;
                }
            }
            if (Main.GameUpdateCount % 50 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                Vector2 dir = NPC.SafeDirectionTo(Target.Center);
                for (int i = -1; i <= 1; i++)
                    Shoot(dir.RotatedBy(i * 0.3f) * 10f, ModContent.ProjectileType<ScamCard>(), Damage(100));
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Frostburn, 3 * 60);

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ScramodogensSoul>()));

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                ScramodogenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 5); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GreenTorch, hit.HitDirection * 2f, -2f, 100, default, 1.5f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.5f), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Bouclier d'éclats verts (500 PV) : suit Scramodogen, qui ne prend pas de dégâts tant qu'il tient.</summary>
    public class ScramodogenShield : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 200;
            NPC.lifeMax = 500;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.Item27;
            NPC.DeathSound = SoundID.Item27;
            NPC.npcSlots = 0f;
            NPC.chaseable = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.lifeMax = 500;

        public override void AI()
        {
            NPC owner = Main.npc[(int)NPC.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<Scramodogen>())
            {
                NPC.active = false;
                return;
            }
            NPC.Center = owner.Center;
            NPC.velocity = owner.velocity;
            NPC.rotation -= 0.02f;
        }

        public override bool CheckActive() => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 50 : 4); i++)
            {
                Vector2 pos = NPC.Center + Main.rand.NextVector2CircularEdge(100f, 100f);
                Dust.NewDustPerfect(pos, DustID.GreenTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.6f).noGravity = true;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.5f), NPC.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Scram shard : éclat vert (45 dégâts).</summary>
    public class ScramShard : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Scramodogen/ScramodogenShard";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.1f, 0.5f, 0.15f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
    }

    /// <summary>Scramo flame : flamme verte (60 dégâts, On Fire! 4 s), en poussière.</summary>
    public class ScramoFlame : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Scramodogen/ScramodogenShard";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.2f, 0.8f, 0.2f);
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CursedTorch, 0f, 0f, 100, default, 1.8f);
                d.noGravity = true;
                d.velocity = Projectile.velocity * 0.3f + Main.rand.NextVector2Circular(1f, 1f);
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 4 * 60);
    }

    /// <summary>Scam card : carte qui tourne (100 dégâts), dessinée (pas d'image sur le wiki).</summary>
    public class ScamCard : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Scramodogen/ScramodogenShard";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            if (Projectile.timeLeft > 180 && target.active && !target.dead)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * Projectile.velocity.Length(), 0.03f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            var src = new Rectangle(0, 0, 1, 1);
            Main.EntitySpriteDraw(pixel, pos, src, new Color(30, 160, 60), Projectile.rotation, new Vector2(0.5f), new Vector2(16f, 22f), SpriteEffects.None);
            Main.EntitySpriteDraw(pixel, pos, src, Color.White, Projectile.rotation, new Vector2(0.5f), new Vector2(12f, 18f), SpriteEffects.None);
            Main.EntitySpriteDraw(pixel, pos, src, new Color(30, 160, 60), Projectile.rotation, new Vector2(0.5f), new Vector2(4f, 6f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Scramodogens soul.txt — lâché par Scramodogen ; clic droit : « this soul is special a green esscence you feel ».
    /// Équipé : 2 cœurs de plus (+40 PV max), ailes vertes qui tiennent 15 s, et des orbes vertes qui protègent des chutes.
    /// [choix] Ailes : celles de la Leaf Wings (vertes) avec 15 s de vol ; orbes = poussière verte en chute, pas de dégâts de
    /// chute ; rareté Lime, 4 pièces d'or ; nom « Scramodogen's Soul » (texte des pages, le titre est « Scramodogens soul »).
    /// </summary>
    public class ScramodogensSoul : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Scramodogen/ScramodogensSoul";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 4);
            Item.wingSlot = ArmorIDs.Wing.LeafWings;
        }

        public override bool CanRightClick() => true;

        public override bool ConsumeItem(Player player) => false;

        public override void RightClick(Player player) =>
            Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Items.ScramodogensSoul.RightClick"), 80, 220, 90);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += 40;
            player.noFallDmg = true;
            player.GetModPlayer<ScramodogenSoulPlayer>().Equipped = true;
            if (player.velocity.Y > 2f && !player.controlJump && !hideVisual && Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustPerfect(player.Bottom + Main.rand.NextVector2Circular(16f, 4f), DustID.GreenFairy, new Vector2(0f, -1f), 100, default, 1.3f);
                d.noGravity = true;
            }
        }
    }

    /// <summary>Temps de vol de l'âme : 15 s (remplace celui des Leaf Wings, après le calcul des équipements).</summary>
    public class ScramodogenSoulPlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        public override void PostUpdateEquips()
        {
            if (Equipped && Player.wingsLogic == ArmorIDs.Wing.LeafWings)
                Player.wingTimeMax = Math.Max(Player.wingTimeMax, 15 * 60);
        }
    }

    /// <summary>Scramodogen est-il vaincu dans ce monde (sauvegardé).</summary>
    public class ScramodogenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedScramodogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedScramodogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// Invocation : la Cryo Key (qui ne s'utilise que dans la neige chez Calamity) s'utilise aussi dans la forêt en surface une
    /// fois Cryogen, Pathogen et Pyrogen vaincus, et y fait apparaître Scramodogen au lieu de Cryogen. Dans la neige, la nuit,
    /// après l'Elemental Ending : Supreme Cryogen au lieu de Cryogen.
    /// </summary>
    public class ScramodogenSummon : ModSystem
    {
        private delegate bool orig_CanUseItem(CryoKey self, Player player);
        private delegate bool? orig_UseItem(CryoKey self, Player player);

        public static bool CanSummon(Player player) =>
            player.ZoneForest && player.ZoneOverworldHeight && !player.ZoneSnow && DownedBossSystem.downedCryogen
            && Pathogen.PathogenSystem.Downed && Pyrogen.PyrogenSystem.Downed && !NPC.AnyNPCs(ModContent.NPCType<Scramodogen>());

        public override void Load()
        {
            MonoModHooks.Add(typeof(CryoKey).GetMethod(nameof(CryoKey.CanUseItem)),
                (orig_CanUseItem orig, CryoKey self, Player player) => CanSummon(player) || orig(self, player));
            MonoModHooks.Add(typeof(CryoKey).GetMethod(nameof(CryoKey.UseItem)), (orig_UseItem orig, CryoKey self, Player player) =>
            {
                // Supreme Cryogen (Content/NPCs/SupremeCryogen) : neige, nuit, après l'Elemental Ending
                if (SupremeCryogen.SupremeCryogenSystem.CanSummon(player))
                {
                    CalamityUtils.SpawnBossUsingItem(player, ModContent.NPCType<SupremeCryogen.SupremeCryogen>(), SoundID.Roar);
                    return true;
                }
                if (!CanSummon(player))
                    return orig(self, player);
                CalamityUtils.SpawnBossUsingItem(player, ModContent.NPCType<Scramodogen>(), SoundID.Roar);
                return true;
            });
        }
    }
}
