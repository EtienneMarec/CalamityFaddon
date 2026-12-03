using System;
using System.Collections.Generic;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki : Rampart of Deicide.txt — covering d'après Umbrus (Revengeance) : 25 défense, 10 % de réduction des dégâts,
    /// immunité au recul, +0,5 s d'invincibilité ; à la fin d'une invincibilité, +50 % de réduction des dégâts 0,5 s (10 %
    /// de moins par coup d'affilée) ; touché : 3 à 5 Little Blood Demons qui tirent chacun 2 boules de feu (350) ; deux
    /// auras sanguines autour du curseur (-15 défense dans l'ovale, -40 dans le cercle) ; un démon suit le curseur et
    /// n'attaque que dans les auras, chair et sang en alternance toutes les 4 s ; clic : explosion sanguine (Hemophilia).
    /// Rage et Adrenaline se remplissent 3 fois moins vite. Choix (paliers de Rage/Adrenaline non faits...) :
    /// docs/decisions.md.
    /// </summary>
    public class RampartofDeicide : WikiCovering
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 5 * 1000000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.defense = 25;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += 0.1f;
            player.noKnockback = true;
            if (CalamityWorld.revenge)
                player.GetModPlayer<RampartDeicidePlayer>().Active = true;
        }
    }

    public class RampartDeicidePlayer : ModPlayer
    {
        public const float OvalHalfWidth = 6 * 16f, OvalHalfHeight = 2.5f * 16f, CircleRadius = 5 * 16f;
        public bool Active;
        public Vector2 AuraCenter;
        private bool wasImmune;
        private int bonusDRTime, hitStreak, sinceHit, clickCooldown;
        private float lastRage, lastAdrenaline;
        /// <summary>Rage donnée par les poings du démon de chair (non ralentie).</summary>
        public float OwnRage;

        public override void ResetEffects() => Active = false;

        /// <summary>L'ennemi est-il dans l'ovale (5 × 12 blocs) ou le cercle (rayon 5) ? 0 : non, 1 : ovale, 2 : cercle.</summary>
        public int AuraLevel(NPC npc)
        {
            Vector2 d = npc.Center - AuraCenter;
            if (d.Length() <= CircleRadius + npc.width / 2f)
                return 2;
            float ox = d.X / (OvalHalfWidth + npc.width / 2f), oy = d.Y / (OvalHalfHeight + npc.height / 2f);
            return ox * ox + oy * oy <= 1f ? 1 : 0;
        }

        public override void PostUpdateEquips()
        {
            if (!Active)
                return;
            var cal = Player.Calamity();
            cal.AdrenalineChargeTime *= 3;
            if (Player.whoAmI == Main.myPlayer)
                AuraCenter = Main.MouseWorld;
            // Réduction des dégâts après l'invincibilité
            if (bonusDRTime > 0)
                Player.endurance += Math.Max(0f, 0.5f - 0.1f * hitStreak);
        }

        public override void PostUpdate()
        {
            if (!Active)
            {
                hitStreak = 0;
                return;
            }
            if (bonusDRTime > 0)
                bonusDRTime--;
            if (++sinceHit >= 60)
                hitStreak = 0;
            bool immune = Player.immune && Player.immuneTime > 0;
            if (wasImmune && !immune)
                bonusDRTime = 30;
            wasImmune = immune;

            // Rage 3 fois moins vite (sauf celle des poings du démon de chair)
            var cal = Player.Calamity();
            float dr = cal.rage - lastRage - OwnRage;
            if (dr > 0f && !cal.rageModeActive)
                cal.rage -= dr * 2f / 3f;
            OwnRage = 0f;
            lastRage = cal.rage;
            lastAdrenaline = cal.adrenaline;

            if (Player.whoAmI != Main.myPlayer)
                return;
            // Démon gardien
            int demon = ModContent.ProjectileType<DeicideDemon>();
            if (Player.ownedProjectileCounts[demon] == 0)
                Projectile.NewProjectile(Player.GetSource_Misc("RampartofDeicide"), Main.MouseWorld, Vector2.Zero, demon, 0, 0f, Player.whoAmI);
            // Auras (particules)
            if (Main.rand.NextBool(2))
            {
                float a = Main.rand.NextFloat(MathHelper.TwoPi);
                Dust.NewDustPerfect(AuraCenter + new Vector2((float)Math.Cos(a) * OvalHalfWidth, (float)Math.Sin(a) * OvalHalfHeight), DustID.Blood, Vector2.Zero, 0, default, 1.1f).noGravity = true;
                Dust.NewDustPerfect(AuraCenter + a.ToRotationVector2() * CircleRadius, DustID.LifeDrain, Vector2.Zero, 0, default, 0.9f).noGravity = true;
            }
            // Clic : explosion sanguine
            if (clickCooldown > 0)
                clickCooldown--;
            else if (Main.mouseLeft && Main.mouseLeftRelease && !Player.mouseInterface)
            {
                clickCooldown = 30;
                Projectile.NewProjectile(Player.GetSource_Misc("RampartofDeicide"), Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<SanguineExplosionRampart>(),
                    (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(50), 0f, Player.whoAmI);
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Active)
                return;
            hitStreak++;
            sinceHit = 0;
            Player.immuneTime += 30;
            if (Player.whoAmI != Main.myPlayer)
                return;
            int count = Main.rand.Next(3, 6);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Player.GetSource_OnHurt(info.DamageSource), Player.Center + Main.rand.NextVector2Circular(40f, 40f), Main.rand.NextVector2Circular(3f, 3f),
                    ModContent.ProjectileType<RampartBloodDemon>(), AverageDamage(350), 1f, Player.whoAmI);
        }

        /// <summary>Dégâts sans classe, avec la moyenne des bonus de toutes les classes.</summary>
        public int AverageDamage(int baseDamage)
        {
            DamageClass[] classes = { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon, ModContent.GetInstance<RogueDamageClass>() };
            float sum = 0f;
            foreach (var c in classes)
                sum += Player.GetTotalDamage(c).ApplyTo(baseDamage);
            return (int)(sum / classes.Length);
        }
    }

    /// <summary>Les auras : -15 défense dans l'ovale, -40 dans le cercle.</summary>
    public class RampartDeicideAura : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            var p = Main.LocalPlayer.GetModPlayer<RampartDeicidePlayer>();
            if (!p.Active)
                return;
            int level = p.AuraLevel(npc);
            if (level > 0)
                modifiers.Defense.Flat -= level == 2 ? 40 : 15;
        }
    }

    /// <summary>
    /// Démon gardien du Rampart of Deicide : suit le curseur ; chair (poings alternés, 750, Vulnerability Hex, +3 % de Rage)
    /// et sang (saisit jusqu'à 7 ennemis : 550 puis 200/s, Slow, -4 % de DR par coup, soigne 5 %, +2 % d'Adrenaline) en
    /// alternance toutes les 4 s ; pendant la Rage : chair seulement, deux fois plus vite, 1150 ; pendant l'Adrenaline : sang
    /// seulement, ennemis sans limite, 450 toutes les 0,5 s.
    /// </summary>
    public class DeicideDemon : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1203/FleshDemon";

        private readonly Dictionary<int, int> grabbed = new();
        private int punchTimer, fist;

        private bool Flesh(Player owner)
        {
            var cal = owner.Calamity();
            if (cal.rageModeActive)
                return true;
            if (cal.adrenalineModeActive)
                return false;
            return (int)(Projectile.ai[0] / 240) % 2 == 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            var mp = owner.GetModPlayer<RampartDeicidePlayer>();
            if (!owner.active || owner.dead || !mp.Active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.ai[0]++;
            Vector2 goal = mp.AuraCenter + new Vector2(0f, -70f);
            Projectile.velocity = (goal - Projectile.Center) * 0.12f;
            bool flesh = Flesh(owner);
            if (flesh)
                grabbed.Clear();
            if (Projectile.owner != Main.myPlayer)
                return;
            var cal = owner.Calamity();
            if (flesh)
            {
                int every = cal.rageModeActive ? 30 : 60;
                if (++punchTimer < every)
                    return;
                NPC target = null;
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.CanBeChasedBy() && mp.AuraLevel(n) > 0 && Collision.CanHitLine(Projectile.Center, 1, 1, n.Center, 1, 1)
                        && (target == null || n.Distance(Projectile.Center) < target.Distance(Projectile.Center)))
                        target = n;
                if (target == null)
                    return;
                punchTimer = 0;
                fist ^= 1;
                int damage = mp.AverageDamage(cal.rageModeActive ? 1150 : 750);
                bool crit = Main.rand.Next(100) < owner.GetTotalCritChance(DamageClass.Generic);
                owner.ApplyDamageToNPC(target, damage, 6f, target.Center.X > Projectile.Center.X ? 1 : -1, crit, DamageClass.Generic);
                target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), 120);
                if (!cal.rageModeActive)
                {
                    cal.rage = Math.Min(cal.rageMax, cal.rage + cal.rageMax * 0.03f);
                    mp.OwnRage += cal.rageMax * 0.03f;
                }
                Vector2 fistPos = Projectile.Center + new Vector2(fist == 0 ? -20f : 20f, 10f);
                for (int i = 0; i < 12; i++)
                    Dust.NewDustPerfect(Vector2.Lerp(fistPos, target.Center, i / 12f), DustID.Blood, Vector2.Zero, 0, default, 1.4f).noGravity = true;
                SoundEngine.PlaySound(SoundID.Item88 with { Volume = 0.5f }, target.Center);
                return;
            }
            // Démon de sang : saisies
            bool frenzy = cal.adrenalineModeActive;
            int max = frenzy ? int.MaxValue : 7;
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (grabbed.Count >= max)
                    break;
                if (n.CanBeChasedBy() && mp.AuraLevel(n) > 0 && !grabbed.ContainsKey(n.whoAmI))
                {
                    grabbed[n.whoAmI] = 0;
                    int grab = mp.AverageDamage(550);
                    bool crit = Main.rand.Next(100) < owner.GetTotalCritChance(DamageClass.Generic);
                    owner.ApplyDamageToNPC(n, grab, 2f, 0, crit, DamageClass.Generic);
                    HitEffects(owner, n, crit ? grab * 2 : grab);
                    if (!cal.adrenalineModeActive)
                        cal.adrenaline = Math.Min(cal.adrenalineMax, cal.adrenaline + cal.adrenalineMax * 0.02f);
                }
            }
            var keys = new List<int>(grabbed.Keys);
            foreach (int id in keys)
            {
                NPC n = Main.npc[id];
                if (!n.active || n.life <= 0 || mp.AuraLevel(n) == 0)
                {
                    grabbed.Remove(id);
                    continue;
                }
                int period = frenzy ? 30 : 60;
                if (++grabbed[id] % period == 0)
                {
                    owner.ApplyDamageToNPC(n, mp.AverageDamage(frenzy ? 450 : 200), 0f, 0, false, DamageClass.Generic);
                    HitEffects(owner, n, 0);
                }
                if (Main.rand.NextBool(3))
                    Dust.NewDustPerfect(Vector2.Lerp(Projectile.Center, n.Center, Main.rand.NextFloat()), DustID.Torch, Vector2.Zero, 0, Color.Red, 1.2f).noGravity = true;
            }
        }

        private static void HitEffects(Player owner, NPC n, int healFrom)
        {
            n.AddBuff(BuffID.Slow, 180);
            n.Calamity().DR = Math.Max(0f, n.Calamity().DR - 0.04f);
            if (healFrom > 0)
                owner.Heal(Math.Max(1, healFrom / 20));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            string tex = Flesh(owner) ? "FleshDemon" : "BloodDemon";
            Texture2D t = ModContent.Request<Texture2D>("CalamityFandom/Content/Items/Accessories/Lot1203/" + tex).Value;
            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.3f) * 0.9f, 0f, t.Size() / 2f, 0.8f,
                Main.MouseWorld.X < owner.Center.X ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Little Blood Demon du Rampart : tire 2 boules de feu (350, cherchent, traversent les blocs, sans critique) puis s'envole.</summary>
    public class RampartBloodDemon : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1201/LittleBloodDemon";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            if (Projectile.ai[0] < 60)
            {
                Projectile.velocity *= 0.92f;
                if (Projectile.owner == Main.myPlayer && (Projectile.ai[0] == 20 || Projectile.ai[0] == 45))
                {
                    NPC t = Projectile.FindTargetWithinRange(800f);
                    Vector2 v = t != null ? Projectile.DirectionTo(t.Center) * 10f : -Vector2.UnitY * 10f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<RampartFireball>(), Projectile.damage, 1f, Projectile.owner);
                }
            }
            else
            {
                Projectile.velocity.Y -= 0.4f;
                Projectile.alpha = Math.Min(255, Projectile.alpha + 6);
            }
        }
    }

    /// <summary>Petite boule de feu sanglante (image de celle de la Regeterrence).</summary>
    public class RampartFireball : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Lot1201b/RegeterrenceFireball";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 8)
                CalamityUtils.HomeInOnNPC(Projectile, true, 800f, 11f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();
    }

    /// <summary>Explosion sanguine du clic : 4 blocs, Hemophilia +2 s (20 s au plus).</summary>
    public class SanguineExplosionRampart : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 128;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 5;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.5f }, Projectile.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Main.rand.NextVector2Circular(7f, 7f), 0, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int hemo = ModContent.BuffType<Hemophilia>();
            int i = target.FindBuffIndex(hemo);
            target.AddBuff(hemo, Math.Min(20 * 60, (i >= 0 ? target.buffTime[i] : 0) + 120));
        }
    }
}
