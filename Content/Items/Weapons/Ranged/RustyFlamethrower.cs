using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki : Rusty Flamethrower.txt — lance-flammes de Hardmode fabriqué (Mythril Anvil) : 60 dégâts, use 10, vitesse 7,
    /// On Fire! 1 s ; utilisé trop longtemps, il surchauffe : inutilisable 15 s et 150 dégâts au joueur. Charge de Calamity :
    /// 0,025 par tir, 90 au plus. 4 or 80 argent.
    /// [choix] Rareté « a » sur la page → Pink (5, niveau des âmes des boss mécaniques de la recette) ; pas de munition (il
    /// tourne à la charge) ; chaleur : +1 par image de tir, surchauffe à 5 s de tir continu, refroidit de 2 par image sans
    /// tirer ; jauge de chaleur sous le joueur.
    /// </summary>
    public class RustyFlamethrower : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item34;
            Item.width = 42;
            Item.height = 32;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.shoot = ModContent.ProjectileType<RustyFlame>();
            Item.shootSpeed = 7f;
            var cal = Item.Calamity();
            cal.UsesCharge = true;
            cal.MaxCharge = 90f;
            cal.ChargePerUse = 0.025f;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

        public override bool CanUseItem(Player player) => player.GetModPlayer<RustyFlamethrowerPlayer>().Overheated <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 muzzle = position + Vector2.Normalize(velocity) * 36f;
            if (Collision.CanHit(position, 0, 0, muzzle, 0, 0))
                position = muzzle;
            Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.08f), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>Chaleur du Rusty Flamethrower.</summary>
    public class RustyFlamethrowerPlayer : ModPlayer
    {
        public const int MaxHeat = 300, OverheatTime = 15 * 60, OverheatDamage = 150;
        public int Heat, Overheated;

        public override void PostUpdate()
        {
            if (Overheated > 0)
            {
                Overheated--;
                Heat = Math.Max(0, Heat - 1);
                if (Main.rand.NextBool(3) && Player.HeldItem.type == ModContent.ItemType<RustyFlamethrower>())
                    Dust.NewDustDirect(Player.itemLocation - new Vector2(8f), 16, 16, DustID.Smoke, 0f, -2f, 120, default, 1.2f).noGravity = true;
                return;
            }
            bool firing = Player.itemAnimation > 0 && Player.HeldItem.type == ModContent.ItemType<RustyFlamethrower>();
            Heat = firing ? Heat + 1 : Math.Max(0, Heat - 2);
            if (Heat < MaxHeat)
                return;
            Overheated = OverheatTime;
            Player.itemAnimation = Player.itemTime = 0;
            SoundEngine.PlaySound(SoundID.Item14, Player.Center);
            if (Player.whoAmI == Main.myPlayer)
                Player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.RustyFlamethrower.Death", Player.name)),
                    OverheatDamage, 0, dodgeable: false, armorPenetration: 9999);
        }
    }

    /// <summary>Jauge de chaleur sous le joueur quand il tient le Rusty Flamethrower.</summary>
    public class RustyFlamethrowerHud : ModSystem
    {
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
            if (index < 0)
                return;
            layers.Insert(index + 1, new LegacyGameInterfaceLayer("CalamityFandom: Rusty Flamethrower Heat", () =>
            {
                Player player = Main.LocalPlayer;
                var rp = player.GetModPlayer<RustyFlamethrowerPlayer>();
                if (player.dead || player.HeldItem.type != ModContent.ItemType<RustyFlamethrower>() || rp.Heat <= 0 && rp.Overheated <= 0)
                    return true;
                Vector2 at = player.Bottom + new Vector2(-24f, 22f) - Main.screenPosition;
                Texture2D px = TextureAssets.MagicPixel.Value;
                Main.spriteBatch.Draw(px, new Rectangle((int)at.X - 1, (int)at.Y - 1, 50, 6), Color.Black * 0.7f);
                float fill = rp.Overheated > 0 ? rp.Overheated / (float)RustyFlamethrowerPlayer.OverheatTime : rp.Heat / (float)RustyFlamethrowerPlayer.MaxHeat;
                Color color = rp.Overheated > 0 ? Color.Gray : Color.Lerp(Color.Orange, Color.Red, fill);
                Main.spriteBatch.Draw(px, new Rectangle((int)at.X, (int)at.Y, (int)(48 * fill), 4), color);
                return true;
            }, InterfaceScaleType.Game));
        }
    }

    /// <summary>Flamme du Rusty Flamethrower : traverse, On Fire! 1 s.</summary>
    public class RustyFlame : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Flames;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 45;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.scale = 1f + (45 - Projectile.timeLeft) / 45f;
            Projectile.Resize((int)(12 * Projectile.scale), (int)(12 * Projectile.scale));
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool(4) ? DustID.Smoke : DustID.Torch,
                    Projectile.velocity.X * 0.3f, Projectile.velocity.Y * 0.3f, 100, default, 1.6f * Projectile.scale);
                d.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 60);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 60);

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
