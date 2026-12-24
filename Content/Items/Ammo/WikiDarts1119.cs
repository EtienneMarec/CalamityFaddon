using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityFandom.Content.Projectiles.WikiDarts;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Batch AC (19/11): wiki darts (wiki recipes). Infobox values; behaviors from the pages' prose.

namespace CalamityFandom.Content.Items.Ammo
{
    /// <summary>Wiki dart: Dart-type ammo, its projectile has the same name followed by "Proj".</summary>
    public abstract class WikiDart : ModItem
    {
        protected abstract int Damage { get; }
        protected abstract int Rarity { get; }
        protected abstract float Velocity { get; }
        protected abstract int SellSilver { get; }
        protected abstract int Projectile { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.damage = Damage;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 18;
            Item.height = 28;
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.knockBack = 1.5f;
            Item.value = Item.sellPrice(silver: SellSilver);
            Item.rare = Rarity;
            Item.shoot = Projectile;
            Item.shootSpeed = Velocity;
            Item.ammo = AmmoID.Dart;
        }
    }

    /// <summary>
    /// Wiki: Exterminative Dart.txt — goes through blocks, homes on enemies, God Slayer Inferno 2 s; on impact:
    /// explosion (30%) and 4 planetary darts (10%, pierce once, home on enemies, 1.5 s) that weaken the
    /// target: solar -1% damage reduction, vortex -2% speed, nebula -1% damage, stardust
    /// 50 HP/s; 4 stacks at most each, one stack lost every 2 s.
    /// </summary>
    public class ExterminativeDart : WikiDart
    {
        protected override int Damage => 30;
        protected override int Rarity => ModContent.RarityType<CosmicPurple>();
        protected override float Velocity => 8f;
        protected override int SellSilver => 30;
        protected override int Projectile => ModContent.ProjectileType<ExterminativeDartProj>();
    }

    /// <summary>
    /// Wiki: Nighterrial Dart.txt — with an enemy within 12 blocks, the dart stops and throws a spectral hook that
    /// grabs it (-30% speed), 150% every 2 s, Moon Burnt (= Nightwither) 3 s; 4 s later the hook vanishes
    /// and the dart falls. 3 hooks per dart (not two on the same enemy), 3 per enemy.
    /// </summary>
    public class NighterrialDart : WikiDart
    {
        protected override int Damage => 15;
        protected override int Rarity => ModContent.RarityType<PureGreen>();
        protected override float Velocity => 5f;
        protected override int SellSilver => 20;
        protected override int Projectile => ModContent.ProjectileType<NighterrialDartProj>();
    }

    /// <summary>
    /// Wiki: Profaned Crystal Dart.txt — ricochets 6 times off blocks and enemies (piercing them); on each ricochet, a
    /// small profaned rock that homes on the nearest enemy (10%, Holy Flames 2 s). The dart inflicts Holy Flames 2 s.
    /// </summary>
    public class ProfanedCrystalDart : WikiDart
    {
        protected override int Damage => 20;
        protected override int Rarity => ItemRarityID.Red;
        protected override float Velocity => 12f;
        protected override int SellSilver => 15;
        protected override int Projectile => ModContent.ProjectileType<ProfanedCrystalDartProj>();
    }

    /// <summary>
    /// Wiki: Profaned Fire Dart.txt — infinite pierce without homing; after 7 blocks, splits into 2 to 4 fireballs (50%,
    /// strong homing, pierce 3 times) that leave sparks every 0.33 s (5%, slight homing). Holy Flames 2 s
    /// (dart, balls), 1 s (sparks).
    /// </summary>
    public class ProfanedFireDart : WikiDart
    {
        protected override int Damage => 20;
        protected override int Rarity => ItemRarityID.Red;
        protected override float Velocity => 6f;
        protected override int SellSilver => 15;
        protected override int Projectile => ModContent.ProjectileType<ProfanedFireDartProj>();
    }

