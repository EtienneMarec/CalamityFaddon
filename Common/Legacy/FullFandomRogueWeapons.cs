// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Projectiles.Rogue;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Spy weapons that fire like on their page (version of 2022) in Full Fandom: one class per weapon, see <see cref="OldWeapon{T}"/>.
    /// Projectiles: Content/Legacy/Projectiles/Rogue/LegacyRogue1224.cs. Tooltips: tools/gen_tooltips.py.
    /// - Wiki: Adamantite Throwing Axe.txt, Ballistic Poison Bomb.txt, Bloodsoaked Crasher.txt, Burning Strife.txt, Cosmic Kunai.txt
    /// - Wiki: Cursed Dagger.txt, Fantasy Talisman.txt, Fishbone Boomerang.txt, Frostcrush Valari.txt, Frosty Flare.txt, Gel Dart.txt
    /// - Wiki: Gilded Dagger.txt, Gleaming Dagger.txt, God_s Paranoia.txt, Hardened Honeycomb.txt, Heavenfallen Stardisk.txt
    /// - Wiki: Ice Star.txt, Ichor Spear.txt, Infernal Kris.txt, Iron Francisca.txt, Lead Tomahawk.txt, Kylie.txt, Leviathan Teeth.txt
    /// - Wiki: Lionfish.txt, Refraction Rotor.txt, Scourge of the Seas.txt, Shinobi Blade.txt, Snap Clam.txt, Spear of Paleolith.txt
    /// - Wiki: Terror Talons.txt, Urchin Stinger.txt
    /// </summary>
    public class FullFandomRogueWeapons
    {
        private class AdamantiteThrowingAxeOld : OldWeapon<AdamantiteThrowingAxe>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAdamantiteThrowingAxeProjectile>();
            }

            protected override float StealthDamage => 1f / 1.2f;

            protected override float StealthSpeed => 1f / 1.3f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                        Main.projectile[stealth].usesLocalNPCImmunity = true;
                    }
                    return false;
                }
                return true;
            }
        }

        private class BallisticPoisonBombOld : OldWeapon<BallisticPoisonBomb>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBallisticPoisonBombProj>();
            }

            protected override float StealthDamage => 0.3333f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int spread = 5;
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 perturbedspeed = new Vector2(velocity.X + Main.rand.Next(-3,4), velocity.Y + Main.rand.Next(-3,4)).RotatedBy(MathHelper.ToRadians(spread));
                        int proj = Projectile.NewProjectile(source, position, perturbedspeed, type, damage, knockback, player.whoAmI);
                        if (proj.WithinBounds(Main.maxProjectiles))
                            Main.projectile[proj].Calamity().stealthStrike = true;
                        spread -= Main.rand.Next(2,6);
                    }
                    return false;
                }
                return true;
            }
        }

        private class BloodsoakedCrasherOld : OldWeapon<BloodsoakedCrasher>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBloodsoakedCrashax>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int proj = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                if (proj.WithinBounds(Main.maxProjectiles))
                    Main.projectile[proj].Calamity().stealthStrike = player.Calamity().StealthStrikeAvailable();
                return false;
            }
        }

        private class BurningStrifeOld : OldWeapon<BurningStrife>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBurningStrifeProj>();
            }

            protected override float StealthDamage => 1.3f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int proj = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                if (player.Calamity().StealthStrikeAvailable() && proj.WithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[proj].Calamity().stealthStrike = true;
                    Main.projectile[proj].penetrate = 5;
                }
                return false;
            }
        }

        private class CosmicKunaiOld : OldWeapon<CosmicKunai>
        {
            private static int counter = 0;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCosmicKunaiProj>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                if (player.Calamity().StealthStrikeAvailable() && player.ownedProjectileCounts[ModContent.ProjectileType<LegacyCosmicScythe>()] < 10 && counter == 0 && stealth.WithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[stealth].Calamity().stealthStrike = true;
                    Main.projectile[stealth].damage = (int)(damage * 3.21f);
                    SoundEngine.PlaySound(SoundID.Item73, player.position);
                    for (float i = 0; i < 5; i++)
                    {
                        float angle = MathHelper.TwoPi / 5f * i;
                        Projectile.NewProjectile(source, player.Center, angle.ToRotationVector2() * 8f, ModContent.ProjectileType<LegacyCosmicScythe>(), (int)(damage * 2.568f / 1.25f), knockback, player.whoAmI, angle, 0f);
                    }
                }

                counter++;
                if (counter >= item.useAnimation / item.useTime)
                    counter = 0;
                return false;
            }
        }

        private class CursedDaggerOld : OldWeapon<CursedDagger>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCursedDaggerProj>();
                item.shootSpeed = 12f;
                item.UseSound = SoundID.Item1;
            }

            protected override float StealthDamage => 1f / 0.75f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                        Main.projectile[stealth].usesLocalNPCImmunity = true;
                    }
                    return false;
                }
                return true;
            }
        }

        private class FantasyTalismanOld : OldWeapon<FantasyTalisman>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFantasyTalismanProj>();
            }

            protected override float StealthDamage => 0.8f / 0.75f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyFantasyTalismanStealth>(), damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class FishboneBoomerangOld : OldWeapon<FishboneBoomerang>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFishboneBoomerangProjectile>();
            }

            public override bool CanUseItem(Item item, Player player)
            {
                return !Main.projectile.Any(n => n.active && n.owner == player.whoAmI && n.type == ModContent.ProjectileType<LegacyFishboneBoomerangProjectile>());
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int proj = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                if (proj.WithinBounds(Main.maxProjectiles))
                    Main.projectile[proj].Calamity().stealthStrike = player.Calamity().StealthStrikeAvailable();
                return false;
            }
        }

        private class FrostcrushValariOld : OldWeapon<FrostcrushValari>
        {
            public static float Speed = 15f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyValariBoomerang>();
            }

            protected override float StealthDamage => 0.3667f;

            protected override float StealthKnockback => 0.3333f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                CalamityPlayer modPlayer = Main.player[Main.myPlayer].Calamity();
                //If stealth is full, shoot a spread of 3 boomerangs with reduced range and 6 to 10 icicles
                if (modPlayer.StealthStrikeAvailable())
                {
                    int spread = 10;
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 perturbedspeed = velocity.RotatedBy(MathHelper.ToRadians(spread));
                        int proj = Projectile.NewProjectile(source, position, perturbedspeed, type, damage, knockback, player.whoAmI, 0f, 1f);
                        if (proj.WithinBounds(Main.maxProjectiles))
                            Main.projectile[proj].Calamity().stealthStrike = true;
                        spread -= 10;
                    }
                    int spread2 = 3;
                    int icicleAmt = Main.rand.Next(6,11);
                    for (int i = 0; i < icicleAmt; i++)
                    {
                        Vector2 perturbedspeed = new Vector2(velocity.X + Main.rand.Next(-3,4), velocity.Y + Main.rand.Next(-3,4)).RotatedBy(MathHelper.ToRadians(spread2));
                        Projectile.NewProjectile(source, position, perturbedspeed, (Main.rand.NextBool(2) ? ModContent.ProjectileType<LegacyValaricicle>() : ModContent.ProjectileType<LegacyValaricicle2>()), (int)(damage * 1.2f), 0f, player.whoAmI, 0f, 0f);
                        spread2 -= Main.rand.Next(1,4);
                    }
                    return false;
                }
                return true;
            }
        }

        private class FrostyFlareOld : OldWeapon<FrostyFlare>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFrostyFlareProj>();
            }

            protected override float StealthDamage => 0.9f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int flare = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyFrostyFlareStealth>(), damage, knockback, player.whoAmI);
                    if (flare.WithinBounds(Main.maxProjectiles))
                        Main.projectile[flare].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class GelDartOld : OldWeapon<GelDart>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyGelDartProjectile>();
            }

            protected override float StealthDamage => 1f / 1.5f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                        Main.projectile[stealth].usesLocalNPCImmunity = true;
                        Main.projectile[stealth].penetrate = 6;
                        Main.projectile[stealth].aiStyle = -1;
                    }
                    return false;
                }
                return true;
            }
        }

        private class GildedDaggerOld : OldWeapon<GildedDagger>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyGildedDaggerProj>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI, 0f, 1f);
                    if (p.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].Calamity().stealthStrike = true;
                        Main.projectile[p].penetrate = 4;
                    }
                    return false;
                }
                return true;
            }
        }

        private class GleamingDaggerOld : OldWeapon<GleamingDagger>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyGleamingDaggerProj>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI, 0f, 1f);
                    if (p.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].Calamity().stealthStrike = true;
                        Main.projectile[p].penetrate = 4;
                    }
                    return false;
                }
                return true;
            }
        }

        private class GodsParanoiaOld : OldWeapon<GodsParanoia>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyGodsParanoiaProj>();
                item.shootSpeed = 5f;
                item.maxStack = 10;
            }

            protected override float StealthDamage => 1.345f / 0.85f;

            public override bool CanUseItem(Item item, Player player) => (player.ownedProjectileCounts[item.shoot] > 0 || player.altFunctionUse != 2)
                && (player.ownedProjectileCounts[item.shoot] < item.stack || player.altFunctionUse == 2);

            public override bool AltFunctionUse(Item item, Player player) => true;

            // Right click removes the balls
            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse == 2)
                {
                    foreach (Projectile ball in Main.ActiveProjectiles)
                        if (ball.owner == player.whoAmI && ball.type == item.shoot)
                            ball.Kill();
                    return false;
                }
                Projectile thrown = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
                thrown.Calamity().stealthStrike = player.Calamity().StealthStrikeAvailable();
                return false;
            }
        }

        private class HardenedHoneycombOld : OldWeapon<HardenedHoneycomb>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyHoneycomb>();
                item.shootSpeed = 10f;
            }

            protected override float StealthDamage => 1f / 0.8f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                        Main.projectile[stealth].penetrate = 3;
                    }
                    return false;
                }
                return true;
            }
        }

        private class HeavenfallenStardiskOld : OldWeapon<HeavenfallenStardisk>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyHeavenfallenStardiskBoomerang>();
            }

            protected override float StealthDamage => 1.25f / 1.2f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int proj = Projectile.NewProjectile(source, position.X, position.Y, 0f, -10f, type, damage, knockback, player.whoAmI);
                    if (proj.WithinBounds(Main.maxProjectiles))
                        Main.projectile[proj].Calamity().stealthStrike = true;
                }
                else
                {
                    Projectile.NewProjectile(source, position.X, position.Y, 0f, -10f, type, damage, knockback, player.whoAmI);
                }
                return false;
            }
        }

        private class IceStarOld : OldWeapon<IceStar>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyIceStarProjectile>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int proj = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (proj.WithinBounds(Main.maxProjectiles))
                        Main.projectile[proj].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class IchorSpearOld : OldWeapon<IchorSpear>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyIchorSpearProj>();
                item.shootSpeed = 20f;
                item.UseSound = SoundID.Item1;
            }

            protected override float StealthDamage => 1.6f / 0.5f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                        Main.projectile[stealth].usesLocalNPCImmunity = true;
                    }
                    return false;
                }
                return true;
            }
        }

        private class InfernalKrisOld : OldWeapon<InfernalKris>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyInfernalKrisProjectile>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI, 0f, 1f);
                    if (p.WithinBounds(Main.maxProjectiles))
                        Main.projectile[p].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class IronFranciscaOld : OldWeapon<IronFrancisca>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyIronFranciscaProj>();
            }

            protected override float StealthDamage => 1f / 3f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI, 0f, 1f);
                    if (p.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].Calamity().stealthStrike = true;
                        Main.projectile[p].penetrate = -1;
                    }
                    return false;
                }
                return true;
            }
        }

        private class LeadTomahawkOld : OldWeapon<LeadTomahawk>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyLeadTomahawkProj>();
            }

            protected override float StealthDamage => 1f / 3f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI, 0f, 1f);
                    if (p.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].Calamity().stealthStrike = true;
                        Main.projectile[p].penetrate = -1;
                    }
                    return false;
                }
                return true;
            }
        }

        private class KylieOld : OldWeapon<Kylie>
        {
            public static float Speed = 11f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyKylieBoomerang>();
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] < 3;

            protected override float StealthDamage => 0.3333f;

            protected override float StealthSpeed => 1.5f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                CalamityPlayer p = Main.player[Main.myPlayer].Calamity();
                //If stealth is full, shoot a spread of 3 boomerangs with reduced range
                if (p.StealthStrikeAvailable())
                {
                    int spread = 10;
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 perturbedspeed = velocity.RotatedBy(MathHelper.ToRadians(spread));
                        int proj = Projectile.NewProjectile(source, position, perturbedspeed, type, damage, knockback, player.whoAmI, 0f, 1f);
                        if (proj.WithinBounds(Main.maxProjectiles))
                            Main.projectile[proj].Calamity().stealthStrike = true;
                        spread -= 10;
                    }
                    return false;
                }
                return true;
            }
        }

        private class LeviathanTeethOld : OldWeapon<LeviathanTeeth>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyLeviathanTooth>();
                item.shootSpeed = 12f;
            }

            protected override float StealthDamage => 1.3f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                bool stealthStrike = false;
                int teethCount;
                if (player.Calamity().StealthStrikeAvailable())
                {
                    teethCount = 3;
                    stealthStrike = true;
                }
                else
                {
                    teethCount = Main.rand.Next(1, 4);
                }

                float spreadAngle = MathHelper.ToRadians(10);

                for (int i = 0; i < teethCount; i++)
                {
                    float offsetSpeedX = velocity.X + Main.rand.NextFloat(-4f, 4f);
                    float offsetSpeedY = velocity.Y + Main.rand.NextFloat(-4f, 4f);

                    if (stealthStrike)
                    {
                        int tooth = Projectile.NewProjectile(source, position.X, position.Y, offsetSpeedX * 1.5f, offsetSpeedY * 1.5f, type, damage, knockback * 10f, player.whoAmI);
                        if (tooth.WithinBounds(Main.maxProjectiles))
                        {
                            Main.projectile[tooth].Calamity().stealthStrike = true;
                            Main.projectile[tooth].localAI[2] = Main.rand.Next(3);
                        }
                    }
                    else
                    {
                        int tooth = Projectile.NewProjectile(source, position.X, position.Y, offsetSpeedX, offsetSpeedY, type, damage, knockback, player.whoAmI);
                        if (tooth.WithinBounds(Main.maxProjectiles))
                            Main.projectile[tooth].localAI[2] = Main.rand.Next(3);
                    }
                }
                return false;
            }
        }

        private class LionfishOld : OldWeapon<Lionfish>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyLionfishProj>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class RefractionRotorOld : OldWeapon<RefractionRotor>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyRefractionRotorProjectile>();
            }

            protected override float StealthDamage => 0.75f / 0.3f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int shuriken = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                if (player.Calamity().StealthStrikeAvailable() && Main.projectile.IndexInRange(shuriken))
                    Main.projectile[shuriken].Calamity().stealthStrike = true;
                return false;
            }
        }

        private class ScourgeoftheSeasOld : OldWeapon<ScourgeoftheSeas>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyScourgeoftheSeasProjectile>();
                item.shootSpeed = 8f;
            }

            protected override float StealthDamage => 1f / 1.55f;

            protected override float StealthSpeed => 1f / 1.2f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyScourgeoftheSeasProjectile>(), damage, knockback, player.whoAmI, 0f, 1f);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class ShinobiBladeOld : OldWeapon<ShinobiBlade>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyShinobiBladeProjectile>();
                item.shootSpeed = 20f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    float spreadAngle = MathHelper.ToRadians(7.5f);
                    Vector2 direction = velocity;
                    Vector2 baseDirection = direction.RotatedBy(-spreadAngle);

                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 currentDirection = baseDirection.RotatedBy(spreadAngle * i);

                        int p = Projectile.NewProjectile(source, position, currentDirection, type, damage, knockback, player.whoAmI);
                        if (p.WithinBounds(Main.maxProjectiles))
                            Main.projectile[p].Calamity().stealthStrike = true;
                    }
                    return false;
                }
                return true;
            }
        }

        private class SnapClamOld : OldWeapon<SnapClam>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySnapClamProj>();
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int spread = 3;
                    for (int i = 0; i < 5; i++)
                    {
                        Vector2 perturbedspeed = new Vector2(velocity.X + Main.rand.Next(-3,4), velocity.Y + Main.rand.Next(-3,4)).RotatedBy(MathHelper.ToRadians(spread));
                        int proj = Projectile.NewProjectile(source, position, perturbedspeed, ModContent.ProjectileType<LegacySnapClamStealth>(), Math.Max(damage / 5, 1), knockback / 5f, player.whoAmI);
                        if (proj.WithinBounds(Main.maxProjectiles))
                            Main.projectile[proj].Calamity().stealthStrike = true;
                        spread -= Main.rand.Next(1,3);
                    }
                    return false;
                }
                return true;
            }
        }

        private class SpearofPaleolithOld : OldWeapon<SpearofPaleolith>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySpearofPaleolithProj>();
                item.shootSpeed = 35f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable())
                {
                    int stabDevice = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                    if (stabDevice.WithinBounds(Main.maxProjectiles))
                        Main.projectile[stabDevice].Calamity().stealthStrike = true;
                    return false;
                }
                return true;
            }
        }

        private class TerrorTalonsOld : OldWeapon<TerrorTalons>
        {
            private static float sign = 1f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTalonSmallProj>();
                item.shootSpeed = 10.5f;
            }

            protected override float StealthDamage => 3.25f / 1.8f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.Calamity().StealthStrikeAvailable()) //setting the stealth strike
                {
                    int stealth = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyTalonLargeProj>(), damage, knockback, player.whoAmI);
                    if (stealth.WithinBounds(Main.maxProjectiles))
                        Main.projectile[stealth].Calamity().stealthStrike = true;
                }
                else
                {
                    // flip flop every standard projectile
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyTalonSmallProj>(), damage, knockback, player.whoAmI, 0f, sign);
                    sign = -sign;
                }
                return false;
            }
        }

        private class UrchinStingerOld : OldWeapon<UrchinStinger>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyUrchinStingerProj>();
            }

            protected override float StealthDamage => 2f;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int proj = Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyUrchinStingerProj>(), damage, knockback, player.whoAmI, 0f, 0f);
                if (player.Calamity().StealthStrikeAvailable())
                    Main.projectile[proj].Calamity().stealthStrike = true;
                return false;
            }
        }
    }

    /// <summary>Damage over time of the projectiles stuck to an enemy, with the values per second of the pages.</summary>
    public class StuckProjectileDamage : GlobalNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            int perSecond = 0;
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.ai[0] != 1f || projectile.ai[1] != npc.whoAmI)
                    continue;
                if (npc.venom && projectile.type == ModContent.ProjectileType<LegacyLionfishProj>())
                    perSecond += 50; // Up to 300 with 6
                else if (npc.venom && projectile.type == ModContent.ProjectileType<LegacyLeviathanTooth>())
                    perSecond += 12; // Up to 216 with 18
                else if (projectile.type == ModContent.ProjectileType<LegacySnapClamProj>())
                    perSecond += 30; // Up to 60 with 2
                else if (projectile.type == ModContent.ProjectileType<LegacySnapClamStealth>())
                    perSecond += 15; // Up to 75 with 5
            }
            if (perSecond == 0)
                return;
            npc.lifeRegen = Math.Min(npc.lifeRegen, 0) - perSecond * 2;
            damage = Math.Max(damage, perSecond / 5);
        }

        // Slow, given by the Sludge Splotch and the Gel Dart, does nothing to an enemy in Terraria: half of its horizontal movement
        public override void PostAI(NPC npc)
        {
            if (npc.HasBuff(BuffID.Slow) && !npc.boss && !npc.townNPC)
                npc.position.X -= npc.velocity.X * 0.5f;
        }
    }

    /// <summary>Debuffs of the pages for weapons that otherwise work like in Calamity.</summary>
    /// - Wiki: Mythril Knife.txt, Sludge Splotch.txt
    public class SpyWeaponDebuffs : GlobalProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.type == ModContent.ProjectileType<SludgeSplotchProj1>())
                target.AddBuff(BuffID.Slow, 240);
            else if (projectile.type == ModContent.ProjectileType<SludgeSplotchProj2>())
                target.AddBuff(BuffID.Slow, 120);
            else if (projectile.type == ModContent.ProjectileType<MythrilKnifeProjectile>() && projectile.Calamity().stealthStrike)
                foreach (int debuff in new[] { BuffID.CursedInferno, BuffID.Venom, ModContent.BuffType<ArmorCrunch>(), ModContent.BuffType<Irradiated>(), ModContent.BuffType<GodSlayerInferno>() })
                    target.AddBuff(debuff, 300);
        }
    }

    /// <summary>Stacks up to 2, one boomerang in the air for each.</summary>
    /// - Wiki: Sand Dollar.txt
    public class SandDollarStack : GlobalItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is SandDollar;

        public override void SetDefaults(Item item) => item.maxStack = 2;

        public override bool CanUseItem(Item item, Player player) =>
            player.ownedProjectileCounts[item.shoot] < item.stack || player.Calamity().StealthStrikeAvailable();
    }
}
