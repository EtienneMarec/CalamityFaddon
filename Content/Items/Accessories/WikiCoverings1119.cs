using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

// Batch P (19/11): wiki "coverings" (accessories) craftable with what the game already has (addon pages included,
// decisions section 11). Values and effects from the pages; wiki recipes (WikiRecipes).

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>Batch P accessory: effects carried by <see cref="WikiCoveringPlayer"/>.</summary>
    public abstract class WikiCovering : ModItem
    {
        protected abstract int Rarity { get; }
        protected abstract int SellCopper { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.accessory = true;
            Item.rare = Rarity;
            Item.value = SellCopper * 5;
        }
    }

    /// <summary>
    /// Wiki: Blazing Powder.txt — one ranged attack out of two creates an astral fireball (25 damage, Hellfire 5 s).
    /// [choix] The 25 damage follows ranged damage bonuses; the ball goes towards the cursor.
    /// </summary>
    public class BlazingPowder : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 33200;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoveringPlayer>().BlazingPowder = true;
    }

    /// <summary>
    /// Wiki: BFB.txt — "The Brutal Floating Behemoth": quadruple jump, then 5 s of flight once the jumps are used up; no
    /// fall damage, higher and faster jumps, auto jump; counts as wings.
    /// [technique] No worn wings image: flight is an upward push while Jump is held (5 s, restored on the ground).
    /// </summary>
    public class BFB : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 288000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetJumpState(ExtraJump.CloudInABottle).Enable();
            player.GetJumpState(ExtraJump.BlizzardInABottle).Enable();
            player.GetJumpState(ExtraJump.SandstormInABottle).Enable();
            player.noFallDmg = true;
            player.jumpBoost = true;
            player.jumpSpeedBoost += 1.5f;
            player.autoJump = true;
            player.GetModPlayer<WikiCoveringPlayer>().BFB = true;
        }
    }

    /// <summary>
    /// Wiki: Magna Core.txt — +30% magic damage and +25% magic crit, -100% mana spent, +250 max mana, picks up
    /// mana stars from farther away; drinking a mana potion launches 8 homing granite spheres (20,000 damage,
    /// 5 enemies each), 20 s cooldown.
    /// </summary>
    public class MagnaCore : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
        protected override int SellCopper => 350000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Magic) += 0.3f;
            player.GetCritChance(DamageClass.Magic) += 25f;
            player.manaCost -= 1f;
            player.statManaMax2 += 250;
            player.manaMagnet = true;
            player.GetModPlayer<WikiCoveringPlayer>().MagnaCore = true;
        }
    }

    /// <summary>
    /// Wiki: Quiver of Madness.txt — +30% ranged damage and +25% ranged crit, Deadshot Brooch effects (ammo
    /// not consumed, 15 defense, +2 regeneration, +35% mining speed); 4 sulphur portals circle the
    /// player: a ranged projectile that goes through one deals x3 and homes on enemies.
    /// Skulls appear on nearby enemies, bosses first: a ranged projectile that hits there deals 500%.
    /// [choix] Portals at 90 px; 3 skulls at most, on the outline of the enemy, one per second; 500% is the total even through a portal.
    /// </summary>
    public class QuiverofMadness : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
        protected override int SellCopper => 350000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Ranged) += 0.3f;
            player.GetCritChance(DamageClass.Ranged) += 25f;
            player.statDefense += 15;
            player.lifeRegen += 4;
            player.pickSpeed -= 0.35f;
            player.GetModPlayer<WikiCoveringPlayer>().QuiverOfMadness = true;
        }
    }

    /// <summary>
    /// Wiki: Socratic Sapphire.txt — crit chance and damage reduction halved; 10% chance that a
    /// crit becomes a "savage hit" (x5), up to 75% with crit and damage reduction bonuses; debuff
    /// duration -70%. [choix] Chance = 10% + (crit bonus + damage reduction x 100) / 2, at most 75%.
    /// </summary>
    public class SocraticSapphire : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Purple;
        protected override int SellCopper => 250000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoveringPlayer>().SocraticSapphire = true;
    }

    /// <summary>
    /// Wiki: Cobalt Night Circuit.txt — "night mech": +40 max HP, +10 defense, floats up to 5 blocks above the ground,
    /// +50% speed, 5-block aura (120 damage per second). [choix] Floating = holding Jump in the air within 5 blocks
    /// of the ground; aura: 60 damage every 30 frames. [technique] No mech look (no image).
    /// </summary>
    public class CobaltNightCircuit : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 300000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += 40;
            player.statDefense += 10;
            player.moveSpeed += 0.5f;
            player.GetModPlayer<WikiCoveringPlayer>().NightCircuit = true;
        }
    }

    /// <summary>Wiki: Palladium Light Circuit.txt — "light mech": +100 max HP, +30 defense, +25% jump height, -50% speed.</summary>
    public class PalladiumLightCircuit : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 300000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += 100;
            player.statDefense += 30;
            player.jumpSpeedBoost += 1.25f;
            player.moveSpeed -= 0.5f;
        }
    }

    /// <summary>Wiki: Terraformance.txt — +25% max mana (by day and by night: upgrade of the Nightform).</summary>
    public class Terraformance : WikiCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 50000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.statManaMax2 += player.statManaMax2 / 4;
    }

    /// <summary>
    /// Wiki: Earth Destruction Core.txt — after each hit taken, for 5 s: +150% mining speed, +50% movement
    /// speed, -25% damage reduction. Upgrade of the Babil Destruction Core.
    /// </summary>
    public class EarthDestructionCore : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellCopper => 400000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mp = player.GetModPlayer<BabilCorePlayer>();
            mp.Equipped = true;
            if (mp.Timer > 0)
            {
                player.pickSpeed -= 0.6f;
                player.moveSpeed += 0.5f;
                player.endurance -= 0.25f;
            }
        }
    }

    /// <summary>Batch P effects.</summary>
    public class WikiCoveringPlayer : ModPlayer
    {
        public bool BlazingPowder, BFB, MagnaCore, QuiverOfMadness, SocraticSapphire, NightCircuit;
        private int rangedShots, bfbFlight, magnaCooldown, skullTimer;

        public override void ResetEffects() => BlazingPowder = BFB = MagnaCore = QuiverOfMadness = SocraticSapphire = NightCircuit = false;

        public override bool CanConsumeAmmo(Item weapon, Item ammo) => !QuiverOfMadness;

        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (BlazingPowder && item.CountsAsClass(DamageClass.Ranged) && ++rangedShots % 2 == 0)
            {
                int dmg = (int)Player.GetTotalDamage(DamageClass.Ranged).ApplyTo(25);
                Projectile.NewProjectile(source, position, (Main.MouseWorld - position).SafeNormalize(Vector2.UnitX) * 12f, ModContent.ProjectileType<AstralFireball>(), dmg, 2f, Player.whoAmI);
            }
            return true;
        }

        public override void PostUpdateEquips()
        {
            if (SocraticSapphire)
            {
                // Crit and damage reduction halved
                Player.GetCritChance(DamageClass.Generic) -= Player.GetTotalCritChance(DamageClass.Generic) / 2f;
                Player.endurance /= 2f;
            }
            if (QuiverOfMadness && Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[ModContent.ProjectileType<MadnessPortal>()] < 4)
                for (int i = 0; i < 4; i++)
                    Projectile.NewProjectile(Player.GetSource_Accessory(Player.HeldItem), Player.Center, Vector2.Zero, ModContent.ProjectileType<MadnessPortal>(), 0, 0f, Player.whoAmI, i);
            if (QuiverOfMadness && Player.whoAmI == Main.myPlayer && ++skullTimer >= 60)
            {
                skullTimer = 0;
                MadnessSkull.TryMark(Player);
            }
        }

        public override void PostUpdateBuffs()
        {
            if (!SocraticSapphire)
                return;
            // Debuff duration -70%: time runs 3.33 times faster
            for (int i = 0; i < Player.MaxBuffs; i++)
            {
                int type = Player.buffType[i];
                if (type > 0 && Main.debuff[type] && !BuffID.Sets.NurseCannotRemoveDebuff[type] && Player.buffTime[i] > 3)
                    Player.buffTime[i] -= Main.GameUpdateCount % 3 == 0 ? 3 : 2;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!SocraticSapphire)
                return;
            float chance = 0.1f + (Player.GetTotalCritChance(DamageClass.Generic) + Player.endurance * 100f) / 200f;
            if (Main.rand.NextFloat() < Math.Min(chance, 0.75f))
                modifiers.CritDamage *= 5f / 2f;
        }

        public override void PostUpdate()
        {
            if (magnaCooldown > 0)
                magnaCooldown--;
            if (BFB)
            {
                bool grounded = Player.velocity.Y == 0f;
                if (grounded)
                    bfbFlight = 300;
                else if (Player.controlJump && Player.jump == 0 && bfbFlight > 0 && !Player.GetJumpState(ExtraJump.CloudInABottle).Available && !Player.GetJumpState(ExtraJump.BlizzardInABottle).Available && !Player.GetJumpState(ExtraJump.SandstormInABottle).Available)
                {
                    bfbFlight--;
                    Player.velocity.Y = Math.Max(Player.velocity.Y - 0.6f, -6f);
                }
            }
            if (NightCircuit)
            {
                // Floats: hold Jump in the air within 5 blocks of the ground
                if (Player.controlJump && Player.velocity.Y > 0f && GroundWithin(5))
                    Player.velocity.Y = 0f;
                if (Player.whoAmI == Main.myPlayer && Main.GameUpdateCount % 30 == 0)
                    Projectile.NewProjectile(Player.GetSource_Accessory(Player.HeldItem), Player.Center, Vector2.Zero, ModContent.ProjectileType<CircuitAura>(), 60, 0f, Player.whoAmI);
            }
        }

        private bool GroundWithin(int blocks)
        {
            Point feet = Player.Bottom.ToTileCoordinates();
            for (int y = feet.Y; y <= feet.Y + blocks; y++)
                if (WorldGen.InWorld(feet.X, y) && WorldGen.SolidTile(feet.X, y))
                    return true;
            return false;
        }

        /// <summary>Magna Core: drinking a mana potion (mana heal) launches 8 granite spheres (20 s cooldown).</summary>
        public void ManaPotionUsed()
        {
            if (!MagnaCore || magnaCooldown > 0 || Player.whoAmI != Main.myPlayer)
                return;
            magnaCooldown = 1200;
            SoundEngine.PlaySound(SoundID.Item92, Player.Center);
            int damage = (int)Player.GetTotalDamage(DamageClass.Magic).ApplyTo(20000);
            for (int i = 0; i < 8; i++)
                Projectile.NewProjectile(Player.GetSource_Accessory(Player.HeldItem), Player.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 10f,
                    ModContent.ProjectileType<GraniteSphere>(), damage, 4f, Player.whoAmI);
        }
    }

    /// <summary>Mana potions drunk with the Magna Core.</summary>
    public class MagnaCoreManaPotion : GlobalItem
    {
        public override void OnConsumeItem(Item item, Player player)
        {
            if (item.healMana > 0)
                player.GetModPlayer<WikiCoveringPlayer>().ManaPotionUsed();
        }
    }

    /// <summary>Blazing Powder astral fireball: Hellfire 5 s.</summary>
    public class AstralFireball : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, Main.rand.NextBool() ? DustID.PinkTorch : DustID.BlueTorch, Vector2.Zero, 100, default, 1.4f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 300);
    }

    /// <summary>Magna Core granite sphere: homes on enemies, 5 enemies.</summary>
    public class GraniteSphere : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowBeamFriendly;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 15f)
                CalamityUtils.HomeInOnNPC(Projectile, true, 1200f, 18f, 10f);
            if (!Main.dedServ)
                for (int i = 0; i < 2; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.Granite, Vector2.Zero, 100, default, 1.6f).noGravity = true;
        }

        public override bool PreDraw(ref Microsoft.Xna.Framework.Color lightColor) => false;
    }

    /// <summary>Quiver of Madness sulphur portal: circles the player; a ranged projectile that goes through it deals x3 and homes on enemies.</summary>
    public class MadnessPortal : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 36;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.GetModPlayer<WikiCoveringPlayer>().QuiverOfMadness)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            float angle = Main.GlobalTimeWrappedHourly * 1.5f + MathHelper.PiOver2 * Projectile.ai[0];
            Projectile.Center = owner.Center + angle.ToRotationVector2() * 90f;
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(16f, 16f), DustID.RedTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == Projectile.owner && p.friendly && p.CountsAsClass(DamageClass.Ranged) && p.Hitbox.Intersects(Projectile.Hitbox))
                {
                    var g = p.GetGlobalProjectile<MadnessEmpowered>();
                    if (g.Empowered)
                        continue;
                    g.Empowered = true;
                    p.damage *= 3;
                    p.netUpdate = true;
                }
        }
    }

    /// <summary>Quiver of Madness skull: ai[0] = marked enemy, ai[1] = angle on its outline. Only its owner needs it.</summary>
    public class MadnessSkull : ModProjectile
    {
        private const float Range = 1000f;
        private const int Max = 3;

        public override string Texture => "Terraria/Images/Item_" + ItemID.Skull;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 36;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        /// <summary>Marks the nearest enemy without a skull, bosses first.</summary>
        public static void TryMark(Player player)
        {
            int type = ModContent.ProjectileType<MadnessSkull>();
            if (player.ownedProjectileCounts[type] >= Max)
                return;
            NPC best = null;
            float bestScore = float.MaxValue;
            foreach (NPC n in Main.ActiveNPCs)
            {
                float distance = n.Distance(player.Center);
                if (distance > Range || !n.CanBeChasedBy())
                    continue;
                float score = distance + (n.boss ? 0f : Range);
                if (score >= bestScore)
                    continue;
                bool marked = false;
                foreach (Projectile p in Main.ActiveProjectiles)
                    marked |= p.owner == player.whoAmI && p.type == type && (int)p.ai[0] == n.whoAmI;
                if (marked)
                    continue;
                best = n;
                bestScore = score;
            }
            if (best != null)
                Projectile.NewProjectile(player.GetSource_FromThis(), best.Center, Vector2.Zero, type, 0, 0f, player.whoAmI, best.whoAmI, Main.rand.NextFloat(MathHelper.TwoPi));
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            NPC npc = Main.npc[(int)Projectile.ai[0]];
            if (!owner.active || owner.dead || !owner.GetModPlayer<WikiCoveringPlayer>().QuiverOfMadness || !npc.CanBeChasedBy() || npc.Distance(owner.Center) > Range * 1.5f)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.Center = npc.Center + Projectile.ai[1].ToRotationVector2() * npc.Size / 2f;
        }

        public override bool? CanDamage() => false;

        public override Color? GetAlpha(Color lightColor) => new Color(255, 90, 90, 160);
    }

    /// <summary>Projectile that went through a Quiver of Madness portal: strongly homes on enemies.</summary>
    public class MadnessEmpowered : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Empowered;

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!projectile.CountsAsClass(DamageClass.Ranged) || !projectile.TryGetOwner(out Player owner) || !owner.GetModPlayer<WikiCoveringPlayer>().QuiverOfMadness)
                return;
            foreach (Projectile skull in Main.ActiveProjectiles)
            {
                if (skull.owner != projectile.owner || skull.type != ModContent.ProjectileType<MadnessSkull>() || (int)skull.ai[0] != target.whoAmI)
                    continue;
                // The skull is on the outline: the projectile may touch the enemy just before it
                Vector2 step = projectile.velocity.SafeNormalize(Vector2.Zero) * 48f;
                if (!Collision.CheckAABBvLineCollision(skull.position, skull.Size, projectile.Center - step, projectile.Center + step))
                    continue;
                modifiers.SourceDamage *= Empowered ? 5f / 3f : 5f;
                skull.Kill();
                return;
            }
        }

        public override void AI(Projectile projectile)
        {
            if (Empowered && projectile.velocity != Vector2.Zero)
                CalamityUtils.HomeInOnNPC(projectile, !projectile.tileCollide, 900f, Math.Max(projectile.velocity.Length(), 10f), 8f);
        }
    }

    /// <summary>Cobalt Night Circuit aura: 5 blocks, hits once.</summary>
    public class CircuitAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.Center = Main.player[Projectile.owner].Center;
            if (!Main.dedServ && Projectile.timeLeft == 3)
                for (int i = 0; i < 12; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(80f, 80f), DustID.Electric, Vector2.Zero, 100, default, 0.8f).noGravity = true;
        }
    }
}
