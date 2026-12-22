using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Projectiles.Weapons1119ac;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Dart = CalamityFandom.Content.Projectiles.WikiDarts.WikiDartProj;
using Blast = CalamityFandom.Content.Projectiles.WikiDarts.DartBlast;

// Batch AL (19/11): craftable wiki weapons (wiki recipes). "C3" rarity → 0.

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: H.S Trident.txt — spear that splits in two: a ray of light leaves from the side opposite the player; pierces
    /// a lot; Crush Depth 2 s. [choix] Ray at 100%, pierces infinitely, 1 s.
    /// </summary>
    public class HSTrident : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Spears[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.crit = 11;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 110;
            Item.height = 108;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<HSTridentProj>();
            Item.shootSpeed = 5f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            Projectile.NewProjectile(source, player.Center, -velocity.SafeNormalize(Vector2.UnitX) * 16f, ModContent.ProjectileType<HSLightBeam>(), damage, knockback, player.whoAmI);
            return false;
        }
    }

    // XB-∞ Hekate: the class of 03/12 (Lot1203/ExoWeapons1203.cs) replaces it (same page, two classes with the same name)

    /// <summary>
    /// Wiki: Gloomy Trident.txt — 3-hit combo: two swings (upwards then downwards) that throw black pearls
    /// (Crush Depth 3 s), then a thrust that throws a maelstrom (lightning, Electrified 2 s); true melee: Crush Depth 8 s.
    /// In Revengeance, Rage slowly rises while it is held; activating Rage replaces it with the mirage of the
    /// Sovereign: a much stronger maelstrom (x2) that pulls enemies in, Terror of the Abyss (5 s) on the whole screen; the
    /// Rage drops to 0; 60 s cooldown.
    /// [choix] 5 pearls at 50% per swing; 2 s maelstrom (one lightning bolt at 50% every 15 frames); Rage rises by 1% per
    /// second; the mirage is not drawn (only its maelstrom).
    /// </summary>
    public class GloomyTrident : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 447;
            Item.DamageType = DamageClass.Melee;
            Item.crit = 8;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 88;
            Item.height = 100;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 50);
            Item.shoot = ModContent.ProjectileType<BlackPearl>();
            Item.shootSpeed = 30f;
        }

        public override bool CanUseItem(Player player)
        {
            var mp = player.GetModPlayer<GloomyPlayer>();
            bool thrust = mp.Combo == 2;
            Item.useStyle = thrust ? ItemUseStyleID.Shoot : ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = thrust;
            Item.shoot = thrust ? ModContent.ProjectileType<GloomySpear>() : ModContent.ProjectileType<BlackPearl>();
            Item.shootSpeed = thrust ? 6f : 30f;
            return !thrust || player.ownedProjectileCounts[ModContent.ProjectileType<GloomySpear>()] < 1;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var mp = player.GetModPlayer<GloomyPlayer>();
            if (mp.Combo == 2)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                Projectile.NewProjectile(source, player.Center + velocity.SafeNormalize(Vector2.UnitX) * 120f, velocity * 0.5f, ModContent.ProjectileType<GloomMaelstrom>(),
                    damage, 0f, player.whoAmI, 0f);
            }
            else
                for (int i = 0; i < 5; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.3f, 0.3f, i / 4f)) * Main.rand.NextFloat(0.4f, 0.6f), type, damage / 2, 2f, player.whoAmI);
            mp.Combo = (mp.Combo + 1) % 3;
            return false;
        }

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            // 2nd swing: from top to bottom (opposite direction to the 1st)
            if (player.GetModPlayer<GloomyPlayer>().Combo == 2 && player.itemAnimation > 0)
                player.itemRotation = -player.itemRotation;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 480);

        public override void HoldItem(Player player)
        {
            var cal = player.Calamity();
            var mp = player.GetModPlayer<GloomyPlayer>();
            if (cal.RageEnabled && !cal.rageModeActive && player.miscCounter % 60 == 0)
                cal.rage = Math.Min(cal.rageMax, cal.rage + cal.rageMax * 0.01f);
            if (cal.rageModeActive && mp.MirageCooldown <= 0 && player.whoAmI == Main.myPlayer)
            {
                mp.MirageCooldown = 3600;
                cal.rage = 0f;
                cal.rageModeActive = false;
                player.ClearBuff(ModContent.BuffType<CalamityMod.Buffs.StatBuffs.RageMode>());
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<GloomMaelstrom>(),
                    player.GetWeaponDamage(Item) * 2, 0f, player.whoAmI, 1f);
                foreach (NPC n in Main.ActiveNPCs)
                    if (!n.friendly && Vector2.Distance(n.Center, player.Center) < 1400f)
                        n.AddBuff(ModContent.BuffType<TerroroftheAbyss>(), 300);
                SoundEngine.PlaySound(SoundID.Zombie104, player.Center);
            }
        }
    }

    public class GloomyPlayer : ModPlayer
    {
        public int Combo, MirageCooldown;

        public override void PostUpdate()
        {
            if (MirageCooldown > 0)
                MirageCooldown--;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Stringstreaker.txt — upgrade of the Auralis: creates 2 lines that deal 1200 damage per second and regularly
    /// fires very fast bullets along them (1800). [choix] 800 px lines at ±4° towards the cursor while firing (one
    /// hit every 6 frames = 1200/s); one bullet per line on each shot; uses bullets.
    /// </summary>
    public class Stringstreaker : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1200;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item40;
            Item.width = 78;
            Item.height = 32;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(platinum: 2);
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 34f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int lines = ModContent.ProjectileType<StringLine>();
            for (int i = -1; i <= 1; i += 2)
            {
                float angle = i * MathHelper.ToRadians(4f);
                if (player.ownedProjectileCounts[lines] < 2)
                    Projectile.NewProjectile(source, player.Center, velocity.SafeNormalize(Vector2.UnitX), lines, damage / 10, 0f, player.whoAmI, angle);
                Projectile.NewProjectile(source, position, velocity.RotatedBy(angle), ModContent.ProjectileType<StringBullet>(), (int)(damage * 1.5f), knockback, player.whoAmI);
            }
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Wrath of the Gods.txt — a divine pulse at the cursor that periodically launches a ring of 48 treacherous
    /// homing fireballs; every 10 rings, it explodes into a hexagram of orbs (75%) and fires a homing red
    /// beam (500%), without vanishing. Whispering Death and Brimstone Flames (3 s balls, 2 s orbs, 10 s beam),
    /// Vulnerability Hex 4 s (beam). [choix] One pulse at a time (a new one replaces the old one), 20 s; one ring
    /// per second; balls at 25%.
    /// </summary>
    public class WrathoftheGods : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 999;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 75;
            Item.useTime = Item.useAnimation = 120;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item119;
            Item.width = 38;
            Item.height = 44;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(gold: 40);
            Item.shoot = ModContent.ProjectileType<GodlyPulse>();
            Item.shootSpeed = 0f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == type && p.owner == player.whoAmI)
                    p.Kill();
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Grand Purification.txt — wand: fast blue fireball that bursts into lingering flames (ignore half of
    /// invulnerability, rising damage, Moon Burnt 4 s); "Open" key: holy Supernova (Betsy's Curse
    /// 10 s); 2 min cooldown, during which the key makes a pillar of light at the cursor (75%).
    /// [choix] "Open" = right click; 1 s flames, damage x1 to x2.5; 480 px Supernova at 500%.
    /// </summary>
    public class GrandPurification : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 640;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 65;
            Item.useTime = Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item20;
            Item.width = Item.height = 116;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(platinum: 22);
            Item.shoot = ModContent.ProjectileType<PurificationFireball>();
            Item.shootSpeed = 20f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
                return true;
            var wp = player.GetModPlayer<WikiWeaponsACPlayer>();
            if (wp.SupernovaCooldown <= 0)
            {
                wp.SupernovaCooldown = 7200;
                var p = Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<Blast>(), damage * 5, 10f, player.whoAmI, 480f, DustID.GoldFlame, BuffID.BetsysCurse);
                p.DamageType = DamageClass.Magic;
                SoundEngine.PlaySound(SoundID.Item122, Main.MouseWorld);
            }
            else
                Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<LightPillar>(), (int)(damage * 0.75f), 0f, player.whoAmI);
            return false;
        }
    }

    public class WikiWeaponsACPlayer : ModPlayer
    {
        public int SupernovaCooldown;

        public override void PostUpdate()
        {
            if (SupernovaCooldown > 0)
                SupernovaCooldown--;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki: Consequences of Power.txt — final upgrade of the Black Hawk Remote: a plane (PW-MK1) that alternates large numbers
    /// of homing missiles, piercing railgun bursts, and rushes at the nearest enemy while laying aura
    /// mines. [choix] 4 s per mode; 4 missiles (50%) every 20 frames; railgun (150%) 3 shots every 40 frames;
    /// one mine (120 px aura, 30% every 10 frames, 3 s) every 30 frames of rushing; 1 minion slot.
    /// </summary>
    public class ConsequencesofPower : WikiMinionStaff
    {
        protected override int Damage => 432;
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 400000;
        protected override int BuffType => ModContent.BuffType<Buffs.PWMK1Buff>();
        protected override int MinionType => ModContent.ProjectileType<PWMK1>();
        protected override float Knockback => 20f;
        protected override int UseTime => 9;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.mana = 21;
            Item.width = 48;
            Item.height = 36;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Terror of the Abyss (Gloomy Trident): -50% damage reduction (Calamity), -30% damage, -60 defense.</summary>
    public class TerroroftheAbyss : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Obstructed;

        public override void SetStaticDefaults() => Main.debuff[Type] = true;

        public override void Update(NPC npc, ref int buffIndex) => npc.GetGlobalNPC<TerrorNPC>().Terror = true;
    }

    public class TerrorNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool Terror;

        public override void ResetEffects(NPC npc) => Terror = false;

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (!Terror)
                return;
            modifiers.Defense.Flat -= 60f;
            float dr = npc.Calamity().DR;
            if (dr > 0f && dr < 1f)
                modifiers.FinalDamage *= (1f - dr / 2f) / (1f - dr);
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (Terror)
                modifiers.SourceDamage *= 0.7f;
        }
    }

    public class PWMK1Buff : WikiMinionBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/PWMK1Buff";

        protected override int MinionType => ModContent.ProjectileType<PWMK1>();
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119ac
{
    public class HSTridentProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Melee/HSTridentSpear";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Spear;
            AIType = ProjectileID.Trident;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.hide = true;
            Projectile.scale = 0.6f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);
    }

    /// <summary>H.S Trident ray of light: leaves from the opposite side, pierces infinitely, 1 s; Crush Depth 2 s.</summary>
    public class HSLightBeam : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.LightBeam;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

        public override Color? GetAlpha(Color lightColor) => new Color(200, 240, 255, 100);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);
    }

    /// <summary>Gloomy Trident black pearl (50%): slows down, Crush Depth 3 s.</summary>
    public class BlackPearl : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BlackPearl;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.98f;
            Projectile.rotation += 0.2f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 180);
    }

    public class GloomySpear : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/GloomyTrident";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Spear;
            AIType = ProjectileID.Trident;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.hide = true;
            Projectile.scale = 0.8f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 480);
    }

    /// <summary>
    /// Gloomy Trident maelstrom: ai[0] 0 = normal (2 s, moves forward slowly), 1 = mirage (5 s, pulls enemies in, bigger);
    /// one lightning bolt (50%, Electrified 2 s) on a nearby enemy every 15 frames (5 as a mirage).
    /// </summary>
    public class GloomMaelstrom : ModProjectile
    {
        public override string Texture => "CalamityMod/ExtraTextures/GreyscaleVortex";

        private bool Mirage => Projectile.ai[0] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Mirage)
            {
                Projectile.timeLeft = 300;
                Projectile.Resize(400, 400);
            }
        }

        public override void AI()
        {
            Projectile.velocity *= 0.97f;
            Projectile.rotation += Mirage ? 0.15f : 0.1f;
            if (Mirage)
                foreach (NPC n in Main.ActiveNPCs)
                    if (!n.friendly && !n.boss && n.knockBackResist > 0f && Vector2.Distance(n.Center, Projectile.Center) < 600f)
                        n.velocity = Vector2.Lerp(n.velocity, (Projectile.Center - n.Center).SafeNormalize(Vector2.Zero) * 8f, 0.08f);
            if (Projectile.owner != Main.myPlayer || ++Projectile.localAI[0] % 15 != 0)
                return;
            for (int i = 0; i < (Mirage ? 5 : 1); i++)
            {
                NPC n = Dart.Closest(Projectile.Center + Main.rand.NextVector2Circular(100f, 100f), Mirage ? 700f : 400f);
                if (n == null)
                    break;
                var p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), n.Center, Vector2.Zero, ModContent.ProjectileType<Blast>(), Projectile.damage / 2, 0f,
                    Projectile.owner, 40f, DustID.Electric, BuffID.Electrified);
                p.DamageType = DamageClass.Melee;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float scale = (Mirage ? 1.05f : 0.45f) * Math.Min(1f, Projectile.timeLeft / 20f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(60, 80, 160, 150), Projectile.rotation, tex.Size() / 2f, scale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Stringstreaker line: from the player towards the cursor (ai[0] = offset), while firing; hits every 6 frames.</summary>
    public class StringLine : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public const float Length = 800f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.itemAnimation > 0 && owner.HeldItem.type == ModContent.ItemType<Items.Weapons.Ranged.Stringstreaker>())
                Projectile.timeLeft = 2;
            Projectile.Center = owner.MountedCenter;
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 dir = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedBy(Projectile.ai[0]);
                if (dir != Projectile.velocity)
                    Projectile.netUpdate = Projectile.localAI[0]++ % 10 == 0;
                Projectile.velocity = dir;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity * Length, 6f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(150, 255, 230, 0) * 0.8f,
                Projectile.velocity.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, 2f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Stringstreaker very fast bullet (150%).</summary>
    public class StringBullet : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BulletHighVelocity;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 4;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
    }

    /// <summary>
    /// Divine pulse (Wrath of the Gods): 20 s; one ring of 48 fireballs (25%) per second; every 10 rings,
    /// hexagram of orbs (75%) and red beam (500%) towards the nearest enemy.
    /// </summary>
    public class GodlyPulse : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Magic/GodlyPulse";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.rotation += 0.05f;
            Lighting.AddLight(Projectile.Center, 0.9f, 0.4f, 0.2f);
            if (Projectile.owner != Main.myPlayer || ++Projectile.ai[0] % 60 != 0)
                return;
            var source = Projectile.GetSource_FromThis();
            for (int i = 0; i < 48; i++)
                Projectile.NewProjectile(source, Projectile.Center, (MathHelper.TwoPi * i / 48f).ToRotationVector2() * 8f, ModContent.ProjectileType<TraitorousFireball>(),
                    Projectile.damage / 4, 2f, Projectile.owner);
            SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.5f }, Projectile.Center);
            if (++Projectile.ai[1] % 10 != 0)
                return;
            // Hexagram: two triangles of orbs
            for (int t = 0; t < 2; t++)
                for (int s = 0; s < 3; s++)
                {
                    Vector2 a = (MathHelper.TwoPi * s / 3f + t * MathHelper.Pi / 3f).ToRotationVector2() * 160f;
                    Vector2 b = (MathHelper.TwoPi * (s + 1) / 3f + t * MathHelper.Pi / 3f).ToRotationVector2() * 160f;
                    for (int k = 0; k < 6; k++)
                    {
                        Vector2 point = Vector2.Lerp(a, b, k / 6f);
                        Projectile.NewProjectile(source, Projectile.Center + point, point.SafeNormalize(Vector2.UnitX) * 6f, ModContent.ProjectileType<TraitorousOrb>(),
                            (int)(Projectile.damage * 0.75f), 2f, Projectile.owner);
                    }
                }
            NPC target = Dart.Closest(Projectile.Center, 1600f);
            if (target != null)
                Projectile.NewProjectile(source, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX), ModContent.ProjectileType<TraitorousDeathray>(),
                    Projectile.damage * 5, 0f, Projectile.owner, target.whoAmI);
            SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
        }

        public static void Debuffs(NPC target, int seconds)
        {
            target.AddBuff(ModContent.BuffType<WhisperingDeath>(), seconds * 60);
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), seconds * 60);
        }
    }

    public class TraitorousFireball : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Magic/TraitorousFireball";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 20f)
                Dart.Home(Projectile, Dart.Closest(Projectile.Center, 900f), 12f, 20f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => GodlyPulse.Debuffs(target, 3);
    }

    public class TraitorousOrb : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Magic/TraitorousOrb";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => GodlyPulse.Debuffs(target, 2);
    }

    /// <summary>Red beam (Wrath of the Gods, 500%): follows enemy ai[0] for 1 s; Vulnerability Hex 4 s.</summary>
    public class TraitorousDeathray : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public const float Length = 1600f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (target.active)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Projectile.velocity), 0.1f).SafeNormalize(Vector2.UnitX);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity * Length, 24f, ref _);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            GodlyPulse.Debuffs(target, 10);
            target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), 240);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float width = 20f * Math.Min(1f, Projectile.timeLeft / 15f);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 40, 40, 0),
                Projectile.velocity.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, width), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Blue fireball (Grand Purification): bursts into lingering flames.</summary>
    public class PurificationFireball : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 2; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(1f, 1f), 100, default, 1.8f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 240);

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PurificationFlames>(), Projectile.damage, 0f, Projectile.owner);
        }
    }

    /// <summary>Lingering flames (Grand Purification): 1 s, hit every 5 frames, damage x1 → x2.5; Moon Burnt 4 s.</summary>
    public class PurificationFlames : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 120;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + 1.5f * (60 - Projectile.timeLeft) / 60f;

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 4; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BlueTorch, 0f, -1f, 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 240);
    }

    /// <summary>Pillar of light at the cursor (Grand Purification, 75%): 1 s.</summary>
    public class LightPillar : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 600;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float a = Math.Min(1f, Projectile.timeLeft / 20f);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 250, 200, 0) * a,
                0f, new Vector2(0.5f, 0.5f), new Vector2(Projectile.width, Projectile.height), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// PW-MK1 (Consequences of Power): alternates every 4 s missiles (4 at 50% every 20 frames), railgun (3 shots at
    /// 150% every 40 frames) and rushing at the enemy while laying mines (every 30 frames).
    /// </summary>
    public class PWMK1 : Weapons1119m.WikiMinion
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/PWMK1";

        protected override int BuffType => ModContent.BuffType<Buffs.PWMK1Buff>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 30;
            Projectile.height = 40;
        }

        private int Mode => (int)(Projectile.ai[0] / 240f) % 3;

        public override bool? CanDamage() => Mode == 2 ? null : false;

        public override void AI()
        {
            if (!KeepAlive())
                return;
            Projectile.ai[0]++;
            NPC target = Projectile.OwnerMinionAttackTargetNPC ?? Dart.Closest(Owner.Center, 1200f);
            if (target == null)
            {
                Idle();
                Projectile.rotation = Projectile.velocity.X * 0.05f;
                return;
            }
            var source = Projectile.GetSource_FromThis();
            if (Mode == 2)
            {
                Dart.Home(Projectile, target, 22f, 8f);
                if (Projectile.owner == Main.myPlayer && Projectile.ai[0] % 30 == 0)
                    Projectile.NewProjectile(source, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<AerialMine>(), (int)(Projectile.damage * 0.3f), 0f, Projectile.owner);
            }
            else
            {
                Vector2 hover = target.Center + new Vector2(-Math.Sign(target.Center.X - Owner.Center.X) * 300f, -200f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (hover - Projectile.Center) * 0.05f, 0.1f);
                if (Projectile.owner == Main.myPlayer)
                {
                    Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);
                    if (Mode == 0 && Projectile.ai[0] % 20 == 0)
                        for (int i = 0; i < 4; i++)
                            Projectile.NewProjectile(source, Projectile.Center, aim.RotatedBy(MathHelper.Lerp(-0.8f, 0.8f, i / 3f)) * 10f, ModContent.ProjectileType<MiniMissile>(),
                                Projectile.damage / 2, 1f, Projectile.owner);
                    if (Mode == 1 && Projectile.ai[0] % 40 < 9 && Projectile.ai[0] % 3 == 0)
                        Projectile.NewProjectile(source, Projectile.Center, aim * 30f, ModContent.ProjectileType<RailgunShot>(), (int)(Projectile.damage * 1.5f), 4f, Projectile.owner);
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }
    }

    public class MiniMissile : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/ScorchedEarthRocket";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
            Projectile.scale = 0.4f;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 10f)
                Dart.Home(Projectile, Dart.Closest(Projectile.Center, 900f), 16f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                for (int i = 0; i < 8; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.4f).velocity *= 2f;
        }
    }

    public class RailgunShot : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BulletHighVelocity;

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 3;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override Color? GetAlpha(Color lightColor) => new Color(255, 80, 80, 150);
    }

    /// <summary>EM aerial mine: 3 s, 120 px aura (30%, every 10 frames).</summary>
    public class AerialMine : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/CrimsonMine";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 120;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 255, 150), 0f, tex.Size() / 2f, 0.55f, SpriteEffects.None);
            return false;
        }
    }
}
