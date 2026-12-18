using System;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Lot1201
{
    /// <summary>
    /// Wiki: Chilled Soda Blade.txt — sword found in the Sunken Sea's Forgotten Chest (Content/Tiles/ForgottenChest/).
    /// Right click ("Open"): Sparkling Rush, a dash towards the cursor that stops near an enemy or after a distance,
    /// then a swing in that direction (150% damage). Revengeance: Adrenaline rises while it is held; the
    /// Adrenaline Mode key instead creates a large wave that pierces everything, and gives After-School Sparring (bigger,
    /// stronger, faster weapon, blue circular swing); wave and buff duration depend on Adrenaline; 30 s cooldown;
    /// being hit blocks the rise for 3 s; switching weapons resets Adrenaline to 0.
    /// [choix] Dash of 400 px at most at 22 px/frame, stops 80 px from an enemy; Adrenaline full in 10 s; 8 s buff
    /// (infobox) at full Adrenaline: size x1.5, damage +25%, speed +25%; wave at 300% damage.
    /// </summary>
    public class ChilledSodaBlade : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 54;
            Item.damage = 200;
            Item.crit = 6;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 40);
            Item.shootSpeed = 9f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            var sp = player.GetModPlayer<SodaPlayer>();
            if (player.altFunctionUse == 2)
            {
                if (sp.Rush > 0)
                    return false;
                sp.StartRush();
                return true;
            }
            return true;
        }

        public override void ModifyItemScale(Player player, ref float scale)
        {
            if (player.HasBuff<AfterSchoolSparring>())
                scale *= 1.5f;
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (player.HasBuff<AfterSchoolSparring>())
                damage += 0.25f;
        }

        public override float UseSpeedMultiplier(Player player) => player.HasBuff<AfterSchoolSparring>() ? 1.25f : 1f;

        public override void UseItemFrame(Player player)
        {
            // Under After-School Sparring: blue circular swing
            if (player.HasBuff<AfterSchoolSparring>() && player.itemAnimation == player.itemAnimationMax - 1 && player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<SodaCircleSlash>(),
                    player.GetWeaponDamage(Item), 3f, player.whoAmI);
        }
    }

    public class SodaPlayer : ModPlayer
    {
        public int Rush, Cooldown, HitPause;
        private Vector2 rushDir, rushStart;
        private bool wasHolding;

        private bool Holding => Player.HeldItem.type == ModContent.ItemType<ChilledSodaBlade>();

        public void StartRush()
        {
            Rush = 30;
            rushStart = Player.Center;
            rushDir = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);
            SoundEngine.PlaySound(SoundID.Item88 with { Pitch = 0.4f }, Player.Center);
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (Holding)
                HitPause = 180;
        }

        public override void PostUpdate()
        {
            var cal = Player.Calamity();
            if (Cooldown > 0)
                Cooldown--;
            if (HitPause > 0)
                HitPause--;

            // Sparkling Rush
            if (Rush > 0)
            {
                Rush--;
                Player.velocity = rushDir * 22f;
                Player.immune = true;
                Player.immuneTime = Math.Max(Player.immuneTime, 4);
                if (!Main.dedServ)
                    Dust.NewDustPerfect(Player.Center, DustID.IceTorch, -rushDir * 2f, 0, default, 1.5f).noGravity = true;
                NPC near = Player.Center.ClosestNPCAt(80f);
                if (near != null || Player.Distance(rushStart) > 400f || Rush == 0)
                {
                    Rush = 0;
                    Player.velocity *= 0.2f;
                    if (Player.whoAmI == Main.myPlayer)
                        Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.Center + rushDir * 40f, rushDir, ModContent.ProjectileType<SodaRushSlash>(),
                            (int)(Player.GetWeaponDamage(Player.HeldItem) * 1.5f), 4f, Player.whoAmI);
                    SoundEngine.PlaySound(SoundID.Item71, Player.Center);
                }
            }

            if (!CalamityWorld.revenge)
                return;
            // Switching weapons: Adrenaline drops back to 0
            if (wasHolding && !Holding)
                cal.adrenaline = 0f;
            wasHolding = Holding;
            if (!Holding)
                return;
            if (HitPause <= 0 && Cooldown <= 0)
                cal.adrenaline = Math.Min(cal.adrenalineMax, cal.adrenaline + cal.adrenalineMax / 600f);
            // The Adrenaline Mode key: wave and After-School Sparring instead
            if (cal.adrenalineModeActive)
            {
                float fill = Math.Clamp(cal.adrenaline / cal.adrenalineMax, 0.2f, 1f);
                cal.adrenalineModeActive = false;
                cal.adrenaline = 0f;
                Cooldown = 30 * 60;
                Player.AddBuff(ModContent.BuffType<AfterSchoolSparring>(), (int)(8 * 60 * fill));
                if (Player.whoAmI == Main.myPlayer)
                    Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX) * 10f,
                        ModContent.ProjectileType<SodaWave>(), Player.GetWeaponDamage(Player.HeldItem) * 3, 6f, Player.whoAmI, fill);
                SoundEngine.PlaySound(SoundID.Item84, Player.Center);
            }
        }
    }

    /// <summary>Sparkling Rush swing (150%).</summary>
    public class SodaRushSlash : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 110;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 8;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            if (Projectile.timeLeft == 8 && !Main.dedServ)
                for (int i = 0; i < 20; i++)
                    Dust.NewDustPerfect(Projectile.Center + Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-50f, 50f), DustID.IceTorch,
                        Projectile.velocity * 6f, 0, default, 1.6f).noGravity = true;
        }
    }

    /// <summary>Coup circulaire bleu (After-School Sparring).</summary>
    public class SodaCircleSlash : SodaRushSlash
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 220;
        }

        public override void AI()
        {
            Projectile.Center = Main.player[Projectile.owner].Center;
            if (Projectile.timeLeft == 8 && !Main.dedServ)
                for (int i = 0; i < 30; i++)
                    Dust.NewDustPerfect(Projectile.Center + (MathHelper.TwoPi * i / 30).ToRotationVector2() * 100f, DustID.BlueTorch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
        }
    }

    /// <summary>Large wave: pierces everything; lasts according to Adrenaline (ai[0], 0.2 to 1).</summary>
    public class SodaWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.timeLeft = (int)(180 * Math.Max(0.2f, Projectile.ai[0]));

        public override void AI()
        {
            if (Main.dedServ)
                return;
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            for (int i = 0; i < 6; i++)
                Dust.NewDustPerfect(Projectile.Center + side * Main.rand.NextFloat(-80f, 80f), Main.rand.NextBool() ? DustID.Water : DustID.IceTorch, -Projectile.velocity * 0.2f, 0, default, 1.8f).noGravity = true;
        }
    }

    /// <summary>After-School Sparring (Chilled Soda Blade): bigger, stronger, faster weapon, circular swing.</summary>
    public class AfterSchoolSparring : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Sharpened;

        public override void SetStaticDefaults() => Main.buffNoSave[Type] = true;
    }
}