    /// <summary>
    /// Wiki: Terrestrial Dart.txt — sticks into the enemy: 10% every 0.5 s, every 3 hits a life energy
    /// (30%); vanishes after 3 s. [choix] The life energy homes on the nearest enemy.
    /// </summary>
    public class TerrestrialDart : WikiDart
    {
        protected override int Damage => 15;
        protected override int Rarity => ItemRarityID.Yellow;
        protected override float Velocity => 4f;
        protected override int SellSilver => 5;
        protected override int Projectile => ModContent.ProjectileType<TerrestrialDartProj>();
    }

    /// <summary>
    /// Wiki: Vortex Dart.txt — with no enemy within 10 blocks, circles the player; otherwise rushes at it. 20 at most (the
    /// oldest vanishes). [choix] 10 s of life.
    /// </summary>
    public class VortexDart : WikiDart
    {
        protected override int Damage => 25;
        protected override int Rarity => ItemRarityID.Cyan;
        protected override float Velocity => 6f;
        protected override int SellSilver => 10;
        protected override int Projectile => ModContent.ProjectileType<VortexDartProj>();
    }

    /// <summary>
    /// Wiki: Waterfrost Dart.txt — slows down until it stops (~16 blocks), then leaps every 1.5 s (~12 blocks) towards
    /// where the nearest enemy will be, leaving a stalactite; on impact: ice explosion (30%,
    /// Glacial State 2 s) and its stalactites are thrown at the enemy hit (10%); after 5 leaps, explodes the same way (the
    /// stalactites aim at the nearest enemy). Goes through blocks, the stalactites do not. Rarity "C1" → 0.
    /// [technique] Reactive Flames (no page) not done.
    /// </summary>
    public class WaterfrostDart : WikiDart
    {
        protected override int Damage => 40;
        protected override int Rarity => ItemRarityID.White;
        protected override float Velocity => 20f;
        protected override int SellSilver => 50;
        protected override int Projectile => ModContent.ProjectileType<WaterfrostDartProj>();
    }
}

