using System;
using System.Linq;
using CalamityFandom.Content.Buffs;
using CalamityMod.World;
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
    /// Wiki : Gift of the Red.txt — covering d'invocateur de Hardmode (Revengeance) : +12 % de dégâts d'invocation ; les
    /// sbires infligent Confused (25 %, 3 s) et Slow (2 s), ont 50 % de chances d'un critique (double) ; après un critique
    /// ou 4 attaques, le sbire explose en 2 ou 3 Gluttonous Worms (un de sang, un d'ichor, le 3e au hasard ; 16 au plus,
    /// sinon le sbire revient aussitôt) qui mordent l'ennemi le plus proche ; quand ils ont fini, le sbire revient. Cliquer
    /// un ennemi lui fait 3 dégâts (bonus d'invocation) et le désigne aux sbires.
    /// [choix] « 2-3 » : le 3e ver une fois sur deux. Les sbires sans place (minionSlots 0) ne comptent pas. Effets
    /// seulement en Revengeance (comme le Butcher's Glove).
    /// </summary>
    public class GiftOfTheRed : WikiCovering
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 150000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!CalamityWorld.revenge)
                return;
            player.GetDamage<SummonDamageClass>() += 0.12f;
            player.GetModPlayer<GiftOfTheRedPlayer>().Active = true;
        }
    }

    public class GiftOfTheRedPlayer : ModPlayer
    {
        public const int MaxWorms = 16;
        public bool Active;
        private int clickCooldown;

        public override void ResetEffects() => Active = false;

        public override void PostUpdate()
        {
            if (clickCooldown > 0)
                clickCooldown--;
            if (!Active || Player.whoAmI != Main.myPlayer || clickCooldown > 0 || !Main.mouseLeft || !Main.mouseLeftRelease || Player.mouseInterface)
                return;
            // Clic sur un ennemi : 3 dégâts (bonus d'invocation) et cible des sbires
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy() || !npc.Hitbox.Contains(Main.MouseWorld.ToPoint()))
                    continue;
                clickCooldown = 20;
                Player.MinionAttackTargetNPC = npc.whoAmI;
                Player.ApplyDamageToNPC(npc, (int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(3), 0f, 0, false);
                for (int i = 0; i < 8; i++)
                    Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Blood);
                break;
            }
        }
    }

    /// <summary>Sbires sous Gift of the Red : debuffs, critiques, explosion en vers puis retour.</summary>
    public class GiftOfTheRedMinion : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        private int attacks;
        /// <summary>Le sbire a explosé : invisible et inoffensif tant que ses vers vivent (12 s au plus).</summary>
        public int Dead;

        private static bool Owned(Projectile p) => p.minion && p.minionSlots > 0f && p.owner >= 0 && p.owner < Main.maxPlayers && Main.player[p.owner].active
            && Main.player[p.owner].GetModPlayer<GiftOfTheRedPlayer>().Active;

        public override bool PreAI(Projectile projectile)
        {
            if (Dead <= 0)
                return true;
            Dead--;
            projectile.timeLeft = Math.Max(projectile.timeLeft, 2);
            int worm = ModContent.ProjectileType<GluttonousWorm>();
            bool wormsLeft = Main.projectile.Any(w => w.active && w.type == worm && w.owner == projectile.owner && (int)w.ai[1] == projectile.identity);
            if (!wormsLeft && Dead < 12 * 60 - 10)
                Dead = 0;
            if (Dead == 0)
                for (int i = 0; i < 15; i++)
                    Dust.NewDustPerfect(projectile.Center, DustID.Blood, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f);
            return true;
        }

        public override bool? CanDamage(Projectile projectile) => Dead > 0 ? false : null;

        public override bool PreDraw(Projectile projectile, ref Color lightColor) => Dead <= 0;

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Owned(projectile) && Main.rand.NextBool(2))
            {
                modifiers.SetCrit();
                attacks = 99;
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Owned(projectile))
                return;
            if (Main.rand.NextBool(4))
                target.AddBuff(BuffID.Confused, 180);
            target.AddBuff(BuffID.Slow, 120);
            if (++attacks < 4 || projectile.owner != Main.myPlayer)
                return;
            attacks = 0;
            int wormType = ModContent.ProjectileType<GluttonousWorm>();
            int worms = Main.projectile.Count(w => w.active && w.type == wormType && w.owner == projectile.owner);
            if (worms >= GiftOfTheRedPlayer.MaxWorms)
                return; // trop de vers : le sbire « revient » aussitôt (il ne disparaît pas)
            Dead = 12 * 60;
            int count = Math.Min(GiftOfTheRedPlayer.MaxWorms - worms, Main.rand.NextBool() ? 3 : 2);
            for (int i = 0; i < count; i++)
            {
                bool ichor = i == 1 || i == 2 && Main.rand.NextBool();
                Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Main.rand.NextVector2Circular(4f, 4f) - Vector2.UnitY * 3f,
                    wormType, projectile.damage, 1f, projectile.owner, ichor ? 1f : 0f, projectile.identity);
            }
            for (int i = 0; i < 25; i++)
                Dust.NewDustPerfect(projectile.Center, DustID.Blood, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.6f);
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.6f }, projectile.Center);
            projectile.netUpdate = true;
        }
    }

    /// <summary>
    /// Gluttonous Worm : ver rapide qui reste au sol sauf pour atteindre un ennemi ou le joueur, s'accroche à l'ennemi le
    /// plus proche et le mord toutes les 0,5 s (dégâts du sbire, jusqu'à 5 ennemis touchés à la fois). Une morsure sur deux :
    /// Hemophilia (sang, +2 s, 15 s au plus, 3 ennemis par joueur) ou Ichor (+2 s, 6 s au plus). Explose sans dégâts après 3 s
    /// de morsures ou 7 s sans cible. ai[0] = 1 : ichor ; ai[1] = identité du sbire d'origine.
    /// </summary>
    public class GluttonousWorm : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1203/GluttonousWormBlood";

        private bool Ichor => Projectile.ai[0] == 1f;
        private int latched = -1, biteTimer, bites, bitingTime, searchTime;

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20 * 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.tileCollide = true;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.Y = -6f; // saute par-dessus l'obstacle
            return false;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            if (latched >= 0)
            {
                NPC target = Main.npc[latched];
                if (!target.active || target.life <= 0 || ++bitingTime >= 180)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = target.Center + new Vector2(0f, target.height * 0.2f);
                Projectile.velocity = Vector2.Zero;
                Projectile.tileCollide = false;
                if (++biteTimer >= 30)
                {
                    biteTimer = 0;
                    Bite(target);
                }
                return;
            }
            Projectile.tileCollide = true;
            NPC near = null;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.CanBeChasedBy() && n.Distance(Projectile.Center) < 600f && (near == null || n.Distance(Projectile.Center) < near.Distance(Projectile.Center)))
                    near = n;
            if (owner.HasMinionAttackTargetNPC && Main.npc[owner.MinionAttackTargetNPC].CanBeChasedBy())
                near = Main.npc[owner.MinionAttackTargetNPC];
            if (near == null && ++searchTime >= 7 * 60)
            {
                Projectile.Kill();
                return;
            }
            Vector2 goal = near?.Center ?? owner.Center;
            float dx = goal.X - Projectile.Center.X;
            Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, Math.Sign(dx) * Math.Min(12f, Math.Abs(dx) * 0.1f + 3f), 0.15f);
            // Quitte le sol seulement si la cible est au-dessus et proche, ou très loin
            bool needsAir = goal.Y < Projectile.Center.Y - 48f && Math.Abs(dx) < 160f || Projectile.Distance(goal) > 900f;
            if (needsAir)
            {
                Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, Math.Sign(goal.Y - Projectile.Center.Y) * 9f, 0.12f);
                Projectile.tileCollide = Projectile.Distance(goal) < 900f;
            }
            else
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 12f);
            Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            if (near != null && Projectile.Hitbox.Intersects(near.Hitbox))
            {
                latched = near.whoAmI;
                Projectile.netUpdate = true;
            }
        }

        private void Bite(NPC target)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            bites++;
            Player owner = Main.player[Projectile.owner];
            int hit = 0;
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (hit >= 5 || !n.CanBeChasedBy() || n.whoAmI != target.whoAmI && !n.Hitbox.Intersects(Projectile.Hitbox.Modified(-16, -16, 32, 32)))
                    continue;
                hit++;
                owner.ApplyDamageToNPC(n, Projectile.damage, 0f, 0, false, DamageClass.Summon);
                if (bites % 2 == 0)
                    Afflict(n);
            }
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.4f }, Projectile.Center);
        }

        private void Afflict(NPC n)
        {
            if (Ichor)
            {
                int idx = n.FindBuffIndex(BuffID.Ichor);
                n.AddBuff(BuffID.Ichor, Math.Min(6 * 60, (idx >= 0 ? n.buffTime[idx] : 0) + 120));
                return;
            }
            int hemo = ModContent.BuffType<Hemophilia>();
            if (!n.HasBuff(hemo) && Main.npc.Count(o => o.active && o.HasBuff(hemo)) >= 3)
                return;
            int i = n.FindBuffIndex(hemo);
            n.AddBuff(hemo, Math.Min(15 * 60, (i >= 0 ? n.buffTime[i] : 0) + 120));
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 12; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Ichor ? DustID.Ichor : DustID.Blood, 0f, 0f, 0, default, 1.3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/Items/Accessories/Lot1203/GluttonousWorm" + (Ichor ? "Ichor" : "Blood")).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, 0f, tex.Size() / 2f, 1f,
                Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }
}
