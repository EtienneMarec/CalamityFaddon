// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod;
using CalamityMod.Items.Placeables;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Rarities;
using CalamityMod.Sounds;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomMagicWeapons
    {
        private class AcidGunOld : OldGun<AcidGun>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAcidGunStream>();
                item.useTime = item.useAnimation = 45;
                item.mana = 9;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                // Page: an even spread, centered on the cursor
                float angle = -0.097f;
                int acid1 = Projectile.NewProjectile(source, position, velocity.RotatedBy(angle), type, damage, knockback, player.whoAmI);

                angle = 0f;
                int acid2 = Projectile.NewProjectile(source, position, velocity.RotatedBy(angle), type, damage, knockback, player.whoAmI);

                angle = 0.097f;
                int acid3 = Projectile.NewProjectile(source, position, velocity.RotatedBy(angle), type, damage, knockback, player.whoAmI);

                // Keep track of the other 2 acid streams
                if (Main.projectile.IndexInRange(acid1))
                {
                    Main.projectile[acid1].ai[0] = acid2;
                    Main.projectile[acid1].ai[1] = acid3;
                }
                if (Main.projectile.IndexInRange(acid2))
                {
                    Main.projectile[acid2].ai[0] = acid1;
                    Main.projectile[acid2].ai[1] = acid3;
                }
                if (Main.projectile.IndexInRange(acid3))
                {
                    Main.projectile[acid3].ai[0] = acid1;
                    Main.projectile[acid3].ai[1] = acid2;
                }
                return false;
            }
        }

        private class AethersWhisperOld : OldGun<AethersWhisper>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAetherBeam>();
                item.useTime = item.useAnimation = 24;
            }
        }

        private class AnahitasArpeggioOld : OldGun<AnahitasArpeggio>
        {
            private delegate void Mana(AnahitasArpeggio self, Player player, ref float reduce, ref float mult);

            public override void Load()
            {
                base.Load();
                Replace(nameof(ModItem.ModifyManaCost), (Mana _, AnahitasArpeggio _, Player _, ref float _, ref float _) => { });
            }

            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAnahitasArpeggioNote>();
                item.useTime = 18;
                item.useAnimation = 18;
                item.useStyle = ItemUseStyleID.Shoot;
                item.channel = false;
                item.attackSpeedOnlyAffectsWeaponAnimation = false;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float xDist = Main.mouseX + Main.screenPosition.X - position.X;
                float yDist = Main.mouseY + Main.screenPosition.Y - position.Y;
                Vector2 mouseDist = new Vector2(xDist, yDist);
                float soundMult = mouseDist.Length() / (Main.screenHeight / 2f);
                if (soundMult > 1f)
                    soundMult = 1f;
                float soundPitch = soundMult * 2f - 1f;
                soundPitch = MathHelper.Clamp(soundPitch, -1f, 1f);

                // Page: random directions within about 30 degrees of the cursor
                velocity = velocity.RotatedByRandom(MathHelper.ToRadians(30f)) * (soundMult + 0.25f);

                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, soundPitch, 0f);
                return false;
            }
        }

        private class CoralSpoutOld : OldGun<CoralSpout>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCoralSpike>();
                item.shootSpeed = 16f;
                item.useTime = item.useAnimation = 26;
                item.UseSound = SoundID.Item17;
                item.channel = item.noUseGraphic = false;
                item.mana = 4;
            }
        }

        private class DeathValleyDusterOld : OldGun<DeathValleyDuster>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyDustProjectile>();
                item.useTime = 25;
                item.useAnimation = 25;
                item.shootSpeed = 5f;
                item.UseSound = SoundID.Item20;
                item.mana = 9;
            }
        }

        private class EidolicWailOld : OldGun<EidolicWail>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyEidolicWailSoundwave>();
                // Page: three waves, 17 ticks apart
                item.useTime = 17;
                item.useAnimation = 36;
                item.shootSpeed = 8f;
                item.reuseDelay = 30;
                item.mana = 10;
            }
        }

        private class FlareBoltOld : OldGun<FlareBolt>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFlareBoltProjectile>();
                item.useTime = 30;
                item.useAnimation = 30;
                item.shootSpeed = 7.5f;
                item.UseSound = SoundID.Item20;
                item.mana = 12;
                item.width = 28;
                item.height = 30;
            }
        }

        private class FrigidflashBoltOld : OldGun<FrigidflashBolt>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFrigidflashBoltProjectile>();
                item.useTime = 15;
                item.useAnimation = 15;
                item.UseSound = SoundID.Item21;
                item.mana = 13;
                item.width = 28;
                item.height = 30;
            }
        }

        private class FrostBoltOld : OldGun<FrostBolt>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFrostBoltProjectile>();
                item.useTime = 20;
                item.useAnimation = 20;
                item.shootSpeed = 6f;
                item.UseSound = SoundID.Item8;
                item.mana = 6;
                item.width = 28;
                item.height = 30;
            }
        }
    }
}
