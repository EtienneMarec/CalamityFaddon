using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki: Aquatic Shardstone.txt — Hardmode covering (The Forbidden Lantern): hitting an enemy with ranged spawns
    /// a shadow (Shadow Shatter) that grows with the damage dealt and bursts out when the enemy dies or is no longer hit
    /// for 1 s (2% of its max HP for a boss); its "life" = the damage dealt (+15% if the enemy died); each
    /// charge deals 33% of that life, without crit; 4 shadows at most. When hit: a stronger shadow (150% of the damage
    /// taken) stays near the player, fires lasers (50%, go through 3 enemies) and charges nearby enemies (100%);
    /// 2 at most. [choix] Shadows are not attacked by enemies: a shadow makes 3 charges, a strong shadow lasts
    /// 10 s (see docs/decisions.md).
    /// </summary>
    public class AquaticShardstone : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 100000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<ShardstonePlayer>().Active = true;
    }

    public class ShardstonePlayer : ModPlayer
    {
        public const int MaxShadows = 4, MaxStrong = 2;
        public bool Active;

        public override void ResetEffects() => Active = false;

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active && Player.whoAmI == Main.myPlayer && proj.CountsAsClass(DamageClass.Ranged) && proj.type != ModContent.ProjectileType<ShadowShatter>())
                target.GetGlobalNPC<ShardstoneNPC>().Charge(Player, damageDone);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active && Player.whoAmI == Main.myPlayer && item.CountsAsClass(DamageClass.Ranged))
                target.GetGlobalNPC<ShardstoneNPC>().Charge(Player, damageDone);
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Active || Player.whoAmI != Main.myPlayer)
                return;
            int type = ModContent.ProjectileType<ShadowShatter>();
            var strong = Main.projectile.Where(p => p.active && p.owner == Player.whoAmI && p.type == type && p.ai[1] == 1f).OrderBy(p => p.timeLeft).ToList();
            if (strong.Count >= MaxStrong)
                strong[0].Kill();
            int health = Math.Max(1, (int)(info.Damage * 1.5f));
            Projectile.NewProjectile(Player.GetSource_OnHurt(info.DamageSource), Player.Center, Vector2.Zero, type, 0, 2f, Player.whoAmI, health, 1f);
        }

        public static void Burst(Player player, Vector2 at, int health)
        {
            int type = ModContent.ProjectileType<ShadowShatter>();
            var weak = Main.projectile.Where(p => p.active && p.owner == player.whoAmI && p.type == type && p.ai[1] == 0f).OrderBy(p => p.timeLeft).ToList();
            if (weak.Count >= MaxShadows)
                weak[0].Kill();
            Projectile.NewProjectile(player.GetSource_Misc("AquaticShardstone"), at, Main.rand.NextVector2Circular(4f, 4f), type, 0, 2f, player.whoAmI, Math.Max(1, health), 0f);
            SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.5f }, at);
        }
    }

    /// <summary>Shadow growing inside an enemy: ranged damage accumulated by the local player.</summary>
    public class ShardstoneNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int stored, idle, owner = -1;

        public void Charge(Player player, int damage)
        {
            owner = player.whoAmI;
            stored += damage;
            idle = 0;
            // Bosses and mini-bosses: the shadow bursts out at 2% of their max HP
            if ((npcIsBoss || npcLifeMax > 20000) && stored >= npcLifeMax * 0.02f)
                Release(1f);
        }

        private bool npcIsBoss;
        private int npcLifeMax;
        private Vector2 npcCenter;

        public override void PostAI(NPC npc)
        {
            npcIsBoss = npc.boss;
            npcLifeMax = npc.lifeMax;
            npcCenter = npc.Center;
            if (stored <= 0)
                return;
            if (Main.rand.NextBool(6))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Shadowflame, 0f, -1f, 100, default, 0.8f + Math.Min(1.5f, stored / 500f)).noGravity = true;
            if (++idle >= 60)
                Release(1f);
        }

        public override void OnKill(NPC npc)
        {
            npcCenter = npc.Center;
            if (stored > 0)
                Release(1.15f);
        }

        private void Release(float mult)
        {
            if (owner >= 0 && owner == Main.myPlayer && Main.player[owner].active && Main.player[owner].GetModPlayer<ShardstonePlayer>().Active)
                ShardstonePlayer.Burst(Main.player[owner], npcCenter, (int)(stored * mult));
            stored = 0;
            idle = 0;
        }
    }

    /// <summary>Shadow Shatter: ai[0] = life (accumulated damage), ai[1] = 1 for the player's strong shadow.</summary>
    public class ShadowShatter : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1203/ShadowShatter";

        private bool Strong => Projectile.ai[1] == 1f;
        private int Health => (int)Projectile.ai[0];
        private int rams, cooldown;

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 10 * 60;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            if (cooldown > 0)
                cooldown--;
            NPC target = Projectile.FindTargetWithinRange(Strong ? 600f : 900f);
            if (Strong)
            {
                Vector2 home = owner.Center + new Vector2(-owner.direction * 40f, -50f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center) * 0.1f, 0.2f);
                if (target != null && Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] >= 40)
                {
                    Projectile.localAI[0] = 0;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 22f,
                        ModContent.ProjectileType<ShadowLaser>(), Math.Max(1, Health / 2), 1f, Projectile.owner);
                }
                if (target != null && target.Distance(owner.Center) < 160f)
                    Ram(target, 1f);
            }
            else if (target != null)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 14f, 0.1f);
                Ram(target, 0.33f);
            }
            else
                Projectile.velocity *= 0.95f;
            Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 100, default, 1f).noGravity = true;
        }

        private void Ram(NPC target, float fraction)
        {
            if (cooldown > 0 || !Projectile.Hitbox.Intersects(target.Hitbox) || Projectile.owner != Main.myPlayer)
                return;
            cooldown = 30;
            Main.player[Projectile.owner].ApplyDamageToNPC(target, Math.Max(1, (int)(Health * fraction)), 3f, Math.Sign(Projectile.velocity.X), false, DamageClass.Ranged);
            Projectile.velocity = -Projectile.velocity * 0.6f;
            if (!Strong && ++rams >= 3)
                Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 12; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 100, default, 1.3f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity, 0f, tex.Size() / 2f, Strong ? 1.3f : 1f,
                Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    /// <summary>Strong shadow laser: goes through 3 enemies, without crit.</summary>
    public class ShadowLaser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 90;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.1f).noGravity = true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();
    }
}
