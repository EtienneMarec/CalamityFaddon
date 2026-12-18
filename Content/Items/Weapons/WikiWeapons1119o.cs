using System;
using CalamityFandom.Content.Projectiles.Weapons1119o;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

// Batch S (19/11): wiki weapons craftable at the Cosmic Anvil (wiki recipes), addon pages included (section 11).
// "Moon Burnt" = Calamity's Nightwither (glossary).

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: First Crescent.txt — a small crescent that fires small moon fragments in all directions (50%);
    /// Moon Burnt 5 s. [choix] 2 s crescent, one fragment every 8 frames.
    /// </summary>
    public class FirstCrescent : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 144;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 30;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item9;
            Item.width = Item.height = 74;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 25);
            Item.shoot = ModContent.ProjectileType<LittleCrescent>();
            Item.shootSpeed = 16f;
        }
    }

    /// <summary>
    /// Wiki: Wrath of the Dragons.txt — a draconic pulse at the cursor regularly fires two rings of 32 homing fire
    /// dusts (Dragonfire 3 s) and sometimes two homing Flare Tornadoes (200%) that leave a Flarenado
    /// (150%, Dragonfire 4 s) on contact. Upgrade of the Wrath of the Cosmos.
    /// [choix] Tornadoes every 3 volleys (the page says 7, but the pulse only makes 4).
    /// </summary>
    public class WrathoftheDragons : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 555;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 50;
            Item.useTime = Item.useAnimation = 33;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item117;
            Item.width = 38;
            Item.height = 44;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<Projectiles.Weapons1119j.WrathPulse>();
            Item.shootSpeed = 12f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 2f);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Rivers of Frost.txt — always deals 1 damage, without crit; each hit removes 1% of the enemy's max life
    /// (ignoring defense and reduction); right click: costs 6.5% of max life and all mana, imbues the sword for 1 minute:
    /// swings fire a long frost blade (-0.5% life) and sword hits remove 2%. Providence: 0.5% and
    /// immune to the blades (notes).
    /// </summary>
    public class RiversofFrost : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 32;
            Item.height = 62;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 36);
            Item.shoot = ProjectileID.None;
            Item.shootSpeed = 14f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse != 2)
            {
                Item.shoot = player.GetModPlayer<RiversOfFrostPlayer>().Imbued > 0 ? ModContent.ProjectileType<RiversFrostBlade>() : ProjectileID.None;
                return true;
            }
            Item.shoot = ProjectileID.None;
            if (player.whoAmI == Main.myPlayer)
            {
                var hurt = PlayerDeathReason.ByCustomReason(Terraria.Localization.NetworkText.FromKey("Mods.CalamityFandom.Items.RiversofFrost.Death", player.name));
                player.Hurt(hurt, Math.Max(1, (int)(player.statLifeMax2 * 0.065f)), 0, dodgeable: false, armorPenetration: 9999);
                player.statMana = 0;
                player.GetModPlayer<RiversOfFrostPlayer>().Imbued = 3600;
                SoundEngine.PlaySound(SoundID.Item30, player.Center);
            }
            return true;
        }

        public override void ModifyWeaponCrit(Player player, ref float crit) => crit = 0f;

        public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
            float percent = player.GetModPlayer<RiversOfFrostPlayer>().Imbued > 0 ? 0.02f : 0.01f;
            if (target.type == ModContent.NPCType<CalamityMod.NPCs.Providence.Providence>())
                percent = 0.005f;
            RiversOfFrostPlayer.Drain(target, percent);
            modifiers.SetMaxDamage(1);
        }
    }

    public class RiversOfFrostPlayer : ModPlayer
    {
        public int Imbued;

        public override void PostUpdate()
        {
            if (Imbued > 0)
                Imbued--;
        }

        /// <summary>Removes a percentage of max life, ignoring defense (never the final blow: the 1-damage hit handles it).</summary>
        public static void Drain(NPC target, float percent)
        {
            NPC real = target.realLife >= 0 ? Main.npc[target.realLife] : target;
            int amount = Math.Max(1, (int)(real.lifeMax * percent));
            real.life = Math.Max(1, real.life - amount);
            CombatText.NewText(real.Hitbox, new Color(150, 220, 255), amount);
            real.netUpdate = true;
        }
    }

    /// <summary>
    /// Wiki: The Otherside.txt — each hit leaves a tear in reality (about 10 s, 5 at most) that hurts; two
    /// tears that touch merge, bigger and stronger: 25% damage for one, +15% per extra
    /// tear, up to 100%. [choix] 60 px tear (+30 per merge) at the tip of the blade, one hit every 15 frames.
    /// </summary>
    public class TheOtherside : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 980;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item71;
            Item.width = 50;
            Item.height = 74;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 35);
            Item.shoot = ModContent.ProjectileType<RealityTear>();
            Item.shootSpeed = 1f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 at = player.Center + (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction) * 70f;
            // 5 at most: the oldest vanishes
            int count = 0, oldest = -1, oldestTime = int.MaxValue;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == player.whoAmI && p.type == type)
                {
                    count++;
                    if (p.timeLeft < oldestTime)
                    {
                        oldestTime = p.timeLeft;
                        oldest = p.whoAmI;
                    }
                }
            if (count >= 5 && oldest >= 0)
                Main.projectile[oldest].Kill();
            Projectile.NewProjectile(source, at, Vector2.Zero, type, damage, knockback, player.whoAmI, 1f);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Ecological Collapse.txt — up to 10 glowing mines that slow down to a stop, then make a 20-block electric
    /// aura that ignores enemy invincibility; after 20 s, they burst into 8 to 10 Lumenyl
    /// shards; stealth strike: one mine beyond the maximum, 20 to 30 shards, but only 8 s.
    /// [choix] Aura: 10% damage every 10 frames; shards at 50%.
    /// </summary>
    public class EcologicalCollapse : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 2000;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 39;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 40;
            Item.height = 38;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<LumenousMine>();
            Item.shootSpeed = 7f;
        }

        public override bool CanUseItem(Player player) =>
            player.Calamity().StealthStrikeAvailable() || player.ownedProjectileCounts[Item.shoot] < 10;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable() && Main.projectile.IndexInRange(p))
            {
                Main.projectile[p].Calamity().stealthStrike = true;
                Main.projectile[p].timeLeft = 480;
            }
            return false;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119o
{
    /// <summary>First Crescent small crescent: 2 s, a moon fragment (50%) every 8 frames in a random direction.</summary>
    public class LittleCrescent : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.97f;
            if (!Main.dedServ)
                for (int i = 0; i < 2; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(10f, 10f), DustID.IceTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 8 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(10f, 10f), ModContent.ProjectileType<MoonFragment>(),
                    Projectile.damage / 2, 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 300);
    }

    /// <summary>Moon fragment: Moon Burnt (Nightwither) 5 s.</summary>
    public class MoonFragment : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.WhiteTorch, Vector2.Zero, 100, new Color(200, 220, 255), 1f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 300);
    }

    /// <summary>Imbued Rivers of Frost frost blade: long range, removes 0.5% of max life (not Providence).</summary>
    public class RiversFrostBlade : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 50;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool? CanHitNPC(NPC target) => target.type == ModContent.NPCType<CalamityMod.NPCs.Providence.Providence>() ? false : null;

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 3; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), DustID.IceTorch, Vector2.Zero, 100, default, 1.4f).noGravity = true;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
            modifiers.SetMaxDamage(1);
            Items.Weapons.Melee.RiversOfFrostPlayer.Drain(target, 0.005f);
        }
    }

    /// <summary>
    /// The Otherside tear: ~10 s; ai[0] = number of merged tears; damage 25% + 15% per merge (100% at
    /// most); merges with another tear of the player that it touches.
    /// </summary>
    public class RealityTear : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private int baseDamage;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnSpawn(IEntitySource source)
        {
            baseDamage = Projectile.damage;
            UpdateSize();
        }

        private void UpdateSize()
        {
            int merged = Math.Max(1, (int)Projectile.ai[0]);
            Projectile.Resize(30 + 30 * merged, 30 + 30 * merged);
            Projectile.damage = (int)(baseDamage * Math.Min(1f, 0.25f + 0.15f * (merged - 1)));
        }

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 3; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2f, Projectile.height / 2f), DustID.Shadowflame, Vector2.Zero, 100, default, 1.3f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.whoAmI != Projectile.whoAmI && p.type == Type && p.owner == Projectile.owner && p.Hitbox.Intersects(Projectile.Hitbox) && p.whoAmI > Projectile.whoAmI)
                {
                    Projectile.ai[0] += Math.Max(1f, p.ai[0]);
                    Projectile.timeLeft = Math.Max(Projectile.timeLeft, p.timeLeft);
                    p.Kill();
                    UpdateSize();
                    Projectile.netUpdate = true;
                    break;
                }
        }
    }

    /// <summary>
    /// Glowing mine: slows down to a stop, then 20-block electric aura (10% every 10 frames, local
    /// immunity: ignores enemy invincibility); after 20 s (8 when stealthy), bursts into 8-10 shards (20-30 when stealthy).
    /// </summary>
    public class LumenousMine : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Rogue/EcologicalCollapse";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            Projectile.rotation += Projectile.velocity.Length() * 0.05f;
            if (Projectile.velocity.Length() > 0.3f)
                return;
            Projectile.velocity = Vector2.Zero;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.9f);
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(320f, 320f), DustID.Electric, Vector2.Zero, 100, default, 0.8f).noGravity = true;
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 10 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LumenousAura>(), Projectile.damage / 10, 0f, Projectile.owner);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            bool stealth = Projectile.Calamity().stealthStrike;
            int count = stealth ? Main.rand.Next(20, 31) : Main.rand.Next(8, 11);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(10f, 10f) * Main.rand.NextFloat(0.6f, 1f),
                    ModContent.ProjectileType<LumenylShard>(), Projectile.damage / 2, 0f, Projectile.owner);
        }
    }

    /// <summary>Mine electric aura: 20 blocks, one hit, local immunity.</summary>
    public class LumenousAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 640;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) < 320f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Electrified, 60);
    }

    /// <summary>Lumenyl shard.</summary>
    public class LumenylShard : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = false;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override Color? GetAlpha(Color lightColor) => new Color(120, 220, 255, 200);
    }
}
