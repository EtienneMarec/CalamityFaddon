// Adapted from Calamity Mod (monthly 2022 builds, legacy_extract.py), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 31/10: removed items that unlock wiki recipes (Terra Edge, Lightning Hawk, Plague Hive) and their
// predecessors. Page values where they differ from the code; recipes from the wiki (WikiRecipes), no AddRecipes.

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>On-hit healing of the bloody swords (not on target dummies nor with Moon Bite).</summary>
    internal static class SwordLifesteal
    {
        public static void Heal(Player player, NPC target, int min, int max, float chance)
        {
            if (!target.canGhostHeal || player.moonLeech || Main.rand.NextFloat() >= chance)
                return;
            int amount = Main.rand.Next(min, max + 1);
            player.statLife += amount;
            player.HealEffect(amount);
        }
    }

    /// <summary>Wiki: Bloody Edge.txt — Burning Blood 1 s; 50% chance to restore 2 to 3 HP (page; the code healed on every hit).</summary>
    public class BloodyEdge : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 60;
            Item.scale = 1.25f;
            Item.damage = 70;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.knockBack = 5.25f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = ItemRarityID.Orange;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(5))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Blood);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<BurningBlood>(), 60);
            SwordLifesteal.Heal(player, target, 2, 3, 0.5f);
        }
    }

    /// <summary>
    /// Wiki: True Bloody Edge.txt — yellow blade that pierces 2 enemies; the sword and the blade inflict Ichor and Burning Blood
    /// 1 s; the sword has a 50% chance to restore 1 to 6 HP (page; 3 to 5 in the code).
    /// </summary>
    public class TrueBloodyEdge : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 64;
            Item.scale = 1.5f;
            Item.damage = 75;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Projectiles.Melee.BloodyBlade>();
            Item.shootSpeed = 11f;
            Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Yellow;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(5))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Blood);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 60);
            target.AddBuff(ModContent.BuffType<BurningBlood>(), 60);
            SwordLifesteal.Heal(player, target, 1, 6, 0.5f);
        }
    }

    /// <summary>
    /// Wiki: Terra Edge.txt — beam at 75% of the damage (Ichor 0.75 s); the sword restores 2 to 3 HP and inflicts Ichor 1.5 s.
    /// </summary>
    public class TerraEdge : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 58;
            Item.scale = 1.5f;
            Item.damage = 112;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.knockBack = 6.25f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Projectiles.Melee.TerraEdgeBeam>();
            Item.shootSpeed = 12f;
            Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Yellow;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) =>
            damage = (int)(damage * 0.75f);

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(5))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.TerraBlade);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 90);
            SwordLifesteal.Heal(player, target, 2, 3, 1f);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    /// <summary>True Bloody Edge yellow blade: pierces 2 enemies, Ichor and Burning Blood 1 s.</summary>
    public class BloodyBlade : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 48;
            Projectile.aiStyle = ProjAIStyleID.Sickle;
            AIType = ProjectileID.DeathSickle;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
        }

        public override void AI() =>
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.3f / 255f, (255 - Projectile.alpha) * 0.3f / 255f, 0f);

        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.timeLeft < 85)
            {
                byte b = (byte)(Projectile.timeLeft * 3);
                return new Color(b, b, b, (byte)(100f * b / 255f));
            }
            return new Color(255, 255, 255, 100);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 9;
            target.AddBuff(ModContent.BuffType<BurningBlood>(), 60);
            target.AddBuff(BuffID.Ichor, 60);
        }
    }

    /// <summary>Terra Edge beam: Ichor 0.75 s, pierces 2 enemies.</summary>
    public class TerraEdgeBeam : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            AIType = ProjectileID.TerraBeam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 600;
        }

        public override void AI() => Lighting.AddLight(Projectile.Center, 0f, (255 - Projectile.alpha) * 1.3f / 255f, 0f);

        public override Color? GetAlpha(Color lightColor) => new Color(0, 200, 0, 0);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Ichor, 45);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 4; i < 31; i++)
            {
                Vector2 back = Projectile.oldVelocity * (30f / i);
                int d = Dust.NewDust(Projectile.oldPosition - back, 8, 8, DustID.TerraBlade, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.8f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 0.5f;
                d = Dust.NewDust(Projectile.oldPosition - back, 8, 8, DustID.TerraBlade, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.4f);
                Main.dust[d].velocity *= 0.05f;
            }
        }
    }
}

namespace CalamityFandom.Content.Legacy.Items.Weapons.Typeless
{
    /// <summary>
    /// Magnum and Lightning Hawk (pages): classless weapons that fire Magnum Rounds (fast bullet, does not pierce,
    /// +1.33% of the target's max HP); once a boss has appeared, only 3 shots until it is defeated; fixed critical
    /// hits, with no bonus from coverings or modifiers. [technique] Calamity's counter (timesUsed) and the
    /// Magnum's sound no longer exist: counter rebuilt here, the game's revolver sound.
    /// </summary>
    public abstract class FiniteUseGun : ModItem
    {
        public const int UsesPerBoss = 3;
        protected abstract int Crit { get; }
        public int TimesUsed;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.Default;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 8f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item41;
            Item.shootSpeed = 12f;
            Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.MagnumRound>();
            Item.useAmmo = ModContent.ItemType<Ammo.MagnumRounds>();
        }

