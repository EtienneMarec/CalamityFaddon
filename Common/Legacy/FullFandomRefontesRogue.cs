using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using CalamityMod;
using CalamityMod.Items.Weapons.Rogue;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Rogue (Spy) weapons that Calamity remade after 2.0.1.005: same rule as <see cref="FullFandomRefontes"/> (Full
    /// Fandom only, behavior of 2.0.1.005 that the page describes; Calamity++ keeps the current weapon; stats:
    /// WikiStats). Projectiles in Content/Legacy/Projectiles/Rogue/LegacyRogueRefontes1205.cs. Stealth strikes
    /// stay handled by Calamity (consumption); we only replace the multipliers of the current weapon
    /// (RogueWeapon.ModifyShootStats) with those of 2.0.1.005. Page tooltip.
    /// Batch of 05/12 (151):
    /// - Wiki: Glaive.txt — boomerang stackable to 3 (as many throws in flight as copies); stealth strike 80%
    ///   faster that pierces everything.
    /// - Wiki: Blazing Star.txt — boomerang stackable to 4; stealth strike: all the stars of the stack at once, 155%
    ///   damage, pierce everything.
    /// - Wiki: Toxicant Twister.txt — a single slow boomerang that targets an enemy after a while (a third of the damage before);
    ///   stealth strike 135%: targets faster and drops sand.
    /// Batch of 05/12 (152):
    /// - Wiki: Star of Destruction.txt — a big slow mine that goes through blocks and bursts into homing bolts,
    ///   one per enemy hit (up to 16); stealth strike: always 16 bolts.
    /// - Wiki: Molten Amputator.txt — boomerang scythe that drops lava globs on the enemies hit; stealth strike:
    ///   globs in flight and more on impact. The right click (Calamity's "focus") is disabled.
    /// Batch of 05/12 (153):
    /// - Wiki: Spear of Destiny.txt — three spears (−7°, 0°, +7°): the two outer ones home in on enemies, the center one
    ///   is an Ichor Spear; stealth strike: all three home in, go through blocks and two more enemies.
    /// - Wiki: Exorcism.txt — falling cross, stronger and stronger, that explodes into lightning (stronger near the center); stealth
    ///   strike (115%): charged from the start, stars fall from the sky.
    /// - Wiki: Cinquedea.txt — falling dagger, pierces one enemy; stealth strike: homes in on enemies after hitting one.
    /// Batch of 05/12 (154):
    /// - Wiki: Meteor Fist.txt — fist that explodes; stealth strike: ricochets from enemy to enemy up to 4 times.
    /// - Wiki: Deep Wounder.txt — hatchet (Armor Crunch, Marked for Death); stealth strike 50% faster with a water
    ///   trail, Crush Depth on top.
    /// Batch of 05/12 (155):
    /// - Wiki: Cranium Smasher.txt — rolling disks (pierce 4 enemies), one in 5 explosive; stealth strike (175%):
    ///   disk that explodes on each enemy, pierces 9 and explodes on blocks.
    /// - Wiki: Contaminated Bile.txt — flask that bursts into a bile explosion (75%); stealth strike: bigger
    ///   and longer explosion.
    /// Batch of 05/12 (156):
    /// - Wiki: Scourge of the Desert.txt — javelin that speeds up; stealth strike: pierces 19 enemies, +20% per enemy hit.
    /// - Wiki: Stormfront Razor.txt — dagger that leaves sparks; faster stealth strike, many more sparks.
    /// Batch of 06/12 (157):
    /// - Wiki: Brackish Flask.txt — (Whitewater in Calamity) flask that bursts into brackish water (8 jets and clouds at 50%,
    ///   Venom + Poisoned 5 s); stealth strike (85%): an Atlantis spear springs upwards (Venom + Poisoned 10 s).
    /// - Wiki: Duststorm in a Bottle.txt — bottle that bursts into dust clouds; stealth strike: twice as many
    ///   clouds, longer lasting. The current weapon (held to charge, without ordinary stealth) is disabled.
    /// Batch of 06/12 (158):
    /// - Wiki: Slick Cane.txt — (Walking Cane in Calamity) swept cane that drops coins on each hit; stealth
    ///   strike: 1 chance in 15 to add 1 to 3 gold. Without the Walking Cane's speed bonus.
    /// Batch of 06/12 (159):
    /// - Wiki: Equanimity.txt — fast returning disk (Confused): light shards on the enemies hit on the way out,
    ///   homing shadow shards on the way back; stealth strike: both kinds each time.
    /// Batch of 06/12 (160):
    /// - Wiki: Profaned Partisan.txt — spear that pierces 5 enemies and explodes (Holy Flames 3 s); stealth strike: small
    ///   Profaned Spears that come along, bounce then home in on enemies.
    /// Batch of 06/12 (161):
    /// - Wiki: Shard of Antumbra.txt — consumable javelins (stack of 9999) that pierce everything while losing half their
    ///   damage per enemy, recovered one time in two; stealth strike (150%): homing stars.
    /// Batch of 06/12 (162):
    /// - Wiki: Sealed Singularity.txt — flask that shatters into a black hole (5 s) that pulls enemies, and 3 shards; stealth
    ///   strike (72%): 8 s black hole that pulls from farther and harder. The current weapon (held to charge) is
    ///   disabled like the Duststorm in a Bottle.
    /// Batch of 06/12 (163):
    /// - Wiki: Phantasmal Ruin.txt — phantom spear that leaves lost souls (25%, stop on blocks) and bursts into
    ///   phantasmal spirits (10%); stealth strike (122%): homing clones of the spear instead of the souls.
    /// Batch of 06/12 (164):
    /// - Wiki: Supernova.txt — bomb that falls and explodes in a large explosion, 3 or 4 spikes (60%) and 6 homing
    ///   energies (50%), Exo debuffs; stealth strike (108%): energies all along the flight. The current weapon (held to
    ///   charge, right click) is disabled.
    /// Batch of 06/12 (165):
    /// - Wiki: Eclipse_s Fall.txt — javelin that pierces everything and drops 3 to 5 small spears on each hit; stealth
    ///   strike: sticks 10 s in the enemy and drops spears continuously.
    /// Batch of 06/12 (166):
    /// - Wiki: Dynamic Pursuer.txt — fast disk that comes back while speeding up and throws lightning bolts (25%, small area
    ///   of effect); stealth strike (15% damage, 120% speed): ricochets 4 times, plasma explosion, lasers on the way back.
    /// </summary>
    public class FullFandomRefontesRogue : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<Glaive>() || entity.type == ModContent.ItemType<BlazingStar>()
            || entity.type == ModContent.ItemType<ToxicantTwister>() || entity.type == ModContent.ItemType<StarofDestruction>()
            || entity.type == ModContent.ItemType<MoltenAmputator>() || entity.type == ModContent.ItemType<SpearofDestiny>()
            || entity.type == ModContent.ItemType<Exorcism>() || entity.type == ModContent.ItemType<Cinquedea>()
            || entity.type == ModContent.ItemType<MeteorFist>() || entity.type == ModContent.ItemType<DeepWounder>()
            || entity.type == ModContent.ItemType<CraniumSmasher>() || entity.type == ModContent.ItemType<ContaminatedBile>()
            || entity.type == ModContent.ItemType<ScourgeoftheDesert>() || entity.type == ModContent.ItemType<StormfrontRazor>()
            || entity.type == ModContent.ItemType<Whitewater>() || entity.type == ModContent.ItemType<DuststormInABottle>()
            || entity.type == ModContent.ItemType<WalkingCane>() || entity.type == ModContent.ItemType<Equanimity>()
            || entity.type == ModContent.ItemType<ProfanedPartisan>() || entity.type == ModContent.ItemType<ShardofAntumbra>()
            || entity.type == ModContent.ItemType<SealedSingularity>() || entity.type == ModContent.ItemType<PhantasmalRuin>() || entity.type == ModContent.ItemType<Supernova>() || entity.type == ModContent.ItemType<EclipsesFall>() || entity.type == ModContent.ItemType<DynamicPursuer>());

        /// <summary>Stealth multipliers of 2.0.1.005 (damage, speed).</summary>
        private static (float damage, float velocity) OldStealth(int type)
        {
            if (type == ModContent.ItemType<Glaive>())
                return (1f, 1.8f);
            if (type == ModContent.ItemType<BlazingStar>())
                return (1.55f, 1f);
            if (type == ModContent.ItemType<ToxicantTwister>())
                return (1.35f, 1f);
            if (type == ModContent.ItemType<StarofDestruction>())
                return (0.8f, 1f);
            if (type == ModContent.ItemType<MoltenAmputator>())
                return (1.07f, 1f);
            if (type == ModContent.ItemType<Exorcism>())
                return (1.15f, 1f);
            if (type == ModContent.ItemType<DeepWounder>())
                return (1f, 1.5f);
            if (type == ModContent.ItemType<CraniumSmasher>())
                return (1.75f, 1f);
            if (type == ModContent.ItemType<StormfrontRazor>())
                return (1.1f, 1.6f);
            if (type == ModContent.ItemType<Whitewater>())
                return (0.85f, 1f);
            if (type == ModContent.ItemType<ShardofAntumbra>())
                return (1.5f, 1f);
            if (type == ModContent.ItemType<SealedSingularity>())
                return (0.72f, 1f);
            if (type == ModContent.ItemType<PhantasmalRuin>())
                return (1.22f, 1f);
            if (type == ModContent.ItemType<Supernova>())
                return (1.08f, 1f);
            if (type == ModContent.ItemType<DynamicPursuer>())
                return (0.15f, 1.2f);
            return (1f, 1f);
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<Glaive>())
            {
                item.maxStack = 3;
                item.shoot = ModContent.ProjectileType<LegacyGlaive>();
            }
            else if (item.type == ModContent.ItemType<BlazingStar>())
            {
                item.maxStack = 4;
                item.shoot = ModContent.ProjectileType<LegacyBlazingStar>();
            }
            else if (item.type == ModContent.ItemType<ToxicantTwister>())
                item.shoot = ModContent.ProjectileType<LegacyToxicantTwister>();
            else if (item.type == ModContent.ItemType<StarofDestruction>())
                item.shoot = ModContent.ProjectileType<LegacyDestructionStar>();
            else if (item.type == ModContent.ItemType<MoltenAmputator>())
            {
                item.shoot = ModContent.ProjectileType<LegacyMoltenAmputator>();
                item.UseSound = Terraria.ID.SoundID.Item1;
            }
            else if (item.type == ModContent.ItemType<SpearofDestiny>())
            {
                item.shoot = ModContent.ProjectileType<LegacySpearofDestiny>();
                item.UseSound = Terraria.ID.SoundID.Item1;
            }
            else if (item.type == ModContent.ItemType<Exorcism>())
            {
                item.shoot = ModContent.ProjectileType<LegacyExorcism>();
                item.UseSound = Terraria.ID.SoundID.Item1;
            }
            else if (item.type == ModContent.ItemType<Cinquedea>())
                item.shoot = ModContent.ProjectileType<LegacyCinquedea>();
            else if (item.type == ModContent.ItemType<MeteorFist>())
                item.shoot = ModContent.ProjectileType<LegacyMeteorFist>();
            else if (item.type == ModContent.ItemType<DeepWounder>())
                item.shoot = ModContent.ProjectileType<LegacyDeepWounder>();
            else if (item.type == ModContent.ItemType<CraniumSmasher>())
                item.shoot = ModContent.ProjectileType<LegacyCraniumDisk>();
            else if (item.type == ModContent.ItemType<ContaminatedBile>())
                item.shoot = ModContent.ProjectileType<LegacyContaminatedBile>();
            else if (item.type == ModContent.ItemType<ScourgeoftheDesert>())
                item.shoot = ModContent.ProjectileType<LegacyScourgeoftheDesert>();
            else if (item.type == ModContent.ItemType<StormfrontRazor>())
                item.shoot = ModContent.ProjectileType<LegacyStormfrontRazor>();
            else if (item.type == ModContent.ItemType<Whitewater>())
            {
                item.shoot = ModContent.ProjectileType<LegacyBrackishFlask>();
                item.UseSound = Terraria.ID.SoundID.Item106;
            }
            else if (item.type == ModContent.ItemType<DuststormInABottle>())
            {
                item.shoot = ModContent.ProjectileType<LegacyDuststormBottle>();
                item.channel = false;
            }
            else if (item.type == ModContent.ItemType<WalkingCane>())
            {
                item.shoot = ModContent.ProjectileType<LegacySlickCane>();
                item.useStyle = Terraria.ID.ItemUseStyleID.Swing;
                item.shootSpeed = 22f;
            }
            else if (item.type == ModContent.ItemType<Equanimity>())
                item.shoot = ModContent.ProjectileType<LegacyEquanimity>();
            else if (item.type == ModContent.ItemType<ProfanedPartisan>())
                item.shoot = ModContent.ProjectileType<LegacyProfanedPartisan>();
            else if (item.type == ModContent.ItemType<ShardofAntumbra>())
            {
                item.shoot = ModContent.ProjectileType<LegacyAntumbraShard>();
                item.consumable = true;
                item.maxStack = 9999;
            }
            else if (item.type == ModContent.ItemType<SealedSingularity>())
            {
                item.shoot = ModContent.ProjectileType<LegacySealedSingularity>();
                item.channel = false;
                item.UseSound = Terraria.ID.SoundID.Item106;
            }
            else if (item.type == ModContent.ItemType<PhantasmalRuin>())
                item.shoot = ModContent.ProjectileType<LegacyPhantasmalRuin>();
            else if (item.type == ModContent.ItemType<Supernova>())
            {
                item.shoot = ModContent.ProjectileType<LegacySupernovaBomb>();
                item.channel = false;
                item.UseSound = Terraria.ID.SoundID.Item15;
            }
            else if (item.type == ModContent.ItemType<EclipsesFall>())
                item.shoot = ModContent.ProjectileType<LegacyEclipsesFall>();
            else if (item.type == ModContent.ItemType<DynamicPursuer>())
                item.shoot = ModContent.ProjectileType<LegacyDynamicPursuer>();
        }

        // As many boomerangs in flight as copies in the stack; Supernova: no right click (charge of the current weapon)
        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<Supernova>())
                return player.altFunctionUse != 2;
            return item.type != ModContent.ItemType<Glaive>() && item.type != ModContent.ItemType<BlazingStar>()
                || player.ownedProjectileCounts[item.shoot] < item.stack;
        }

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (item.ModItem is not RogueWeapon rogue || !player.Calamity().StealthStrikeAvailable())
                return;
            var (oldDamage, oldVelocity) = OldStealth(item.type);
            if (rogue.StealthDamageMultiplier > 0f)
                damage = (int)(damage / rogue.StealthDamageMultiplier * oldDamage);
            if (rogue.StealthVelocityMultiplier > 0f)
                velocity = velocity / rogue.StealthVelocityMultiplier * oldVelocity;
            if (rogue.StealthKnockbackMultiplier > 0f)
                knockback /= rogue.StealthKnockbackMultiplier;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            if (item.type == ModContent.ItemType<BlazingStar>() && stealth && item.stack > 1)
            {
                // All the stars of the stack, in a ±8° fan
                for (int i = 0; i < item.stack; i++)
                {
                    Vector2 spread = velocity.RotatedBy(MathHelper.Lerp(-MathHelper.ToRadians(8f), MathHelper.ToRadians(8f), i / (float)(item.stack - 1)));
                    Projectile.NewProjectileDirect(source, position, spread, item.shoot, damage, knockback, player.whoAmI).Calamity().stealthStrike = true;
                }
                return false;
            }
            if (item.type == ModContent.ItemType<SpearofDestiny>())
            {
                // Three spears; the center one is an Ichor Spear, except in a stealth strike
                for (int angle = -7; angle <= 7; angle += 7)
                {
                    int spear = angle != 0 || stealth ? item.shoot : ModContent.ProjectileType<LegacyIchorSpear>();
                    Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(MathHelper.ToRadians(angle)), spear, damage, knockback, player.whoAmI)
                        .Calamity().stealthStrike = stealth;
                }
                return false;
            }
            // Exorcism: ai[0] = charge (1, or 2 in a stealth strike), ai[1] = base damage; Cinquedea: ai[1] = 1 in a stealth strike
            float ai0 = 0f, ai1 = 0f;
            if (item.type == ModContent.ItemType<Exorcism>())
            {
                ai0 = stealth ? 2f : 1f;
                ai1 = damage;
            }
            else if (item.type == ModContent.ItemType<Cinquedea>() && stealth)
                ai1 = 1f;
            else if (item.type == ModContent.ItemType<MeteorFist>() && stealth)
                ai1 = 4f;
            else if (item.type == ModContent.ItemType<StormfrontRazor>())
                ai1 = stealth ? 10f : 1f;
            else if (item.type == ModContent.ItemType<WalkingCane>())
                ai0 = Main.rand.NextFloat() * item.shootSpeed * 0.75f * player.direction; // sweep amplitude
            int shoot = item.shoot;
            if (item.type == ModContent.ItemType<CraniumSmasher>())
            {
                // Stealth strike: stealth disk; otherwise one explosive disk in 5, at 125% damage
                if (stealth)
                    shoot = ModContent.ProjectileType<LegacyCraniumStealth>();
                else if (Main.rand.NextBool(5))
                {
                    shoot = ModContent.ProjectileType<LegacyCraniumExplosive>();
                    damage = (int)(damage * 1.25f);
                }
            }
            else if (item.type == ModContent.ItemType<EclipsesFall>() && stealth)
                shoot = ModContent.ProjectileType<LegacyEclipsesStealth>();
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, shoot, damage, knockback, player.whoAmI, ai0, ai1);
            proj.Calamity().stealthStrike = stealth;
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            if (!Language.Exists(key))
                return;
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }

    /// <summary>
    /// Molten Amputator in Full Fandom: the current weapon's right click ("focus", which consumes stealth) does not exist
    /// in 2.0.1.005; the right click read by Calamity (PreUpdate) is cleared before the item is used (HoldItem).
    /// Duststorm in a Bottle, Sealed Singularity, Supernova: the current weapon resets stealth (HoldItem) as long as its
    /// held projectile does not exist; we count one projectile for that test (the count is redone on each player update).
    /// Slick Cane: no speed bonus (Calamity's +20% when the Walking Cane is held, removed after it).
    /// </summary>
    public class FullFandomRefontesRoguePlayer : ModPlayer
    {
        public override void PostUpdateMiscEffects()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<WalkingCane>())
                Player.moveSpeed -= WalkingCane.MoveSpeedBoost;
        }

        public override bool PreItemCheck()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<MoltenAmputator>())
                Player.Calamity().mouseRight = false;
            if (FandomMode.IsFull && (Player.HeldItem.type == ModContent.ItemType<DuststormInABottle>() || Player.HeldItem.type == ModContent.ItemType<SealedSingularity>()
                || Player.HeldItem.type == ModContent.ItemType<Supernova>()))
            {
                int shoot = Player.HeldItem.shoot;
                Player.ownedProjectileCounts[shoot] = System.Math.Max(1, Player.ownedProjectileCounts[shoot]);
            }
            return true;
        }
    }

    /// <summary>
    /// Wiki: Elephant Killer.txt — (batch of 06/12, 167) in Full Fandom, the Elephant Killer of 2.0.1.005: classless pistol
    /// of the Magnum family (<see cref="Content.Legacy.Items.Weapons.Typeless.FiniteUseGun"/>) that fires Magnum Rounds,
    /// only 3 shots per boss fight, fixed critical hits (66%). Calamity made it a thrown Rogue weapon (right
    /// click to shoot): in Full Fandom, Calamity's item is transformed (class, ammo, shot, page tooltip);
    /// Calamity++ keeps the current weapon. Stats: WikiStats ({{mode}} of the page).
    /// </summary>
    public class FullFandomElephantKiller : GlobalItem
    {
        public int TimesUsed;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && entity.type == ModContent.ItemType<ElephantKiller>();

        public override void SetDefaults(Item item)
        {
            item.DamageType = DamageClass.Default;
            item.useStyle = Terraria.ID.ItemUseStyleID.Shoot;
            item.noUseGraphic = false;
            item.noMelee = true;
            item.autoReuse = true;
            item.UseSound = Terraria.ID.SoundID.Item41;
            // The real shot is the ammo's (MagnumRound); Item.shoot is only used for the current weapon's test
            // (CanUseItem: no Item.shoot projectile of the player in flight), hence an ordinary bullet that it never fires.
            item.shoot = Terraria.ID.ProjectileID.Bullet;
            item.useAmmo = ModContent.ItemType<Content.Legacy.Items.Ammo.MagnumRounds>();
        }

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit) => crit = 66f;

        // No right click (shot of the current weapon); 3 shots per boss fight
        public override bool CanUseItem(Item item, Player player) =>
            player.altFunctionUse != 2 && (!CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses || TimesUsed < Content.Legacy.Items.Weapons.Typeless.FiniteUseGun.UsesPerBoss);

        public override void UpdateInventory(Item item, Player player)
        {
            if (!CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses)
                TimesUsed = 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses)
            {
                foreach (Item other in player.inventory)
                    if (other.type == item.type && other.TryGetGlobalItem(out FullFandomElephantKiller gun))
                        gun.TimesUsed++;
            }
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override Vector2? HoldoutOffset(int type) => new Vector2(-5f, 0f);

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue("Mods.CalamityFandom.FullFandomRefontes.ElephantKiller.Tooltip").Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }
}
