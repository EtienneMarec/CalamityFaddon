using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Lot BF (29/11) : armes du Destroyer of Sanity (une sur cinq au moins tombe, butin du wiki par WikiLoot).

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki : Bleeding Influx.txt — chaque coup lance une épée rouge qui cherche l'ennemi le plus proche ; au contact d'un
    /// ennemi ou d'un tir ennemi, jusqu'à six dents se téléportent et plongent dans trois ennemis proches (la cible d'abord,
    /// 85 % des dégâts), 25 % de Hemorrhaging 2,5 s.
    /// </summary>
    public class BleedingInflux : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 185;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 68;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<Projectiles.DestroyerofSanity.InfluxBlade>();
            Item.shootSpeed = 13f;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki : Draftogen.txt — chaque tir pompe une bouffée de gaz vert qui grossit et reste 20 s (Suffocation) ; clic droit :
    /// une étincelle (75 %, Hellfire). Un tir de feu du joueur qui touche le gaz le fait exploser, avec tout le gaz voisin.
    /// [choix] Explosion à 300 % des dégâts de l'arme, 120 px ; « tirs de feu » = l'étincelle et les projectiles qui infligent
    /// du feu connus (flèches de feu, Flamethrower...) ; 12 bouffées au plus.
    /// </summary>
    public class Draftogen : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 180;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0.3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item34;
            Item.width = 44;
            Item.height = 28;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<Projectiles.DestroyerofSanity.DraftGas>();
            Item.shootSpeed = 14f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity * 1.3f, ModContent.ProjectileType<Projectiles.DestroyerofSanity.DraftSpark>(), (int)(damage * 0.75f), knockback, player.whoAmI);
                return false;
            }
            if (player.ownedProjectileCounts[type] >= 12)
                foreach (Projectile old in Main.projectile.Where(p => p.active && p.owner == player.whoAmI && p.type == type).OrderBy(p => p.timeLeft).Take(1))
                    old.Kill();
            Projectile.NewProjectile(source, position, velocity * 0.4f, type, damage / 6, 0f, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki : Fleshly Megaphone.txt — un « A » qui rebondit sur les blocs, perce 10 fois, dure un moment, ralentit de 5 % à
    /// chaque ennemi et inflige Irritated (l'ennemi reçoit et inflige 50 % de dégâts en plus) ; deux fois moins
    /// d'invulnérabilité. [choix] Irritated 3 s (infobox) ; 2 s de vie.
    /// </summary>
    public class FleshlyMegaphone : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 140;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 3;
            Item.useTime = Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item103 with { Pitch = 0.4f };
            Item.width = 46;
            Item.height = 36;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 15);
            Item.shoot = ModContent.ProjectileType<Projectiles.DestroyerofSanity.ScreamLetter>();
            Item.shootSpeed = 15f;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki : Neural Whipper-Snapper.txt — fouet : 25 de marque ; un sbire qui frappe l'ennemi marqué lui retire 3 défense et
    /// déclenche un choc à 175 % du coup, 5 fois avant de remettre la marque ; le fouet sur un ennemi à 0 défense ou moins
    /// rend 10 PV ; chaque coup du fouet remplit l'excitation (150 au plus), qui donne Manic Seeker (+70 % de vitesse de fouet,
    /// 13 s) et se vide.
    /// </summary>
    public class NeuralWhipperSnapper : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<Projectiles.DestroyerofSanity.NeuralWhip>(), 160, 4f, 11f, 20);
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 10);
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki : Hemorr-Rang.txt — boomerang : un ennemi touché est marqué ; le boomerang fonce souvent sur lui (150 %) et
    /// arrache une pointe à chaque coup, qui reste plantée (50 % par seconde) ; sans pointe, il revient. Frappe furtive : 3
    /// boomerangs de plus tournent autour du premier et tous sont surchargés 10 s (plus rapides, ne perdent pas de pointes),
    /// puis les trois partent un moment avant de foncer sur l'ennemi marqué.
    /// [choix] 5 pointes ; une charge toutes les 30 images.
    /// </summary>
    public class HemorrRang : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 105;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item1;
            Item.width = 24;
            Item.height = 36;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<Projectiles.DestroyerofSanity.HemorrRangProj>();
            Item.shootSpeed = 17f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int main = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, -1f);
            if (player.Calamity().StealthStrikeAvailable() && Main.projectile.IndexInRange(main))
            {
                Main.projectile[main].Calamity().stealthStrike = true;
                for (int i = 0; i < 3; i++)
                {
                    int p = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, main, i);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].Calamity().stealthStrike = true;
                }
                player.Calamity().ConsumeStealthByAttacking();
            }
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Irritated (Fleshly Megaphone) : l'ennemi reçoit et inflige 50 % de dégâts en plus.</summary>
    public class Irritated : WikiDebuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Rage;
        public override float NPCDamageTaken => 1.5f;
        public override float NPCDamageDealt => 1.5f;
    }

    /// <summary>Manic Seeker (Neural Whipper-Snapper) : +70 % de vitesse des fouets.</summary>
    public class ManicSeeker : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.SwordWhipPlayerBuff;

        public override void Update(Player player, ref int buffIndex) => player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.7f;
    }
}

