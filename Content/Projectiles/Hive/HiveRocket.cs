using System;
using System.Collections.Generic;
using CalamityFandom.Common.Legacy;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Projectiles.Hive
{
    /// <summary>
    /// Every rocket of The Hive (Full Fandom); data in <see cref="HiveRockets"/>. ai[0]: <see cref="HiveType"/>; ai[1]: 1 for a rocket released by another
    /// one (half damage, never releases more rockets than its row says); ai[2]: state of the rocket (bounce, surface, thrown).
    /// Wiki: The Hive.txt
    /// </summary>
    public class HiveRocket : ModProjectile
    {
        private const int Columns = 13, Rows = 4;

        private bool exploding;

        public HiveType Kind => (HiveType)(int)Projectile.ai[0];
        private bool Child => Projectile.ai[1] == 1f;
        private ref float State => ref Projectile.ai[2];
        private ref float Time => ref Projectile.localAI[0];
        private HiveSpec Spec => HiveRockets.Spec(Kind);
        private bool Mine => Projectile.owner == Main.myPlayer;

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override bool ShouldUpdatePosition() => true;

        public override void AI()
        {
            if (Time++ == 0f)
                Launch();
            Projectile.rotation = Projectile.velocity == Vector2.Zero ? Projectile.rotation : Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Trail();

            switch (Kind)
            {
                case HiveType.StingerRocket:
                case HiveType.PlagueHomingMissile:
                case HiveType.StingerMissile when Child:
                    if (Time > 10f)
                        CalamityUtils.HomeInOnNPC(Projectile, true, 600f, 15f, 18f);
                    break;
                case HiveType.BeeOrdnance:
                    Fall();
                    break;
                case HiveType.StingerWarhead when Mine && Time % 8f == 0f:
                    Glob(HiveGlob.PollenKind, Main.rand.NextVector2Circular(2f, 2f));
                    break;
                case HiveType.DiseaseRPG when Mine && Time % 8f == 0f:
                    Glob(HiveGlob.DiseaseKind, Main.rand.NextVector2Circular(3f, 3f));
                    break;
                case HiveType.FlareRocket when Time % 12f == 0f:
                    Burst();
                    break;
                case HiveType.BeeRocket when Mine && Time % 12f == 0f:
                    HiveBee.Release(Projectile, 1, HiveBeeEffect.Intercept);
                    break;
                case HiveType.StingerBomb:
                    Projectile.velocity *= 1.03f;
                    PassClouds();
                    break;
                case HiveType.StingerRPG:
                    PassClouds();
                    break;
                case HiveType.BlightNuke when Mine && Time % 10f == 0f:
                    foreach (NPC npc in Main.ActiveNPCs)
                        if (npc.friendly && npc.Hitbox.Intersects(Projectile.Hitbox))
                            HiveBee.Release(Projectile, 1, HiveBeeEffect.None);
                    break;
                case HiveType.BlightMissile when State > 0f:
                    Crawl();
                    break;
                case HiveType.TaintedBeeRPG:
                    Tainted();
                    break;
            }
            if (Projectile.velocity.Length() > 40f)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 40f;
        }

        private void Launch()
        {
            if (Kind == HiveType.BlightRPG)
                Projectile.tileCollide = false;
            if (Kind == HiveType.MeteorRocket)
                Projectile.penetrate = 2;
            if (Kind == HiveType.TaintedBeeRPG)
                Projectile.timeLeft = 900;
            if (Kind == HiveType.BlightMissile)
                Projectile.timeLeft = 300;
            // Runs on every client and on the server: the world's count stays the same everywhere
            if (Kind == HiveType.BeeWarhead && !Child)
                HiveSystem.BeeWarheads++;
        }

        private void Trail()
        {
            if (Main.dedServ || Projectile.velocity.Length() < 1f)
                return;
            // "A green velocity rocket"
            Dust fire = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * 14f, Kind == HiveType.DiseaseRPG ? DustID.GreenTorch : DustID.Torch,
                -Projectile.velocity * 0.15f + Main.rand.NextVector2Circular(0.6f, 0.6f), 100, default, 1.5f);
            fire.noGravity = true;
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(fire.position, DustID.Smoke, fire.velocity, 120, default, 1.1f).noGravity = true;
        }

        private void Fall()
        {
            Projectile.velocity.X *= 0.97f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
        }

        /// <summary>Tainted Bee RPG: lies on the ground among its enemy bees until a player picks it up and throws it.</summary>
        private void Tainted()
        {
            if (State == 1f)
            {
                Projectile.velocity.Y += 0.12f;
                return;
            }
            Fall();
            if (Main.netMode != NetmodeID.MultiplayerClient && Time % 90f == 0f)
                HiveSystem.EnemyBee(Projectile, false);
            Player owner = Main.player[Projectile.owner];
            if (!Mine || Time < 30f || owner.dead || !owner.Hitbox.Intersects(Projectile.Hitbox))
                return;
            State = 1f;
            Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(-Vector2.UnitY) * 16f;
            Projectile.timeLeft = 180;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
        }

        /// <summary>Blight Missile: follows the surface it touched; State: 1 to 4, the side the surface is on.</summary>
        private void Crawl()
        {
            Vector2 into = State switch { 1f => Vector2.UnitX, 2f => -Vector2.UnitX, 3f => Vector2.UnitY, _ => -Vector2.UnitY };
            Vector2 along = Projectile.velocity - into * Vector2.Dot(Projectile.velocity, into);
            if (along.Length() < 1f)
                along = new Vector2(into.Y, -into.X);
            Projectile.velocity = Vector2.Normalize(along) * 13f + into * 3f;
        }

        private void PassClouds()
        {
            foreach (Projectile cloud in Main.ActiveProjectiles)
            {
                if (cloud.owner != Projectile.owner || cloud.ModProjectile is not HiveCloud gas || !cloud.Hitbox.Intersects(Projectile.Hitbox) || !gas.Visited.Add(Projectile.identity))
                    continue;
                if (Kind == HiveType.StingerBomb)
                    Projectile.velocity *= 1.3f;
                if (Mine)
                    HiveBee.Release(Projectile, 3, HiveBeeEffect.None);
            }
        }

        private void Glob(int kind, Vector2 velocity) => Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<HiveGlob>(),
            Projectile.damage / 4, 0f, Projectile.owner, kind);

        /// <summary>Small burst in the air: a third of the damage around the rocket.</summary>
        private void Burst()
        {
            for (int i = 0; i < 12; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.6f).noGravity = true;
            if (Mine)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<HiveBlast>(), Projectile.damage / 3, 1f, Projectile.owner, Spec.Debuff);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            bool sideways = Projectile.velocity.X != oldVelocity.X;
            switch (Kind)
            {
                case HiveType.MeteorRocket when State == 0f:
                    // One bounce or one enemy, not both
                    State = 1f;
                    Projectile.penetrate = 1;
                    Projectile.velocity = new Vector2(sideways ? -oldVelocity.X : oldVelocity.X, Projectile.velocity.Y != oldVelocity.Y ? -oldVelocity.Y : oldVelocity.Y);
                    return false;
                case HiveType.BlightMissile:
                    State = sideways ? oldVelocity.X > 0f ? 1f : 2f : oldVelocity.Y > 0f ? 3f : 4f;
                    Projectile.velocity = sideways ? new Vector2(0f, oldVelocity.Y == 0f ? -13f : oldVelocity.Y) : new Vector2(oldVelocity.X == 0f ? 13f : oldVelocity.X, 0f);
                    return false;
                case HiveType.BeeOrdnance:
                case HiveType.TaintedBeeRPG when State == 0f:
                    Projectile.velocity.X *= 0.8f;
                    return false;
            }
            return true;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (Kind == HiveType.BeeOrdnance || Kind == HiveType.TaintedBeeRPG && State == 0f)
                return false;
            // Explosions stop at walls, except the Goliath Mortar's (its page row says so)
            if (exploding && Kind != HiveType.GoliathMortar && !Collision.CanHitLine(Projectile.Center, 1, 1, target.Center, 1, 1))
                return false;
            return null;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            bool airborne = target.noGravity || target.velocity.Y != 0f;
            if (Kind == HiveType.PlagueRocket && airborne && !HiveSystem.IsEnemyBee(target))
                modifiers.SourceDamage *= 1.5f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Only the bees and the clouds of these rockets carry their debuff
            if (Spec.Debuff > 0 && Kind != HiveType.BeeBomb)
                target.AddBuff(Spec.Debuff, 180);
            if (Kind is HiveType.PlagueGrenade or HiveType.GoliathRPG)
                target.GetGlobalNPC<HiveNPC>().Pollinate(Kind == HiveType.PlagueGrenade);
            if (Kind == HiveType.MeteorRocket && !exploding)
                State = 1f;
        }

        public override void OnKill(int timeLeft)
        {
            if (Kind == HiveType.BeeOrdnance)
                return; // It's a dud
            exploding = true;
            Projectile.ExpandHitboxBy(Child ? Math.Min(Spec.Blast, 80) : Spec.Blast);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = Child ? 0.4f : 0.8f }, Projectile.Center);
            for (int i = 0; i < (Child ? 12 : 30); i++)
                Dust.NewDustPerfect(Projectile.Center, i % 3 == 0 ? DustID.Smoke : DustID.Torch, Main.rand.NextVector2Circular(7f, 7f), 100, default, 2f).noGravity = i % 3 != 0;

            Effects(Kind);
            if (Kind != HiveType.PestilentOrdnance || !Mine)
                return;
            // Repeats up to three previous rockets
            foreach (HiveType echo in Main.player[Projectile.owner].GetModPlayer<HivePlayer>().Previous)
                Effects(echo);
        }

        /// <summary>What a rocket leaves behind when it explodes (also used by the echoes of the Pestilent Ordnance, on the owner's side).</summary>
        private void Effects(HiveType type)
        {
            HiveSpec spec = HiveRockets.Spec(type);
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (type == HiveType.PestilentMissile)
                    for (int i = 0; i < 3; i++)
                        HiveSystem.EnemyBee(Projectile, true);
                if (type is HiveType.HiveGrenade or HiveType.PestilentWarhead)
                    HiveSystem.Convert(Projectile.Center, type == HiveType.HiveGrenade ? BiomeConversionID.Corruption : BiomeConversionID.Hallow);
            }
            if (!Mine)
                return;

            if (spec.Bees > 0)
                HiveBee.Release(Projectile, spec.Bees, spec.BeeEffect);
            if (type == HiveType.StingerMissile && Child)
                HiveBee.Release(Projectile, 1, HiveBeeEffect.None);
            if (spec.Cloud is Color color && !Child)
                HiveCloud.Release(Projectile, spec.Effect, color);

            switch (type)
            {
                case HiveType.GoliathBomb when !Child:
                    Cluster(HiveType.GoliathBomb, 4);
                    break;
                case HiveType.StingerMissile when !Child:
                    Cluster(HiveType.StingerMissile, 4);
                    break;
                case HiveType.HiveRocket:
                    Cluster(HiveType.StingerNuke, 2);
                    break;
                case HiveType.StingerNuke:
                    Cluster(HiveType.BlightRPG, 3);
                    break;
                case HiveType.GoliathWarhead:
                    Main.player[Projectile.owner].AddBuff(ModContent.BuffType<Plague>(), 180);
                    break;
                case HiveType.DiseaseBomb:
                    const int Radius = 3;
                    Point center = Projectile.Center.ToTileCoordinates();
                    int left = Math.Max(center.X - Radius, 0), right = Math.Min(center.X + Radius, Main.maxTilesX);
                    int top = Math.Max(center.Y - Radius, 0), bottom = Math.Min(center.Y + Radius, Main.maxTilesY);
                    Projectile.ExplodeTiles(Projectile.Center, Radius, left, right, top, bottom, Projectile.ShouldWallExplode(Projectile.Center, Radius, left, right, top, bottom));
                    break;
            }
        }

        private void Cluster(HiveType type, int count)
        {
            float start = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (start + MathHelper.TwoPi * i / count).ToRotationVector2() * 9f, Type,
                    Math.Max(1, Projectile.damage / 2), Projectile.knockBack / 2f, Projectile.owner, (float)type, 1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int cell = (int)Kind;
            Rectangle frame = texture.Frame(Columns, Rows, cell % Columns, cell / Columns);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2f,
                Child ? 0.7f : 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>One-tick explosion (bursts of the Flare Rocket, bees of the Bee Mortar, clouds of the Plague RPG). ai[0]: debuff.</summary>
    public class HiveBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 90;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ > 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f }, Projectile.Center);
            for (int i = 0; i < 14; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.7f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] > 0f)
                target.AddBuff((int)Projectile.ai[0], 180);
        }
    }

    /// <summary>Drops left along the way. ai[0]: pollen (Stinger Warhead) or disease (Disease RPG, sticks to surfaces and goes through debuffs up to the Plague).</summary>
    public class HiveGlob : ModProjectile
    {
        public const int PollenKind = 0, DiseaseKind = 1;

        /// <summary>[choix] The page only names the last one.</summary>
        private static readonly int[] Cycle = { BuffID.Poisoned, BuffID.OnFire, BuffID.Frostburn, BuffID.CursedInferno, BuffID.Ichor, BuffID.Venom };

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            bool disease = Projectile.ai[0] == DiseaseKind;
            if (disease)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 10f);
            else
                Projectile.velocity *= 0.97f;
            Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), disease ? DustID.GreenTorch : DustID.YellowTorch, Vector2.Zero, 100, default, 1.2f);
            dust.noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == DiseaseKind)
                Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == PollenKind)
            {
                target.GetGlobalNPC<HiveNPC>().Pollinate(false);
                return;
            }
            int step = (300 - Projectile.timeLeft) / 30;
            target.AddBuff(step < Cycle.Length ? Cycle[step] : ModContent.BuffType<Plague>(), 180);
        }
    }

    /// <summary>Colored cloud of a rocket, three seconds. ai[0]: <see cref="HiveCloudEffect"/>; ai[1]: color; ai[2]: 1 for an invisible cloud.</summary>
    public class HiveCloud : ModProjectile
    {
        public const int Lifetime = 180;

        /// <summary>Rockets that already crossed this cloud.</summary>
        public readonly HashSet<int> Visited = new();

        private int critters;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public HiveCloudEffect Effect => (HiveCloudEffect)(int)Projectile.ai[0];

        protected override bool CloneNewInstances => false;

        public static void Release(Projectile rocket, HiveCloudEffect effect, Color color) => Projectile.NewProjectile(rocket.GetSource_FromThis(), rocket.Center,
            effect == HiveCloudEffect.Bounce ? Main.rand.NextVector2CircularEdge(5f, 5f) : Vector2.Zero, ModContent.ProjectileType<HiveCloud>(), Math.Max(1, rocket.damage / 4), 0f, rocket.owner,
            (float)effect, color.R << 16 | color.G << 8 | color.B, color.A == 0 ? 1f : 0f);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 110;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Lifetime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 20;
            fallThrough = false;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void AI()
        {
            Projectile.tileCollide = Effect == HiveCloudEffect.Bounce;
            int age = Lifetime - Projectile.timeLeft;
            if (!Main.dedServ && Projectile.ai[2] == 0f)
            {
                int rgb = (int)Projectile.ai[1];
                Color color = new(rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255);
                for (int i = 0; i < 2; i++)
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(50f, 50f), DustID.TintableDust, Main.rand.NextVector2Circular(0.8f, 0.8f), 120, color, 2f);
                    dust.noGravity = true;
                }
            }

            bool mine = Projectile.owner == Main.myPlayer;
            switch (Effect)
            {
                case HiveCloudEffect.Bees when mine && age % 60 == 30:
                    HiveBee.Release(Projectile, 1, HiveBeeEffect.None);
                    break;
                case HiveCloudEffect.HomingBees:
                    if (mine && age % 60 == 30)
                        HiveBee.Release(Projectile, 1, HiveBeeEffect.None);
                    CalamityUtils.HomeInOnNPC(Projectile, true, 500f, 5f, 20f);
                    break;
                case HiveCloudEffect.Explode when mine && age == 60:
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<HiveBlast>(), Projectile.damage * 2, 2f, Projectile.owner);
                    Projectile.Kill();
                    break;
                case HiveCloudEffect.Crimson when age == 60 && Main.netMode != NetmodeID.MultiplayerClient:
                    HiveSystem.Convert(Projectile.Center, BiomeConversionID.Crimson);
                    break;
                case HiveCloudEffect.Critters when age % 20 == 0 && Main.netMode != NetmodeID.MultiplayerClient && critters < 3:
                    // Page: endless friendly NPCs, down to a corrupted save. Three rabbits per cloud here
                    foreach (Projectile bee in Main.ActiveProjectiles)
                    {
                        if (!HiveBee.IsBee(bee) || !bee.Hitbox.Intersects(Projectile.Hitbox))
                            continue;
                        critters++;
                        int rabbit = NPC.NewNPC(Projectile.GetSource_FromThis(), (int)bee.Center.X, (int)bee.Center.Y, NPCID.Bunny);
                        if (rabbit < Main.maxNPCs)
                            Main.npc[rabbit].SpawnedFromStatue = true;
                        break;
                    }
                    break;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Effect == HiveCloudEffect.Plague)
                target.AddBuff(ModContent.BuffType<Plague>(), 180);
        }
    }
}
