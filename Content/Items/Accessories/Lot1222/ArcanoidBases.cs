using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Projectiles.Weapons1119m;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1222
{
    /// <summary>
    /// Wiki: Astral Arcanoid Base.txt — Arcanoid Orb key: the base comes to the cursor for 7 mana; held for 1.5 seconds, it
    /// follows it for 21 mana per second. 260 on contact; an astral star (120) every 2 seconds.
    /// </summary>
    public class AstralArcanoidBase : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 100000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.expert = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) =>
            Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<AstralBaseMinion>(), ModContent.BuffType<AstralBaseBuff>(), 260);
    }

    /// <summary>
    /// Wiki: Lunar Arcanoid Base.txt — left click moves the orb; 260 on contact; its aura deals 60 per second and enemies in
    /// it deal 20% less damage. [choix] Radius of the aura: 15 blocks.
    /// </summary>
    public class LunarArcanoidBase : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellCopper => 200000;

        public override void UpdateAccessory(Player player, bool hideVisual) =>
            Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<LunarBaseMinion>(), ModContent.BuffType<LunarBaseBuff>(), 260);
    }

    /// <summary>
    /// Wiki: Godterminal Arcanoid Base.txt — the same with 320 on contact, God Slayer Inferno in the aura, and cluster
    /// projectiles (80) that shatter into four (30). [choix] One every 1.5 seconds, at 50 blocks at most.
    /// </summary>
    public class GodterminalArcanoidBase : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
        protected override int SellCopper => 500000;

        public override void UpdateAccessory(Player player, bool hideVisual) =>
            Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<GodterminalBaseMinion>(), ModContent.BuffType<GodterminalBaseBuff>(), 320);
    }

    public class AstralBaseBuff : WikiMinionBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Clairvoyance;
        protected override int MinionType => ModContent.ProjectileType<AstralBaseMinion>();
    }

    public class LunarBaseBuff : WikiMinionBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Clairvoyance;
        protected override int MinionType => ModContent.ProjectileType<LunarBaseMinion>();
    }

    public class GodterminalBaseBuff : WikiMinionBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Clairvoyance;
        protected override int MinionType => ModContent.ProjectileType<GodterminalBaseMinion>();
    }

    /// <summary>A base that hovers where it was put.</summary>
    public abstract class ArcanoidBaseMinion : WikiMinion
    {
        protected override float Slots => 0f;

        protected ref float Timer => ref Projectile.ai[1];

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 58;
            Projectile.height = 42;
            // "A third of a second of static immunity frames"
            Projectile.usesLocalNPCImmunity = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }

        public sealed override void AI()
        {
            if (!KeepAlive())
                return;
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[0] = 1f;
                Projectile.Center = Owner.Center + new Vector2(0f, -80f);
            }
            Projectile.velocity = Vector2.Zero;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.4f, 0.9f);
            Timer++;
            if (Projectile.owner == Main.myPlayer && !Owner.mouseInterface)
                Control();
            Work();
        }

        protected abstract void Control();

        protected abstract void Work();

        protected void MoveTo(Vector2 to, bool sync)
        {
            Projectile.Center = to;
            if (sync)
                Projectile.netUpdate = true;
        }

        protected int Damage(int baseDamage) => (int)Owner.GetTotalDamage<SummonDamageClass>().ApplyTo(baseDamage);

        protected NPC Nearest(float range)
        {
            NPC best = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy(Projectile) && npc.Distance(Projectile.Center) < (best?.Distance(Projectile.Center) ?? range))
                    best = npc;
            return best;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 at = Projectile.Center - Main.screenPosition + new Vector2(0f, 4f * MathF.Sin(Main.GlobalTimeWrappedHourly * 2f));
            Main.EntitySpriteDraw(tex, at, null, Color.Lerp(lightColor, Color.White, 0.5f), 0f, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    public class AstralBaseMinion : ArcanoidBaseMinion
    {
        private int held;

        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1222/AstralArcanoidBase";
        protected override int BuffType => ModContent.BuffType<AstralBaseBuff>();

        protected override void Control()
        {
            var key = ArcanoidOrb.Key;
            if (key == null)
                return;
            if (key.JustPressed && Owner.CheckMana(7, true))
                MoveTo(Main.MouseWorld, true);
            held = key.Current ? held + 1 : 0;
            // 21 mana per second = 7 every 20 frames
            if (held > 90 && (held % 20 != 0 || Owner.CheckMana(7, true)) && Owner.statMana > 0)
                MoveTo(Vector2.Lerp(Projectile.Center, Main.MouseWorld, 0.15f), held % 10 == 0);
        }

        protected override void Work()
        {
            if (Projectile.owner == Main.myPlayer && Timer % 120 == 0 && Nearest(900f) is { } target)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 14f,
                    ModContent.ProjectileType<ArcanoidStar>(), Damage(120), 2f, Projectile.owner);
        }
    }

    /// <summary>Astral star of the base: Astral Infection for 5 seconds.</summary>
    public class ArcanoidStar : Projectiles.Typeless.BulwarkStar
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            base.AI();
            CalamityUtils.HomeInOnNPC(Projectile, true, 400f, 14f, 25f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 300);
    }

    /// <summary>"Left click anywhere to move the orb to that place": it glides there; an aura around it.</summary>
    public class LunarBaseMinion : ArcanoidBaseMinion
    {
        public const float Radius = 16f * 15f;

        private Vector2? goal;

        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1222/LunarArcanoidBase";
        protected override int BuffType => ModContent.BuffType<LunarBaseBuff>();
        protected virtual int AuraDebuff => ModContent.BuffType<LunarAuraDebuff>();
        protected virtual Color AuraColor => new(110, 230, 200);

        protected override void Control()
        {
            if (Owner.controlUseItem)
                goal = Main.MouseWorld;
            else if (Projectile.Distance(Owner.Center) > 2400f)
                goal = Owner.Center + new Vector2(0f, -80f);
            if (goal is not { } to)
                return;
            MoveTo(Vector2.Lerp(Projectile.Center, to, 0.12f), Main.GameUpdateCount % 10 == 0);
            if (Projectile.Distance(to) < 4f)
            {
                goal = null;
                Projectile.netUpdate = true;
            }
        }

        protected override void Work()
        {
            if (Projectile.owner == Main.myPlayer && Timer % 15 == 0)
                foreach (NPC npc in Main.ActiveNPCs)
                    if (npc.CanBeChasedBy(Projectile) && npc.Distance(Projectile.Center) < Radius)
                        npc.AddBuff(AuraDebuff, 45);
            if (Main.dedServ)
                return;
            for (int i = 0; i < 3; i++)
            {
                Vector2 edge = Main.rand.NextVector2CircularEdge(Radius, Radius);
                var dust = Dust.NewDustPerfect(Projectile.Center + edge, DustID.RainbowMk2, edge.RotatedBy(MathHelper.PiOver2).SafeNormalize(Vector2.Zero) * 2f, 0, AuraColor, 0.8f);
                dust.noGravity = true;
            }
        }
    }

    public class GodterminalBaseMinion : LunarBaseMinion
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1222/GodterminalArcanoidBase";
        protected override int BuffType => ModContent.BuffType<GodterminalBaseBuff>();
        protected override int AuraDebuff => ModContent.BuffType<GodSlayerInferno>();
        protected override Color AuraColor => new(230, 90, 240);

        protected override void Work()
        {
            base.Work();
            if (Projectile.owner == Main.myPlayer && Timer % 90 == 0 && Nearest(800f) is { } target)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 13f,
                    ModContent.ProjectileType<GodterminalCluster>(), Damage(80), 2f, Projectile.owner);
        }
    }

    /// <summary>Cluster projectile: shatters into four pieces on what it touches (ai[0] = 1: a piece).</summary>
    public class GodterminalCluster : ModProjectile
    {
        private bool Piece => Projectile.ai[0] == 1f;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f && Piece)
                Projectile.timeLeft = 60;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.6f);
            for (int i = 0; i < (Piece ? 1 : 3); i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), DustID.RainbowMk2, Projectile.velocity * 0.1f, 0,
                    Main.rand.NextBool() ? new Color(230, 90, 240) : new Color(90, 220, 250), Piece ? 0.8f : 1.3f);
                dust.noGravity = true;
            }
        }

        // The pieces leave from the enemy that was hit: they spare it for their first frames
        public override bool? CanHitNPC(NPC target) => Piece && Projectile.localAI[0] < 6f ? false : null;

        public override void OnKill(int timeLeft)
        {
            if (Piece)
                return;
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.6f }, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            float turn = Main.rand.NextFloat(MathHelper.PiOver2);
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, (turn + MathHelper.PiOver2 * i).ToRotationVector2() * 9f, Type,
                    Projectile.damage * 30 / 80, 1f, Projectile.owner, 1f);
        }
    }

    /// <summary>"The pressure of the moon rips you apart": 60 damage per second, and 20% less damage dealt.</summary>
    public class LunarAuraDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    public class LunarAuraNPC : GlobalNPC
    {
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (!npc.HasBuff<LunarAuraDebuff>())
                return;
            npc.lifeRegen = Math.Min(npc.lifeRegen, 0) - 120;
            damage = Math.Max(damage, 15);
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (npc.HasBuff<LunarAuraDebuff>())
                modifiers.SourceDamage *= 0.8f;
        }
    }
}
