using System;
using CalamityFandom.Content.Items.Accessories.Lot1130;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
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
    /// Wiki: Wrath of the Machines.txt — post-Fabricational Quartet covering: summons the four machine
    /// elementals (Cyn, Eleanor, Ash, Xun'Bakyr) with their powers, at 550 base damage (summoner bonus), and their
    /// new attacks: Cyn turns weak enemies into Solver Bioforms, Eleanor drops Shadow Remnants, Ash throws
    /// Arc Snares at bosses, Xun'Bakyr summons Mini Necrons (Irradiated 20 s). Does not work with the Heart of the
    /// Elements (Notes). See docs/decisions.md for the choices (rates, ranges).
    /// </summary>
    public class WrathOfTheMachines : WikiCovering
    {
        public const int BaseDamage = 550;

        protected override int Rarity => ItemRarityID.Expert;
        protected override int SellCopper => 160000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddBuff(ModContent.BuffType<EntourageOfExtinction>(), 2);
            var elementals = player.GetModPlayer<Covering1130Player>();
            elementals.Elementals.Add(ModContent.ProjectileType<XunBakyr>());
            elementals.Elementals.Add(ModContent.ProjectileType<Ash>());
            elementals.Elementals.Add(ModContent.ProjectileType<Eleanor>());
            player.noKnockback = true; // Eternal Pillow
            Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<Weapons.Summon.Cyn>(), ModContent.BuffType<Buffs.CynBuff>(), 0);
            player.GetModPlayer<WrathMachinesPlayer>().Active = true;
        }

        /// <summary>[choix] "Does not work with the Heart of the Elements": the two cannot be worn together.</summary>
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
            => equippedItem.type != ModContent.ItemType<CalamityMod.Items.Accessories.HeartoftheElements>()
            && incomingItem.type != ModContent.ItemType<CalamityMod.Items.Accessories.HeartoftheElements>();
    }

    public class EntourageOfExtinction : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1203/EntourageOfExtinction";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>New attacks of the elementals (rates: [choix]).</summary>
    public class WrathMachinesPlayer : ModPlayer
    {
        public bool Active;
        private int cyn, eleanor, ash;

        public override void ResetEffects() => Active = false;

        public int Damage => (int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(WrathOfTheMachines.BaseDamage);

        private Projectile Find(int type)
        {
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == Player.whoAmI && p.type == type)
                    return p;
            return null;
        }

        public override void PostUpdate()
        {
            if (!Active || Player.whoAmI != Main.myPlayer)
                return;
            var source = Player.GetSource_Misc("WrathOfTheMachines");
            // The elementals go up to 550 base
            foreach (int type in new[] { ModContent.ProjectileType<XunBakyr>(), ModContent.ProjectileType<Ash>(), ModContent.ProjectileType<Eleanor>() })
                if (Find(type) is Projectile e)
                    e.damage = Damage;

            // Cyn: a weak enemy (not a boss, at most 2 times the base damage in HP) becomes a Solver Bioform, every 4 s
            if (++cyn >= 240 && Find(ModContent.ProjectileType<Weapons.Summon.Cyn>()) is Projectile c)
            {
                NPC weak = null;
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.CanBeChasedBy() && !n.boss && n.life <= Damage * 2 && n.Distance(Player.Center) < 30 * 16f
                        && (weak == null || n.Distance(Player.Center) < weak.Distance(Player.Center)))
                        weak = n;
                if (weak != null)
                {
                    cyn = 0;
                    Vector2 at = weak.Center;
                    weak.StrikeInstantKill();
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendStrikeNPC(weak, new NPC.HitInfo { InstantKill = true });
                    Projectile.NewProjectile(source, at, Vector2.Zero, ModContent.ProjectileType<SolverBioform>(), Damage, 4f, Player.whoAmI);
                    SoundEngine.PlaySound(SoundID.Item8, at);
                }
            }
            // Eleanor: cluster of 4 Shadow Remnants every 3 s if an enemy is near
            if (++eleanor >= 180 && Find(ModContent.ProjectileType<Eleanor>()) is Projectile el && el.FindTargetWithinRange(50 * 16f) != null)
            {
                eleanor = 0;
                for (int i = 0; i < 4; i++)
                    Projectile.NewProjectile(source, el.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<ShadowRemnant>(), Damage, 1f, Player.whoAmI);
            }
            // Ash: Arc Snare on the nearest boss, every 10 s
            if (++ash >= 600 && Find(ModContent.ProjectileType<Ash>()) is Projectile a)
            {
                NPC boss = null;
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.boss && n.CanBeChasedBy() && n.Distance(Player.Center) < 60 * 16f && (boss == null || n.Distance(Player.Center) < boss.Distance(Player.Center)))
                        boss = n;
                if (boss != null)
                {
                    ash = 0;
                    Projectile.NewProjectile(source, a.Center, a.SafeDirectionTo(boss.Center) * 18f, ModContent.ProjectileType<ArcSnare>(), Damage, 0f, Player.whoAmI, boss.whoAmI);
                }
            }
            // Xun'Bakyr: 2 Mini Necrons
            int necron = ModContent.ProjectileType<MiniNecron>();
            if (Find(ModContent.ProjectileType<XunBakyr>()) is Projectile x)
                for (int i = Player.ownedProjectileCounts[necron]; i < 2; i++)
                    Projectile.NewProjectile(source, x.Center, Vector2.Zero, necron, Damage, 1f, Player.whoAmI, i);
        }
    }

    /// <summary>
    /// Solver Bioform: leaps 3 times onto enemies then becomes a mini singularity that sucks in nearby enemies.
    /// [choix] Small tinted image of Cyn; 8 s at most before exploding.
    /// </summary>
    public class SolverBioform : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/Cyn";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 8 * 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            // ai[0]: leaps done; ai[1]: wait before the next leap
            Projectile.velocity *= 0.95f;
            if (--Projectile.ai[1] <= 0f)
            {
                NPC target = Projectile.FindTargetWithinRange(40 * 16f);
                if (target != null)
                {
                    Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 18f;
                    Projectile.ai[1] = 30f;
                }
            }
            Projectile.rotation += Projectile.velocity.X * 0.03f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (++Projectile.ai[0] >= 3f)
                Projectile.Kill();
            Projectile.velocity *= -0.4f;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<SolverSingularity>(), Projectile.damage, 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 120, 60).MultiplyRGB(lightColor), Projectile.rotation, tex.Size() / 2f, 0.25f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Mini singularity: 2 s, sucks in enemies (not bosses) within 15 blocks, hurts those within 4 blocks.</summary>
    public class SolverSingularity : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 128;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (!n.friendly && !n.boss && n.knockBackResist > 0f && n.Distance(Projectile.Center) < 15 * 16f)
                    n.velocity = Vector2.Lerp(n.velocity, n.SafeDirectionTo(Projectile.Center) * 8f, 0.15f);
            for (int i = 0; i < 3; i++)
            {
                Vector2 edge = Main.rand.NextVector2CircularEdge(120f, 120f);
                Dust d = Dust.NewDustPerfect(Projectile.Center + edge, DustID.Shadowflame, -edge * 0.06f, 0, default, 1.3f);
                d.noGravity = true;
            }
        }
    }

    /// <summary>Shadow Remnant (Eleanor): homes on an enemy; ignores defense and damage reduction.</summary>
    public class ShadowRemnant : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.timeLeft < 225 && Projectile.FindTargetWithinRange(60 * 16f) is NPC target)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 14f, 0.08f);
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(1f, 1f), 0, default, 1.4f).noGravity = true;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.ScalingArmorPenetration += 1f;
            float dr = target.Calamity().DR;
            if (dr > 0f && dr < 1f)
                modifiers.FinalDamage /= 1f - dr;
        }
    }

    /// <summary>
    /// Arc Snare (Ash): latches onto a boss (ai[0]) and holds it for 5 s near the spot hit; 10-block electric aura.
    /// [choix] "Attached to a nearby block": the boss cannot move more than 6 blocks away from that point.
    /// </summary>
    public class ArcSnare : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private bool Attached => Projectile.ai[1] > 0f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override bool? CanHitNPC(NPC target) => Attached ? target.Distance(Projectile.Center) < 10 * 16f ? null : false : target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Attached ? true : null;

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[0]];
            if (!boss.active)
            {
                Projectile.Kill();
                return;
            }
            if (!Attached)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(boss.Center) * 20f, 0.2f);
                if (Projectile.Hitbox.Intersects(boss.Hitbox))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.localAI[0] = boss.Center.X;
                    Projectile.localAI[1] = boss.Center.Y;
                    Projectile.timeLeft = 5 * 60;
                    Projectile.netUpdate = true;
                }
                Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Vector2.Zero, 0, default, 0.8f).noGravity = true;
                return;
            }
            Vector2 anchor = new(Projectile.localAI[0], Projectile.localAI[1]);
            Projectile.Center = boss.Center;
            Projectile.velocity = Vector2.Zero;
            if (boss.Distance(anchor) > 6 * 16f)
            {
                boss.Center = anchor + -boss.SafeDirectionTo(anchor) * 6 * 16f;
                boss.velocity *= 0.5f;
            }
            if (Main.rand.NextBool())
            {
                Vector2 edge = Main.rand.NextVector2CircularEdge(10 * 16f, 10 * 16f);
                Dust.NewDustPerfect(Projectile.Center + edge, DustID.Electric, Vector2.Zero, 0, default, 0.9f).noGravity = true;
                Dust.NewDustPerfect(Vector2.Lerp(Projectile.Center, anchor, Main.rand.NextFloat()), DustID.Electric, Vector2.Zero, 0, default, 0.6f).noGravity = true;
            }
        }
    }

    /// <summary>Mini Necron (Xun'Bakyr): floats near the player and fires the mini Gauss Rifle (Irradiated 20 s), every 1.5 s.</summary>
    public class MiniNecron : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1130/XunBakyr";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.GetModPlayer<WrathMachinesPlayer>().Active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Vector2 home = owner.Center + new Vector2((Projectile.ai[0] == 0 ? -1 : 1) * 90f, -40f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + Projectile.ai[0]) * 8f);
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center) * 0.12f, 0.2f);
            if (Projectile.Distance(home) > 2000f)
                Projectile.Center = home;
            NPC target = Projectile.FindTargetWithinRange(50 * 16f);
            if (target != null)
                Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
            if (++Projectile.ai[1] >= 90f && target != null && Projectile.owner == Main.myPlayer)
            {
                Projectile.ai[1] = 0f;
                Projectile.damage = owner.GetModPlayer<WrathMachinesPlayer>().Damage;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 20f,
                    ModContent.ProjectileType<MiniGaussBolt>(), Projectile.damage, 2f, Projectile.owner);
                SoundEngine.PlaySound(SoundID.Item91 with { Volume = 0.5f }, Projectile.Center);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.3f), 0f, tex.Size() / 2f, 0.18f,
                Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    /// <summary>Mini Gauss Rifle shot: Irradiated 20 s.</summary>
    public class MiniGaussBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 2;
        }

        public override void AI() => Dust.NewDustPerfect(Projectile.Center, DustID.GreenTorch, Vector2.Zero, 0, default, 1.2f).noGravity = true;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Irradiated>(), 20 * 60);
    }
}
