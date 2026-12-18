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

// Batch BF (29/11): weapons of the Destroyer of Sanity (at least one in five drops, wiki loot through WikiLoot).

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Bleeding Influx.txt — each swing throws a red sword that seeks the nearest enemy; on contact with an
    /// enemy or an enemy shot, up to six teeth teleport and dive into three nearby enemies (the target first,
    /// 85% of the damage), 25% Hemorrhaging 2.5 s.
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
    /// Wiki: Draftogen.txt — each shot pumps a puff of green gas that grows and stays 20 s (Suffocation); right-click:
    /// a spark (75%, Hellfire). A player's fire shot that touches the gas makes it explode, along with all the nearby gas.
    /// [choix] Explosion at 300% of the weapon's damage, 120 px; "fire shots" = the spark and the known projectiles that inflict
    /// fire (fire arrows, Flamethrower...); 12 puffs at most.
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
    /// Wiki: Fleshly Megaphone.txt — an "A" that bounces off blocks, pierces 10 times, lasts a while, slows down by 5% on
    /// each enemy and inflicts Irritated (the enemy takes and deals 50% more damage); half the
    /// invulnerability. [choix] Irritated 3 s (infobox); 2 s lifetime.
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
    /// Wiki: Neural Whipper-Snapper.txt — whip: 25 tag damage; a minion that hits the tagged enemy removes 3 defense and
    /// triggers a shock at 175% of the hit, 5 times before the tag is reapplied; the whip on an enemy at 0 defense or less
    /// heals 10 HP; each whip hit fills the excitement (150 at most), which gives Manic Seeker (+70% whip speed,
    /// 13 s) and empties.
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
    /// Wiki: Hemorr-Rang.txt — boomerang: an enemy hit is marked; the boomerang often rushes at it (150%) and
    /// tears off a spike on each hit, which stays stuck (50% per second); with no spike left, it comes back. Stealth strike: 3
    /// more boomerangs circle the first and all are overcharged for 10 s (faster, they lose no spikes),
    /// then the three fly off for a while before rushing at the marked enemy.
    /// [choix] 5 spikes; one charge every 30 frames.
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
    /// <summary>Irritated (Fleshly Megaphone): the enemy takes and deals 50% more damage.</summary>
    public class Irritated : WikiDebuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Rage;
        public override float NPCDamageTaken => 1.5f;
        public override float NPCDamageDealt => 1.5f;
    }

    /// <summary>Manic Seeker (Neural Whipper-Snapper): +70% whip speed.</summary>
    public class ManicSeeker : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.SwordWhipPlayerBuff;

        public override void Update(Player player, ref int buffIndex) => player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.7f;
    }
}

namespace CalamityFandom.Content.Projectiles.DestroyerofSanity
{
    /// <summary>Red sword (Bleeding Influx): seeks the nearest enemy; on contact with an enemy or an enemy shot, six teeth.</summary>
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

    /// <summary>Tooth (Bleeding Influx): dives toward the enemy; 25% Hemorrhaging 2.5 s.</summary>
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

    /// <summary>Gas puff (Draftogen): slows down, grows, 20 s; Suffocation; explodes on contact with a fire shot.</summary>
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

        /// <summary>Gas explosion, which makes the nearby gas explode (full damage).</summary>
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

    /// <summary>Draftogen spark: Hellfire; makes the gas explode.</summary>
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

    /// <summary>The Fleshly Megaphone "A": bounces, pierces 10 times, slows down by 5% per enemy, Irritated 3 s.</summary>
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

    /// <summary>Neural Whipper-Snapper whip: nerve tag (5 shocks), healing on an enemy with no defense, excitement.</summary>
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

    /// <summary>Nerve tag: a minion hit removes 3 defense and triggers a shock at 175%, 5 times.</summary>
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
    /// Hemorr-Rang: ai[0] = -1 for the main one, otherwise the index of the main one (stealth strike orbiter); ai[1] = slot.
    /// localAI[0] = spikes left; Mark = marked enemy.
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
                // Charge at the marked enemy every 30 frames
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

    /// <summary>Spike stuck in the enemy (Hemorr-Rang): 50% of the damage per second, 5 s.</summary>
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
