// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    /// <summary>Wiki: Sun God Staff.txt — spirit that floats over the head of the player and shoots at nearby enemies.</summary>
    public class LegacySolarGod : ModProjectile
    {
        private const float Range = 700f, ShootSpeed = 15f;
        private const int ShootDelay = 20;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 74;
            Projectile.height = 90;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => false;

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 200);

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.active || !player.HasBuff<LegacySolarGodBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;

            bool upsideDown = player.gravDir == -1f;
            Projectile.Center = player.Center + Vector2.UnitY * (player.gfxOffY + (upsideDown ? 60f : -60f));
            Projectile.position = Projectile.position.Floor();
            Projectile.rotation = upsideDown ? MathHelper.Pi : 0f;
            Projectile.scale = 0.95f + (Main.mouseTextColor / 200f - 0.35f) * 0.2f;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0f);

            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                for (int i = 0; i < 50; i++)
                {
                    Dust fire = Dust.NewDustDirect(Projectile.position + Vector2.UnitY * 16f, Projectile.width, Projectile.height - 16, DustID.CopperCoin);
                    fire.velocity *= 2f;
                    fire.scale *= 1.15f;
                }
            }

            if (Projectile.owner != Main.myPlayer || --Projectile.ai[0] > 0f)
                return;
            NPC target = FindTarget(player);
            if (target == null)
                return;
            Projectile.ai[0] = ShootDelay;
            int beam = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * ShootSpeed,
                ModContent.ProjectileType<LegacySolarBeam>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (Main.projectile.IndexInRange(beam))
                Main.projectile[beam].originalDamage = Projectile.originalDamage;
        }

        /// <summary>The enemy marked by the player, or else the closest one in sight.</summary>
        internal NPC FindTarget(Player player)
        {
            bool InSight(NPC npc, float range) => npc.CanBeChasedBy(Projectile) && Projectile.Distance(npc.Center) < range
                && Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height);

            if (player.HasMinionAttackTargetNPC && InSight(Main.npc[player.MinionAttackTargetNPC], Range))
                return Main.npc[player.MinionAttackTargetNPC];
            NPC closest = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (InSight(npc, closest == null ? Range : Projectile.Distance(closest.Center)))
                    closest = npc;
            return closest;
        }
    }

    /// <summary>Wiki: Sun God Staff.txt — yellow sun beam that explodes.</summary>
    public class LegacySolarBeam : ModProjectile
    {
        /// <summary>Side of the explosion, in pixels ([choix], the page gives no size).</summary>
        internal const int BlastSize = 80;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 220;
            Projectile.timeLeft = 200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] <= 9f)
                return;
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, 1, 1, DustID.GoldCoin);
                dust.position = Projectile.position - Projectile.velocity * (i * 0.25f);
                dust.scale = Main.rand.Next(70, 110) * 0.013f;
                dust.velocity *= 0.2f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            // Out of range without a hit: nothing to explode on
            if (timeLeft <= 0)
                return;
            Projectile.Resize(BlastSize, BlastSize);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.Damage();
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin, Main.rand.NextVector2Circular(5f, 5f), Scale: 1.3f);
                dust.noGravity = true;
            }
        }
    }
}
