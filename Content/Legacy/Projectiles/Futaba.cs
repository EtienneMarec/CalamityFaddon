using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    /// <summary>
    /// Wiki: Oracle Headphones.txt — picture of Futaba that fights for the player.
    /// The page says nothing about how it attacks: it floats near the player and dashes at enemies, through walls ([choix]).
    /// </summary>
    public class Futaba : ModProjectile
    {
        private const float Range = 1000f, DashSpeed = 22f, TeleportDistance = 2000f;
        private const int DashDelay = 30;

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 146;
            Projectile.height = 136;
            Projectile.scale = 0.5f;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override bool MinionContactDamage() => true;

        public override bool? CanCutTiles() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.active || !player.HasBuff<FutabaBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;

            NPC target = FindTarget(player);
            if (target == null)
                Idle(player);
            else if (--Projectile.ai[0] <= 0f)
            {
                Projectile.ai[0] = DashDelay;
                Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * DashSpeed;
                Projectile.netUpdate = true;
            }
            else
                Projectile.velocity *= 0.98f;

            if (System.Math.Abs(Projectile.velocity.X) > 1f)
                Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            Projectile.rotation = Projectile.velocity.X * 0.01f;
        }

        private void Idle(Player player)
        {
            Projectile.ai[0] = 0f;
            Vector2 spot = player.Center - new Vector2((60f + 50f * Projectile.minionPos) * player.direction, 50f);
            if (Projectile.Distance(player.Center) > TeleportDistance)
            {
                Projectile.Center = spot;
                Projectile.velocity = Vector2.Zero;
                Projectile.netUpdate = true;
            }
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (spot - Projectile.Center) * 0.1f, 0.2f);
        }

        /// <summary>The enemy marked by the player, or else the one closest to Futaba, never too far from the player.</summary>
        internal NPC FindTarget(Player player)
        {
            bool InRange(NPC npc) => npc.CanBeChasedBy(Projectile) && player.Distance(npc.Center) < Range;

            if (player.HasMinionAttackTargetNPC && InRange(Main.npc[player.MinionAttackTargetNPC]))
                return Main.npc[player.MinionAttackTargetNPC];
            NPC closest = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (InRange(npc) && (closest == null || Projectile.Distance(npc.Center) < Projectile.Distance(closest.Center)))
                    closest = npc;
            return closest;
        }
    }
}
