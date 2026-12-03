using System;
using CalamityMod;
using CalamityMod.NPCs.ExoMechs.Apollo;
using CalamityMod.NPCs.ExoMechs.Ares;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki : Divine Hunters Staff.txt — bâton d'invocation post-Moon Lord lâché par les Exo Mechs quand XS-01 Artemis et
    /// XS-03 Apollo sont battus en dernier : 1000 dégâts, 10 mana, 6 places, une seule paire ; Artemilite (mini-Artemis)
    /// tire des lasers orange, Apollite (mini-Apollo) des boules de plasma. Rareté 15, 30 or. Élément Fire (système d'éléments).
    /// [choix] Une invocation = la paire (3 places chacun) ; réutiliser le bâton remplace la paire. Artemilite : laser toutes
    /// les 20 images ; Apollite : plasma toutes les 45 images, qui explose (100 px, moitié des dégâts). Minions dessinés à
    /// la moitié du sprite du wiki (88×100 : « miniature clones »). Butin : 100 % sur Apollo s'il meurt en dernier, dans tous
    /// les modes (le sac de Calamity ne sait pas quelle machine est morte en dernier).
    /// </summary>
    public class DivineHuntersStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.knockBack = 2f;
            Item.useTime = Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item82;
            Item.width = Item.height = 54;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.buffType = ModContent.BuffType<Buffs.DivineHuntersBuff>();
            Item.shoot = ModContent.ProjectileType<Projectiles.Summon.Artemilite>();
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Une seule paire
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == player.whoAmI && (p.type == ModContent.ProjectileType<Projectiles.Summon.Artemilite>() || p.type == ModContent.ProjectileType<Projectiles.Summon.Apollite>()))
                    p.Kill();
            player.AddBuff(Item.buffType, 2);
            Vector2 at = Main.MouseWorld;
            foreach (int t in new[] { ModContent.ProjectileType<Projectiles.Summon.Artemilite>(), ModContent.ProjectileType<Projectiles.Summon.Apollite>() })
            {
                int p = Projectile.NewProjectile(source, at, Vector2.Zero, t, damage, knockback, player.whoAmI);
                Main.projectile[p].originalDamage = Item.damage;
            }
            return false;
        }
    }

    /// <summary>Butin : Apollo, quand les jumeaux sont les derniers Exo Mechs en vie.</summary>
    public class DivineHuntersDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<Apollo>();

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
            => npcLoot.Add(ItemDropRule.ByCondition(DropHelper.If(() => AresBody.CanDropLoot(), desc: "Artemis and Apollo defeated last"),
                ModContent.ItemType<DivineHuntersStaff>()));
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class DivineHuntersBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<Projectiles.Summon.Artemilite>()] > 0
                || player.ownedProjectileCounts[ModContent.ProjectileType<Projectiles.Summon.Apollite>()] > 0)
                player.buffTime[buffIndex] = 18000;
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Summon
{
    /// <summary>Mini Exo Mech : suit le joueur, tourne autour de sa cible et tire. Sprite du wiki tourné vers le haut.</summary>
    public abstract class DivineHunter : ModProjectile
    {
        protected abstract int Shot { get; }
        protected abstract int FireRate { get; }
        protected abstract float ShotSpeed { get; }
        protected abstract SoundStyle ShotSound { get; }
        protected abstract float Side { get; }
        protected abstract Color Light { get; }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            Main.projPet[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 44;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 3f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 18000;
            Projectile.netImportant = true;
        }

        public override bool? CanDamage() => false;

        public override bool? CanCutTiles() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.HasBuff<Buffs.DivineHuntersBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Lighting.AddLight(Projectile.Center, Light.ToVector3() * 0.6f);
            NPC target = Projectile.Center.MinionHoming(1600f, owner);
            Vector2 aim;
            if (target == null)
            {
                Vector2 home = owner.Center + new Vector2(Side * 70f, -70f + (float)Math.Sin(Main.GameUpdateCount * 0.05f + Side) * 8f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center) * 0.1f, 0.2f);
                aim = Projectile.velocity.LengthSquared() > 4f ? Projectile.velocity : -Vector2.UnitY;
                if (Projectile.Distance(owner.Center) > 2400f)
                    Projectile.Center = owner.Center;
            }
            else
            {
                // Les deux tournent autour de la cible, face à face
                float angle = Main.GameUpdateCount * 0.03f + (Side > 0 ? MathHelper.Pi : 0f);
                Vector2 spot = target.Center + angle.ToRotationVector2() * (target.width / 2f + 220f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (spot - Projectile.Center) * 0.12f, 0.25f);
                aim = target.Center - Projectile.Center;
                if (Projectile.owner == Main.myPlayer && ++Projectile.ai[0] >= FireRate)
                {
                    Projectile.ai[0] = 0f;
                    Vector2 dir = Vector2.Normalize(aim);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + dir * 24f, dir * ShotSpeed, Shot,
                        Projectile.damage, Projectile.knockBack, Projectile.owner);
                    SoundEngine.PlaySound(ShotSound with { Volume = 0.5f }, Projectile.Center);
                }
            }
            Projectile.rotation = Projectile.rotation.AngleLerp(aim.ToRotation() + MathHelper.PiOver2, 0.2f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.5f),
                Projectile.rotation, tex.Size() / 2f, 0.5f, SpriteEffects.None);
            return false;
        }
    }

    public class Artemilite : DivineHunter
    {
        protected override int Shot => ModContent.ProjectileType<ArtemiliteLaser>();
        protected override int FireRate => 20;
        protected override float ShotSpeed => 18f;
        protected override SoundStyle ShotSound => SoundID.Item12;
        protected override float Side => -1f;
        protected override Color Light => Color.Orange;
    }

    public class Apollite : DivineHunter
    {
        protected override int Shot => ModContent.ProjectileType<ApolliteBlast>();
        protected override int FireRate => 45;
        protected override float ShotSpeed => 12f;
        protected override SoundStyle ShotSound => SoundID.Item92;
        protected override float Side => 1f;
        protected override Color Light => Color.LimeGreen;
    }

    /// <summary>Laser orange de l'Artemilite (planche du wiki : 4 images horizontales).</summary>
    public class ArtemiliteLaser : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Boule de plasma de l'Apollite : explose au contact (100 px, moitié des dégâts).</summary>
    public class ApolliteBlast : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.1f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.TerraBlade, 0f, 0f, 100, default, 0.9f).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
            for (int i = 0; i < 20; i++)
                Dust.NewDustDirect(Projectile.Center - new Vector2(30f), 60, 60, DustID.TerraBlade, 0f, 0f, 100, default, 1.4f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ApolliteExplosion>(),
                Projectile.damage / 2, 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Explosion invisible de la boule de plasma (100 px).</summary>
    public class ApolliteExplosion : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/ApolliteBlast";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
