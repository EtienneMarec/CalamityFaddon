using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki : The King_s Gambit.txt — yoyo d'avant le Hardmode lâché par King Slime (50 % / 66,66 %, loot.json). Durée
    /// infinie ; près des ennemis, lâche sans arrêt des boules de slime qui blessent et infligent Slimed 10 s (le yoyo :
    /// 2 s). Relancé tout seul tant que le bouton est tenu.
    /// [choix] Portée 15 blocs (« reach = 15 ») ; vitesse 13 (« somewhat agile ») ; une boule toutes les 20 images si un
    /// ennemi est à moins de 15 blocs, à la moitié des dégâts du yoyo ; projectile = image de l'objet.
    /// </summary>
    public class TheKingsGambit : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Yoyo[Type] = true;
            ItemID.Sets.GamepadExtraRange[Type] = 15;
            ItemID.Sets.GamepadSmartQuickReach[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.damage = 16;
            Item.knockBack = 2f;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.shoot = ModContent.ProjectileType<TheKingsGambitYoyo>();
            Item.shootSpeed = 16f;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 40);
        }
    }

    public class TheKingsGambitYoyo : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/TheKingsGambit";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 15 * 16f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 13f;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.scale = 0.8f;
        }

        public override void AI()
        {
            if (Projectile.owner != Main.myPlayer || ++Projectile.localAI[1] < 20f)
                return;
            Projectile.localAI[1] = 0f;
            bool enemyNear = false;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < 15 * 16f)
                {
                    enemyNear = true;
                    break;
                }
            if (enemyNear)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), 1f),
                    ModContent.ProjectileType<TheKingsGambitSlime>(), Projectile.damage / 2, 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slimed, 2 * 60);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Boule de slime de The King's Gambit : tombe, blesse et inflige Slimed 10 s.</summary>
    public class TheKingsGambitSlime : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SlimeGun}";

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 10f);
            Projectile.rotation += 0.1f * Projectile.direction;
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, 0f, 150, new Color(0, 80, 255, 100)).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slimed, 10 * 60);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, 0f, 150, new Color(0, 80, 255, 100));
        }
    }
}
