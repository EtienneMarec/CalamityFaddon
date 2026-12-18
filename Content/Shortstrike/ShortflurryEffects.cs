using System;
using System.IO;
using CalamityFandom.Common.Shortstrike;
using CalamityMod;
using CalamityMod.Projectiles.BaseProjectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Shortstrike
{
    /// <summary>
    /// "On hit" and "on thrust" effects of a Shortflurry (data from the Shortstrike page), shared by both kinds of
    /// clones: the weapon's real attack projectile (ShortflurryRealClone) or the drawn clone (ShortflurryClone).
    /// </summary>
    public static class ShortflurryEffects
    {
        /// <summary>
        /// Projectiles fired on each thrust of a clone, in its direction (Value = chance): Cosmic Shiv's "second beam"
        /// at 20%, Galileo Gladius crescent (Full Fandom)...
        /// </summary>
        public static void FireOnStab(Projectile clone, ShortstrikeData.Attack attack, Vector2 direction)
        {
            if (clone.owner != Main.myPlayer)
                return;
            Player owner = Main.player[clone.owner];
            int stab = ++owner.GetModPlayer<ShortstrikePlayer>().FlurryStabs;
            foreach (var effect in attack.Effects)
            {
                if (effect.Type != "spawnOnStab" || effect.ProjectileType <= 0 || Main.rand.NextFloat() >= effect.Value)
                    continue;
                if (effect.Every > 1 && stab % effect.Every != 0)
                    continue;
                for (int i = 0; i < effect.Count; i++)
                {
                    // Spread (Spread, in radians on each side): a second shot doesn't overlap the first
                    Vector2 velocity = direction.RotatedByRandom(effect.Spread) * effect.Speed;
                    var shot = Projectile.NewProjectileDirect(clone.GetSource_FromThis(), owner.MountedCenter + direction * 24f, velocity,
                        effect.ProjectileType, (int)(clone.damage * effect.DamageMult), clone.knockBack, clone.owner, effect.Ai0);
                    shot.DamageType = clone.DamageType;
                    if (effect.RainType > 0)
                        shot.GetGlobalProjectile<ShortstrikeProjectile>().RainType = effect.RainType;
                }
            }
        }

        /// <summary>Thrust direction of a clone (drawn clone: localAI[1]; real clone: its velocity).</summary>
        private static Vector2 AttackDirection(Projectile clone, Player owner) =>
            clone.ModProjectile is ShortflurryClone
                ? clone.localAI[1].ToRotationVector2()
                : clone.velocity.SafeNormalize(Vector2.UnitX * owner.direction);

        /// <summary>Tip of a clone's sword: its center + half the diagonal of the weapon sprite, in the thrust direction.</summary>
        private static Vector2 SwordTip(Projectile clone, Vector2 dir)
        {
            float reach = ContentSamples.ItemsByType.TryGetValue(WeaponOf(clone), out var weapon)
                ? new Vector2(weapon.width, weapon.height).Length() / 2f * clone.scale
                : 20f;
            return clone.Center + dir * reach;
        }

        /// <summary>Weapon type of a clone (drawn clone: ai[0]; real clone: ShortflurryRealClone).</summary>
        private static int WeaponOf(Projectile clone) =>
            clone.ModProjectile is ShortflurryClone ? (int)clone.ai[0] : clone.GetGlobalProjectile<ShortflurryRealClone>().WeaponType;

        public static void ModifyHit(Projectile clone, ShortstrikeData.Attack attack, NPC target, ref NPC.HitModifiers modifiers)
        {
            foreach (var effect in attack.Effects)
            {
                // "Hits drain 3% health": 3% of the remaining life, at most 5 times the hit's damage ([choix])
                if (effect.Type == "drainPercent")
                    modifiers.FlatBonusDamage += Math.Min(target.life * effect.Value, clone.damage * 5f);
            }
        }

        public static void OnHit(Projectile clone, ShortstrikeData.Attack attack, NPC target)
        {
            Player owner = Main.player[clone.owner];
            bool local = clone.owner == Main.myPlayer;
            foreach (var effect in attack.Effects)
            {
                switch (effect.Type)
                {
                    case "inflict" when effect.BuffType > 0:
                        // No written duration ("Attacks inflict Hellfire"): 5 seconds ([choix])
                        target.AddBuff(effect.BuffType, (int)((effect.Seconds ?? 5f) * 60));
                        break;
                    case "healPerHit" when local:
                        owner.Heal((int)effect.Value);
                        break;
                    case "spawnOnHit" when effect.ProjectileType > 0 && local:
                        // Support projectile: half the hit's damage ([choix])
                        var spawned = Projectile.NewProjectileDirect(clone.GetSource_FromThis(), target.Center,
                            Main.rand.NextVector2CircularEdge(8f, 8f), effect.ProjectileType, clone.damage / 2, 2f, clone.owner);
                        spawned.DamageType = clone.DamageType;
                        break;
                    case "cloud" when local:
                        Projectile.NewProjectile(clone.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ShortflurryCloud>(),
                            clone.damage / 4, 0f, clone.owner, effect.BuffType, (effect.Seconds ?? 3f) * 60);
                        break;
                    case "flurryBeam" when local:
                        // Beam in the thrust direction (feedback of 30/11: before, player → enemy), starting from the tip of
                        // the sword (feedback of 30/11, 2nd feedback: before, from the hit enemy)
                        Vector2 dir = AttackDirection(clone, owner);
                        Projectile.NewProjectile(clone.GetSource_FromThis(), SwordTip(clone, dir), dir * effect.Speed, ModContent.ProjectileType<ShortflurryBeam>(),
                            clone.damage, clone.knockBack, clone.owner, WeaponOf(clone));
                        break;
                    case "verticalBeams" when effect.ProjectileType > 0 && local:
                        // "vertical beams of holy light": one beam upward and one downward, from the enemy
                        foreach (float sign in new[] { -1f, 1f })
                        {
                            var pillar = Projectile.NewProjectileDirect(clone.GetSource_FromThis(), target.Center, new Vector2(0f, 12f * sign),
                                effect.ProjectileType, (int)(clone.damage * effect.DamageMult), 2f, clone.owner);
                            pillar.DamageType = clone.DamageType;
                        }
                        break;
                    case "vine" when local:
                        // 1 to 3 thorns per hit, each in a random direction ([choix] of 28/10)
                        for (int i = Main.rand.Next(1, 4); i > 0; i--)
                            Projectile.NewProjectile(clone.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ShortflurryVine>(),
                                clone.damage / 4, 0f, clone.owner, effect.Value, Main.rand.NextFloat(MathHelper.TwoPi));
                        break;
                }
            }
        }
    }

    /// <summary>
    /// "Real" clone of a Shortflurry (test feedback of 28/10: a clone must be the attack itself): the weapon's attack
    /// projectile (thrust from Calamity or this mod, Galileo Gladius held sword), with its images, its particles
    /// and its on-hit effects, but animated here: its own AI handles the player (held weapon, direction, use time)
    /// and must not run for a clone that strikes next to the normal attack.
    /// </summary>
    public class ShortflurryRealClone : GlobalProjectile
    {
        /// <summary>Weapon type of the Shortflurry; 0 = not a clone.</summary>
        public int WeaponType;
        private Vector2 direction;
        /// <summary>
        /// Offset between the player and the clone, in its direction: the normal attack's reach left it stuck to the player
        /// (test feedback of 28/10); the drawn clone went from 16 to 72 px.
        /// </summary>
        private const float CloneDistance = 40f;
        private int timer, previousHeldProj = -1;

        public override bool InstancePerEntity => true;

        public bool IsClone => WeaponType > 0;

        private ShortstrikeData.Attack Attack => ContentSamples.ItemsByType.TryGetValue(WeaponType, out var item) ? ShortstrikeData.For(item) : ShortstrikeData.Generic;

        /// <summary>Can the weapon's attack projectile be used as a clone? (Calamity thrust or held sword)</summary>
        public static bool CanClone(int type) =>
            type > 0 && ContentSamples.ProjectilesByType.TryGetValue(type, out var sample)
            && sample.ModProjectile is BaseShortswordProjectile or BaseSwordHoldoutProjectile;

        /// <summary>Launches the clone: projectile <paramref name="type"/> toward <paramref name="aim"/>, Shortflurry damage.</summary>
        public static void Spawn(Player player, Item weapon, int type, Vector2 aim, int damage)
        {
            var proj = Projectile.NewProjectileDirect(player.GetSource_ItemUse(weapon), player.MountedCenter, aim * Math.Max(1f, weapon.shootSpeed), type,
                damage, player.GetWeaponKnockback(weapon), player.whoAmI);
            var clone = proj.GetGlobalProjectile<ShortflurryRealClone>();
            clone.WeaponType = weapon.type;
            clone.direction = aim;
            clone.Setup(proj);
            proj.GetGlobalProjectile<ShortstrikeProjectile>().FromShortsword = false; // clones don't fill the gauge
            proj.netUpdate = true;
            ShortflurryEffects.FireOnStab(proj, clone.Attack, aim);
        }

        private void Setup(Projectile proj)
        {
            // Drawn with the other projectiles (a thrust is hidden and drawn "in the player's hand"), one hit per enemy,
            // fixed damage (otherwise a held sword copies the held weapon's every frame)
            proj.hide = false;
            proj.usesLocalNPCImmunity = true;
            proj.localNPCHitCooldown = -1;
            proj.ContinuouslyUpdateDamageStats = false;
            if (proj.ModProjectile is BaseSwordHoldoutProjectile holdout)
            {
                Player player = Main.player[proj.owner];
                holdout.angle = -direction; // Calamity: from the cursor toward the player
                proj.spriteDirection = direction.X >= 0f ? 1 : -1;
                holdout.swingTime = Math.Max(1, (ContentSamples.ItemsByType[WeaponType].useTime) * proj.MaxUpdates);
                proj.scale *= player.GetMeleeScale();
                holdout.baseScale = proj.scale;
            }
        }

        public override bool PreAI(Projectile projectile)
        {
            if (!IsClone)
                return true;
            if (projectile.ModProjectile is BaseShortswordProjectile stab)
                AnimateStab(projectile, stab);
            else if (projectile.ModProjectile is BaseSwordHoldoutProjectile holdout)
                AnimateHoldout(projectile, holdout);
            return false;
        }

        /// <summary>Thrust (BaseShortswordProjectile.Behavior without what touches the player): out and back, fade, particles.</summary>
        private void AnimateStab(Projectile projectile, BaseShortswordProjectile stab)
        {
            Player owner = Main.player[projectile.owner];
            stab.Timer++;
            if (stab.Timer >= stab.TotalDuration)
            {
                projectile.Kill();
                return;
            }
            projectile.Opacity = Utils.GetLerpValue(0f, stab.FadeInDuration, stab.Timer, true) * Utils.GetLerpValue(stab.TotalDuration, stab.TotalDuration - stab.FadeOutDuration, stab.Timer, true);
            projectile.Center = owner.MountedCenter + direction * CloneDistance + stab.OffsetFromPlayer;
            // The weapon's "on thrust" effect (Cosmic Shiv beam...), fired from the clone already in place
            if (projectile.localAI[0] == 0f && stab.EffectBeforePullback != null && Main.myPlayer == projectile.owner)
            {
                projectile.localAI[0] = 1f;
                stab.EffectBeforePullback.Invoke(projectile);
            }
            projectile.scale = 1f + (float)Math.Sin(stab.FullUse * MathHelper.Pi) * 0.2f;
            projectile.spriteDirection = (Vector2.Dot(projectile.velocity, Vector2.UnitX) >= 0f).ToDirectionInt();
            projectile.rotation = projectile.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4 * projectile.spriteDirection;
            stab.SetVisualOffsets();
            stab.ExtraBehavior();
        }

        /// <summary>Held sword (BaseSwordHoldoutProjectile.AI without what touches the player): thrust in the clone's direction.</summary>
        private void AnimateHoldout(Projectile projectile, BaseSwordHoldoutProjectile holdout)
        {
            Player owner = Main.player[projectile.owner];
            projectile.gfxOffY = owner.gfxOffY;
            float adjust = MathHelper.ToRadians(projectile.spriteDirection == -1 ? -45 : 225);
            int side = direction.X >= 0f ? 1 : -1;
            Vector2 armCenter = owner.MountedCenter - new Vector2(5 * side, 2);
            float swing = holdout.SwingFunction();
            projectile.Center = armCenter + direction * CloneDistance
                - (holdout.angle * holdout.OffsetDistance * (1 + (projectile.scale - 1) * 0.75f)).RotatedBy(projectile.spriteDirection * swing);
            projectile.rotation = holdout.angle.RotatedBy(projectile.spriteDirection * swing).ToRotation() + adjust;
            // Its visual effects (glowing blade, sparks); it declares itself the player's held weapon: give control back to the normal attack
            previousHeldProj = owner.heldProj;
            holdout.AdditionalAI();
            owner.heldProj = previousHeldProj;
            if (!projectile.active)
                return;
            if (holdout.timer > holdout.swingTime)
            {
                projectile.Kill();
                return;
            }
            holdout.timer++;
            if (holdout.swingTimer < holdout.swingTime)
                holdout.swingTimer++;
        }

        /// <summary>
        /// Hit area of an offset thrust: BaseShortswordProjectile's starts from the player, so move it with the clone (a
        /// held sword measures its own from its center: nothing to do).
        /// </summary>
        public override bool? Colliding(Projectile projectile, Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!IsClone || projectile.ModProjectile is not BaseShortswordProjectile stab)
                return null;
            float collisionPoint = 0f;
            Vector2 start = Main.player[projectile.owner].MountedCenter + direction * CloneDistance + stab.OffsetFromPlayer;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, start + projectile.velocity * 12f * projectile.scale, 24, ref collisionPoint);
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (IsClone)
                ShortflurryEffects.ModifyHit(projectile, Attack, target, ref modifiers);
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (IsClone)
                ShortflurryEffects.OnHit(projectile, Attack, target);
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(IsClone);
            if (!IsClone)
                return;
            binaryWriter.Write(WeaponType);
            binaryWriter.WriteVector2(direction);
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            if (!bitReader.ReadBit())
                return;
            bool wasClone = IsClone;
            WeaponType = binaryReader.ReadInt32();
            direction = binaryReader.ReadVector2();
            if (!wasClone)
                Setup(projectile);
        }
    }
}