namespace CalamityFandom.Content.Projectiles.WikiDarts
{
    /// <summary>Wiki dart: item texture, tip forward (upwards on the sprite).</summary>
    public abstract class WikiDartProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Ammo/" + Name.Replace("Proj", "");

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }

        protected void FaceVelocity() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public static NPC Closest(Vector2 from, float range, int except = -1)
        {
            NPC best = null;
            float dist = range;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.whoAmI != except && n.CanBeChasedBy() && Vector2.Distance(from, n.Center) < dist)
                {
                    dist = Vector2.Distance(from, n.Center);
                    best = n;
                }
            return best;
        }

        public static void Home(Projectile p, NPC target, float speed, float inertia)
        {
            if (target == null)
                return;
            Vector2 want = (target.Center - p.Center).SafeNormalize(Vector2.Zero) * speed;
            p.velocity = (p.velocity * (inertia - 1f) + want) / inertia;
        }
    }

    /// <summary>Dart explosion: ai[0] radius, ai[1] dust, ai[2] debuff (0 none), 2 s.</summary>
    public class DartBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 5;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            Projectile.Resize((int)Projectile.ai[0], (int)Projectile.ai[0]);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
            if (!Main.dedServ)
                for (int i = 0; i < 20; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, (int)Projectile.ai[1], 0f, 0f, 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[2] > 0f)
                target.AddBuff((int)Projectile.ai[2], Projectile.ai[2] == ModContent.BuffType<global::CalamityFandom.Content.Buffs.ReactiveFlames>() ? 240 : 120);
        }
    }

    public class ExterminativeDartProj : WikiDartProj
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Home(Projectile, Closest(Projectile.Center, 600f), 14f, 15f);
            FaceVelocity();
            Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.8f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);
            if (Projectile.owner != Main.myPlayer)
                return;
            var source = Projectile.GetSource_FromThis();
            Projectile.NewProjectile(source, target.Center, Vector2.Zero, ModContent.ProjectileType<DartBlast>(), (int)(Projectile.damage * 0.3f), 0f,
                Projectile.owner, 80f, DustID.PurpleTorch, ModContent.BuffType<GodSlayerInferno>());
            for (int i = 0; i < 4; i++)
            {
                Vector2 dir = (MathHelper.PiOver2 * i).ToRotationVector2();
                Projectile.NewProjectile(source, target.Center + dir * 160f, -dir * 10f, ModContent.ProjectileType<PlanetaryDart>(),
                    Math.Max(1, Projectile.damage / 10), 0f, Projectile.owner, i);
            }
        }
    }

    /// <summary>Planetary dart: ai[0] 0 solar, 1 vortex, 2 nebula, 3 stardust.</summary>
    public class PlanetaryDart : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Ammo/ExterminativeDart";

        private static readonly Color[] Colors = { new(255, 150, 50), new(80, 255, 200), new(255, 80, 220), new(80, 160, 255) };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            WikiDartProj.Home(Projectile, WikiDartProj.Closest(Projectile.Center, 500f), 12f, 10f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.GetGlobalNPC<ExterminativeNPC>().Add((int)Projectile.ai[0]);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Colors[(int)Projectile.ai[0] % 4] with { A = 100 },
                Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Planetary dart stacks (4 at most each, one lost every 2 s).</summary>
    public class ExterminativeNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int[] Stacks = new int[4];
        private int decay;

        public void Add(int kind)
        {
            Stacks[kind] = Math.Min(4, Stacks[kind] + 1);
            decay = 120;
        }

        public override void PostAI(NPC npc)
        {
            if (Stacks[0] + Stacks[1] + Stacks[2] + Stacks[3] == 0)
                return;
            if (--decay <= 0)
            {
                decay = 120;
                for (int i = 0; i < 4; i++)
                    Stacks[i] = Math.Max(0, Stacks[i] - 1);
            }
            // Vortex: -2% speed per stack
            if (Stacks[1] > 0 && !npc.boss)
                npc.position -= npc.velocity * 0.02f * Stacks[1];
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (Stacks[3] <= 0)
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= 100 * Stacks[3];
            damage = Math.Max(damage, 10 * Stacks[3]);
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (Stacks[0] > 0)
                modifiers.FinalDamage *= 1f + 0.01f * Stacks[0];
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (Stacks[2] > 0)
                modifiers.SourceDamage *= 1f - 0.01f * Stacks[2];
        }
    }

    public class NighterrialDartProj : WikiDartProj
    {
        // ai[0]: hooks thrown; ai[1]: stop frames left
        public override void AI()
        {
            if (Projectile.ai[1] > 0f)
            {
                Projectile.velocity *= 0.8f;
                if (--Projectile.ai[1] <= 0f)
                    Projectile.velocity = new Vector2(0f, 2f);
            }
            else if (Projectile.ai[0] > 0f)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
            if (Projectile.owner == Main.myPlayer && Projectile.ai[0] < 3f && Projectile.localAI[0]++ % 10 == 0)
            {
                int hookType = ModContent.ProjectileType<Polterhook>();
                foreach (NPC n in Main.ActiveNPCs)
                {
                    if (!n.CanBeChasedBy() || Vector2.Distance(n.Center, Projectile.Center) > 192f)
                        continue;
                    int onNpc = 0;
                    bool mine = false;
                    foreach (Projectile p in Main.ActiveProjectiles)
                        if (p.type == hookType && (int)p.ai[0] == n.whoAmI)
                        {
                            onNpc++;
                            mine |= (int)p.ai[1] == Projectile.identity;
                        }
                    if (onNpc >= 3 || mine)
                        continue;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (n.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 20f,
                        hookType, (int)(Projectile.damage * 1.5f), 0f, Projectile.owner, n.whoAmI, Projectile.identity);
                    Projectile.ai[0]++;
                    Projectile.ai[1] = 240f;
                    Projectile.netUpdate = true;
                    break;
                }
            }
            FaceVelocity();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
    }

    /// <summary>Spectral hook: ai[0] target enemy, ai[1] original dart. Grabs for 4 s, 150% every 2 s.</summary>
    public class Polterhook : ModProjectile
    {
        public override string Texture => "CalamityMod/NPCs/Polterghast/PolterghastHook";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 120;
            Projectile.scale = 0.6f;
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (!target.active || target.dontTakeDamage)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.localAI[0] == 0f)
            {
                WikiDartProj.Home(Projectile, target, 24f, 4f);
                if (Projectile.Hitbox.Intersects(target.Hitbox))
                {
                    Projectile.localAI[0] = 1f;
                    Projectile.timeLeft = 240;
                }
            }
            else
            {
                Projectile.Center = target.Center;
                Projectile.velocity = Vector2.Zero;
                if (!target.boss)
                    target.position -= target.velocity * 0.3f;
            }
            Projectile.rotation += 0.1f;
            if (!Main.dedServ && Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonSpirit, 0f, 0f, 100, default, 1f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
    }

    public class ProfanedCrystalDartProj : WikiDartProj
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 7;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI() => FaceVelocity();

        private void Ricochet()
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(4f, 4f),
                    ModContent.ProjectileType<ProfanedDartRock>(), Math.Max(1, Projectile.damage / 10), 0f, Projectile.owner);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (--Projectile.penetrate <= 0)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Ricochet();
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
            Ricochet();
            NPC next = Closest(Projectile.Center, 500f, target.whoAmI);
            float speed = Projectile.velocity.Length();
            Projectile.velocity = next != null ? (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed : -Projectile.velocity;
        }
    }

    /// <summary>Small profaned rock: homes on the nearest enemy, Holy Flames 2 s.</summary>
    public class ProfanedDartRock : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BoulderStaffOfEarth;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.scale = 0.4f;
        }

        public override void AI()
        {
            WikiDartProj.Home(Projectile, WikiDartProj.Closest(Projectile.Center, 500f), 10f, 12f);
            Projectile.rotation += 0.2f;
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0f, 0f, 100, default, 0.9f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
    }

    public class ProfanedFireDartProj : WikiDartProj
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            FaceVelocity();
            Projectile.localAI[0] += Projectile.velocity.Length();
            if (Projectile.localAI[0] < 112f)
                return;
            if (Projectile.owner == Main.myPlayer)
            {
                int n = Main.rand.Next(2, 5);
                for (int i = 0; i < n; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedByRandom(0.8f) * 1.5f,
                        ModContent.ProjectileType<ProfanedFireball>(), Projectile.damage / 2, 0f, Projectile.owner);
            }
            Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
    }

    /// <summary>Profaned fireball: strong homing, pierces 3 times, leaves sparks every 20 frames.</summary>
    public class ProfanedFireball : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            WikiDartProj.Home(Projectile, WikiDartProj.Closest(Projectile.Center, 700f), 15f, 8f);
            if (!Main.dedServ)
                for (int i = 0; i < 2; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(1f, 1f), 100, default, 1.6f).noGravity = true;
            if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 20 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(3f, 3f),
                    ModContent.ProjectileType<ProfanedSpark>(), Math.Max(1, Projectile.damage / 10), 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
    }

    /// <summary>Profaned spark (5% of the dart): slight homing, Holy Flames 1 s.</summary>
    public class ProfanedSpark : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            WikiDartProj.Home(Projectile, WikiDartProj.Closest(Projectile.Center, 400f), 8f, 25f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Vector2.Zero, 100, default, 0.9f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 60);
    }

    public class TerrestrialDartProj : WikiDartProj
    {
        // ai[0]: 1 = stuck; ai[1]: enemy; localAI[0]: hits; localAI[1]: base damage
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.ai[0] == 1f && target.whoAmI != (int)Projectile.ai[1] ? false : null;

        public override void AI()
        {
            if (Projectile.ai[0] != 1f)
            {
                FaceVelocity();
                return;
            }
            NPC target = Main.npc[(int)Projectile.ai[1]];
            if (!target.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = target.Center + new Vector2(Projectile.localAI[1], Projectile.localAI[2]);
            Projectile.velocity = Vector2.Zero;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] != 1f)
            {
                Projectile.ai[0] = 1f;
                Projectile.ai[1] = target.whoAmI;
                Vector2 offset = (Projectile.Center - target.Center) * 0.6f;
                Projectile.localAI[1] = offset.X;
                Projectile.localAI[2] = offset.Y;
                Projectile.timeLeft = 180;
                Projectile.tileCollide = false;
                Projectile.originalDamage = Projectile.damage;
                Projectile.damage = Math.Max(1, Projectile.damage / 10);
                Projectile.netUpdate = true;
                return;
            }
            if (++Projectile.localAI[0] % 3 == 0 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f),
                    ModContent.ProjectileType<LifeEnergy>(), (int)(Projectile.originalDamage * 0.3f), 0f, Projectile.owner);
        }
    }

    /// <summary>Terrestrial Dart life energy (30%).</summary>
    public class LifeEnergy : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            WikiDartProj.Home(Projectile, WikiDartProj.Closest(Projectile.Center, 600f), 10f, 14f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.GreenFairy, Vector2.Zero, 100, default, 1.2f).noGravity = true;
        }
    }

    public class VortexDartProj : WikiDartProj
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = false;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            // 20 at most: the oldest vanishes
            int count = 0;
            Projectile oldest = null;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == Type && p.owner == Projectile.owner && p.whoAmI != Projectile.whoAmI)
                {
                    count++;
                    if (oldest == null || p.timeLeft < oldest.timeLeft)
                        oldest = p;
                }
            if (count >= 20)
                oldest?.Kill();
        }

        public override void AI()
        {
            NPC target = Closest(Projectile.Center, 160f);
            if (target != null)
                Home(Projectile, target, 18f, 6f);
            else if (++Projectile.ai[0] > 20f)
            {
                Player owner = Main.player[Projectile.owner];
                float angle = (Projectile.ai[0] * 0.06f) + Projectile.identity;
                Vector2 spot = owner.Center + angle.ToRotationVector2() * 100f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (spot - Projectile.Center) * 0.15f, 0.2f);
            }
            FaceVelocity();
            Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
        }
    }

    public class WaterfrostDartProj : WikiDartProj
    {
        // ai[0]: leaps done; ai[1]: countdown to the next leap; ai[2]: enemy hit (-1 none)
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.92f;
            if (Projectile.velocity.LengthSquared() > 1f)
                FaceVelocity();
            if (Projectile.velocity.LengthSquared() > 0.25f)
                return;
            if (++Projectile.ai[1] < 90f)
                return;
            Projectile.ai[1] = 0f;
            if (Projectile.ai[0]++ >= 5f)
            {
                Projectile.ai[2] = -1f;
                Projectile.Kill();
                return;
            }
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<WaterfrostIcicle>(),
                    Math.Max(1, Projectile.damage / 10), 0f, Projectile.owner, Projectile.identity);
            NPC target = Closest(Projectile.Center, 800f);
            Vector2 aim = target != null ? target.Center + target.velocity * 20f : Projectile.Center + Projectile.rotation.ToRotationVector2().RotatedBy(-MathHelper.PiOver2) * 100f;
            Projectile.velocity = (aim - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15.4f;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.4f }, Projectile.Center);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.ai[2] = target.whoAmI + 1;

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<DartBlast>(), (int)(Projectile.damage * 0.3f), 0f,
                Projectile.owner, 64f, DustID.IceTorch, ModContent.BuffType<GlacialState>());
            NPC target = Projectile.ai[2] >= 1f ? Main.npc[(int)Projectile.ai[2] - 1] : Closest(Projectile.Center, 800f);
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == ModContent.ProjectileType<WaterfrostIcicle>() && p.owner == Projectile.owner && (int)p.ai[0] == Projectile.identity && p.ai[1] == 0f)
                {
                    p.ai[1] = 1f;
                    Vector2 aim = target != null && target.active ? target.Center + target.velocity * 10f : p.Center + Vector2.UnitY * 100f;
                    p.velocity = (aim - p.Center).SafeNormalize(Vector2.UnitY) * 18f;
                    p.timeLeft = 120;
                    p.netUpdate = true;
                }
        }
    }

    /// <summary>Waterfrost Dart stalactite: ai[0] dart, ai[1] 1 = thrown (10%, stops on blocks).</summary>
    public class WaterfrostIcicle : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FrostShard;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 900;
            Projectile.tileCollide = false;
        }

        public override bool? CanDamage() => Projectile.ai[1] == 1f ? null : false;

        public override void AI()
        {
            if (Projectile.ai[1] == 1f)
            {
                Projectile.tileCollide = true;
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }
        }
    }
}
