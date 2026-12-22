using System;
using System.Linq;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Weapons.Rogue;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Two items whose effect was rewritten by the Fandom; Full Fandom only.
    /// - Wiki: Nanoblack Reaper.txt — charges for 10 seconds while releasing 75 energy blades per second, then flies through every enemy
    ///   within 75 blocks and explodes; heals 93 health per second while held without charging.
    /// - Wiki: Wulfrum Acrobatics Pack.txt — jumps in the air, within a time window halved by each jump; 30 jumps per Energy Orb.
    /// </summary>
    public class FullFandomReaper : GlobalItem
    {
        private static int Reaper => ModContent.ItemType<NanoblackReaper>();
        private static int Pack => ModContent.ItemType<WulfrumAcrobaticsPack>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && entity.ModItem != null && (entity.type == Reaper || entity.type == Pack);

        public override void SetDefaults(Item item)
        {
            if (item.type != Reaper)
                return;
            item.channel = true;
            item.autoReuse = false;
            item.useStyle = ItemUseStyleID.Shoot;
            item.UseSound = null;
            item.shoot = ModContent.ProjectileType<ReaperCharge>();
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            tooltips.RemoveAll(l => l.Name is "CalamityMod:HoldShiftTooltip" or "CalamityMod:FlavorTooltip");
            FullFandomMechanics.ReplaceTooltip(Mod, item, tooltips);
        }

        public override bool CanUseItem(Item item, Player player) =>
            item.type != Reaper || player.ownedProjectileCounts[ModContent.ProjectileType<ReaperCharge>()] == 0;

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type != Reaper)
                return true;
            int index = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<ReaperCharge>(), damage, knockback, player.whoAmI);
            if (index.WithinBounds(Main.maxProjectiles))
                Main.projectile[index].Calamity().stealthStrike = player.Calamity().StealthStrikeAvailable();
            return false;
        }

        private delegate void orig_HoldItem(NanoblackReaper self, Player player);
        private delegate void orig_UpdateAccessory(WulfrumAcrobaticsPack self, Player player, bool hideVisual);

        public override void Load()
        {
            // The right click of Calamity's reaper and the grappling hooks of its pack are not on the wiki.
            MonoModHooks.Add(typeof(NanoblackReaper).GetMethod(nameof(NanoblackReaper.HoldItem)), (orig_HoldItem orig, NanoblackReaper self, Player player) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player);
            });
            MonoModHooks.Add(typeof(WulfrumAcrobaticsPack).GetMethod(nameof(WulfrumAcrobaticsPack.UpdateAccessory)), (orig_UpdateAccessory orig, WulfrumAcrobaticsPack self, Player player, bool hideVisual) =>
            {
                if (FandomMode.IsFull)
                    player.GetJumpState<AcrobaticsJump>().Enable();
                else
                    orig(self, player, hideVisual);
            });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            Item reaper = ContentSamples.ItemsByType[Reaper];
            test.Expect((reaper.channel && reaper.shoot == ModContent.ProjectileType<ReaperCharge>()) == full, $"Nanoblack Reaper: {(full ? "charged throw" : "Calamity's attacks")}");
            Player player = new();
            ContentSamples.ItemsByType[Pack].ModItem.UpdateAccessory(player, false);
            test.Expect(player.GetJumpState<AcrobaticsJump>().Enabled == full, $"Wulfrum Acrobatics Pack: {(full ? "jumps in the air" : "grappling hooks")}");
            int[] windows = Enumerable.Range(0, 7).Select(AcrobaticsPlayer.Window).ToArray();
            test.Expect(windows.SequenceEqual(new[] { 30, 15, 7, 3, 1, 1, 1 }), "Wulfrum Acrobatics Pack: window halved by each jump, 1 frame at least");
            if (full)
                CheckJumps(test, player);
        }

        /// <summary>Plays the jumps of a player who carries two Energy Orbs.</summary>
        private static void CheckJumps(Debug.SelfTest test, Player player)
        {
            AcrobaticsPlayer data = player.GetModPlayer<AcrobaticsPlayer>();
            player.whoAmI = Main.myPlayer; // only the owner consumes orbs
            player.inventory[0] = new Item(AcrobaticsPlayer.Orb, 2);

            void Fall(int frames, float speed = 1f)
            {
                player.velocity.Y = speed;
                for (int i = 0; i < frames; i++)
                    data.PostUpdateEquips();
            }

            Fall(1, -5f);
            bool rising = data.CanJump;
            Fall(30);
            bool lastFrame = data.CanJump;
            Fall(1);
            test.Expect(!rising && lastFrame && !data.CanJump, "Wulfrum Acrobatics Pack: first jump within the 30 frames after the player starts to fall");

            Fall(2, 0f);
            Fall(1);
            data.OnAirJump();
            Fall(1, -5f);
            Fall(16);
            bool tooLate = !data.CanJump;
            Fall(2, 0f);
            Fall(16);
            test.Expect(tooLate && data.CanJump, "Wulfrum Acrobatics Pack: second window of 15 frames, 30 again after landing");

            int jumps = 1;
            for (; jumps < 100; jumps++)
            {
                Fall(1, -5f);
                Fall(1);
                if (!data.CanJump)
                    break;
                data.OnAirJump();
            }
            test.Expect(jumps == 2 * AcrobaticsPlayer.JumpsPerOrb && !player.HasItem(AcrobaticsPlayer.Orb), $"Wulfrum Acrobatics Pack: {jumps} jumps with 2 Energy Orbs");
        }
    }

    /// <summary>
    /// The reaper held and charged. [choix] Released before the 10 seconds, it is not thrown; a blade deals 5% of the weapon's damage
    /// (the page gives no value).
    /// </summary>
    public class ReaperCharge : ModProjectile
    {
        public const int ChargeTime = 600;

        public override string Texture => "CalamityMod/Items/Weapons/Rogue/NanoblackReaper";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 64;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead || player.noItems || player.CCed || !player.channel || player.HeldItem.type != ModContent.ItemType<NanoblackReaper>())
            {
                Projectile.Kill();
                return;
            }

            float charge = ++Projectile.ai[0] / ChargeTime;
            Projectile.timeLeft = 2;
            player.heldProj = Projectile.whoAmI;
            player.itemTime = player.itemAnimation = 2;
            Projectile.Center = player.MountedCenter - Vector2.UnitY * 44f;
            Projectile.rotation += (0.1f + 0.5f * charge) * player.direction;
            Lighting.AddLight(Projectile.Center, new Vector3(0.14f, 0.99f, 0.83f) * charge);
            if (Projectile.ai[0] % 20f == 0f)
                SoundEngine.PlaySound(SoundID.Item18 with { Pitch = charge - 0.5f, Volume = 0.6f }, Projectile.Center);
            if (Main.myPlayer != Projectile.owner)
                return;

            player.ChangeDir(Main.MouseWorld.X > player.Center.X ? 1 : -1);
            if (Projectile.ai[0] % 4f == 0f)
                EnergyBlade.Release(Projectile, 5, Projectile.damage / 20);
            if (Projectile.ai[0] < ChargeTime)
                return;

            int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(Main.MouseWorld) * 27f, ModContent.ProjectileType<ReaperThrow>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (index.WithinBounds(Main.maxProjectiles))
                Main.projectile[index].Calamity().stealthStrike = Projectile.Calamity().stealthStrike;
            player.channel = false;
            Projectile.Kill();
        }
    }

    /// <summary>The thrown reaper: once through every enemy within 75 blocks, then an explosion. [choix] Radius of 20 blocks.</summary>
    public class ReaperThrow : ModProjectile
    {
        public const float SearchRadius = 75f * 16f, BlastRadius = 20f * 16f;

        public override string Texture => "CalamityMod/Items/Weapons/Rogue/NanoblackReaper";

        private bool Stealth => Projectile.Calamity().stealthStrike;
        private float Radius => BlastRadius * (Stealth ? 3f : 1f);
        private bool exploding;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 64;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation += 0.5f * (Projectile.velocity.X < 0f ? -1 : 1);
            Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(30f, 30f), DustID.RainbowMk2, -Projectile.velocity * 0.2f, 0, new Color(36, 252, 212), 1.3f);
            dust.noGravity = true;

            NPC target = null;
            float best = SearchRadius;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                float distance = Projectile.Distance(npc.Center);
                if (distance < best && Projectile.localNPCImmunity[npc.whoAmI] == 0 && npc.CanBeChasedBy(Projectile))
                {
                    best = distance;
                    target = npc;
                }
            }
            if (target != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 27f, 0.25f);
            else if (Projectile.numHits > 0 || ++Projectile.ai[0] > 60f)
                Projectile.Kill();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!exploding)
                return null;
            Vector2 nearest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            return Projectile.WithinRange(nearest, Radius);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.4f }, Projectile.Center);
            for (int i = 0; i < 120; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / 120f).ToRotationVector2();
                Dust.NewDustPerfect(Projectile.Center + direction * Radius * Main.rand.NextFloat(0.2f, 1f), DustID.RainbowMk2, direction * 6f, 0, new Color(36, 252, 212), 1.8f).noGravity = true;
            }
            if (Main.myPlayer != Projectile.owner)
                return;

            exploding = true;
            int blade = Projectile.damage / 20;
            Projectile.Resize((int)(Radius * 2f), (int)(Radius * 2f));
            Projectile.damage /= 2;
            Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
            Projectile.Damage();
            if (Stealth)
                EnergyBlade.Release(Projectile, 575, blade);
        }
    }

    /// <summary>Energy blade that homes in on enemies.</summary>
    public class EnergyBlade : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/NanoblackBlade";

        public static void Release(Projectile parent, int count, int damage)
        {
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(parent.GetSource_FromThis(), parent.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(8f, 16f), ModContent.ProjectileType<EnergyBlade>(), damage, 2f, parent.owner);
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation += 0.35f;
            Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);
            if (Projectile.timeLeft > 105)
                return;
            NPC target = Projectile.Center.ClosestNPCAt(SearchRadius);
            if (target != null)
                Projectile.velocity = (Projectile.velocity * 11f + Projectile.SafeDirectionTo(target.Center) * 20f) / 12f;
        }

        private const float SearchRadius = 1200f;
    }

    /// <summary>Healing of the Nanoblack Reaper held without charging it.</summary>
    public class ReaperPlayer : ModPlayer
    {
        public override void UpdateLifeRegen()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<NanoblackReaper>() && Player.ownedProjectileCounts[ModContent.ProjectileType<ReaperCharge>()] == 0)
                Player.lifeRegen += 186; // 93 health per second
        }
    }

    /// <summary>
    /// Air jumps of the Wulfrum Acrobatics Pack. [choix] The time window opens when the player starts to fall; missing it ends the jumps until
    /// the next landing.
    /// </summary>
    public class AcrobaticsJump : ExtraJump
    {
        public override Position GetDefaultPosition() => AfterBottleJumps;

        public override float GetDurationMultiplier(Player player) => 1f;

        public override bool CanStart(Player player) => player.GetModPlayer<AcrobaticsPlayer>().CanJump;

        public override void OnStarted(Player player, ref bool playSound)
        {
            player.GetModPlayer<AcrobaticsPlayer>().OnAirJump();
            for (int i = 0; i < 12; i++)
                Dust.NewDust(player.Bottom - new Vector2(16f, 4f), 32, 8, DustID.Electric, 0f, 2f, 0, default, 0.7f);
        }
    }

    public class AcrobaticsPlayer : ModPlayer
    {
        public const int JumpsPerOrb = 30;

        private int airJumps, fallTime, restTime, jumpsLeft;

        /// <summary>Frames in which the next jump can start.</summary>
        public static int Window(int airJumps) => Math.Max(1, 30 >> Math.Min(airJumps, 5));

        public static int Orb => ModContent.GetInstance<CalamityFandom>().Find<ModItem>("EnergyOrb").Type;

        public bool CanJump => fallTime > 0 && fallTime <= Window(airJumps) && (jumpsLeft > 0 || Player.HasItem(Orb));

        public void OnAirJump()
        {
            if (jumpsLeft == 0 && (Player.whoAmI != Main.myPlayer || Player.ConsumeItem(Orb)))
                jumpsLeft = JumpsPerOrb;
            jumpsLeft--;
            airJumps++;
            fallTime = 0;
        }

        public override void PostUpdateEquips()
        {
            ref ExtraJumpState jump = ref Player.GetJumpState<AcrobaticsJump>();
            if (!jump.Enabled)
                return;
            jump.Available = true;
            // The top of a jump can also have no vertical speed, for a single frame
            restTime = Player.velocity.Y == 0f ? restTime + 1 : 0;
            if (restTime > 1)
                airJumps = 0;
            fallTime = Player.velocity.Y * Player.gravDir > 0f ? fallTime + 1 : 0;
        }
    }
}
