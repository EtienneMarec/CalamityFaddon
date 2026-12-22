using System;
using System.Linq;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Onyx Overlord_s Gunsaw.txt — Epilogue chainsaw, held out: full damage on contact, circling saw blades whose
    /// range and damage grow over 1.5 seconds, and bursts of bullets. Same in both modes.
    /// </summary>
    public class OnyxOverlordsGunsaw : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 132;
            Item.height = 54;
            Item.damage = 6514;
            Item.crit = 19; // 23% with the base 4%
            Item.knockBack = 15f;
            Item.useTime = Item.useAnimation = 23;
            Item.axe = 9001 / 5; // the game shows five times this value
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = Item.noUseGraphic = Item.channel = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ModContent.ProjectileType<OnyxGunsawHoldout>();
            Item.shootSpeed = 1f;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(gold: 75);
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;

        // Without the Onyx Gun Parts of the page, which have no page of their own: WikiRecipes rewrites this recipe
        // as soon as that item exists
        public override void AddRecipes() => CreateRecipe()
            .AddIngredient(ModContent.ItemType<OnyxGunblade>())
            .AddIngredient(ModContent.ItemType<PhotonRipper>())
            .AddIngredient(ModContent.ItemType<ShadowspecBar>(), 20)
            .AddTile(ModContent.TileType<DraedonsForge>())
            .Register();

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            test.Expect(OnyxGunsawHoldout.BladeRatio(0) == 0.08f && Math.Abs(OnyxGunsawHoldout.BladeRatio(OnyxGunsawHoldout.ChargeTime) - 0.2056f) < 0.0001f,
                "Onyx Overlord's Gunsaw: blades from 8% to 20.56% of the damage");
            int recipes = Main.recipe.Take(Recipe.numRecipes).Count(r => !r.Disabled && r.createItem.type == Type && r.HasIngredient(ModContent.ItemType<PhotonRipper>()));
            test.Expect(recipes == 1, $"Onyx Overlord's Gunsaw: {recipes} recipe, with the Photon Ripper");
        });
    }

    /// <summary>The held chainsaw ("Somewhat Cost-Efficient Chainsaw" on the page). ai[0] = time held.</summary>
    public class OnyxGunsawHoldout : ModProjectile
    {
        public const int ChargeTime = 90;
        private const int BladeRate = 6, BurstRate = 18, BurstBullets = 4;
        private const float MinReach = 240f, MaxReach = 880f, BulletRatio = 0.08f;

        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/OnyxOverlordsGunsaw";

        private Player Owner => Main.player[Projectile.owner];
        private float Charge => MathHelper.Clamp(Projectile.ai[0] / ChargeTime, 0f, 1f);

        public static float BladeRatio(float time) => MathHelper.Lerp(0.08f, 0.2056f, MathHelper.Clamp(time / ChargeTime, 0f, 1f));

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 54;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ContinuouslyUpdateDamageStats = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.CCed || owner.noItems || !owner.channel || owner.HeldItem.type != ModContent.ItemType<OnyxOverlordsGunsaw>())
            {
                Projectile.Kill();
                return;
            }
            Vector2 hand = owner.RotatedRelativePoint(owner.MountedCenter);
            if (Main.myPlayer == Projectile.owner)
            {
                Vector2 aim = (Main.MouseWorld - hand).SafeNormalize(Vector2.UnitX * owner.direction);
                Vector2 turned = Vector2.Lerp(Projectile.velocity, aim, 0.3f).SafeNormalize(aim);
                if (Vector2.DistanceSquared(turned, Projectile.velocity) > 0.0001f)
                    Projectile.netUpdate = true;
                Projectile.velocity = turned;
            }
            Vector2 direction = Projectile.velocity;
            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);
            Projectile.Center = hand + direction * 40f * Projectile.scale + Main.rand.NextVector2Circular(1.4f, 1.4f);
            Projectile.direction = Projectile.spriteDirection = direction.X >= 0f ? 1 : -1;
            Projectile.rotation = direction.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi);
            Projectile.timeLeft = 2;
            owner.heldProj = Projectile.whoAmI;
            owner.ChangeDir(Projectile.direction);
            owner.itemTime = owner.itemAnimation = 2;
            owner.itemRotation = (direction * Projectile.direction).ToRotation();

            if (Projectile.soundDelay <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item22, Projectile.Center);
                Projectile.soundDelay = (int)MathHelper.Lerp(28f, 12f, Charge);
            }
            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + direction * Main.rand.NextFloat(10f, 60f) * Projectile.scale, DustID.Shadowflame, direction.RotatedByRandom(0.6) * 4f);
                dust.noGravity = true;
            }
            Fire(hand, direction);
            Projectile.ai[0]++;
        }

        private void Fire(Vector2 hand, Vector2 direction)
        {
            bool blade = Projectile.ai[0] % BladeRate == BladeRate - 1, burst = Projectile.ai[0] % BurstRate == BurstRate - 1;
            if (burst)
                SoundEngine.PlaySound(SoundID.Item36 with { Volume = 0.6f }, Projectile.Center);
            if (Main.myPlayer != Projectile.owner)
                return;
            Vector2 tip = hand + direction * 90f * Projectile.scale;
            if (blade)
            {
                // Past the cursor, or at the end of the range of the charge
                float reach = Math.Min(MathHelper.SmoothStep(MinReach, MaxReach, Charge), Math.Max(100f, Vector2.Distance(hand, Main.MouseWorld) + 32f));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), hand + direction * 30f, direction * 14f, ModContent.ProjectileType<OnyxSawblade>(),
                    (int)(Projectile.damage * BladeRatio(Projectile.ai[0])), 0f, Projectile.owner, reach, 0f, Main.rand.NextBool() ? 1f : -1f);
            }
            if (burst)
            {
                for (int i = 0; i < BurstBullets; i++)
                {
                    int bullet = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Collision.CanHit(hand, 1, 1, tip, 1, 1) ? tip : hand,
                        direction.RotatedByRandom(0.14) * Main.rand.NextFloat(14f, 18f), ProjectileID.BulletHighVelocity, (int)(Projectile.damage * BulletRatio), 2f, Projectile.owner);
                    if (bullet < Main.maxProjectiles)
                        Main.projectile[bullet].DamageType = DamageClass.Melee;
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 half = Projectile.velocity * 62f * Projectile.scale;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - half * 0.4f, Projectile.Center + half, 40f * Projectile.scale, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f,
                Projectile.scale, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    /// <summary>Flies out to its reach, then circles back to the player. Cuts the trees it crosses.
    /// ai[0] = reach, ai[1] = distance flown (-1: coming back), ai[2] = side of the turn.</summary>
    public class OnyxSawblade : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 36;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.rotation += 0.35f * Projectile.ai[2];
            if (Projectile.ai[1] >= 0f)
            {
                Projectile.ai[1] += Projectile.velocity.Length();
                if (Projectile.ai[1] >= Projectile.ai[0])
                {
                    Projectile.ai[1] = -1f;
                    Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.PiOver2 * Projectile.ai[2]);
                }
            }
            else
            {
                // The turn tightens with time, so that a blade never orbits a moving player forever
                Projectile.localAI[0]++;
                float angle = Projectile.velocity.ToRotation().AngleTowards(Projectile.AngleTo(owner.Center), 0.07f + Projectile.localAI[0] * 0.002f);
                Projectile.velocity = angle.ToRotationVector2() * Math.Max(14f, owner.velocity.Length() + 6f);
                if (Projectile.DistanceSQ(owner.Center) < 40f * 40f)
                    Projectile.Kill();
            }
            if (Main.myPlayer == Projectile.owner)
                CutTrees();
        }

        private void CutTrees()
        {
            Point from = Projectile.position.ToTileCoordinates(), to = Projectile.BottomRight.ToTileCoordinates();
            for (int x = from.X; x <= to.X; x++)
            {
                for (int y = from.Y; y <= to.Y; y++)
                {
                    if (!WorldGen.InWorld(x, y, 5))
                        continue;
                    Tile tile = Main.tile[x, y];
                    if (!tile.HasTile || !Main.tileAxe[tile.TileType] || !WorldGen.CanKillTile(x, y))
                        continue;
                    WorldGen.KillTile(x, y);
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                float fade = 1f - i / (float)Projectile.oldPos.Length;
                Main.EntitySpriteDraw(texture, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, (i == 0 ? Color.White : new Color(150, 60, 200, 0) * 0.5f) * fade,
                    Projectile.oldRot[i], texture.Size() / 2f, Projectile.scale, SpriteEffects.None);
            }
            return false;
        }
    }
}
