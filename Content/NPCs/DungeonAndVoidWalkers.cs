using System;
using CalamityFandom.Content.Subworlds.TheVoid;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs
{
    /// <summary>
    /// Wiki: Irate Bones.txt — Hardmode fighter of the Dungeon, which does not wait for Plantera. Drops: WikiData/loot.json.
    /// [choix] The wiki has no picture: Terraria's Armored Skeleton in red, as its page describes it.
    /// </summary>
    public class IrateBones : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.ArmoredSkeleton;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.ArmoredSkeleton];
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.ArmoredSkeleton);
            AIType = AnimationType = NPCID.ArmoredSkeleton;
            NPC.damage = 35;
            NPC.lifeMax = 300;
            NPC.defense = 15;
            NPC.value = Item.buyPrice(silver: 5);
            NPC.color = new Color(255, 70, 50, 130);
            Banner = Item.NPCtoBanner(NPCID.AngryBones);
            BannerItem = Item.BannerToItem(Banner);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.IrateBones.Bestiary"),
            });

        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
            Main.hardMode && spawnInfo.Player.ZoneDungeon && !spawnInfo.PlayerSafe && !SubworldLibrary.SubworldSystem.AnyActive() ? 0.08f : 0f;

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Bone, hit.HitDirection, -1f);
        }
    }

    /// <summary>
    /// Wiki: The Melter.txt — rare enemy of the Pure Dark (The Void) after Plantera: walks like a zombie, faster, and through walls.
    /// Too far away or too high, the player is jumped at (stronger than a Scorn Eater) or showered with infested blood (Poisoned).
    /// [choix] No damage on the page: 140 on contact, 100 for the blood. No picture: Terraria's Blood Zombie, dark and larger.
    /// </summary>
    public class TheMelter : ModNPC
    {
        /// <summary>0: walks, 1: jumps, 2: spits.</summary>
        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];

        public override string Texture => "Terraria/Images/NPC_" + NPCID.BloodZombie;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.BloodZombie];
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 62;
            NPC.scale = 1.4f;
            NPC.lifeMax = 60000;
            NPC.damage = 140;
            NPC.defense = 30;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 16);
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.rarity = 2;
            NPC.color = new Color(40, 0, 60, 160);
            NPC.HitSound = SoundID.NPCHit18;
            NPC.DeathSound = SoundID.NPCDeath21;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.TheMelter.Bestiary"));

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];
            if (player.dead || !player.active)
            {
                NPC.velocity.Y += 0.3f; // sinks into the ground
                NPC.EncourageDespawn(60);
                return;
            }
            Vector2 to = player.Center - NPC.Center;
            NPC.direction = NPC.spriteDirection = to.X < 0f ? -1 : 1;
            Timer++;
            switch ((int)State)
            {
                case 0:
                    // On foot at the height of the player's ground: the walls do not stop it
                    NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * 4.5f, 0.08f);
                    float feet = player.Bottom.Y - NPC.Bottom.Y;
                    bool ground = Collision.SolidCollision(NPC.BottomLeft, NPC.width, 8);
                    if (Collision.SolidCollision(NPC.position, NPC.width, NPC.height - 8))
                        NPC.velocity.Y = MathHelper.Clamp(feet * 0.04f, -3f, 5f); // inside a wall
                    else if (ground && feet < 48f)
                        NPC.velocity.Y = 0f;
                    else
                        NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.35f, 9f); // falls like a zombie: it has to jump to go up
                    if (Timer > 150 && (to.Length() > 480f || to.Y < -200f) && Main.netMode != NetmodeID.MultiplayerClient)
                        Next(Main.rand.NextBool() ? 1f : 2f);
                    break;
                case 1:
                    if (Timer < 25f)
                        NPC.velocity *= 0.8f;
                    else if (Timer == 25f)
                    {
                        // Lands on the player 40 frames later
                        NPC.velocity = new Vector2(MathHelper.Clamp(to.X / 40f, -20f, 20f), MathHelper.Clamp(to.Y / 40f - 0.4f * 20f, -24f, 4f));
                        SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.Center);
                    }
                    else
                        NPC.velocity.Y += 0.4f;
                    if (Timer > 75f)
                        Next(0f);
                    break;
                default:
                    NPC.velocity *= 0.85f;
                    if (Timer >= 30f && Timer % 8 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit13, NPC.Center);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Top + Vector2.UnitY * 16f,
                                (to - Vector2.UnitY * 60f).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.18f) * 13f,
                                ModContent.ProjectileType<InfestedBlood>(), Dv.ProjDamage(100, 200, 230, 250), 0f, Main.myPlayer);
                    }
                    if (Timer > 80f)
                        Next(0f);
                    break;
            }
        }

        private void Next(float state)
        {
            State = state;
            Timer = 0f;
            NPC.netUpdate = true;
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter < 7)
                return;
            NPC.frameCounter = 0;
            NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Poisoned, 300);

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < (NPC.life <= 0 ? 40 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.CorruptGibs, hit.HitDirection, -1f, 0, default, 1.4f);
        }
    }

    public class InfestedBlood : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BloodShot;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.BloodShot];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(170, 255, 120);

        public override void AI()
        {
            Projectile.velocity.Y += 0.15f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center, DustID.CorruptGibs, Projectile.velocity * 0.2f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Poisoned, 600);
    }
}
