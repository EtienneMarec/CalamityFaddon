using System;
using CalamityFandom.Common.Modes;
using CalamityFandom.Content.NPCs.TheCauldron;
using CalamityFandom.Content.Projectiles.Cauldron;
using CalamityMod;
using CalamityMod.Items.Weapons.Rogue;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Weapons of The Cauldron: names of its page only, no page of their own: Calamity++ only (22/12). [choix] All their values: the
// level of a boss fought with Hellstone gear. They all inflict Infernal (10 life per second).

namespace CalamityFandom.Content.Items.CalamityPlus.Cauldron
{
    public abstract class CauldronWeapon : CauldronItem
    {
        protected void Weapon(int damage, DamageClass type, int use, float knockback, int shoot, float speed, int mana = 0)
        {
            Item.damage = damage;
            Item.DamageType = type;
            Item.useTime = Item.useAnimation = use;
            Item.knockBack = knockback;
            Item.shoot = shoot;
            Item.shootSpeed = speed;
            Item.mana = mana;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item20;
            Item.value = Item.sellPrice(gold: 1, silver: 60);
        }
    }

    /// <summary>Wiki: Perfect Light.txt. Sword that throws a ball of light, which bursts on the first enemy or block.</summary>
    public class PerfectLight : CauldronWeapon
    {
        protected override int Image => ItemID.EnchantedSword;
        protected override Color Tint => new Color(255, 215, 110);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Weapon(34, DamageClass.Melee, 24, 5f, ModContent.ProjectileType<PerfectLightBall>(), 12f);
            Item.width = Item.height = 40;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.scale = 1.25f;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Infernal>(), 2 * 60);
    }

    /// <summary>Wiki: Scorching Dagger.txt. Shortsword; every third hit releases a spark that goes to another enemy.</summary>
    public class ScorchingDagger : CauldronWeapon
    {
        protected override int Image => ItemID.GoldShortsword;
        protected override Color Tint => new Color(255, 130, 60);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Weapon(30, DamageClass.MeleeNoSpeed, 12, 3f, ModContent.ProjectileType<ScorchingDaggerStab>(), 2.4f);
            Item.width = Item.height = 32;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.noUseGraphic = Item.noMelee = true;
            Item.UseSound = SoundID.Item1;
        }

        public override bool MeleePrefix() => true;
    }

    /// <summary>Wiki: Steamthrower.txt. Flamethrower that uses Gel: burning steam that goes through 3 enemies.</summary>
    public class Steamthrower : CauldronWeapon
    {
        protected override int Image => ItemID.Flamethrower;
        protected override Color Tint => new Color(200, 215, 230);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Weapon(23, DamageClass.Ranged, 30, 1.5f, ModContent.ProjectileType<SteamPuff>(), 8f);
            Item.width = 50;
            Item.height = 18;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.useAmmo = AmmoID.Gel;
            Item.consumeAmmoOnFirstShotOnly = true;
            Item.UseSound = SoundID.Item34;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = Item.shoot;
            Vector2 tip = velocity.SafeNormalize(Vector2.UnitX) * 44f;
            if (Collision.CanHit(position, 0, 0, position + tip, 0, 0))
                position += tip;
        }
    }

    /// <summary>Wiki: Hellrain Staff.txt. Throws a cloud of magma to the cursor, which rains for 5 s (2 clouds at most).</summary>
    public class HellrainStaff : CauldronWeapon
    {
        protected override int Image => ItemID.NimbusRod;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Weapon(22, DamageClass.Magic, 30, 0.5f, ModContent.ProjectileType<HellrainCloud>(), 14f, 16);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item66;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile oldest = null;
            int count = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.owner != player.whoAmI || p.type != type)
                    continue;
                count++;
                if (oldest == null || p.timeLeft < oldest.timeLeft)
                    oldest = p;
            }
            if (count >= 2)
                oldest.Kill();
            Vector2 mouse = Main.MouseWorld;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, mouse.X, mouse.Y);
            return false;
        }
    }

    /// <summary>Wiki: Magmadrop Staff.txt. 4 drops of magma fall from the sky around the cursor.</summary>
    public class MagmadropStaff : CauldronWeapon
    {
        protected override int Image => ItemID.CrimsonRod;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Weapon(26, DamageClass.Magic, 26, 3f, ModContent.ProjectileType<HellrainDrop>(), 12f, 12);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 mouse = Main.MouseWorld;
            for (int i = 0; i < 4; i++)
            {
                Vector2 from = new Vector2(mouse.X + Main.rand.NextFloat(-120f, 120f), player.Center.Y - 560f - 40f * i);
                Vector2 to = mouse + new Vector2(Main.rand.NextFloat(-30f, 30f), 0f);
                Projectile.NewProjectile(source, from, (to - from).SafeNormalize(Vector2.UnitY) * Item.shootSpeed, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }

    /// <summary>Wiki: Melt Staff.txt. Summons a small Molten Creeper that charges at enemies (1 slot).</summary>
    public class MeltStaff : CauldronWeapon
    {
        protected override int Image => ItemID.ImpStaff;
        protected override Color Tint => new Color(255, 190, 120);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Weapon(16, DamageClass.Summon, 36, 3f, ModContent.ProjectileType<MoltenCreeperMinion>(), 1f, 10);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item44;
            Item.buffType = ModContent.BuffType<MoltenCreeperBuff>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            Projectile minion = Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            minion.originalDamage = Item.damage;
            return false;
        }
    }

    public class MoltenCreeperBuff : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/Infernal";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<MoltenCreeperMinion>()] > 0)
                player.buffTime[buffIndex] = 18000;
            else
                player.DelBuff(buffIndex--);
        }
    }

    /// <summary>
    /// Wiki: Hot Ball.txt. Consumable rogue weapon (30-50, 50-75 in Expert), also 50 for a Molten Bar and a Molten Matter. Pierces 2
    /// enemies; stealth strike: leaves a cloud of magma where it hits.
    /// </summary>
    public class HotBall : RogueWeapon, ICalamityPlusOnly
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Snowball;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.width = Item.height = 16;
            Item.damage = 22;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useAnimation = Item.useTime = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 2.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.shoot = ModContent.ProjectileType<HotBallThrown>();
            Item.shootSpeed = 15f;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(copper: 20);
            Item.color = new Color(255, 110, 40);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!player.Calamity().StealthStrikeAvailable())
                return true;
            int i = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (i.WithinBounds(Main.maxProjectiles))
                Main.projectile[i].Calamity().stealthStrike = true;
            return false;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Cauldron
{
    public abstract class CauldronShot : ModProjectile
    {
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Infernal>(), 2 * 60);

        protected void Fire(float scale = 1.2f)
        {
            Lighting.AddLight(Projectile.Center, 0.7f, 0.4f, 0.1f);
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 0, default, scale).noGravity = true;
        }
    }

    public class PerfectLightBall : CauldronShot
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.HallowStar;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 120;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Projectile.velocity.Y += 0.12f;
            Fire();
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 230, 140, 120);

        public override void OnKill(int timeLeft)
        {
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
            for (int i = 0; i < 25; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.6f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 64f + npc.width / 2f)
                    npc.AddBuff(ModContent.BuffType<Infernal>(), 2 * 60);
        }
    }

    public class ScorchingDaggerStab : CauldronShot
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.GoldShortsword;

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.GoldShortswordStab);
            AIType = ProjectileID.GoldShortswordStab;
        }

        public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(255, 130, 60));

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            var player = Main.player[Projectile.owner].GetModPlayer<ScorchingPlayer>();
            if (Projectile.owner != Main.myPlayer || ++player.Hits % 3 != 0)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<ScorchingSpark>(),
                Projectile.damage / 2, 1f, Projectile.owner, target.whoAmI);
        }
    }

    public class ScorchingPlayer : ModPlayer
    {
        public int Hits;
    }

    /// <summary>Goes to the nearest enemy other than the one just hit (ai0), or back to it when it is alone.</summary>
    public class ScorchingSpark : CauldronShot
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/BurningBlob";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft > 125 ? false : null;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Fire(1f);
            NPC best = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy() && npc.whoAmI != (int)Projectile.ai[0] && npc.Distance(Projectile.Center) < 500f
                    && (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center)))
                    best = npc;
            NPC first = Main.npc[(int)Projectile.ai[0]];
            best ??= first.CanBeChasedBy() ? first : null;
            if (best != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(best.Center) * 13f, 0.09f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    public class SteamPuff : CauldronShot
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 66;
            Projectile.ignoreWater = true;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 12;
        }

        public override void AI()
        {
            float age = 1f - Projectile.timeLeft / 66f;
            if (age < 0.08f)
                return;
            Projectile.Resize((int)(14 + 46 * age), (int)(14 + 46 * age));
            Dust steam = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, Projectile.velocity.X * 0.3f, Projectile.velocity.Y * 0.3f, 120,
                new Color(235, 240, 250), 1.2f + 1.3f * age);
            steam.noGravity = true;
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Projectile.velocity.X * 0.4f, Projectile.velocity.Y * 0.4f, 0, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Infernal>(), 5 * 60);
    }

    /// <summary>Goes to the cursor (ai0, ai1), then rains for 5 s.</summary>
    public class HellrainCloud : CauldronShot
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RainCloudRaining;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.RainCloudRaining];

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 28;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 330;
        }

        public override void AI()
        {
            var goal = new Vector2(Projectile.ai[0], Projectile.ai[1]);
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.Opacity = Utils.GetLerpValue(0f, 30f, Projectile.timeLeft, true);
            Lighting.AddLight(Projectile.Center, 0.7f, 0.35f, 0.1f);
            if (Projectile.Distance(goal) > 18f)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(goal) * Math.Min(16f, Projectile.Distance(goal));
                return;
            }
            Projectile.velocity = Vector2.Zero;
            if (++Projectile.localAI[0] % 9f == 0f && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(Main.rand.NextFloat(-22f, 22f), 14f), new Vector2(0f, 7f),
                    ModContent.ProjectileType<HellrainDrop>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 140, 50) * Projectile.Opacity;
    }

    /// <summary>Drop of magma of the Hellrain Staff, the Magmadrop Staff, the Hot Ball and Cauldron's Contents.</summary>
    public class HellrainDrop : CauldronShot
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/BurningBlob";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;
        }

        public override void AI()
        {
            // Falls through the roof above the player it was called by
            Projectile.tileCollide = Projectile.Center.Y > Main.player[Projectile.owner].Center.Y - 120f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.1f, 14f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Fire(1f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    public class HotBallThrown : CauldronShot
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Snowball;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 20f)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 16f);
            Projectile.rotation += Projectile.velocity.X * 0.05f;
            Fire(1.4f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 130, 50);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (!Projectile.Calamity().stealthStrike || Projectile.localAI[0]++ > 0f || Projectile.owner != Main.myPlayer)
                return;
            Vector2 above = target.Top - new Vector2(0f, 90f);
            int i = Projectile.NewProjectile(Projectile.GetSource_FromThis(), above, Vector2.Zero, ModContent.ProjectileType<HellrainCloud>(), Projectile.damage / 2, 1f, Projectile.owner, above.X, above.Y);
            if (i.WithinBounds(Main.maxProjectiles))
                Main.projectile[i].DamageType = ModContent.GetInstance<RogueDamageClass>();
        }
    }

    public class MoltenCreeperMinion : CauldronShot
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/MoltenCreeper";

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 28;
            Projectile.friendly = Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 18000;
            Projectile.scale = 0.65f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 25;
        }

        public override bool MinionContactDamage() => true;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.HasBuff<Items.CalamityPlus.Cauldron.MoltenCreeperBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            // Several of them do not pile up
            foreach (Projectile other in Main.ActiveProjectiles)
                if (other.type == Type && other.owner == Projectile.owner && other.whoAmI != Projectile.whoAmI && other.Distance(Projectile.Center) < 30f)
                    Projectile.velocity.X += Projectile.Center.X < other.Center.X || Projectile.Center.X == other.Center.X && Projectile.whoAmI < other.whoAmI ? -0.2f : 0.2f;
            Projectile.rotation += Projectile.velocity.X * 0.02f;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
            if (Projectile.Distance(owner.Center) > 1800f)
                Projectile.Center = owner.Center;
            NPC target = owner.Center.MinionHoming(1000f, owner);
            if (target != null)
            {
                Projectile.velocity += Projectile.SafeDirectionTo(target.Center) * 0.9f;
                if (Projectile.velocity.Length() > 14f)
                    Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * 14f;
                return;
            }
            Vector2 home = owner.Center + new Vector2(-owner.direction * (40f + 30f * Projectile.minionPos), -60f);
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center) * 0.08f, 0.1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.6f), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }

    public class BurntEyeballPet : Pets.WikiPet
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.SuspiciousLookingEye;
        protected override int PetBuff => ModContent.BuffType<Items.CalamityPlus.Cauldron.BurntEyeballBuff>();
        protected override bool Flying => true;
        public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(130, 85, 75));
    }
}
