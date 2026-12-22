using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1222
{
    /// <summary>Wiki: Astral Pearl.txt — slightly guides the projectiles of all weapons towards enemies (Sightseers).</summary>
    public class AstralPearl : WikiCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 115500;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<HomingCoveringPlayer>().Homing = true;
    }

    /// <summary>
    /// Wiki: Glittering Astral Eye.txt — the same, and each projectile makes a homing fireball (10) every 2 seconds of its
    /// life; Astral Infection 1 second, 10%. [choix] 30 fireballs at most.
    /// </summary>
    public class GlitteringAstralEye : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 78700;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 4));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mp = player.GetModPlayer<HomingCoveringPlayer>();
            mp.Homing = true;
            mp.Fireballs = true;
        }
    }

    public class HomingCoveringPlayer : ModPlayer
    {
        public bool Homing, Fireballs;

        public override void ResetEffects() => Homing = Fireballs = false;
    }

    public class HomingCoveringProjectile : GlobalProjectile
    {
        private int age;

        public override bool InstancePerEntity => true;

        /// <summary>What flies on its own: not what the player holds, nor minions, sentries, yoyos, flails and whips.</summary>
        private static bool Guided(Projectile p) => p.friendly && !p.hostile && !p.npcProj && !p.trap && p.damage > 0 && !p.minion && !p.sentry && !p.ownerHitCheck
            && !ProjectileID.Sets.IsAWhip[p.type] && ProjectileID.Sets.YoyosMaximumRange[p.type] <= 0f && Main.projHook[p.type] == false
            && p.aiStyle is not (ProjAIStyleID.Flail or ProjAIStyleID.Spear or ProjAIStyleID.ShortSword or ProjAIStyleID.Yoyo or ProjAIStyleID.HeldProjectile or ProjAIStyleID.Drill)
            && Main.player[p.owner].heldProj != p.whoAmI;

        public override void PostAI(Projectile projectile)
        {
            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers || !Main.player[projectile.owner].active || !Guided(projectile))
                return;
            var mp = Main.player[projectile.owner].GetModPlayer<HomingCoveringPlayer>();
            if (!mp.Homing)
                return;
            // Counts the frames of the game, not the extra updates
            if (projectile.numUpdates == -1)
                age++;
            float speed = projectile.velocity.Length();
            if (speed > 2f && Nearest(projectile, 320f) is { } target)
            {
                float turn = MathHelper.WrapAngle(projectile.DirectionTo(target.Center).ToRotation() - projectile.velocity.ToRotation());
                float most = 0.03f / projectile.MaxUpdates;
                projectile.velocity = projectile.velocity.RotatedBy(MathHelper.Clamp(turn, -most, most));
            }
            if (mp.Fireballs && age >= 120 && projectile.numUpdates == -1)
            {
                age = 0;
                int fireball = ModContent.ProjectileType<HomingAstralFireball>();
                if (projectile.type != fireball && projectile.owner == Main.myPlayer && Main.player[projectile.owner].ownedProjectileCounts[fireball] < 30)
                    Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Main.rand.NextVector2CircularEdge(8f, 8f), fireball,
                        (int)Main.player[projectile.owner].GetTotalDamage(DamageClass.Generic).ApplyTo(10), 1f, projectile.owner);
            }
        }

        private static NPC Nearest(Projectile projectile, float range)
        {
            NPC best = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy(projectile) && npc.Distance(projectile.Center) < range && Collision.CanHitLine(projectile.Center, 1, 1, npc.Center, 1, 1))
                {
                    range = npc.Distance(projectile.Center);
                    best = npc;
                }
            return best;
        }
    }

    public class HomingAstralFireball : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter % 5 == 0)
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.2f);
            CalamityUtils.HomeInOnNPC(Projectile, true, 600f, 11f, 20f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(10))
                target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 60);
        }
    }
}
