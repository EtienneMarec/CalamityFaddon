using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Summon;
using CalamityFandom.Content.Projectiles.Weapons1119m;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Lot du 01/12 (1) : armes de Pandora, the Hypnotized Witch (Content/NPCs/Pandora) : Severed Eye.exe, Fina's Gun, Pandora's Chest.

namespace CalamityFandom.Content.Items.Weapons.Lot1201
{
    /// <summary>
    /// Wiki : Severed Eye_exe.txt — fléau : en tournant, l'œil crache des jets de sang (50 % des dégâts) ; lancé, l'œil se
    /// détache : il traverse les ennemis, rebondit sur les blocs et crache ses jets sur les ennemis proches un moment
    /// (85 % des dégâts de base). [choix] Jet toutes les 20 images vers l'ennemi le plus proche (500 px) ; œil détaché 4 s.
    /// </summary>
    public class SeveredEye : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 60;
            Item.damage = 210;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 5.5f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<SeveredEyeFlail>();
            Item.shootSpeed = 17.3f;
        }
    }

    /// <summary>Tête du fléau : IA de fléau du jeu (aiStyle 15) ; chaîne (le nerf) dessinée ici.</summary>
    public class SeveredEyeFlail : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1201/SeveredEyeHead";

        public override void SetStaticDefaults() => ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.aiStyle = ProjAIStyleID.Flail;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Main.myPlayer != Projectile.owner)
                return;
            // ai[0] de l'IA de fléau : 0 tourne, 1 lancé
            if (Projectile.ai[0] == 0f && ++Projectile.localAI[0] % 20 == 0)
                SeveredBlood.Shoot(Projectile, Projectile.damage / 2);
            if (Projectile.ai[0] == 1f && Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ModContent.ProjectileType<SeveredEyeDetached>(),
                    (int)(Main.player[Projectile.owner].GetWeaponDamage(Main.player[Projectile.owner].HeldItem) * 0.85f), Projectile.knockBack, Projectile.owner);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Vector2 hand = player.MountedCenter;
            Vector2 to = Projectile.Center - hand;
            float length = to.Length();
            Vector2 dir = to.SafeNormalize(Vector2.UnitY);
            for (float d = 6f; d < length; d += 6f)
            {
                Vector2 pos = hand + dir * d;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, pos - Main.screenPosition, new Rectangle(0, 0, 1, 1), Lighting.GetColor(pos.ToTileCoordinates(), new Color(160, 20, 30)),
                    to.ToRotation(), new Vector2(0.5f), new Vector2(6f, 3f), SpriteEffects.None);
            }
            return true;
        }
    }

    /// <summary>Œil détaché : traverse, rebondit, crache du sang sur les ennemis proches pendant 4 s.</summary>
    public class SeveredEyeDetached : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1201/SeveredEyeHead";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.scale = 0.8f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 12f);
            Projectile.rotation += Projectile.velocity.X * 0.04f;
            if (Main.myPlayer == Projectile.owner && ++Projectile.ai[0] % 20 == 0)
                SeveredBlood.Shoot(Projectile, Projectile.damage / 2);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.8f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.8f;
            return false;
        }
    }

    /// <summary>Jet de sang (Severed Eye.exe).</summary>
    public class SeveredBlood : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public static void Shoot(Projectile from, int damage)
        {
            NPC target = from.Center.ClosestNPCAt(500f);
            if (target == null)
                return;
            Projectile.NewProjectile(from.GetSource_FromThis(), from.Center, from.SafeDirectionTo(target.Center) * 12f, ModContent.ProjectileType<SeveredBlood>(),
                Math.Max(1, damage), 1f, from.owner);
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.1f;
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Vector2.Zero, 0, default, 1.3f).noGravity = true;
        }
    }

    /// <summary>
    /// Wiki : Fina_s Gun.txt — tire 3 à 5 balles bien parallèles très vite (comme le P90) pour une seule munition ; 25 % de
    /// chances de ne pas consommer de munition. [choix] Balles espacées de 6 px.
    /// </summary>
    public class FinasGun : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 36;
            Item.damage = 3;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 2;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11 with { Volume = 0.4f };
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 10);
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 20f;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(4);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int n = Main.rand.Next(3, 6);
            Vector2 side = velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 6f;
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(source, position + side * (i - (n - 1) / 2f), velocity, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);
    }

    /// <summary>
    /// Wiki : Pandora_s Chest.txt — 4 places de sbire, un seul : un coffre ouvert au-dessus du joueur crache des apparitions
    /// maudites sur les ennemis proches ; une chance sur 400 d'un oiseau bleu qui soigne de 10 % de la vie maximale.
    /// Poupées : Whispering Death 2 s ; mains : Exo Freeze et Frostburn 1 s ; sauterelles : Plague et Venom 3 s ; fantômes :
    /// Cursed Inferno, Shadowflame et Temporal Sadness 5 s. [choix] Une apparition toutes les 20 images, à 25 blocs ;
    /// apparitions dessinées en poussières de couleur.
    /// </summary>
    public class PandorasChest : WikiMinionStaff
    {
        protected override int Damage => 35;
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 100000;
        protected override int BuffType => ModContent.BuffType<OpenedPandorasChestBuff>();
        protected override int MinionType => ModContent.ProjectileType<OpenedPandorasChest>();
        protected override float Knockback => 2f;
        protected override int UseTime => 30;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 40;
            Item.height = 44;
            Item.mana = 50;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;
    }

    public class OpenedPandorasChest : WikiMinion
    {
        protected override int BuffType => ModContent.BuffType<OpenedPandorasChestBuff>();
        protected override float Slots => 4f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 60;
            Projectile.height = 32;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (!KeepAlive())
                return;
            Player owner = Owner;
            Vector2 spot = owner.Center + new Vector2(0f, -70f + (float)Math.Sin(Main.GameUpdateCount * 0.05f) * 4f);
            Projectile.velocity = (spot - Projectile.Center) * 0.2f;
            if (Main.myPlayer != Projectile.owner || ++Projectile.ai[0] % 20 != 0)
                return;
            NPC target = Projectile.Center.MinionHoming(400f, owner);
            if (target == null)
                return;
            int kind = Main.rand.NextBool(400) ? 4 : Main.rand.Next(4);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-3f, 3f), -6f),
                ModContent.ProjectileType<CursedApparition>(), Projectile.damage, 1f, Projectile.owner, kind);
        }
    }

    /// <summary>Apparition maudite (ai[0] : 0 poupée, 1 main, 2 sauterelle, 3 fantôme, 4 oiseau bleu qui soigne).</summary>
    public class CursedApparition : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        private static readonly Color[] Colors = { new(230, 220, 200), new(200, 170, 140), new(140, 170, 60), new(170, 180, 255), new(60, 140, 255) };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.minion = false;
        }

        private bool Bird => Projectile.ai[0] == 4f;

        public override void AI()
        {
            if (Bird)
            {
                Player owner = Main.player[Projectile.owner];
                Projectile.friendly = false;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(owner.Center) * 10f, 0.1f);
                if (Projectile.Hitbox.Intersects(owner.Hitbox))
                {
                    if (Main.myPlayer == Projectile.owner)
                        owner.Heal(owner.statLifeMax2 / 10);
                    Projectile.Kill();
                }
            }
            else if (++Projectile.localAI[0] > 10)
                CalamityUtils.HomeInOnNPC(Projectile, true, 600f, 10f, 15f);
            var d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), DustID.RainbowMk2, Vector2.Zero, 0,
                Colors[(int)Projectile.ai[0] % Colors.Length], 1.2f);
            d.noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch ((int)Projectile.ai[0])
            {
                case 0:
                    target.AddBuff(ModContent.BuffType<WhisperingDeath>(), 120);
                    break;
                case 1:
                    target.AddBuff(ModContent.BuffType<ExoFreeze>(), 60);
                    target.AddBuff(BuffID.Frostburn, 60);
                    break;
                case 2:
                    target.AddBuff(ModContent.BuffType<Plague>(), 180);
                    target.AddBuff(BuffID.Venom, 180);
                    break;
                case 3:
                    target.AddBuff(BuffID.CursedInferno, 300);
                    target.AddBuff(BuffID.ShadowFlame, 300);
                    target.AddBuff(ModContent.BuffType<TemporalSadness>(), 300);
                    break;
            }
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    using global::CalamityFandom.Content.Items.Weapons.Lot1201;

    public class OpenedPandorasChestBuff : WikiMinionBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1201/OpenedPandorasChestBuff";
        protected override int MinionType => ModContent.ProjectileType<OpenedPandorasChest>();
    }
}
