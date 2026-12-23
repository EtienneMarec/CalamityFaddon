using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.Items.SummonItems;
using CalamityMod.Items.Weapons.DraedonsArsenal;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.NPCs.Bumblebirb;
using CalamityMod.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Four items whose use was rewritten by the Fandom; Full Fandom only.
    /// - Wiki: Tracking Disk.txt — circles the nearest enemy, slashes it once and falls; shatters after 4 slashes, on a block or after a stealth strike.
    /// - Wiki: Yateveo Bloom.txt — swung at the ground, where damaging roses grow; right click throws a spear that bursts into 12 petals.
    /// - Wiki: Marksman Bow.txt — three arrows at once; wooden arrows become Marksman Arrows, which bounce off Midas Prime's coins.
    /// - Wiki: Exotic Pheromones.txt — a flare; fired from a Flare Gun in the Desert during the day, it calls The Magnificent Lightning Avian.
    /// </summary>
    public class FullFandomArsenal : GlobalItem
    {
        private static int Disk => ModContent.ItemType<AerialTracker>();
        private static int Bloom => ModContent.ItemType<YateveoBloom>();
        private static int Bow => ModContent.ItemType<MarksmanBow>();
        private static int Pheromones => ModContent.ItemType<ExoticPheromones>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.ModItem != null &&
            (entity.type == Disk || entity.type == Bloom || entity.type == Bow || entity.type == Pheromones);

        public override void SetDefaults(Item item)
        {
            if (item.type == Disk)
            {
                CalamityMod.Items.CalamityGlobalItem charge = item.Calamity();
                charge.UsesCharge = true;
                charge.MaxCharge = 50f;
                charge.ChargePerUse = 0.08f;
                item.shoot = ModContent.ProjectileType<TrackingDiskThrow>();
            }
            else if (item.type == Bloom)
            {
                item.shoot = ModContent.ProjectileType<YateveoSwing>();
            }
            else if (item.type == Bow)
            {
                item.useTime = item.useAnimation = 18;
                item.useLimitPerAnimation = null;
                item.reuseDelay = 0;
                item.shoot = ModContent.ProjectileType<MarksmanArrow>();
            }
            else
            {
                item.useStyle = ItemUseStyleID.None;
                item.DamageType = DamageClass.Ranged;
                item.ammo = AmmoID.Flare;
                item.shoot = ModContent.ProjectileType<PheromoneFlare>();
                item.shootSpeed = 6f; // like the vanilla flares
                item.maxStack = 9999;
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) => FullFandomMechanics.ReplaceTooltip(Mod, item, tooltips,
            item.TryGetGlobalItem(out DiskWear wear) ? DiskWear.Max - wear.Slashes : 0);

        public override bool CanUseItem(Item item, Player player) =>
            item.type != Pheromones && (!item.TryGetGlobalItem(out DiskWear wear) || !wear.InFlight);

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (item.type == Disk && player.Calamity().StealthStrikeAvailable())
                velocity *= 6f; // "500% faster"
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == Disk)
            {
                Projectile disk = Projectile.NewProjectileDirect(source, position, velocity, ModContent.ProjectileType<TrackingDiskThrow>(), damage, knockback, player.whoAmI);
                disk.Calamity().stealthStrike = player.Calamity().StealthStrikeAvailable();
                if (item.TryGetGlobalItem(out DiskWear wear))
                    wear.InFlight = true;
                return false;
            }
            if (item.type == Bloom)
            {
                bool thrown = player.altFunctionUse == 2;
                Projectile.NewProjectile(source, position, velocity, thrown ? ModContent.ProjectileType<YateveoThrownSpear>() : ModContent.ProjectileType<YateveoSwing>(),
                    damage, knockback, player.whoAmI);
                return false;
            }
            if (item.type == Bow)
            {
                if (CalamityUtils.CheckWoodenAmmo(type, player))
                    type = ModContent.ProjectileType<MarksmanArrow>();
                for (int i = 0; i < 3; i++) // [choix] spread of 5 degrees on each side, 80 to 120% of the velocity
                    Projectile.NewProjectile(source, position, velocity.RotatedByRandom(MathHelper.ToRadians(5f)) * Main.rand.NextFloat(0.8f, 1.2f), type, damage, knockback, player.whoAmI);
                return false;
            }
            return true;
        }

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            Item disk = new(Disk), bow = ContentSamples.ItemsByType[Bow], bloom = ContentSamples.ItemsByType[Bloom], flare = ContentSamples.ItemsByType[Pheromones];
            test.Expect((disk.shoot == ModContent.ProjectileType<TrackingDiskThrow>() && disk.Calamity().MaxCharge == 50f && disk.Calamity().ChargePerUse == 0.08f) == full, "Tracking Disk: wiki attack and charge in Full Fandom only");
            test.Expect((bow.useTime == bow.useAnimation && bow.shoot == ModContent.ProjectileType<MarksmanArrow>()) == full, "Marksman Bow: three arrows at once in Full Fandom only");
            test.Expect((bloom.shoot == ModContent.ProjectileType<YateveoSwing>()) == full, "Yateveo Bloom: swung spear in Full Fandom only");
            test.Expect((flare.ammo == AmmoID.Flare && flare.useStyle == ItemUseStyleID.None && !flare.consumable) == full, "Exotic Pheromones: flare in Full Fandom only");
            if (!full)
                return;

            Player player = new();
            int[] left = new int[DiskWear.Max];
            player.inventory[3] = disk;
            for (int i = 0; i < DiskWear.Max; i++)
            {
                disk.GetGlobalItem<DiskWear>().InFlight = true;
                Item fallen = DiskWear.TakeBack(player, false);
                left[i] = fallen == null ? 0 : DiskWear.Max - fallen.GetGlobalItem<DiskWear>().Slashes;
                player.inventory[3] = disk = fallen ?? new Item(Disk);
            }
            disk.GetGlobalItem<DiskWear>().InFlight = true;
            bool stealth = DiskWear.TakeBack(player, true) == null && player.inventory[3].IsAir;
            test.Expect(left.SequenceEqual([3, 2, 1, 0]) && stealth, $"Tracking Disk: uses left after each slash {string.Join(", ", left)}; shattered by a stealth strike");

            Vector2 at = new(3200f, 1600f);
            Projectile coin = Projectile.NewProjectileDirect(null, at, Vector2.Zero, ModContent.ProjectileType<RicoshotCoin>(), 0, 0f, ai0: 2f);
            Projectile arrow = Projectile.NewProjectileDirect(null, at, new Vector2(10f, 0f), ModContent.ProjectileType<MarksmanArrow>(), 30, 0f);
            arrow.ModProjectile.AI();
            float bonus = arrow.Calamity().totalRicoshotDamageBonus, speed = arrow.velocity.Length();
            test.Expect(!coin.active && bonus == RicoshotCoin.GoldBonus && speed > 19f, $"Marksman Arrow: bounces off a gold coin (+{bonus:P0} damage, velocity {speed:0})");
            arrow.active = coin.active = false;
        }
    }

    /// <summary>State of a Tracking Disk. It stays in the inventory while it flies, so that nothing is lost when the player leaves the world.</summary>
    public class DiskWear : GlobalItem
    {
        public const int Max = 4;

        public int Slashes;
        public bool InFlight;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.type == ModContent.ItemType<AerialTracker>();

        public override void UpdateInventory(Item item, Player player)
        {
            if (InFlight && player.itemAnimation == 0 && !Main.projectile.Any(p => p.active && p.owner == player.whoAmI && p.type == ModContent.ProjectileType<TrackingDiskThrow>()))
                InFlight = false;
        }

        /// <summary>Removes the flying disk from the inventory after a slash; returns the worn disk to drop, or null if it shattered or was put away.</summary>
        public static Item TakeBack(Player player, bool shatter)
        {
            Item disk = player.inventory.FirstOrDefault(i => !i.IsAir && i.TryGetGlobalItem(out DiskWear w) && w.InFlight);
            if (disk == null)
                return null;
            Item fallen = disk.Clone();
            disk.TurnToAir();
            if (player.whoAmI == Main.myPlayer && player.selectedItem == 58)
                Main.mouseItem.TurnToAir();
            DiskWear wear = fallen.GetGlobalItem<DiskWear>();
            wear.InFlight = false;
            return shatter || ++wear.Slashes >= Max ? null : fallen;
        }

        public override void SaveData(Item item, TagCompound tag)
        {
            if (Slashes > 0)
                tag["slashes"] = Slashes;
        }

        public override void LoadData(Item item, TagCompound tag) => Slashes = tag.GetInt("slashes");

        public override void NetSend(Item item, BinaryWriter writer) => writer.Write((byte)Slashes);

        public override void NetReceive(Item item, BinaryReader reader) => Slashes = reader.ReadByte();
    }

    /// <summary>
    /// ai[0]: 0 flying, 1 circling, 2 slashing, 3 returning; ai[1]: timer; ai[2]: target.
    /// [choix] Detects enemies within 25 blocks, circles for a second, comes back undamaged after 45 frames without a target; blocks only
    /// break it while it flies straight.
    /// </summary>
    public class TrackingDiskThrow : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/DraedonsArsenal/AerialTracker";

        private ref float State => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private bool Stealth => Projectile.Calamity().stealthStrike;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 900;
        }

        public override bool? CanDamage() => Stealth || State == 2f ? null : false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.rotation += 0.35f;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.1f);
            Timer++;
            if (Stealth)
            {
                Projectile.extraUpdates = 3; // at this speed, it would go through its target
                if (Timer == 1f)
                    Projectile.velocity /= 4f;
                if (Timer > 240f)
                    Shatter();
                return;
            }
            if (State == 1f || State == 2f)
            {
                NPC target = Main.npc[(int)Projectile.ai[2]];
                if (!target.CanBeChasedBy())
                    ChangeState(3f);
                else if (State == 1f)
                {
                    float radius = 80f + Math.Max(target.width, target.height) / 2f;
                    float angle = (Projectile.Center - target.Center).ToRotation() + 0.14f;
                    Vector2 goal = target.Center + angle.ToRotationVector2() * radius;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * Math.Min(18f, Projectile.Distance(goal)) + target.velocity, 0.35f);
                    if (Timer > 60f)
                    {
                        ChangeState(2f);
                        SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
                    }
                }
                else
                    Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 22f;
                return;
            }
            if (State == 3f)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(player.Center) * 16f;
                if (Projectile.Hitbox.Intersects(player.Hitbox))
                    Projectile.Kill();
                return;
            }
            NPC nearest = Projectile.Center.ClosestNPCAt(400f);
            if (nearest != null)
            {
                Projectile.ai[2] = nearest.whoAmI;
                ChangeState(1f);
            }
            else if (Timer > 45f)
                ChangeState(3f);
        }

        private void ChangeState(float state)
        {
            State = state;
            Timer = 0f;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Stealth)
            {
                Shatter();
                return;
            }
            Item fallen = DiskWear.TakeBack(Main.player[Projectile.owner], false);
            if (fallen == null)
                Break();
            else
            {
                int index = Item.NewItem(Projectile.GetSource_DropAsItem(), Projectile.Hitbox, fallen);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, number: index, number2: 1f);
            }
            Projectile.Kill();
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Shatter();
            return false;
        }

        private void Shatter()
        {
            if (Projectile.owner == Main.myPlayer)
                DiskWear.TakeBack(Main.player[Projectile.owner], true);
            Break();
            Projectile.Kill();
        }

        private void Break()
        {
            SoundEngine.PlaySound(SoundID.Shatter, Projectile.Center);
            for (int i = 0; i < 20; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, i % 2 == 0 ? DustID.Iron : DustID.Torch, Scale: 1.3f);
        }
    }

    /// <summary>What every attack of the Yateveo Bloom shares.</summary>
    public abstract class YateveoAttack : ModProjectile
    {
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 180);
            target.AddBuff(BuffID.Venom, 120);
        }

        protected void Petals(int count, Func<int, Vector2> velocity, float damage)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity(i), ModContent.ProjectileType<YateveoPetal>(), Math.Max(1, (int)(Projectile.damage * damage)), 0f, Projectile.owner);
        }
    }

    /// <summary>The held spear: comes down in front of the player as long as the button is held. ai[0]: progress of the swing; ai[1]: side.</summary>
    public class YateveoSwing : YateveoAttack
    {
        private const float Length = 104f;
        private const int GroundSearch = 6, MaxRoses = 3; // [choix]

        public override string Texture => "CalamityFandom/Content/Projectiles/YateveoSpear";

        private Player Owner => Main.player[Projectile.owner];
        private float Angle => MathHelper.Lerp(-1.9f, 0.7f, MathF.Pow(Projectile.ai[0], 1.5f));
        private Vector2 Direction => new Vector2(MathF.Cos(Angle) * Projectile.ai[1], MathF.Sin(Angle));

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player player = Owner;
            if (!player.active || player.dead || player.CCed || player.noItems)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.ai[1] == 0f)
                Projectile.ai[1] = Projectile.velocity.X < 0f ? -1f : 1f;
            Projectile.ai[0] += 1f / Math.Max(6f, player.itemAnimationMax);
            if (Projectile.ai[0] >= 1f)
            {
                Strike(player);
                if (Main.myPlayer == Projectile.owner)
                {
                    if (!player.channel)
                    {
                        Projectile.Kill();
                        return;
                    }
                    Projectile.ai[1] = Main.MouseWorld.X < player.Center.X ? -1f : 1f;
                    Projectile.netUpdate = true;
                }
                Projectile.ai[0] = 0f;
                Projectile.ResetLocalNPCHitImmunity();
                SoundEngine.PlaySound(SoundID.Item1, player.Center);
            }
            Projectile.timeLeft = 2;
            Projectile.Center = player.MountedCenter + Direction * Length;
            player.ChangeDir((int)Projectile.ai[1]);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = player.itemAnimation = 2;
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Direction.ToRotation() - MathHelper.PiOver2);
        }

        private void Strike(Player player)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Vector2 tip = player.MountedCenter + Direction * Length;
            Point tile = tip.ToTileCoordinates();
            for (int i = -2; i <= GroundSearch; i++)
            {
                Point below = new(tile.X, tile.Y + i);
                if (!WorldGen.InWorld(below.X, below.Y, 5) || !WorldGen.SolidOrSlopedTile(below.X, below.Y) && !TileID.Sets.Platforms[Main.tile[below].TileType] || WorldGen.SolidTile(below.X, below.Y - 1))
                    continue;
                int rose = ModContent.ProjectileType<YateveoRose>();
                List<Projectile> roses = [.. Main.projectile.Where(p => p.active && p.owner == Projectile.owner && p.type == rose).OrderBy(p => p.timeLeft)];
                if (roses.Count >= MaxRoses)
                    roses[0].Kill();
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), below.ToWorldCoordinates(8f, -14f), Vector2.Zero, rose, Projectile.damage / 3, Projectile.knockBack / 3f, Projectile.owner);
                Collision.HitTiles(below.ToWorldCoordinates(0f, 0f), new Vector2(0f, 4f), 16, 16);
                return;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 start = Owner.MountedCenter;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, start + Direction * (Length + 8f), 26f, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Owner.MountedCenter + new Vector2(0f, Owner.gfxOffY) - Main.screenPosition, null, lightColor, Direction.ToRotation() + MathHelper.PiOver4,
                new Vector2(4f, texture.Height - 4f), Length / 104f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>[choix] Lives 3 seconds, deals a third of the damage twice per second, one chance in two of petals every 45 frames.</summary>
    public class YateveoRose : YateveoAttack
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/YateveoRose";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Projectile.scale = Utils.GetLerpValue(180f, 168f, Projectile.timeLeft, true) * Utils.GetLerpValue(0f, 12f, Projectile.timeLeft, true);
            if (Projectile.timeLeft % 45 == 0 && Main.rand.NextBool())
                Petals(2, _ => new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-8f, -6f)), 0.75f);
        }
    }

    public class YateveoThrownSpear : YateveoAttack
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/YateveoSpear";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (Projectile.timeLeft < 270)
                Projectile.velocity.Y += 0.12f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
            Petals(12, i => (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 6f, 1f / 3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // The hitbox is the flower, at the end of the stem
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, new Vector2(texture.Width - 14f, 14f), 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Pierces without limit, slowly floats downward.</summary>
    public class YateveoPetal : YateveoAttack
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FlowerPetal;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.frame = Main.rand.Next(3);

        public override void AI()
        {
            Projectile.velocity.X *= 0.97f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.18f, 1.6f);
            Projectile.rotation += Projectile.velocity.X * 0.05f + 0.03f;
            Projectile.Opacity = Utils.GetLerpValue(0f, 30f, Projectile.timeLeft, true);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }
    }

    /// <summary>Bounces off the coins of Midas Prime like Calamity's Marksman Shots, with their damage bonus; twice as fast afterwards.</summary>
    public class MarksmanArrow : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/MarksmanArrow";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.arrow = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            bool bounced = Projectile.ai[0] > 0f;
            if (!bounced && Projectile.timeLeft < 560)
                Projectile.velocity.Y += 0.05f;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.05f, 0.3f, 0.5f);

            Projectile[] coins = Projectile.GetAvailableCoins();
            Projectile coin = coins.FirstOrDefault(c => c.type == ModContent.ProjectileType<RicoshotCoin>() && c.Hitbox.Intersects(Projectile.Hitbox));
            if (coin == null)
                return;
            RicoshotTarget target = Projectile.FindRicochetTarget(Projectile.Center, [.. coins.Where(c => c != coin)], true);
            Vector2 direction = target.IsValid ? Projectile.SafeDirectionTo(target.pos) : Projectile.velocity.SafeNormalize(Vector2.UnitX);
            Projectile.velocity = direction * (bounced ? Projectile.velocity.Length() : 20f);
            Projectile.Calamity().totalRicoshotDamageBonus += coin.ai[0] switch
            {
                1f => bounced ? RicoshotCoin.SilverMulticoinBonus : RicoshotCoin.SilverBonus,
                2f => bounced ? RicoshotCoin.GoldMulticoinBonus : RicoshotCoin.GoldBonus,
                _ => bounced ? RicoshotCoin.CopperMulticoinBonus : RicoshotCoin.CopperBonus,
            };
            Projectile.ai[0]++;
            Projectile.netUpdate = true;
            coin.localAI[0] = Projectile.ai[0];
            coin.Kill();
            SoundEngine.PlaySound(SoundID.CoinPickup, Projectile.Center);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 6; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BlueTorch);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height - 8f); // the hitbox is the point
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                bool trail = i > 0;
                if (trail && Projectile.ai[0] == 0f)
                    continue;
                Vector2 position = (trail ? Projectile.oldPos[i] + Projectile.Size / 2f : Projectile.Center) - Main.screenPosition;
                Color color = trail ? new Color(60, 160, 255, 0) * (0.5f * (1f - i / (float)Projectile.oldPos.Length)) : Color.Lerp(lightColor, Color.White, 0.4f);
                Main.EntitySpriteDraw(texture, position, null, color, trail ? Projectile.oldRot[i] : Projectile.rotation, origin, 1f, SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>[choix] Calls the boss after half a second of flight, only if the fight can start.</summary>
    public class PheromoneFlare : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Flare;

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Flare);
            AIType = ProjectileID.Flare;
        }

        internal static bool CanCall(Player player) =>
            player.ZoneDesert && Main.dayTime && !BossRushEvent.BossRushActive && !NPC.AnyNPCs(ModContent.NPCType<Dragonfolly>());

        public override void PostAI()
        {
            Player player = Main.player[Projectile.owner];
            if (++Projectile.localAI[2] != 30f || Projectile.owner != Main.myPlayer || !CanCall(player))
                return;
            CalamityUtils.SpawnBossUsingItem<Dragonfolly>(player, SoundID.Roar);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 140, 220, 160);
    }

    /// <summary>Wiki: The Magnificent Lightning Avian.txt — fought in the Desert: no longer enraged there. Its infobox keeps the Jungle.</summary>
    public class DesertAvian : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => FandomMode.IsFull && entity.type == ModContent.NPCType<Dragonfolly>();

        public override bool PreAI(NPC npc)
        {
            if (npc.HasValidTarget && Main.player[npc.target].ZoneDesert)
                npc.localAI[1] = 0f; // Calamity's timer of the enrage outside of the Jungle
            return true;
        }
    }
}
