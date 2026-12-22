using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 30/11: Goozma's weapons (wiki pages). Goozma does not exist yet: Cheat Sheet (TODO: its loot). They
// change after Supreme Calamitas ("Pre-SCal" / "Post-SCal" tooltips of the pages), except the Tiny Planet.

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>Goozma weapon: different damage and behavior before and after Supreme Calamitas.</summary>
    public abstract class GoozmaWeapon : ModItem
    {
        public static bool PostSCal => DownedBossSystem.downedCalamitas;

        protected abstract int PreDamage { get; }
        protected abstract int PostDamage { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (PostSCal)
                damage *= PostDamage / (float)PreDamage;
        }

        /// <summary>Stage-specific line (PreSCal / PostSCal keys), after the shared tooltip.</summary>
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int last = tooltips.FindLastIndex(t => t.Mod == "Terraria" && (t.Name.StartsWith("Tooltip")
                || t.Name is "ItemName" or "Damage" or "CritChance" or "Speed" or "NoSpeedScaling" or "Knockback" or "UseMana"));
            string text = this.GetLocalization(PostSCal ? "PostSCal" : "PreSCal").Value;
            var lines = text.Split('\n').Select((l, i) => new TooltipLine(Mod, "SCalStage" + i, l));
            tooltips.InsertRange(last < 0 ? tooltips.Count : last + 1, lines);
        }

        protected void Common(int width, int height, int sellGold, int sellSilver = 0)
        {
            Item.width = width;
            Item.height = height;
            Item.damage = PreDamage;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: sellGold, silver: sellSilver);
            Item.noMelee = true;
            Item.autoReuse = true;
        }
    }

    /// <summary>
    /// Wiki: Gel Wand.txt — gel parasite that takes no minion slot: it follows the player, rushes at an enemy
    /// within 43 blocks in sight and bursts into 3 homing bubbles (5% of the damage); Poisoned 2 s; explodes on its own after
    /// 10 s. After Supreme Calamitas: bigger parasite that releases 4 or 5 small homing parasites.
    /// </summary>
    public class GelWand : GoozmaWeapon
    {
        protected override int PreDamage => 15;
        protected override int PostDamage => 320;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Common(56, 56, 12);
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item81;
            Item.shoot = ModContent.ProjectileType<GelParasite>();
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var parasite = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI, PostSCal ? 1f : 0f);
            parasite.originalDamage = damage;
            return false;
        }
    }

    /// <summary>
    /// Wiki: Pearl Gloves.txt — spectral gloves that stick into enemies (once stuck, they no longer hurt). After
    /// Supreme Calamitas: two gloves per shot that stay near the enemy and hit it quickly; right click: the pairs
    /// come together with a clap and the shockwave stuns enemies for 5 s (bosses 2 s).
    /// </summary>
    public class PearlGloves : GoozmaWeapon
    {
        protected override int PreDamage => 24;
        protected override int PostDamage => 510;

        public override void SetDefaults()
        {
            Common(24, 30, 9, 60);
            Item.DamageType = DamageClass.Magic;
            Item.mana = 18;
            Item.useTime = Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 10f;
            Item.UseSound = SoundID.Item8;
            Item.shoot = ModContent.ProjectileType<PearlGlove>();
            Item.shootSpeed = 27f;
        }

        public override bool AltFunctionUse(Player player) => PostSCal;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse != 2)
                return true;
            // Clap: all pairs of gloves come together
            if (player.whoAmI == Main.myPlayer)
            {
                foreach (var glove in Main.ActiveProjectiles)
                {
                    if (glove.owner == player.whoAmI && glove.type == Item.shoot && glove.ai[0] == 1f && glove.ai[2] == 0f)
                    {
                        glove.ai[2] = 1f;
                        glove.netUpdate = true;
                    }
                }
            }
            return false;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!PostSCal)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            foreach (int side in new[] { -1, 1 })
                Projectile.NewProjectile(source, position, velocity.RotatedBy(0.12f * side), type, damage, knockback, player.whoAmI, 1f, side);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Red Umbrella.txt — spear: an enemy hit makes 5 to 7 blood drops fall (20% of the damage, On Fire! 3 s);
    /// On Fire! 4 s. After Supreme Calamitas: right click, at maximum reach, the umbrella opens and drops 20 to 30
    /// drops.
    /// </summary>
    public class RedUmbrella : GoozmaWeapon
    {
        protected override int PreDamage => 20;
        protected override int PostDamage => 1117;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.Spears[Type] = true;
        }

        public override void SetDefaults()
        {
            Common(44, 44, 16);
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noUseGraphic = true;
            Item.knockBack = 6.75f;
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<RedUmbrellaSpear>();
            Item.shootSpeed = 10f;
        }

        public override bool AltFunctionUse(Player player) => PostSCal;

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, 0f, player.altFunctionUse == 2 ? 1f : 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Slime Gun EX.txt — slow balls of ebonian gel that explode on contact with an enemy or a block. After
    /// Supreme Calamitas: fast fire, the balls stick to enemies and hurt them over time; right click: all
    /// stuck balls explode (2 times the weapon's damage, +5% per stuck ball).
    /// </summary>
    public class SlimeGunEX : GoozmaWeapon
    {
        protected override int PreDamage => 30;
        protected override int PostDamage => 150;

        public override void SetDefaults()
        {
            Common(42, 20, 2, 40);
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 67;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3.5f;
            Item.UseSound = SoundID.Item95;
            Item.shoot = ModContent.ProjectileType<EbonianGoop>();
            Item.shootSpeed = 5f;
        }

        /// <summary>After Supreme Calamitas: 13 frames instead of 67.</summary>
        public override float UseSpeedMultiplier(Player player) => PostSCal ? 67f / 13f : 1f;

        public override bool AltFunctionUse(Player player) => PostSCal;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse != 2)
                return true;
            if (player.whoAmI == Main.myPlayer)
            {
                var stuck = Main.projectile.Where(p => p.active).Where(p => p.owner == player.whoAmI && p.type == Item.shoot && p.ai[0] > 0f).ToList();
                int damage = (int)(player.GetWeaponDamage(Item) * 2f * (1f + 0.05f * stuck.Count));
                foreach (var glob in stuck)
                    EbonianGoop.Detonate(glob, damage);
            }
            return false;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, PostSCal ? 1f : 0f);
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);
    }

    /// <summary>
    /// Wiki: Tiny Planet.txt — planet that goes into orbit around the enemy hit (far enough not to touch it);
    /// hitting an enemy that already has its planet speeds it up by 50% (5 times its speed at most); stealth strike: two
    /// extra small planets. Does not change after Supreme Calamitas.
    /// </summary>
    public class TinyPlanet : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.damage = 5;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 26);
            Item.shoot = ModContent.ProjectileType<TinyPlanetProj>();
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            var planet = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (!stealth)
                return false;
            planet.Calamity().stealthStrike = true;
            foreach (int side in new[] { -1, 1 })
            {
                var small = Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(0.25f * side), type, damage, knockback, player.whoAmI, 0f, 1f);
                small.Calamity().stealthStrike = true;
            }
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>Gel Wand parasite. ai[0] = 1 after Supreme Calamitas; ai[1] = 1 for a small released parasite.</summary>
    public class GelParasite : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.VolatileGelatinBall;

        private bool Mature => Projectile.ai[0] == 1f && Projectile.ai[1] == 0f;
        private bool Child => Projectile.ai[1] == 1f;

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // [choix] "quadrupled in size": 4 times the area (2 times the width)
            if (Mature)
            {
                Projectile.scale = 2f;
                Projectile.Resize(40, 40);
            }
            if (Child)
            {
                Projectile.scale = 0.7f;
                Projectile.timeLeft = 240;
            }
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.rotation += 0.05f * Math.Sign(Projectile.velocity.X == 0f ? 1f : Projectile.velocity.X);
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, 0f, 150, new Color(120, 180, 255), 1f).noGravity = true;
            // Target: the closest within 43 blocks, in sight (small parasites: 60 blocks, more aggressive)
            float range = Child ? 60 * 16f : 43 * 16f;
            NPC target = null;
            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.CanBeChasedBy(Projectile) && Projectile.Distance(npc.Center) < range && Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1))
                {
                    range = Projectile.Distance(npc.Center);
                    target = npc;
                }
            }
            if (target != null)
            {
                float speed = Child ? 18f : 14f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * speed, Child ? 0.15f : 0.08f);
                return;
            }
            // No target: floats above the player
            Vector2 idle = owner.Center + new Vector2(-owner.direction * 30f, -60f);
            Vector2 toIdle = idle - Projectile.Center;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toIdle.SafeNormalize(Vector2.Zero) * Math.Min(10f, toIdle.Length() / 8f), 0.1f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 120);
            Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = 0.3f }, Projectile.Center);
            for (int i = 0; i < 15; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, 0f, 150, new Color(120, 180, 255), 1.3f).velocity *= 2f;
            if (Projectile.owner != Main.myPlayer || Child)
                return;
            if (Mature)
            {
                // [choix] Small parasites at half damage
                for (int i = Main.rand.Next(4, 6); i > 0; i--)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(8f, 8f), Type,
                        Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 1f, 1f);
                return;
            }
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f),
                    ModContent.ProjectileType<GelBubble>(), Math.Max(1, Projectile.damage / 20), 0f, Projectile.owner);
        }
    }

    /// <summary>Homing gel bubble of the Gel Wand (5% of the damage), Poisoned 2 s.</summary>
    public class GelBubble : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            NPC target = Projectile.FindTargetWithinRange(500f);
            if (target != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 10f, 0.08f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 120);

        public override Color? GetAlpha(Color lightColor) => new Color(140, 200, 255, 120);
    }

    /// <summary>
    /// Pearl Gloves glove. ai[0] = 0: stuck glove (before Supreme Calamitas); 1: glove of a pair, ai[1] = side (-1/1),
    /// ai[2] = 1 during the clap. localAI[0] = stuck or followed enemy + 1.
    /// </summary>
    public class PearlGlove : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/PearlGloves";

        private const int PunchCycle = 14;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 360;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = PunchCycle;
            Projectile.alpha = 80;
        }

        private NPC Target => Projectile.localAI[0] > 0f ? Main.npc[(int)Projectile.localAI[0] - 1] : null;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.5f);
            NPC target = Target;
            if (target != null && (!target.active || target.dontTakeDamage))
            {
                if (Projectile.ai[0] == 0f)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.localAI[0] = 0f;
                target = null;
            }
            if (Projectile.ai[0] == 0f)
            {
                // Stuck: follows the enemy without hurting it
                if (target != null)
                {
                    Projectile.friendly = false;
                    Projectile.Center = target.Center + new Vector2(Projectile.localAI[1], Projectile.ai[2]);
                    Projectile.velocity = Vector2.Zero;
                }
                else
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                return;
            }
            if (target == null)
            {
                NPC found = Projectile.FindTargetWithinRange(800f);
                if (found != null)
                    Projectile.localAI[0] = found.whoAmI + 1;
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                return;
            }
            Vector2 side = new(Projectile.ai[1] * (target.width / 2f + 34f), 0f);
            if (Projectile.ai[2] >= 1f)
            {
                // Clap: the two gloves come together at the enemy's center
                Projectile.velocity = Vector2.Zero;
                Projectile.Center = Vector2.Lerp(Projectile.Center, target.Center, 0.35f);
                if (++Projectile.ai[2] >= 12f)
                {
                    if (Projectile.ai[1] > 0f && Projectile.owner == Main.myPlayer)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<PearlClap>(), 0, 0f, Projectile.owner);
                    Projectile.Kill();
                }
                return;
            }
            // Fast hits: back and forth between the enemy's side and its center
            float cycle = (Projectile.timeLeft % PunchCycle) / (float)PunchCycle;
            float reach = (float)Math.Sin(cycle * MathHelper.Pi);
            Projectile.velocity = Vector2.Zero;
            Projectile.Center = Vector2.Lerp(target.Center + side, target.Center + side * 0.2f, reach);
            Projectile.rotation = (target.Center - Projectile.Center).ToRotation() + MathHelper.PiOver4;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.ai[2] >= 1f ? false : null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 0f && Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = target.whoAmI + 1;
                Vector2 offset = (Projectile.Center - target.Center) * 0.6f;
                Projectile.localAI[1] = offset.X;
                Projectile.ai[2] = offset.Y;
                Projectile.timeLeft = 180;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(220, 230, 255, 150) * Projectile.Opacity;
    }

    /// <summary>Pearl Gloves clap shockwave: no damage, stuns enemies within 15 blocks for 5 s (bosses 2 s).</summary>
    public class PearlClap : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.timeLeft = 20;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.5f }, Projectile.Center);
                foreach (var npc in Main.ActiveNPCs)
                    if (!npc.friendly && !npc.townNPC && !npc.dontTakeDamage && npc.Distance(Projectile.Center) < 15 * 16f)
                        PearlStunNPC.Stun(npc, npc.boss ? 120 : 300);
            }
            float radius = Projectile.localAI[0] * 12f;
            for (int i = 0; i < 12; i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center + Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 12f + radius) * radius,
                    DustID.WhiteTorch, Vector2.Zero, 100, default, 1.2f);
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Pearl Gloves stun: the enemy does nothing anymore (zero speed, AI stopped).</summary>
    public class PearlStunNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int stun;

        public static void Stun(NPC npc, int ticks)
        {
            var self = npc.GetGlobalNPC<PearlStunNPC>();
            self.stun = Math.Max(self.stun, ticks);
            npc.netUpdate = true;
        }

        public override bool PreAI(NPC npc)
        {
            if (stun <= 0)
                return true;
            stun--;
            npc.velocity *= 0.5f;
            if (Main.rand.NextBool(6))
                Dust.NewDustDirect(npc.position, npc.width, 6, DustID.YellowStarDust, 0f, -1f).noGravity = true;
            return false;
        }
    }

    /// <summary>Red Umbrella spear (vanilla spear AI); ai[2] = 1: opening on right click (20 to 30 drops).</summary>
    public class RedUmbrellaSpear : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/RedUmbrella";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Spear;
            AIType = ProjectileID.Trident;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.hide = true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            // Maximum reach: start of the return (last third of the animation)
            if (Projectile.ai[2] == 1f && Projectile.localAI[0] == 0f && owner.itemAnimation < owner.itemAnimationMax / 3)
            {
                Projectile.localAI[0] = 1f;
                SoundEngine.PlaySound(SoundID.Item95, Projectile.Center);
                if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 forward = Projectile.velocity.SafeNormalize(Vector2.UnitX * owner.direction);
                    for (int i = Main.rand.Next(20, 31); i > 0; i--)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, forward.RotatedByRandom(0.45f) * Main.rand.NextFloat(7f, 14f),
                            ModContent.ProjectileType<BloodGloplet>(), Projectile.damage / 5, 1f, Projectile.owner);
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 240);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = Main.rand.Next(5, 8); i > 0; i--)
            {
                Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-60f, 60f), -Main.rand.NextFloat(220f, 320f));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, new Vector2(Main.rand.NextFloat(-1f, 1f), 8f),
                    ModContent.ProjectileType<BloodGloplet>(), Projectile.damage / 5, 1f, Projectile.owner);
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
            => overPlayers.Add(index);

        /// <summary>Item sprite (tip at the top right), drawn along the velocity, handle towards the player.</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float length = texture.Size().Length();
            Vector2 position = Projectile.Center - direction * (length * 0.5f - 12f) - Main.screenPosition;
            Main.EntitySpriteDraw(texture, position, null, lightColor, direction.ToRotation() + MathHelper.PiOver4, texture.Size() / 2f, 1f, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Red Umbrella blood drop: falls, On Fire! 3 s.</summary>
    public class BloodGloplet : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            // Drop made of blood dust (no sprite on the wiki)
            for (int i = 0; i < 2; i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.5f * i, DustID.Blood, Vector2.Zero, 0, default, 1.5f);
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood);
        }
    }

    /// <summary>
    /// Slime Gun EX ball. ai[1] = 1 after Supreme Calamitas (sticks); ai[0] = stuck enemy + 1. [choix] Stuck:
    /// 20% of the damage every 20 frames, 10 s; explosion: 80 px radius.
    /// </summary>
    public class EbonianGoop : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/UnstableEbonianGlob";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        private bool Sticky => Projectile.ai[1] == 1f;

        public override void AI()
        {
            if (Projectile.ai[0] > 0f)
            {
                NPC target = Main.npc[(int)Projectile.ai[0] - 1];
                if (!target.active || target.dontTakeDamage)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = target.Center + new Vector2(Projectile.localAI[0], Projectile.localAI[1]);
                Projectile.velocity = Vector2.Zero;
                return;
            }
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.08f, 10f);
            Projectile.rotation += 0.1f;
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CorruptGibs, 0f, 0f, 100).noGravity = true;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[0] > 0f)
                modifiers.SourceDamage *= 0.2f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] > 0f || Projectile.localAI[2] > 0f)
                return;
            if (!Sticky)
            {
                Detonate(Projectile, Projectile.damage);
                return;
            }
            Projectile.ai[0] = target.whoAmI + 1;
            Vector2 offset = (Projectile.Center - target.Center) * 0.5f;
            Projectile.localAI[0] = offset.X;
            Projectile.localAI[1] = offset.Y;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Detonate(Projectile, Projectile.damage);
            return false;
        }

        /// <summary>80 px radius explosion (only once per ball).</summary>
        public static void Detonate(Projectile glob, int damage)
        {
            if (glob.localAI[2] > 0f)
                return;
            glob.localAI[2] = 1f;
            SoundEngine.PlaySound(SoundID.Item14, glob.Center);
            for (int i = 0; i < 25; i++)
                Dust.NewDustDirect(glob.Center - new Vector2(40f), 80, 80, DustID.CorruptGibs, 0f, 0f, 100, default, 1.6f).velocity *= 2.5f;
            glob.ai[0] = 0f;
            glob.damage = damage;
            glob.Resize(160, 160);
            glob.usesLocalNPCImmunity = true;
            glob.localNPCHitCooldown = -1;
            glob.ResetLocalNPCHitImmunity();
            glob.velocity = Vector2.Zero;
            glob.tileCollide = false;
            glob.timeLeft = 3;
            glob.alpha = 255;
            glob.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor) => Projectile.localAI[2] == 0f;
    }

    /// <summary>
    /// Tiny Planet planet. ai[0] = orbited enemy + 1, ai[1] = 1 for a small planet (stealth strike),
    /// ai[2] = orbit speed multiplier. [choix] 20 s orbit, 0.06 rad per frame at the start.
    /// </summary>
    public class TinyPlanetProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/TinyPlanet";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        private NPC Orbited => Projectile.ai[0] > 0f ? Main.npc[(int)Projectile.ai[0] - 1] : null;

        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[1] == 1f)
                Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            NPC orbited = Orbited;
            if (orbited == null)
            {
                Projectile.rotation += 0.2f;
                return;
            }
            if (!orbited.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.tileCollide = false;
            Projectile.localAI[0] += 0.06f * Math.Max(1f, Projectile.ai[2]) * (Projectile.ai[1] == 1f ? -1f : 1f);
            float radius = Math.Max(orbited.width, orbited.height) / 2f + 40f * Projectile.scale + 24f + Projectile.ai[1] * 30f;
            Projectile.Center = orbited.Center + Projectile.localAI[0].ToRotationVector2() * radius;
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation += 0.1f;
        }

        // The orbit is wide enough never to touch the orbited enemy
        public override bool? CanHitNPC(NPC target) => Orbited == target ? false : null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Orbited != null || Projectile.owner != Main.myPlayer)
                return;
            var existing = Main.projectile.FirstOrDefault(p => p.active && p.owner == Projectile.owner && p.type == Type && p.whoAmI != Projectile.whoAmI
                && p.ai[0] == target.whoAmI + 1 && p.ai[1] == Projectile.ai[1]);
            if (existing != null)
            {
                // Already a planet: it speeds up by 50% (5 times at most)
                existing.ai[2] = Math.Min(5f, Math.Max(1f, existing.ai[2]) * 1.5f);
                existing.netUpdate = true;
                Projectile.Kill();
                return;
            }
            Projectile.ai[0] = target.whoAmI + 1;
            Projectile.ai[2] = 1f;
            Projectile.localAI[0] = (Projectile.Center - target.Center).ToRotation();
            Projectile.timeLeft = 20 * 60;
            Projectile.netUpdate = true;
        }
    }
}
