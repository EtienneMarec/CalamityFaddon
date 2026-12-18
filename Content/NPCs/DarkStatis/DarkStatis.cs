using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityFandom.Content.Legacy.Items.Weapons.Melee;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod;
using CalamityMod.Sounds;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.DarkStatis
{
    /// <summary>
    /// Wiki: Dark Statis.txt — comes 20 to 40 s after the third Panic Attack of a single life (Stamina Meter): comes out of a
    /// crack in the ground surrounded by a circle of plague flames, floats toward the player (fast from afar, almost still up
    /// close); if the player stays near him, he stops, warns with a sound and rushes forward leaving plague flames and
    /// hurting the enemies in his path. He can only be hurt with the cursor on him; otherwise he stops enemy
    /// projectiles. His death makes a huge explosion. Plague Keeper before the Wall of Flesh. Life based on the stage of the
    /// game (infobox); damage as a % of the player's max life. Choices: `docs/decisions.md`, batch of 30/11.
    /// </summary>
    public class DarkStatis : ModNPC
    {
        private const int SpawnTime = 60;
        private const float NearDistance = 220f;
        private const int NearTimeBeforeDash = 90;
        private const int WindupTime = 40;
        private const int DashTime = 30;

        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float NearTimer => ref NPC.ai[2];

        private Player Target => Main.player[NPC.target];

        /// <summary>Brings Dark Statis to this player (the server creates him in multiplayer).</summary>
        public static void SpawnFor(Player player)
        {
            int type = ModContent.NPCType<DarkStatis>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 5;
            foreach (int buff in new[] { ModContent.BuffType<Plague>(), BuffID.Confused, ModContent.BuffType<KamiFlu>(), BuffID.Poisoned })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 100;
            NPC.aiStyle = -1;
            NPC.damage = 1;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.Item33;
            NPC.DeathSound = SoundID.Item16;
            NPC.value = 0;
            // Infobox life (normal; Expert doubles it): pre-Hardmode, Hardmode, post-Moon Lord ("Godseeker
            // Mode"), Epilogue ([choix]: Supreme Calamitas and the Exo Mechs defeated)
            NPC.lifeMax = DownedBossSystem.downedCalamitas && DownedBossSystem.downedExoMechs ? 2_000_000
                : NPC.downedMoonlord ? 200_000 : Main.hardMode ? 20_000 : 2_000;
        }

        /// <summary>The local player's cursor is on him (this player's hits go through).</summary>
        private bool Hovered => Main.netMode != NetmodeID.Server && NPC.Hitbox.Contains(Main.MouseWorld.ToPoint());

        public override bool? CanBeHitByItem(Player player, Item item) => Hovered ? null : false;

        public override bool? CanBeHitByProjectile(Projectile projectile) => Hovered ? null : false;

        private int PercentDamage(float percent) => Math.Max(1, (int)(Target.statLifeMax2 * percent));

        public override void AI()
        {
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                NPC.TargetClosest(false);
                EmergeNear(Target);
            }
            if (!Target.active || Target.dead)
            {
                NPC.TargetClosest(false);
                if (!Target.active || Target.dead)
                {
                    NPC.velocity.Y -= 0.4f;
                    if (NPC.timeLeft > 120)
                        NPC.timeLeft = 120;
                    return;
                }
            }
            NPC.timeLeft = 600;
            Lighting.AddLight(NPC.Center, 0.3f, 0f, 0.5f);
            BlockProjectiles();

            Vector2 toTarget = Target.Center - NPC.Center;
            float distance = toTarget.Length();
            Vector2 direction = toTarget.SafeNormalize(Vector2.UnitY);
            NPC.spriteDirection = NPC.direction = toTarget.X > 0f ? 1 : -1;
            Timer++;
            switch (State)
            {
                case 0: // coming out of the crack
                    NPC.velocity = new Vector2(0f, -1.5f);
                    if (Main.rand.NextBool())
                        Dust.NewDustDirect(NPC.BottomLeft - new Vector2(0f, 8f), NPC.width, 8, DustID.Shadowflame, 0f, -3f).noGravity = true;
                    if (Timer >= SpawnTime)
                        SetState(1);
                    break;
                case 1: // poursuite
                    float speed = distance > 700f ? 16f : distance > 400f ? 9f : distance > NearDistance ? 4f : 0.4f;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, direction * speed, 0.06f);
                    NearTimer = distance < NearDistance ? NearTimer + 1 : 0f;
                    if (NearTimer >= NearTimeBeforeDash)
                    {
                        NearTimer = 0f;
                        SetState(2);
                        SoundEngine.PlaySound(CommonCalamitySounds.LargeWeaponFireSound with { Pitch = -0.4f }, NPC.Center);
                    }
                    break;
                case 2: // stop before the dash
                    NPC.velocity *= 0.85f;
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GreenTorch, 0f, 0f, 100, default, 1.6f).noGravity = true;
                    if (Timer >= WindupTime)
                    {
                        NPC.velocity = direction * 22f;
                        SetState(3);
                        NPC.netUpdate = true;
                    }
                    break;
                case 3: // plague dash
                    if (Main.netMode != NetmodeID.MultiplayerClient && Timer % 3 == 0)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<StatisPlagueFlame>(),
                            Main.expertMode ? 10 : 20, 0f, Main.myPlayer);
                    HitEnemiesInPath();
                    if (Timer >= DashTime)
                        SetState(1);
                    break;
            }
        }

        private void SetState(float state)
        {
            State = state;
            Timer = 0f;
            NPC.netUpdate = true;
        }

        /// <summary>Comes out of the ground 25 blocks from the player, on a random side, in a circle of plague flames.</summary>
        private void EmergeNear(Player player)
        {
            float x = player.Center.X + (Main.rand.NextBool() ? 1 : -1) * 400f;
            int tileX = (int)(x / 16f);
            int tileY = (int)(player.Center.Y / 16f);
            for (int k = 0; k < 40 && tileY < Main.maxTilesY - 10; k++, tileY++)
                if (WorldGen.SolidTile(tileX, tileY))
                    break;
            NPC.Bottom = new Vector2(x, tileY * 16f);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int damage = PercentDamage(0.005f) / (Main.expertMode ? 2 : 1);
            for (int i = 0; i < 12; i++)
            {
                Vector2 offset = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 12f) * 120f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + offset, Vector2.Zero, ModContent.ProjectileType<StatisPlagueFlame>(),
                    damage, 0f, Main.myPlayer);
            }
            NPC.netUpdate = true;
        }

        /// <summary>Cursor elsewhere: he stops the enemy projectiles that touch him.</summary>
        private void BlockProjectiles()
        {
            if (Hovered)
                return;
            foreach (var projectile in Main.ActiveProjectiles)
            {
                if (projectile.hostile && !projectile.friendly && projectile.type != ModContent.ProjectileType<StatisPlagueFlame>()
                    && projectile.type != ModContent.ProjectileType<StatisExplosion>() && projectile.Hitbox.Intersects(NPC.Hitbox))
                    projectile.Kill();
            }
        }

        /// <summary>[choix] During the dash, enemies hit lose 5% of their max life (5,000 at most), once per dash.</summary>
        private void HitEnemiesInPath()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (var other in Main.ActiveNPCs)
            {
                if (other.whoAmI == NPC.whoAmI || other.friendly || other.dontTakeDamage || other.immortal || other.immune[255] > 0
                    || !other.Hitbox.Intersects(NPC.Hitbox))
                    continue;
                other.SimpleStrikeNPC(Math.Min(5000, Math.Max(1, other.lifeMax / 20)), NPC.direction, false, 8f);
                other.immune[255] = DashTime;
            }
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            // Contact: 0.01% of max life (at least 1)
            modifiers.SourceDamage *= 0f;
            modifiers.SourceDamage.Flat = Math.Max(1, target.statLifeMax2 / 10000);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Plague>(), 120);

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int damage = PercentDamage(0.05f) / (Main.expertMode ? 2 : 1);
            Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<StatisExplosion>(), damage, 0f, Main.myPlayer);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.ByCondition(new BeforeWallOfFlesh(), ModContent.ItemType<PlagueKeeper>()));

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
            }
        }

        private class BeforeWallOfFlesh : IItemDropRuleCondition
        {
            public bool CanDrop(DropAttemptInfo info) => !Main.hardMode;

            public bool CanShowItemDropInUI() => true;

            public string GetConditionDescription() => Language.GetTextValue("Mods.CalamityFandom.Conditions.BeforeWallOfFlesh");
        }
    }

    /// <summary>Motionless plague flame (arrival circle, dash trail): 3 s, Plague 2 s.</summary>
    public class StatisPlagueFlame : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.05f);
            if (Main.rand.NextBool(2))
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, 0f, -1.5f, 100, default, 1.8f);
                dust.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Plague>(), 120);
    }

    /// <summary>Explosion on Dark Statis's death: 5% of max life, very wide (like Ares's Gauss Nuke).</summary>
    public class StatisExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 1200;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            SoundEngine.PlaySound(CommonCalamitySounds.LargeWeaponFireSound with { Pitch = -0.8f, Volume = 1.5f }, Projectile.Center);
            for (int i = 0; i < 200; i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.Shadowflame : DustID.GreenTorch,
                    Main.rand.NextVector2Circular(30f, 30f), 0, default, 2.5f);
                dust.noGravity = true;
            }
        }
    }
}