        public override void ModifyWeaponCrit(Player player, ref float crit) => crit = Crit;

        public override bool CanUseItem(Player player) => !CalamityPlayer.areThereAnyDamnBosses || TimesUsed < UsesPerBoss;

        public override void UpdateInventory(Player player)
        {
            if (!CalamityPlayer.areThereAnyDamnBosses)
                TimesUsed = 0;
        }

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (CalamityPlayer.areThereAnyDamnBosses)
            {
                // Every copy of the same pistol in the inventory counts (no workaround by switching weapons)
                foreach (Item item in player.inventory)
                    if (item.type == Type && item.ModItem is FiniteUseGun gun)
                        gun.TimesUsed++;
            }
            return true;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-5f, 0f);
    }

    /// <summary>Wiki: Magnum.txt</summary>
    public class Magnum : FiniteUseGun
    {
        protected override int Crit => 46;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 52;
            Item.height = 28;
            Item.damage = 80;
            Item.useTime = Item.useAnimation = 25;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Green;
        }
    }

    /// <summary>Wiki: Lightning Hawk.txt</summary>
    public class LightningHawk : FiniteUseGun
    {
        protected override int Crit => 56;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 50;
            Item.height = 28;
            Item.damage = 400;
            Item.useTime = Item.useAnimation = 21;
            Item.value = Item.sellPrice(gold: 9, silver: 60);
            Item.rare = ItemRarityID.LightPurple;
        }
    }

    /// <summary>
    /// Wiki: Magnum Rounds.txt — ammo for the Magnum and the Lightning Hawk (stack of 12), sold by the Arms Dealer when
    /// the player has one of the two pistols in their inventory (or the Elephant Killer in Full Fandom, batch 167: it only
    /// fires them in Full Fandom).
    /// </summary>
    public class MagnumRoundsShop : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType != NPCID.ArmsDealer)
                return;
            var hasGun = new Condition("Mods.CalamityFandom.Conditions.HasMagnum",
                () => Main.LocalPlayer.HasItem(ModContent.ItemType<Magnum>()) || Main.LocalPlayer.HasItem(ModContent.ItemType<LightningHawk>())
                    || Common.Config.FandomMode.IsFull && Main.LocalPlayer.HasItem(ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ElephantKiller>()));
            shop.Add<Ammo.MagnumRounds>(hasGun);
        }
    }
}

namespace CalamityFandom.Content.Legacy.Items.Ammo
{
    /// <summary>Wiki: Magnum Rounds.txt</summary>
    public class MagnumRounds : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = Item.height = 18;
            Item.damage = 80;
            Item.knockBack = 8f;
            Item.maxStack = 12;
            Item.consumable = true;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.Yellow;
            Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.MagnumRound>();
            Item.shootSpeed = 12f;
            Item.ammo = Type;
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Typeless
{
    /// <summary>Magnum Rounds bullet: like a High Velocity Bullet, does not pierce, +1.33% of the target's max HP.</summary>
    public class MagnumRound : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 10;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.BulletHighVelocity;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.FlatBonusDamage += target.lifeMax / 75;
    }
}

namespace CalamityFandom.Content.Legacy.Items.Accessories
{
    /// <summary>
    /// Wiki: Plague Hive.txt — every attack inflicts Plague and spawns Plague Seekers (effect of
    /// Calamity's Alchemical Decanter, alchFlask); bees come out when hit (Hive Pack: stronger
    /// bees); Plague aura about 40 blocks in diameter. [choix] The aura's "20 damage per tick": read as
    /// Plague's damage (the aura inflicts it every half second); Plague immunity from the 2022 code kept.
    /// </summary>
    public class PlagueHive : ModItem
    {
        public const float AuraRadius = 20f * 16f;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        /// <summary>
        /// Calamity++: tooltip that describes the whole effect (aura, immunity, strong bees); Full Fandom: the page's
        /// (feedback of 30/11).
        /// </summary>
        public override void ModifyTooltips(System.Collections.Generic.List<TooltipLine> tooltips)
        {
            if (FandomMode.IsFull)
                return;
            int first = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            if (first < 0)
                return;
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            string[] lines = this.GetLocalization("PlusTooltip").Value.Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(first + i, new TooltipLine(Mod, "PlusTooltip" + i, lines[i]));
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 48;
            Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Cyan;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.Calamity().alchFlask = true;
            player.strongBees = true;
            player.honeyCombItem = Item;
            player.buffImmune[ModContent.BuffType<Plague>()] = true;
            if (player.whoAmI != Main.myPlayer || Main.GameUpdateCount % 30 != 0)
                return;
            foreach (var npc in Main.ActiveNPCs)
                if (!npc.friendly && !npc.dontTakeDamage && npc.Distance(player.Center) < AuraRadius)
                    npc.AddBuff(ModContent.BuffType<Plague>(), 60);
        }
    }
}
