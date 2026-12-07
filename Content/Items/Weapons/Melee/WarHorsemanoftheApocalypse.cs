using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Projectiles.BaseProjectiles;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki : War_ Horseman of the Apocalypse.txt — objet cité seulement par une recette du wiki (Iron Shortsword, 13 Auric
    /// Bar, 17 Cosmilite Bar, 300 Bloodbath Dye, Cosmic Anvil), sans page ni valeurs (décision du 07/12, proposition A de
    /// docs/OBJETS_CITES.md). Les deux modes : sa recette existe sur le Fandom.
    /// Full Fandom : sans effet (le wiki ne lui donne rien, règle du 29/10). Calamity++ : épée courte de fin de jeu
    /// [choix] : 666 dégâts, estoc tous les 8 ticks, War Cleave 5 s, et à chaque ennemi tué, 3 lames rouges tombent du
    /// ciel sur les ennemis proches (moitié des dégâts). Image : l'Iron Shortsword du jeu teintée rouge sang (pas de sprite
    /// sur le wiki).
    /// </summary>
    public class WarHorsemanoftheApocalypse : ModItem
    {
        public static readonly Color Blood = new(210, 35, 35);
        public override string Texture => "Terraria/Images/Item_" + ItemID.IronShortsword;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.buyPrice(platinum: 2, gold: 40);
            // Full Fandom : rien d'autre (ni dégâts ni attaque) ; le mode est fixé au chargement
            if (FandomMode.IsFull)
                return;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.damage = 666;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.useAnimation = Item.useTime = 8;
            Item.shoot = ModContent.ProjectileType<WarHorsemanProj>();
            Item.shootSpeed = 2.4f;
            Item.knockBack = 6.5f;
            Item.UseSound = SoundID.Item1;
        }

        public override bool MeleePrefix() => !FandomMode.IsFull;

        /// <summary>Full Fandom : infobulle « sans effet » à la place de celle de Calamity++.</summary>
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
                return;
            int first = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            var line = new TooltipLine(Mod, "FullTooltip", this.GetLocalization("FullTooltip").Value);
            tooltips.Insert(first < 0 ? tooltips.Count : first, line);
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor,
            Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, Blood, 0f, origin, scale, SpriteEffects.None, 0f);
            return false;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation,
            ref float scale, int whoAmI)
        {
            var texture = TextureAssets.Item[Type].Value;
            var color = lightColor.MultiplyRGB(Blood);
            spriteBatch.Draw(texture, Item.Center - Main.screenPosition, null, color, rotation, texture.Size() / 2f, scale,
                SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Estoc de War, Horseman (Calamity++).</summary>
    public class WarHorsemanProj : BaseShortswordProjectile
    {
        public override Terraria.Localization.LocalizedText DisplayName => ModContent.GetInstance<WarHorsemanoftheApocalypse>().DisplayName;
        public override string Texture => "Terraria/Images/Item_" + ItemID.IronShortsword;

        public override void SetDefaults()
        {
            Projectile.Size = new Vector2(16);
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.ownerHitCheck = true;
            Projectile.timeLeft = 360;
            Projectile.hide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void SetVisualOffsets()
        {
            int halfProjWidth = Projectile.width / 2, halfProjHeight = Projectile.height / 2;
            DrawOriginOffsetX = 0;
            DrawOffsetX = -(32 / 2 - halfProjWidth);
            DrawOriginOffsetY = -(32 / 2 - halfProjHeight);
        }

        public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(WarHorsemanoftheApocalypse.Blood);

        public override void ExtraBehavior()
        {
            if (Main.rand.NextBool(4))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Blood);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<WarCleave>(), 300);
            if (target.life > 0 || Projectile.owner != Main.myPlayer)
                return;
            // 3 lames qui tombent du ciel au-dessus de l'ennemi tué, réparties sur 10 blocs
            for (int i = 0; i < 3; i++)
            {
                var spawn = target.Center + new Vector2(Main.rand.NextFloat(-160f, 160f), -600f - 60f * i);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, new Vector2(0f, 16f),
                    ModContent.ProjectileType<WarHorsemanBlade>(), Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner);
            }
        }
    }

    /// <summary>Lame rouge qui tombe du ciel et vire vers l'ennemi le plus proche (Calamity++).</summary>
    public class WarHorsemanBlade : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.IronShortsword;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            // la pointe de l'épée (en haut à droite de l'image) suit la direction du vol
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.1f, 0.1f);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Vector2.Zero, 100, default, 1.1f).noGravity = true;
            CalamityUtils.HomeInOnNPC(Projectile, true, 700f, 18f, 15f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f).MultiplyRGB(WarHorsemanoftheApocalypse.Blood);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<WarCleave>(), 300);
    }
}
