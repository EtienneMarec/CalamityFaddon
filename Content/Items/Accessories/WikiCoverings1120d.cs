using System;
using System.Linq;
using CalamityFandom.Common.Debug;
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

// Batch AZ (20/11): items the wiki loot gives depending on difficulty ("{{expert|5%}}", "{{revengeance|100%}}"...,
// read by gen_loot.py since 20/11). They drop as soon as they exist.

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Arcanoid Orb.txt — a motionless orb that hurts on contact (120) and inflicts Confused (3 s); "Arcanoid
    /// Orb" key: the orb moves to the cursor for 5 mana; held: it follows the cursor draining mana (Cosmic
    /// Elemental, Expert 5%). [choix] 1 mana every 3 frames while following; summon damage.
    /// </summary>
    public class ArcanoidOrb : WikiCovering
    {
        public static ModKeybind Key;

        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellCopper => 20000;

        public override void Load() => Key = KeybindLoader.RegisterKeybind(Mod, "ArcanoidOrb", "F");

        public override void Unload() => Key = null;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.expert = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
            => Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<Projectiles.Summon.ArcanoidOrbMinion>(), ModContent.BuffType<Buffs.ArcanoidOrbBuff>(), 120);
    }

    /// <summary>
    /// Wiki: Astral Bulwark.txt — former Expert item of Astrum Deus: being hit makes five astral stars fall from the sky
    /// (Astral Infection 2 s); immunity to Astral Infection. [choix] Stars at 50 damage, towards the nearest enemy.
    /// </summary>
    public class AstralBulwark : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Expert;
        protected override int SellCopper => 190000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.expert = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[ModContent.BuffType<AstralInfectionDebuff>()] = true;
            player.GetModPlayer<Coverings1120dPlayer>().Bulwark = true;
        }
    }

    /// <summary>
    /// Wiki: Blood Element.txt — +12% magic damage, +100 mana; a magic hit drops a chunk of frozen
    /// meat (Confused and Burning Blood 3 s to enemies hit); picking it up gives a chunk; "Consume" key: all
    /// chunks power up the next magic attack (Dreadnautilus after Calamitas, Revengeance).
    /// [choix] 10 chunks at most, +15% damage per chunk; a chunk drops at most every 30 frames.
    /// [technique] "The rest of the mana becomes meat containers" is not done.
    /// </summary>
    public class BloodElement : WikiCovering
    {
        public static ModKeybind Key;

        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 200000;

        public override void Load() => Key = KeybindLoader.RegisterKeybind(Mod, "BloodElementConsume", "C");

        public override void Unload() => Key = null;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MagicDamageClass>() += 0.12f;
            player.statManaMax2 += 100;
            player.GetModPlayer<Coverings1120dPlayer>().BloodElement = true;
        }
    }

    /// <summary>
    /// Wiki: Burden Breaker.txt — former Skeletron Prime item: beyond 25 mph horizontal speed, accelerates by
    /// 2.5% per frame until a wall (or the max speed, which resets); inactive during a boss.
    /// [choix] Max speed brought down to 60 px per frame (≈ 300 mph) so that blocks still stop the player.
    /// </summary>
    public class BurdenBreaker : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 48000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<Coverings1120dPlayer>().BurdenBreaker = true;
    }

    /// <summary>
    /// Wiki: Dread Bone.txt — +10% summon damage; minions have a 20% chance of a 300% crit; after 5
    /// attacks or a crit, the minion explodes into blood and comes back a few seconds later (Blood Zombie after the Eater
    /// of Worlds or the Brain of Cthulhu, Expert 1%). [choix] Gone for 3 s (no damage, not drawn).
    /// </summary>
    public class DreadBone : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 60000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<SummonDamageClass>() += 0.1f;
            player.GetModPlayer<Coverings1120dPlayer>().DreadBone = true;
        }
    }

    /// <summary>
    /// Wiki: Fancy Flesh Skull.txt — Adrenaline takes twice as long to fill but lasts four times longer
    /// (Wall of Flesh, Death 10%).
    /// </summary>
    public class FancyFleshSkull : WikiCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 20000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cal = player.Calamity();
            cal.AdrenalineChargeTime *= 2;
            cal.AdrenalineDuration *= 4;
        }
    }

    public class Coverings1120dPlayer : ModPlayer
    {
        public bool Bulwark, BloodElement, BurdenBreaker, DreadBone;
        public int MeatPieces, MeatCooldown;
        public bool MeatPrimed;

        public override void ResetEffects() => Bulwark = BloodElement = BurdenBreaker = DreadBone = false;

        public override void PostUpdateEquips()
        {
            if (MeatCooldown > 0)
                MeatCooldown--;
            if (BloodElement && Player.whoAmI == Main.myPlayer && global::CalamityFandom.Content.Items.Accessories.BloodElement.Key?.JustPressed == true && MeatPieces > 0)
            {
                MeatPrimed = true;
                SoundEngine.PlaySound(SoundID.Item2, Player.Center);
            }
        }

        public override void PostUpdate()
        {
            // Burden Breaker: endless horizontal acceleration (outside boss fights)
            if (!BurdenBreaker || Main.CurrentFrameFlags.AnyActiveBossNPC)
                return;
            float vx = Math.Abs(Player.velocity.X);
            if (vx > 4.9f)
            {
                Player.velocity.X *= 1.025f;
                if (Math.Abs(Player.velocity.X) > 60f)
                    Player.velocity.X = 0f;
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Bulwark || Player.whoAmI != Main.myPlayer)
                return;
            for (int i = 0; i < 5; i++)
            {
                Vector2 from = Player.Center + new Vector2(Main.rand.NextFloat(-400f, 400f), -800f);
                NPC t = Main.npc.Where(n => n.CanBeChasedBy() && n.Distance(Player.Center) < 1000f).OrderBy(n => n.Distance(Player.Center)).FirstOrDefault();
                Vector2 to = t?.Center ?? Player.Center + new Vector2(Main.rand.NextFloat(-200f, 200f), 0f);
                Projectile.NewProjectile(Player.GetSource_OnHurt(info.DamageSource), from, (to - from).SafeNormalize(Vector2.UnitY) * 16f,
                    ModContent.ProjectileType<Projectiles.Typeless.BulwarkStar>(), 50, 2f, Player.whoAmI);
            }
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (BloodElement && MeatPrimed && proj.CountsAsClass<MagicDamageClass>())
            {
                modifiers.SourceDamage *= 1f + 0.15f * MeatPieces;
                MeatPieces = 0;
                MeatPrimed = false;
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (BloodElement && proj.CountsAsClass<MagicDamageClass>() && MeatCooldown <= 0 && Player.whoAmI == Main.myPlayer
                && proj.type != ModContent.ProjectileType<Projectiles.Typeless.FrozenMeat>())
            {
                MeatCooldown = 30;
                Projectile.NewProjectile(Player.GetSource_OnHit(target), target.Top, new Vector2(Main.rand.NextFloat(-2f, 2f), -5f),
                    ModContent.ProjectileType<Projectiles.Typeless.FrozenMeat>(), Math.Max(1, damageDone / 4), 1f, Player.whoAmI);
            }
        }
    }

    /// <summary>Dread Bone: minion crits, explosion after 5 attacks or a crit, back 3 s later.</summary>
    public class DreadBoneMinion : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        private int attacks, dead;

        private static bool Owned(Projectile p) => p.minion && p.owner >= 0 && p.owner < Main.maxPlayers && Main.player[p.owner].active
            && Main.player[p.owner].GetModPlayer<Coverings1120dPlayer>().DreadBone;

        public override bool PreAI(Projectile projectile)
        {
            if (dead > 0)
            {
                dead--;
                projectile.timeLeft = Math.Max(projectile.timeLeft, 2);
                if (dead == 0)
                    for (int i = 0; i < 15; i++)
                        Dust.NewDustPerfect(projectile.Center, DustID.Blood, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f);
            }
            return true;
        }

        public override bool? CanDamage(Projectile projectile) => dead > 0 ? false : null;

        public override bool PreDraw(Projectile projectile, ref Color lightColor) => dead <= 0;

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Owned(projectile) && Main.rand.NextBool(5))
            {
                modifiers.SourceDamage *= 3f;
                modifiers.SetCrit();
                attacks = 5;
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Owned(projectile) || ++attacks < 5)
                return;
            attacks = 0;
            dead = 180;
            for (int i = 0; i < 25; i++)
                Dust.NewDustPerfect(projectile.Center, DustID.Blood, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.6f);
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.5f }, projectile.Center);
        }
    }

    public class WikiCoverings1120dChecks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                foreach (string name in new[] { "Arcanoid Orb", "Astral Bulwark", "Blood Element", "Burden Breaker", "Dread Bone", "Fancy Flesh Skull", "Lead Wizard" })
                    t.Expect(Common.WikiData.WikiLoot.Added.Any(a => a.what.StartsWith(name)), $"butin du wiki : {name}");
            });
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Lead Wizard.txt — former Golem rifle: bullets become high-velocity yellow bullets that go
    /// above and below the cursor (about 30° between the two); 33% chance not to consume ammo.
    /// </summary>
    public class LeadWizard : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 58;
            Item.DamageType = DamageClass.Ranged;
            Item.crit = 30;
            Item.useTime = Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item41;
            Item.width = 72;
            Item.height = 38;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 12);
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 20f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextFloat() >= 0.33f;

        public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -1; i <= 1; i += 2)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(15f * i)), ProjectileID.BulletHighVelocity, damage, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class ArcanoidOrbBuff : WikiMinionBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Clairvoyance;
        protected override int MinionType => ModContent.ProjectileType<Projectiles.Summon.ArcanoidOrbMinion>();
    }
}

