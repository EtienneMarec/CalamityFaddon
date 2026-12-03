using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Lot1203
{
    /// <summary>
    /// Wiki : Li_l Mine.txt — boule à pointes (Spy) de The Plaguebringer Goliath : mine qui s'arme au bout de 2 s (son,
    /// éclair rouge) et explose sous un ennemi (250 % des dégâts, Plague 3 s) ; frappe furtive : 3 mines, éclair rose,
    /// 1000 %. [choix] Mine posée 30 s au plus, 10 mines au plus par joueur ; rayon d'explosion 4 blocs.
    /// </summary>
    public class LilMine : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 20;
            Item.damage = 45;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 1.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<LilMineProj>();
            Item.shootSpeed = 13f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            int count = stealth ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                Vector2 v = count == 1 ? velocity : velocity.RotatedBy(MathHelper.ToRadians(-12f + 12f * i));
                int p = Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                if (stealth && Main.projectile.IndexInRange(p))
                    Main.projectile[p].Calamity().stealthStrike = true;
            }
            if (stealth)
                player.Calamity().ConsumeStealthByAttacking();
            // Pas plus de 10 mines posées
            int mines = 0, oldest = -1, oldestLife = int.MaxValue;
            foreach (Projectile m in Main.ActiveProjectiles)
                if (m.owner == player.whoAmI && m.type == type)
                {
                    mines++;
                    if (m.timeLeft < oldestLife)
                    {
                        oldestLife = m.timeLeft;
                        oldest = m.whoAmI;
                    }
                }
            if (mines > 10 && oldest >= 0)
                Main.projectile[oldest].Kill();
            return false;
        }
    }

    public class LilMineProj : ModProjectile
    {
        public const int ArmTime = 120;
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1203/LilMine";

        private bool Stealth => Projectile.Calamity().stealthStrike;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30 * 60;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.3f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = 0f;
            return false;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 12f);
            if (Projectile.velocity.Y == 0f)
                Projectile.velocity.X *= 0.85f;
            Projectile.rotation += Projectile.velocity.X * 0.05f;
            if (++Projectile.ai[0] == ArmTime)
            {
                SoundEngine.PlaySound(SoundID.Item149, Projectile.Center);
                for (int i = 0; i < 10; i++)
                    Dust.NewDustPerfect(Projectile.Center, Stealth ? DustID.PinkTorch : DustID.RedTorch, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.4f).noGravity = true;
            }
            if (Projectile.ai[0] < ArmTime || Projectile.owner != Main.myPlayer)
                return;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy() && npc.Hitbox.Intersects(Projectile.Hitbox))
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LilMineBlast>(),
                        (int)(Projectile.damage * (Stealth ? 10f : 2.5f)), 6f, Projectile.owner);
                    Projectile.Kill();
                    return;
                }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Color c = lightColor;
            if (Projectile.ai[0] >= ArmTime && Projectile.ai[0] % 40 < 6)
                c = Stealth ? Color.HotPink : Color.Red;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Explosion de la Li'l Mine : 4 blocs, Plague 3 s.</summary>
    public class LilMineBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 128;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 5;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 30; i++)
            {
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, 0f, 0f, 0, default, 2f).noGravity = true;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Plague>(), 180);
    }

    /// <summary>
    /// Wiki : Bundle o_ Bones.txt — arme Rogue consommable des Shadow Chests : grappe d'os qui rebondit sur 3 ennemis ou
    /// blocs puis tombe en os qui restent (5 % des dégâts) ; frappe furtive : à chaque rebond, un os vers l'ennemi le plus
    /// proche (30 %). [choix] 4 os qui restent 3 s ; 1 Shadow Chest sur 3 en contient 15 à 30 (mondes neufs).
    /// </summary>
    public class BundleoBones : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.width = Item.height = 30;
            Item.damage = 24;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Orange;
            Item.value = 60 * 5;
            Item.shoot = ModContent.ProjectileType<BoneCluster>();
            Item.shootSpeed = 8f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable() && Main.projectile.IndexInRange(p))
            {
                Main.projectile[p].Calamity().stealthStrike = true;
                player.Calamity().ConsumeStealthByAttacking();
            }
            return false;
        }
    }

    public class BoneCluster : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1203/BundleoBones";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
            Projectile.rotation += 0.2f * Math.Sign(Projectile.velocity.X);
        }

        private void Bounce()
        {
            if (Projectile.owner == Main.myPlayer && Projectile.Calamity().stealthStrike && Projectile.FindTargetWithinRange(600f) is NPC t)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(t.Center) * 12f,
                    ModContent.ProjectileType<BoneShard>(), (int)(Projectile.damage * 0.3f), 1f, Projectile.owner, 1f);
            if (++Projectile.ai[0] >= 3f)
                Projectile.Kill();
            SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 0.4f }, Projectile.Center);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.8f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.8f;
            Bounce();
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.velocity = -Projectile.velocity * 0.8f + new Vector2(0f, -3f);
            Bounce();
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-4f, -1f)),
                    ModContent.ProjectileType<BoneShard>(), Math.Max(1, (int)(Projectile.damage * 0.05f)), 0f, Projectile.owner, 0f);
            for (int i = 0; i < 10; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone);
        }
    }

    /// <summary>Os : ai[0] = 1 → os lancé vers un ennemi (frappe furtive) ; 0 → os qui reste 3 s au sol.</summary>
    public class BoneShard : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Bone}";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 1f)
                return true;
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
            {
                Projectile.rotation += 0.3f;
                return;
            }
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 10f);
            Projectile.velocity.X *= 0.97f;
            Projectile.rotation += Projectile.velocity.X * 0.1f;
            if (Projectile.timeLeft < 30)
                Projectile.alpha += 8;
        }
    }

    /// <summary>Bundles o' Bones dans les Shadow Chests (1 sur 3, 15 à 30 ; mondes neufs).</summary>
    public class BundleoBonesChests : ModSystem
    {
        public override void PostWorldGen()
        {
            foreach (Chest chest in Main.chest)
            {
                if (chest == null)
                    continue;
                Tile t = Main.tile[chest.x, chest.y];
                if (t.TileType != TileID.Containers || t.TileFrameX / 36 != 4 || !WorldGen.genRand.NextBool(3))
                    continue;
                for (int s = 0; s < Chest.maxItems; s++)
                    if (chest.item[s].IsAir)
                    {
                        chest.item[s].SetDefaults(ModContent.ItemType<BundleoBones>());
                        chest.item[s].stack = WorldGen.genRand.Next(15, 31);
                        break;
                    }
            }
        }
    }

    /// <summary>
    /// Wiki : Pine_s Penetrator.txt — épée de Hardmode vendue par The General (80 or) : comme la Christmas Tree Sword (tire des
    /// ornements qui tombent au bout de 2 s, mêmes dégâts que l'épée). [technique] Projectile de la Christmas Tree Sword.
    /// </summary>
    public class PinesPenetrator : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.ChristmasTreeSword);
            Item.width = 52;
            Item.height = 54;
            Item.damage = 86;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 7f;
            Item.useTime = Item.useAnimation = 22;
            Item.shootSpeed = 14f;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 10);
        }
    }
}
