using System.Collections.Generic;
using CalamityFandom.Common.Modes;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Astral Lash: dropped by the Astrageldon Slime (Astrageldon Slime.txt), no page of its own: Calamity++ only.
    /// [choix] Whip of 120 damage, 30 frames, Astral Infection 3 s.
    /// </summary>
    public class AstralLash : ModItem, ICalamityPlusOnly
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<Projectiles.Summon.AstralLashProj>(), 120, 3f, 4f, 30);
            Item.width = 26;
            Item.height = 42;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(gold: 9, silver: 60);
            Item.rare = ItemRarityID.Lime;
        }

        public override bool MeleePrefix() => true;
    }
}

namespace CalamityFandom.Content.Projectiles.Summon
{
    /// <summary>Astral Lash whip: purple line with a golden core and a star at its tip (no picture on the wiki).</summary>
    public class AstralLashProj : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.Segments = 20;
            Projectile.WhipSettings.RangeMultiplier = 1.2f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
            target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 3 * 60);
            Projectile.damage = (int)(Projectile.damage * 0.75f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var points = new List<Vector2>();
            Projectile.FillWhipControlPoints(Projectile, points);
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            var one = new Rectangle(0, 0, 1, 1);
            for (int i = 0; i < points.Count - 2; i++)
            {
                Vector2 to = points[i + 1] - points[i];
                float width = MathHelper.Lerp(7f, 3f, i / (float)points.Count);
                Main.EntitySpriteDraw(pixel, points[i] - Main.screenPosition, one, new Color(110, 40, 170), to.ToRotation(), new Vector2(0f, 0.5f), new Vector2(to.Length() + 1f, width), SpriteEffects.None);
                Main.EntitySpriteDraw(pixel, points[i] - Main.screenPosition, one, new Color(230, 130, 255), to.ToRotation(), new Vector2(0f, 0.5f), new Vector2(to.Length() + 1f, width * 0.4f), SpriteEffects.None);
            }
            Main.instance.LoadProjectile(ProjectileID.HallowStar);
            Texture2D star = TextureAssets.Projectile[ProjectileID.HallowStar].Value;
            Main.EntitySpriteDraw(star, points[^2] - Main.screenPosition, null, new Color(255, 190, 110, 100), Main.GlobalTimeWrappedHourly * 8f, star.Size() / 2f, 0.9f, SpriteEffects.None);
            return false;
        }
    }
}
