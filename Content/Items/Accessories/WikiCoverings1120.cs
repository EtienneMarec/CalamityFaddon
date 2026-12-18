using System;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Items.Accessories;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

// Batch AQ (20/11): coverings that stack the effects of existing items (Calamity's UpdateAccessory are called as
// they are) and add their own.

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Quantum Flahium Shock Device.txt — effects of the Fungal Symbiote, the Warbanner of the Sun and the Yoyo Bag; +40%
    /// melee damage and speed, +35% true melee damage, +15% melee crit, +10 armor
    /// penetration; melee hits inflict Flahmes (3 s); true melee hits throw flah in several
    /// directions. [choix] Calamity's Warbanner (Warbanner of the Righteous, which Calamity++ calls Warbanner of the Sun);
    /// vanilla counterweight; 4 flah shards (25% of the damage) at most every 10 frames.
    /// </summary>
    public class QuantumFlahiumShockDevice : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 1000000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ModContent.GetInstance<FungalSymbiote>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<WarbanneroftheRighteous>().UpdateAccessory(player, hideVisual);
            player.yoyoGlove = true;
            player.yoyoString = true;
            player.counterWeight = ProjectileID.BlackCounterweight;
            player.GetDamage<MeleeDamageClass>() += 0.4f;
            player.GetAttackSpeed<MeleeDamageClass>() += 0.4f;
            player.GetDamage(ModContent.GetInstance<TrueMeleeDamageClass>()) += 0.35f;
            player.GetCritChance<MeleeDamageClass>() += 15;
            player.GetArmorPenetration<GenericDamageClass>() += 10;
            player.GetModPlayer<Coverings1120Player>().Shock = true;
        }
    }

    /// <summary>
    /// Wiki: Quantum Flahium Ejection Device.txt — effects of the Dragon Scales and the Ethereal Extorter; +50% spy damage and
    /// +25% spy speed, +15% spy crit, +50 max stealth, stealth 15% faster; stealth strikes:
    /// always crit, +50 penetration, +10% damage, only half the stealth, and three flahium flares
    /// (300) that fall around the shot; spy shots drop a flahblade (80, homing) every 0.5 s,
    /// seven at most; Flahmes 3 s. [technique] The "Booster Dash" (description cut on the page) is not done.
    /// </summary>
    public class QuantumFlahiumEjectionDevice : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 1000000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ModContent.GetInstance<DragonScales>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<EtherealExtorter>().UpdateAccessory(player, hideVisual);
            var cal = player.Calamity();
            var rogue = ModContent.GetInstance<RogueDamageClass>();
            player.GetDamage(rogue) += 0.5f;
            player.GetCritChance(rogue) += 15;
            cal.rogueVelocity += 0.25f;
            cal.rogueStealthMax += 0.5f;
            cal.stealthGenStandstill += 0.15f;
            cal.stealthGenMoving += 0.15f;
            cal.stealthStrikeHalfCost = true;
            cal.wearingRogueArmor = true;
            player.GetModPlayer<Coverings1120Player>().Ejection = true;
        }
    }

    /// <summary>
    /// Wiki: Zenith Arcanum.txt — +20% summon damage and defense, +15% mining speed, +4 regeneration,
    /// +8 minions, more minion knockback; summons the spirits of the world (elementals, gladiators, Howl's trio: Heart of
    /// the Elements, Gladiator's Locket and Howl's Heart from Calamity), including the Rare Sand Elemental that heals; minions
    /// inflict eight debuffs 3 s and spawn skeletal limbs (660, Vulnerability Hex) on contact.
    /// [technique] Plague Elemental, Sulphur Elemental and Young Duke do not exist in Calamity: absent.
    /// [choix] One skeletal limb at most every 30 frames (Demon Flames: wiki debuff, batch BC).
    /// </summary>
    public class ZenithArcanum : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 160000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ModContent.GetInstance<HeartoftheElements>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<GladiatorsLocket>().UpdateAccessory(player, hideVisual);
            ModContent.GetInstance<HowlsHeart>().UpdateAccessory(player, hideVisual);
            player.GetDamage<SummonDamageClass>() += 0.2f;
            player.GetKnockback<SummonDamageClass>() += 1f;
            player.pickSpeed -= 0.15f;
            player.lifeRegen += 4;
            player.maxMinions += 8;
            player.GetModPlayer<Coverings1120Player>().Zenith = true;
        }
    }

    public class Coverings1120Player : ModPlayer
    {
        public bool Shock, Ejection, Zenith;
        public int FlahCooldown, LimbCooldown;

        public override void ResetEffects() => Shock = Ejection = Zenith = false;

        public override void PostUpdateEquips()
        {
            if (Zenith)
                Player.statDefense += Player.statDefense.Positive / 5;
            if (FlahCooldown > 0)
                FlahCooldown--;
            if (LimbCooldown > 0)
                LimbCooldown--;
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Shock && item.CountsAsClass<MeleeDamageClass>())
            {
                target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);
                EmitFlah(target, damageDone);
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Shock && proj.CountsAsClass<MeleeDamageClass>())
            {
                target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);
                if (proj.CountsAsClass(ModContent.GetInstance<TrueMeleeDamageClass>()))
                    EmitFlah(target, damageDone);
            }
            if (Ejection && proj.CountsAsClass(ModContent.GetInstance<RogueDamageClass>()))
                target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);
        }

        /// <summary>True melee (Shock Device): 4 flah shards in random directions.</summary>
        private void EmitFlah(NPC target, int damage)
        {
            if (FlahCooldown > 0 || Player.whoAmI != Main.myPlayer)
                return;
            FlahCooldown = 10;
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(Player.GetSource_OnHit(target), target.Center, Main.rand.NextVector2Unit() * Main.rand.NextFloat(9f, 14f),
                    ModContent.ProjectileType<Projectiles.Typeless.FlahShard>(), Math.Max(1, damage / 4), 2f, Player.whoAmI);
        }
    }

    /// <summary>Ejection Device (spy shots) and Zenith Arcanum (minion hits).</summary>
    public class Coverings1120Projectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        private int age;

        private static Coverings1120Player Owner(Projectile p)
            => p.friendly && p.owner >= 0 && p.owner < Main.maxPlayers && Main.player[p.owner].active ? Main.player[p.owner].GetModPlayer<Coverings1120Player>() : null;

        private static bool IsRogue(Projectile p) => p.CountsAsClass(ModContent.GetInstance<RogueDamageClass>()) && p.type != ModContent.ProjectileType<Projectiles.Rogue.Flahblade>()
            && p.type != ModContent.ProjectileType<Projectiles.Rogue.FlahiumFlare>();

        public override void PostAI(Projectile projectile)
        {
            var cp = Owner(projectile);
            if (cp == null || !cp.Ejection || projectile.owner != Main.myPlayer || !IsRogue(projectile))
                return;
            var source = projectile.GetSource_FromThis();
            // Stealth strike: three flahium flares fall around the shot
            if (age == 0 && projectile.Calamity().stealthStrike)
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(source, projectile.Center + new Vector2(i * 120f, -700f), new Vector2(-i * 1.5f, 18f),
                        ModContent.ProjectileType<Projectiles.Rogue.FlahiumFlare>(), (int)cp.Player.GetTotalDamage(ModContent.GetInstance<RogueDamageClass>()).ApplyTo(300), 3f, projectile.owner);
            // One flahblade every 0.5 s, seven at most
            if (++age % 30 == 0 && cp.Player.ownedProjectileCounts[ModContent.ProjectileType<Projectiles.Rogue.Flahblade>()] < 7)
                Projectile.NewProjectile(source, projectile.Center, Main.rand.NextVector2Unit() * 6f, ModContent.ProjectileType<Projectiles.Rogue.Flahblade>(),
                    (int)cp.Player.GetTotalDamage(ModContent.GetInstance<RogueDamageClass>()).ApplyTo(80), 2f, projectile.owner);
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            var cp = Owner(projectile);
            if (cp != null && cp.Ejection && IsRogue(projectile) && projectile.Calamity().stealthStrike)
            {
                modifiers.SetCrit();
                modifiers.ArmorPenetration += 50;
                modifiers.SourceDamage *= 1.1f;
            }
        }

        private static readonly Func<int>[] ZenithDebuffs =
        {
            ModContent.BuffType<Buffs.DemonFlames>, () => BuffID.Electrified, ModContent.BuffType<TemporalSadness>, ModContent.BuffType<AstralInfectionDebuff>,
            ModContent.BuffType<Irradiated>, () => BuffID.ShadowFlame, ModContent.BuffType<SulphuricPoisoning>, ModContent.BuffType<HolyFlames>,
        };

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            var cp = Owner(projectile);
            if (cp == null || !cp.Zenith || !(projectile.minion || ProjectileID.Sets.MinionShot[projectile.type]) || projectile.type == ModContent.ProjectileType<Projectiles.Summon.SkeletalLimb>())
                return;
            foreach (var debuff in ZenithDebuffs)
                target.AddBuff(debuff(), 180);
            if (cp.LimbCooldown <= 0 && projectile.owner == Main.myPlayer)
            {
                cp.LimbCooldown = 30;
                Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-80f, 80f), 260f);
                Projectile.NewProjectile(projectile.GetSource_FromThis(), from, (target.Center - from).SafeNormalize(-Vector2.UnitY) * 16f,
                    ModContent.ProjectileType<Projectiles.Summon.SkeletalLimb>(), (int)cp.Player.GetTotalDamage<SummonDamageClass>().ApplyTo(660), 3f, projectile.owner);
            }
        }
    }

    public class Coverings1120Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                foreach (int type in new[] { ModContent.ItemType<QuantumFlahiumShockDevice>(), ModContent.ItemType<QuantumFlahiumEjectionDevice>(), ModContent.ItemType<ZenithArcanum>() })
                    t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == type && !r.Disabled), $"recette du wiki de {Lang.GetItemNameValue(type)}");
            });
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Typeless
{
    /// <summary>Flah shard (Shock Device): Flahmes 3 s.</summary>
    public class FlahShard : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Typeless/FlahShard";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 50;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.9f, 0.3f, 0.6f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}

namespace CalamityFandom.Content.Projectiles.Rogue
{
    /// <summary>Flahblade (Ejection Device): 80 spy damage, rushes at enemies; Flahmes 3 s.</summary>
    public class Flahblade : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Rogue/Flahblade";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 2;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            NPC t = Projectile.FindTargetWithinRange(900f);
            if (t != null)
                Projectile.velocity = (Projectile.velocity * 9f + Projectile.SafeDirectionTo(t.Center) * 20f) / 10f;
            Projectile.rotation += 0.4f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Flahium flare (Ejection Device stealth strike): falls from the sky, explodes.</summary>
    public class FlahiumFlare : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Typeless/FlahShard";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.scale = 1.6f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Vector2.Zero, 0, default, 1.4f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Buffs.Flahmes>(), 180);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
            for (int i = 0; i < 15; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.6f).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}

namespace CalamityFandom.Content.Projectiles.Summon
{
    /// <summary>Skeletal limb (Zenith Arcanum): bursts out towards the enemy, 660, Vulnerability Hex 3 s.</summary>
    public class SkeletalLimb : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/SkeletalLimb";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), 180);
    }
}
