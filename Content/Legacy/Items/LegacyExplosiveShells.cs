// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Common.Config;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Ammo
{
    /// <summary>
    /// Wiki: Explosive Shotgun Shell.txt — munition réservée au Hydra (pile de 6), vendue par l'Arms Dealer quand le joueur
    /// a un Hydra dans son inventaire. [choix] Vendue en Full Fandom seulement : le Hydra de Calamity++ tire des balles.
    /// </summary>
    public class ExplosiveShells : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Default;
            Item.width = 12;
            Item.height = 22;
            Item.maxStack = 6;
            Item.consumable = true;
            Item.knockBack = 10f;
            Item.value = Item.sellPrice(silver: 30);
            Item.rare = ItemRarityID.Yellow;
            Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.ExplosiveShotgunShell>();
            Item.shootSpeed = 12f;
            Item.ammo = Type;
        }
    }

    public class ExplosiveShellsShop : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType != NPCID.ArmsDealer)
                return;
            var hasHydra = new Condition("Mods.CalamityFandom.Conditions.HasHydra",
                () => FandomMode.IsFull && Main.LocalPlayer.HasItem(ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Hydra>()));
            shop.Add<ExplosiveShells>(hasHydra);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Typeless
{
    /// <summary>
    /// Balle des Explosive Shotgun Shells : très rapide, explose au contact (ennemi ou bloc) ; la balle et l'explosion
    /// ajoutent chacune 0,25 % des PV max de la cible (page du Hydra) ; jamais de critique.
    /// </summary>
    public class ExplosiveShotgunShell : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.BulletHighVelocity;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
            modifiers.FlatBonusDamage += target.lifeMax / 400f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            Projectile.Resize(32, 32);
            for (int i = 0; i < 2; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
            for (int i = 0; i < 20; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 0, default, 2.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 3f;
                d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                Main.dust[d].velocity *= 2f;
                Main.dust[d].noGravity = true;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
        }
    }
}
