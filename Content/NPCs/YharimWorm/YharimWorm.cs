using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.YharimWorm
{
    /// <summary>
    /// Wiki: Yharim Worm.txt — secret boss after the Moon Lord: a worm of 100 segments (Yharims) that rushes at the player
    /// throwing swords; after a few seconds, its segments quickly shoot small Lunatic Cultist fireballs; its
    /// tail throws swords at random; below 50%, much faster and livelier. Summoning: a Worm put in the Codebreaker
    /// or the Altar of the Accursed. Lots of money; unlocks Godseeker, Yharim (TODO). Taming (page): give it a True
    /// Tyrant's Ultisword. Choices: `docs/decisions.md`, batch of 30/11 (17).
    /// </summary>
    [AutoloadBossHead]
    public class YharimWormHead : ModNPC
    {
        public const string TamingKey = "Yharim Worm";
        public const int Segments = 100;

        private ref float Timer => ref NPC.ai[0];
        private Player Target => Main.player[NPC.target];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = NPC.height = 46;
            NPC.lifeMax = 690000;
            NPC.damage = 420;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            // {{value|90|40|75|45}}
            NPC.value = Item.buyPrice(platinum: 90, gold: 40, silver: 75, copper: 45) / 5;
            NPC.npcSlots = 10f;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(690000, 1380000, 2070000, 2070000) * balance);
            NPC.damage = Dv.Dv(420, 840, 1260, 1260);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.YharimWormHead.Bestiary"));

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int previous = NPC.whoAmI;
            for (int i = 1; i <= Segments; i++)
            {
                int type = i == Segments ? ModContent.NPCType<YharimWormTail>() : ModContent.NPCType<YharimWormBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, 0f, previous, NPC.whoAmI, i);
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
        }

        public override void AI()
        {
            NPC.TargetClosest();
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y += 0.5f;
                if (NPC.timeLeft > 180)
                    NPC.timeLeft = 180;
                return;
            }
            NPC.timeLeft = 1800;
            Timer++;
            bool fast = NPC.life < NPC.lifeMax / 2;
            float speed = fast ? 26f : 17f;
            float turn = fast ? 0.07f : 0.04f;
            Vector2 want = NPC.SafeDirectionTo(Target.Center) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, turn);
            if (NPC.velocity.Length() < speed * 0.6f)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY) * speed * 0.6f;
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(NPC.Center, 0.9f, 0.6f, 0.2f);
            // Swords toward the player
            if (Timer % (fast ? 45 : 70) == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(Target.Center) * 14f, ModContent.ProjectileType<YharimWormSword>(),
                    Dv.ProjDamage(360, 720, 1080, 1080), 0f, Main.myPlayer);
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                YharimWormSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.SuperHealingPotion;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => YharimWormBody.DrawSegment(NPC, spriteBatch, screenPos, drawColor);
    }

    /// <summary>Yharim Worm segment: follows the previous one. ai[1] = previous segment, ai[2] = head, ai[3] = rank.</summary>
    public class YharimWormBody : ModNPC
    {
        public override string Texture => "CalamityFandom/Content/NPCs/YharimWorm/YharimWormHead";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 40;
            NPC.lifeMax = 690000;
            NPC.damage = 420;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.dontCountMe = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(690000, 1380000, 2070000, 2070000) * balance);
            NPC.damage = Dv.Dv(420, 840, 1260, 1260);
        }

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not YharimWormHead || !previous.active)
            {
                WormSegment.Lose(NPC);
                return;
            }
            WormSegment.Link(NPC, head);
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation() + MathHelper.PiOver2;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitY) * 36f;
            NPC.velocity = Vector2.Zero;
            SegmentAttack(head);
        }

        /// <summary>After a few seconds of combat, the segments quickly shoot small fireballs (one per segment, in waves).</summary>
        protected virtual void SegmentAttack(NPC head)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || head.ai[0] < 300f || NPC.ai[3] % 5 != 0)
                return;
            int wave = (int)(head.ai[0] % 240);
            if (wave != (int)NPC.ai[3] % 60 * 2)
                return;
            Player target = Main.player[head.target];
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(target.Center) * 8f, ModContent.ProjectileType<YharimWormFireball>(),
                Dv.ProjDamage(160, 320, 480, 480), 0f, Main.myPlayer);
        }

        public static bool DrawSegment(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[npc.type].Value;
            Color color = npc.ModNPC is YharimWormTail ? drawColor * 0.8f : drawColor;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, Color.Lerp(color, Color.White, 0.2f), npc.rotation, tex.Size() / 2f, 0.7f, SpriteEffects.None, 0f);
            return false;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => DrawSegment(NPC, spriteBatch, screenPos, drawColor);
    }

    /// <summary>Yharim Worm tail: throws swords in random directions.</summary>
    public class YharimWormTail : YharimWormBody
    {
        protected override void SegmentAttack(NPC head)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || head.ai[0] % 50 != 25)
                return;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Unit() * 12f, ModContent.ProjectileType<YharimWormSword>(),
                Dv.ProjDamage(360, 720, 1080, 1080), 0f, Main.myPlayer);
        }
    }

    public class YharimWormSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedYharimWorm"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedYharimWorm");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Summoning: right-click on the Codebreaker or the Altar of the Accursed holding a Worm (after the Moon Lord).</summary>
    public class YharimWormSummon : GlobalTile
    {
        public override void RightClick(int i, int j, int type)
        {
            Player player = Main.LocalPlayer;
            if (player.HeldItem.type != ItemID.Worm || !NPC.downedMoonlord || NPC.AnyNPCs(ModContent.NPCType<YharimWormHead>()))
                return;
            if (type != ModContent.TileType<CalamityMod.Tiles.DraedonSummoner.CodebreakerTile>() && type != ModContent.TileType<CalamityMod.Tiles.Furniture.CraftingStations.SCalAltar>())
                return;
            player.HeldItem.stack--;
            if (player.HeldItem.stack <= 0)
                player.HeldItem.TurnToAir();
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            int npc = ModContent.NPCType<YharimWormHead>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, npc);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: npc);
        }
    }

    /// <summary>Taming (page): "Give the Yharim Worm a True Tyrant's Ultisword": the sword dropped on the ground that the head swallows.</summary>
    public class YharimWormGift : GlobalItem
    {
        private static int sword;

        public override void Update(Item item, ref float gravity, ref float maxFallSpeed)
        {
            if (sword <= 0)
                sword = WikiRecipes.ResolveItem("True Tyrant's Ultisword");
            if (Main.netMode == NetmodeID.MultiplayerClient || sword <= 0 || item.type != sword)
                return;
            int head = NPC.FindFirstNPC(ModContent.NPCType<YharimWormHead>());
            if (head < 0 || !Main.npc[head].Hitbox.Intersects(item.Hitbox))
                return;
            item.TurnToAir();
            item.active = false;
            TamingSystem.AddProgress(YharimWormHead.TamingKey, 1f);
        }
    }

    /// <summary>Thrown Yharim sword (wiki sprite, shrunk).</summary>
    public class YharimWormSword : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/YharimWorm/YharimSword";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.scale = 0.35f;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
    }

    /// <summary>Small Lunatic Cultist fireball.</summary>
    public class YharimWormFireball : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CultistBossFireBall;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 180);
    }
}
