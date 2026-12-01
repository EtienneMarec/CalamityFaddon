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
    /// Wiki : Chilled Soda Blade.txt — épée trouvée dans un Forgotten Chest du Sunken Sea (Sea-Imbued Key : TODO, absents).
    /// Clic droit (« Open ») : Sparkling Rush, ruée vers le curseur qui s'arrête près d'un ennemi ou au bout d'une distance,
    /// puis coup dans cette direction (150 % des dégâts). Revengeance : l'Adrénaline monte tant qu'on la tient ; la touche
    /// d'Adrenaline Mode crée à la place une grande vague qui traverse tout, et donne After-School Sparring (arme plus grande,
    /// plus forte, plus rapide, coup circulaire bleu) ; durée de la vague et du buff selon l'Adrénaline ; 30 s de recharge ;
    /// être touché bloque la montée 3 s ; changer d'arme remet l'Adrénaline à 0.
    /// [choix] Ruée de 400 px au plus à 22 px/image, arrêt à 80 px d'un ennemi ; Adrénaline pleine en 10 s ; buff de 8 s
    /// (infobox) à pleine Adrénaline : taille × 1,5, dégâts +25 %, vitesse +25 % ; vague à 300 % des dégâts.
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
            // Sous After-School Sparring : coup circulaire bleu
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
            // Changer d'arme : l'Adrénaline retombe à 0
            if (wasHolding && !Holding)
                cal.adrenaline = 0f;
            wasHolding = Holding;
            if (!Holding)
                return;
            if (HitPause <= 0 && Cooldown <= 0)
                cal.adrenaline = Math.Min(cal.adrenalineMax, cal.adrenaline + cal.adrenalineMax / 600f);
            // La touche d'Adrenaline Mode : vague et After-School Sparring à la place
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

    /// <summary>Coup de la Sparkling Rush (150 %).</summary>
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

    /// <summary>Grande vague : traverse tout ; dure selon l'Adrénaline (ai[0], 0,2 à 1).</summary>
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

    /// <summary>After-School Sparring (Chilled Soda Blade) : arme plus grande, plus forte, plus rapide, coup circulaire.</summary>
    public class AfterSchoolSparring : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Sharpened;

        public override void SetStaticDefaults() => Main.buffNoSave[Type] = true;
    }
}