namespace CalamityFandom.Content.Projectiles.Summon
{
    /// <summary>Arcanoid orb: stays where it is; Arcanoid Orb key: to the cursor (5 mana); held: follows the cursor.</summary>
    public class ArcanoidOrbMinion : WikiMinion
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/ArcanoidOrb";
        protected override int BuffType => ModContent.BuffType<Buffs.ArcanoidOrbBuff>();
        protected override float Slots => 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            if (!KeepAlive())
                return;
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[0] = 1f;
                Projectile.Center = Owner.Center + new Vector2(0f, -80f);
            }
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation += 0.05f;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.9f);
            if (Projectile.owner != Main.myPlayer || Items.Accessories.ArcanoidOrb.Key == null)
                return;
            var key = Items.Accessories.ArcanoidOrb.Key;
            if (key.JustPressed && Owner.CheckMana(5, true))
            {
                Projectile.Center = Main.MouseWorld;
                Projectile.netUpdate = true;
            }
            else if (key.Current && !key.JustPressed && (Main.GameUpdateCount % 3 != 0 || Owner.CheckMana(1, true)))
            {
                Projectile.Center = Vector2.Lerp(Projectile.Center, Main.MouseWorld, 0.15f);
                if (Main.GameUpdateCount % 10 == 0)
                    Projectile.netUpdate = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Confused, 180);
    }
}

namespace CalamityFandom.Content.Projectiles.Typeless
{
    /// <summary>Astral Bulwark astral star: Astral Infection 2 s.</summary>
    public class BulwarkStar : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Typeless/BulwarkStar";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.6f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 120);
    }

    /// <summary>Frozen meat chunk (Blood Element): falls (Confused and Burning Blood 3 s); can be picked up (one chunk, 10 at most).</summary>
    public class FrozenMeat : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.MonsterLasagna;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 10f);
            Projectile.velocity.X *= 0.98f;
            Projectile.rotation += Projectile.velocity.X * 0.05f;
            Player owner = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft < 570 && owner.Hitbox.Intersects(Projectile.Hitbox))
            {
                var cp = owner.GetModPlayer<Items.Accessories.Coverings1120dPlayer>();
                cp.MeatPieces = Math.Min(10, cp.MeatPieces + 1);
                CombatText.NewText(owner.Hitbox, new Color(200, 60, 60), cp.MeatPieces);
                SoundEngine.PlaySound(SoundID.Grab, owner.Center);
                Projectile.Kill();
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Confused, 180);
            target.AddBuff(ModContent.BuffType<BurningBlood>(), 180);
        }
    }
}