namespace CalamityFandom.Content.Projectiles.DestroyerofSanity
{
    /// <summary>Épée rouge (Bleeding Influx) : cherche l'ennemi le plus proche ; au contact d'un ennemi ou d'un tir ennemi, six dents.</summary>
    public class InfluxBlade : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/BleedingInflux";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            NPC t = Projectile.FindTargetWithinRange(600f);
            if (t != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(t.Center) * 13f, 0.08f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if (Projectile.owner == Main.myPlayer)
                foreach (Projectile p in Main.projectile)
                    if (p.active && p.hostile && p.damage > 0 && p.Hitbox.Intersects(Projectile.Hitbox))
                    {
                        Teeth(null);
                        Projectile.Kill();
                        return;
                    }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Teeth(target);

        private void Teeth(NPC first)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var targets = new List<NPC>();
            if (first != null)
                targets.Add(first);
            targets.AddRange(Main.npc.Where(n => n.CanBeChasedBy() && n != first && n.Distance(Projectile.Center) < 500f).OrderBy(n => n.Distance(Projectile.Center)).Take(3 - targets.Count));
            if (targets.Count == 0)
                return;
            for (int i = 0; i < 6; i++)
            {
                NPC t = targets[i % targets.Count];
                Vector2 from = t.Center + Main.rand.NextVector2CircularEdge(90f, 90f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, (t.Center - from).SafeNormalize(Vector2.UnitY) * 14f, ModContent.ProjectileType<InfluxTooth>(),
                    (int)(Projectile.damage * 0.85f), 1f, Projectile.owner);
            }
        }
    }

    /// <summary>Dent (Bleeding Influx) : plonge vers l'ennemi ; 25 % de Hemorrhaging 2,5 s.</summary>
    public class InfluxTooth : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Rogue/HemorrRangSpike";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.scale = 0.6f;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(4))
                target.AddBuff(ModContent.BuffType<Buffs.Hemorrhaging>(), 150);
        }
    }

    /// <summary>Bouffée de gaz (Draftogen) : ralentit, grossit, 20 s ; Suffocation ; explose au contact d'un tir de feu.</summary>
    public class DraftGas : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private static readonly HashSet<int> FireShots = new()
        {
            ProjectileID.FireArrow, ProjectileID.HellfireArrow, ProjectileID.Flames, ProjectileID.BallofFire, ProjectileID.Flamelash,
            ProjectileID.CursedFlameFriendly, ProjectileID.CursedArrow, ProjectileID.MolotovFire, ProjectileID.InfernoFriendlyBolt,
        };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            if (Projectile.scale < 3f)
            {
                Projectile.scale += 0.004f;
                Projectile.Resize((int)(40 * Projectile.scale), (int)(40 * Projectile.scale));
            }
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2f, Projectile.height / 2f), DustID.GreenFairy, Vector2.Zero, 150, default, 1f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            foreach (Projectile p in Main.projectile)
                if (p.active && p.owner == Projectile.owner && p.friendly && (p.type == ModContent.ProjectileType<DraftSpark>() || FireShots.Contains(p.type))
                    && p.Hitbox.Intersects(Projectile.Hitbox))
                {
                    Ignite(Projectile, p.damage);
                    return;
                }
        }

        /// <summary>Explosion du gaz, qui fait exploser le gaz voisin (dégâts pleins).</summary>
        public static void Ignite(Projectile gas, int igniter)
        {
            var source = gas.GetSource_FromThis();
            int damage = gas.damage * 18 + igniter;
            var chain = new Queue<Projectile>();
            chain.Enqueue(gas);
            var done = new HashSet<int> { gas.whoAmI };
            while (chain.Count > 0)
            {
                Projectile g = chain.Dequeue();
                Projectile.NewProjectile(source, g.Center, Vector2.Zero, ModContent.ProjectileType<WikiDarts.DartBlast>(), damage, 6f, g.owner, 60f + g.width / 2f, DustID.Torch, BuffID.OnFire3);
                foreach (Projectile other in Main.projectile)
                    if (other.active && other.type == g.type && other.owner == g.owner && !done.Contains(other.whoAmI) && other.Distance(g.Center) < 140f)
                    {
                        done.Add(other.whoAmI);
                        chain.Enqueue(other);
                    }
                g.Kill();
            }
            SoundEngine.PlaySound(SoundID.Item14, gas.Center);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Suffocation, 120);
    }

    /// <summary>Étincelle du Draftogen : Hellfire ; fait exploser le gaz.</summary>
    public class DraftSpark : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI() => Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 0, default, 1.4f).noGravity = true;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 180);
    }

    /// <summary>Le « A » du Fleshly Megaphone : rebondit, perce 10 fois, ralentit de 5 % par ennemi, Irritated 3 s.</summary>
    public class ScreamLetter : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 10;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Buffs.Irritated>(), 180);
            Projectile.velocity *= 0.95f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Utils.DrawBorderStringBig(Main.spriteBatch, "A", Projectile.Center - Main.screenPosition, new Color(255, 90, 90), 0.8f, 0.5f, 0.5f);
            return false;
        }
    }

    /// <summary>Fouet du Neural Whipper-Snapper : marque nerveuse (5 chocs), soin sur un ennemi sans défense, excitation.</summary>
    public class NeuralWhip : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.Segments = 20;
            Projectile.WhipSettings.RangeMultiplier = 1.1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player owner = Main.player[Projectile.owner];
            owner.MinionAttackTargetNPC = target.whoAmI;
            target.GetGlobalNPC<Buffs.WikiWhipTag>().Mark(25);
            target.GetGlobalNPC<NeuralMark>().Shocks = 5;
            if (target.defense <= 0 && Projectile.owner == Main.myPlayer)
                owner.Heal(10);
            var np = owner.GetModPlayer<NeuralPlayer>();
            if (++np.Excitement >= 150)
            {
                np.Excitement = 0;
                owner.AddBuff(ModContent.BuffType<Buffs.ManicSeeker>(), 780);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var points = new List<Vector2>();
            Projectile.FillWhipControlPoints(Projectile, points);
            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 diff = points[i + 1] - points[i];
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, points[i] - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(220, 120, 160),
                    diff.ToRotation(), new Vector2(0f, 0.5f), new Vector2(diff.Length() + 1f, i == points.Count - 2 ? 6f : 3f), SpriteEffects.None);
            }
            return false;
        }
    }

    public class NeuralPlayer : ModPlayer
    {
        public int Excitement;
    }

    /// <summary>Marque nerveuse : un coup de sbire retire 3 défense et déclenche un choc à 175 %, 5 fois.</summary>
    public class NeuralMark : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int Shocks, DefenseLost;

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (Shocks <= 0 || !(projectile.minion || projectile.sentry || ProjectileID.Sets.MinionShot[projectile.type] || ProjectileID.Sets.SentryShot[projectile.type]))
                return;
            Shocks--;
            DefenseLost += 3;
            npc.defense -= 3;
            if (projectile.owner == Main.myPlayer)
                npc.SimpleStrikeNPC((int)(damageDone * 1.75f), hit.HitDirection, false, 0f, DamageClass.Summon);
            for (int i = 0; i < 6; i++)
                Dust.NewDustPerfect(npc.Center, DustID.Electric, Main.rand.NextVector2Circular(3f, 3f), 0, default, 0.8f).noGravity = true;
        }
    }

    /// <summary>
    /// Hemorr-Rang : ai[0] = -1 pour le principal, sinon l'index du principal (orbiteur de frappe furtive) ; ai[1] = place.
    /// localAI[0] = pointes restantes ; Mark = ennemi marqué.
    /// </summary>
    public class HemorrRangProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Rogue/HemorrRang";

        private int mark = -1, spikes = 5, timer;

        private bool Orbiter => Projectile.ai[0] >= 0f;
        private bool Supercharged => Projectile.Calamity().stealthStrike && timer < 600;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            timer++;
            Projectile.rotation += 0.4f;
            if (Orbiter)
            {
                Projectile main = Main.projectile[(int)Projectile.ai[0]];
                if (!main.active || main.type != Type)
                {
                    Projectile.Kill();
                    return;
                }
                if (Supercharged)
                {
                    Projectile.Center = main.Center + (Projectile.ai[1] / 3f * MathHelper.TwoPi + timer * 0.15f).ToRotationVector2() * 50f;
                    return;
                }
                mark = main.ModProjectile is HemorrRangProj h ? h.mark : -1;
                if (timer < 660)
                {
                    Projectile.velocity = (Projectile.ai[1] / 3f * MathHelper.TwoPi).ToRotationVector2() * 10f;
                    return;
                }
            }
            float speed = Supercharged ? 26f : 17f;
            if (mark >= 0 && Main.npc[mark].active && Main.npc[mark].CanBeChasedBy() && spikes > 0)
            {
                // Charge sur l'ennemi marqué toutes les 30 images
                if (timer % 30 == 0)
                    Projectile.velocity = Projectile.SafeDirectionTo(Main.npc[mark].Center) * speed;
                else
                    Projectile.velocity *= 0.97f;
                return;
            }
            if (timer > 40 || spikes <= 0)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(owner.Center) * speed;
                if (Projectile.Distance(owner.Center) < 30f)
                    Projectile.Kill();
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.whoAmI == mark)
                modifiers.SourceDamage *= 1.5f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (mark < 0)
            {
                mark = target.whoAmI;
                return;
            }
            if (target.whoAmI != mark || Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<HemorrSpike>(), Projectile.damage / 2, 0f, Projectile.owner, target.whoAmI);
            if (!Supercharged)
                spikes--;
        }
    }

    /// <summary>Pointe plantée dans l'ennemi (Hemorr-Rang) : 50 % des dégâts par seconde, 5 s.</summary>
    public class HemorrSpike : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Rogue/HemorrRangSpike";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.scale = 0.5f;
        }

        public override void AI()
        {
            NPC t = Main.npc[(int)Projectile.ai[0]];
            if (!t.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = t.Center + new Vector2(0f, -t.height / 4f);
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;
    }

    public class DestroyerofSanityChecks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                int horn = ModContent.ItemType<Items.SummonItems.FleshlyHorn>();
                t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == horn && !r.Disabled), "recette du wiki du Fleshly Horn");
                foreach (string name in new[] { "Bleeding Influx", "Draftogen", "Fleshly Megaphone", "Neural Whipper-Snapper", "Hemorr-Rang" })
                    t.Expect(Common.WikiData.WikiLoot.Added.Any(a => a.what.Contains(name)), $"butin du wiki : {name} (Destroyer of Sanity)");
            });
        }
    }
}
