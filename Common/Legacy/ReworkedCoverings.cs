// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.LuxorsGift;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Accessories;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Projectiles.Rogue;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Accessories that Calamity has since turned into something else, with the effects of their page in Full Fandom (hooked like the others in FullFandomCoverings).
    /// - Wiki: Abaddon.txt, Bloodflare Core.txt, Giant Pearl.txt, Bloom Stone.txt, Chaos Stone.txt, Corrosive Spine.txt, Feather Crown.txt, Fungal Symbiote.txt, Luxor's Gift.txt, Moonstone Crown.txt
    /// </summary>
    public partial class FullFandomCoverings
    {
        private static ReworkedCoveringPlayer Reworked(CoveringPlayer player) => player.Player.GetModPlayer<ReworkedCoveringPlayer>();

        private static void AddReworked()
        {
            Add<BloomStone>((p, c, _) =>
            {
                Reworked(c).BloomStone = true;
                Lighting.AddLight(p.Center, 0.25f, 0.4f, 0.2f);
            });
            Add<Abaddon>((p, c, _) =>
            {
                Reworked(c).Abaddon = true;
                Immune(p, ModContent.BuffType<SearingLava>());
            });
            Add<BloodflareCore>((_, c, _) => Reworked(c).BloodflareCore = true);
            Add<GiantPearl>((p, _, calamity) =>
            {
                calamity.giantPearl = !CalamityPlayer.areThereAnyDamnBosses;
                Lighting.AddLight(p.Center, 0.45f, 0.8f, 0.8f);
                if (calamity.giantPearl && p.whoAmI == Main.myPlayer)
                    Dust.NewDustPerfect(p.Center + Main.rand.NextVector2CircularEdge(GiantPearl.AuraRadius, GiantPearl.AuraRadius), DustID.BlueTorch, Vector2.Zero, 150, default, 0.9f).noGravity = true;
            });
            Add<ChaosStone>((_, c, _) => Reworked(c).ChaosStone = true);
            Add<LuxorsGift>((_, c, _) => Reworked(c).Luxor = true);
            Add<FeatherCrown>((_, c, calamity) =>
            {
                Reworked(c).FeatherCrown = true;
                calamity.rogueVelocity += 0.15f;
            });
            Add<MoonstoneCrown>((_, c, calamity) =>
            {
                Reworked(c).MoonCrown = true;
                calamity.rogueVelocity += 0.15f;
            });
            Add<CorrosiveSpine>((p, c, _) =>
            {
                Reworked(c).Spine = true;
                p.moveSpeed += 0.1f;
            });
            Add<FungalSymbiote>((p, c, _) =>
            {
                Reworked(c).Fungal = true;
                p.GetDamage<TrueMeleeDamageClass>() += 0.15f;
            });
        }
    }

    public class ReworkedCoveringPlayer : ModPlayer
    {
        private const int FeatherDamage = 15, FlareDamage = 85, SigilDamage = 45, SigilDelay = 120, MaxSigils = 5, MaxMushrooms = 15, CloudDamage = 30, HurtCloudDamage = 100;
        /// <summary>Life regeneration taken at the maximum duration: "peaking at 36 damage per second".</summary>
        private const float PeakManaBurn = 72f;

        public bool BloomStone, ChaosStone, Luxor, FeatherCrown, MoonCrown, Spine, Fungal, Abaddon, BloodflareCore;
        private int crownCooldown;
        /// <summary>Defense taken by the Bloodflare Core: it comes back without the core too, but then heals nothing.</summary>
        private int lostDefense;

        public override void ResetEffects() => BloomStone = ChaosStone = Luxor = FeatherCrown = MoonCrown = Spine = Fungal = Abaddon = BloodflareCore = false;

        private int TypelessSpyDamage(int damage) => (int)Player.GetTotalDamage<RogueDamageClass>().ApplyTo(damage);

        // Bloodflare Core

        public override void UpdateDead() => lostDefense = 0;

        /// <summary>"The amount of defense lost depends on how much damage was taken up to 50% of the player's max defense."</summary>
        public override void OnHurt(Player.HurtInfo info)
        {
            if (!BloodflareCore)
                return;
            // The defense has already been lowered by what was lost before
            int most = (Player.statDefense + lostDefense) / 2;
            lostDefense = Math.Max(lostDefense, Math.Min(lostDefense + info.Damage, most));
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Player.Center);
        }

        /// <summary>"Over time, defense will regenerate at 40 defense points per second."</summary>
        public override void PostUpdateMiscEffects()
        {
            if (lostDefense <= 0)
                return;
            if (Player.miscCounter % 3 != 0)
            {
                lostDefense--;
                if (BloodflareCore && Player.statLife < Player.statLifeMax2)
                {
                    Player.statLife++;
                    Vector2 offset = Main.rand.NextVector2Unit() * Main.rand.NextFloat(23f, 33f);
                    Dust.NewDustPerfect(Player.Center + offset, DustID.GemRuby, offset * -0.08f).noGravity = true;
                }
            }
            Player.statDefense -= lostDefense;
        }

        // Chaos Stone

        /// <summary>The Mana Sickness itself stays, to keep its time and the way potions add to it; only its effect and its look change.</summary>
        public override void PostUpdateEquips()
        {
            if (!ChaosStone || !Player.HasBuff(BuffID.ManaSickness))
                return;
            Player.manaSick = false;
            // Message on death
            Player.Calamity().ManaBurn = true;
        }

        /// <summary>Damage of the Mana Burn in life regeneration, for a debuff between 0 and 1.</summary>
        public static int ManaBurn(float intensity) => (int)(MathF.Sqrt(intensity) * MathF.Pow(6f, intensity - 1f) * PeakManaBurn);

        public override void UpdateBadLifeRegen()
        {
            int index = ChaosStone ? Player.FindBuffIndex(BuffID.ManaSickness) : -1;
            if (index < 0)
                return;
            Player.lifeRegen = Math.Min(Player.lifeRegen, 0) - ManaBurn(MathHelper.Clamp(Player.buffTime[index] / (float)Player.manaSickTimeMax, 0f, 1f));
            Player.lifeRegenTime = 0f;
        }

        private class ManaBurnLook : GlobalBuff
        {
            private static LocalizedText tip;

            public override void SetStaticDefaults() => tip = Mod.GetLocalization("ManaBurnTip", () => "The excess of mana sears your body and mind");

            private static bool Shown(int type) => type == BuffID.ManaSickness && Main.LocalPlayer.GetModPlayer<ReworkedCoveringPlayer>().ChaosStone;

            public override void ModifyBuffText(int type, ref string buffName, ref string text, ref int rare)
            {
                if (Shown(type))
                    (buffName, text) = (Lang.GetBuffName(ModContent.BuffType<ManaBurn>()), tip.Value);
            }

            public override bool PreDraw(SpriteBatch spriteBatch, int type, int buffIndex, ref BuffDrawParams drawParams)
            {
                if (Shown(type))
                    drawParams.Texture = ModContent.Request<Texture2D>(ModContent.GetInstance<ManaBurn>().Texture).Value;
                return true;
            }
        }

        // Bloom Stone

        private bool OnSolidGround(out int x, out int y)
        {
            x = (int)Player.Center.X / 16;
            y = (int)(Player.Bottom.Y - 1f) / 16;
            if (Player.velocity.Y != 0f || Player.gravDir != 1f || !WorldGen.InWorld(x, y, 5))
                return false;
            Tile ground = Main.tile[x, y + 1];
            return ground.HasUnactuatedTile && (Main.tileSolid[ground.TileType] || Main.tileSolidTop[ground.TileType]);
        }

        public override void UpdateLifeRegen()
        {
            // Half of what Calamity takes for these debuffs
            if (Abaddon)
                Player.lifeRegen += (Player.Calamity().brimstoneFlames ? 15 : 0) + (Player.Calamity().weakBrimstoneFlames ? 3 : 0);
            if (BloomStone && OnSolidGround(out _, out _))
                Player.lifeRegen += Main.dayTime ? 6 : 3;
        }

        /// <summary>Flowers on grass, and dye plants now and then on dirt.</summary>
        private void Bloom()
        {
            if (!OnSolidGround(out int x, out int y) || Player.grappling[0] != -1)
                return;
            Tile tile = Main.tile[x, y], ground = Main.tile[x, y + 1];
            if (tile.HasTile || tile.LiquidAmount > 0 || !WorldGen.SolidTile(ground))
                return;
            (ushort plant, int frame) = ground.TileType switch
            {
                TileID.Dirt when Main.rand.NextBool(1000) => (TileID.DyePlants, 34 * Main.rand.Next(12)),
                TileID.Grass when Main.rand.NextBool() => (TileID.Plants, 18 * Main.rand.Next(new[] { 6, 7, 9, 10 })),
                TileID.Grass => (TileID.Plants2, 18 * Main.rand.Next(new[] { 6, 7 })),
                TileID.HallowedGrass when Main.rand.NextBool() => (TileID.HallowedPlants, 18 * Main.rand.Next(new[] { 4, 6 })),
                TileID.HallowedGrass => (TileID.HallowedPlants2, 18 * Main.rand.Next(new[] { 2, 3, 4, 6, 7 })),
                TileID.JungleGrass => (TileID.JunglePlants2, 18 * Main.rand.Next(9, 17)),
                _ => ((ushort)0, 0),
            };
            if (plant == 0)
                return;
            tile.HasTile = true;
            tile.TileType = plant;
            tile.TileFrameX = (short)frame;
            tile.TileFrameY = 0;
            tile.Slope = SlopeType.Solid;
            tile.IsHalfBlock = false;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, x, y);
        }

        // Luxor's Gift

        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!Luxor || item.channel)
                return true;
            // "The damage decreases by 10% for each point of use time below 10"
            float scaled = damage * Math.Min(item.useTime, 10) / 10f;
            if (item.CountsAsClass<MeleeDamageClass>())
                Gift<RedOrb>(velocity * 0.5f, 0.25f);
            else if (item.CountsAsClass<RogueDamageClass>())
                Gift<PurpleScorpion>(velocity, 0.2f);
            else if (item.CountsAsClass<RangedDamageClass>())
                Gift<BlueLightningBolt>(velocity * 1.5f, 0.15f);
            else if (item.CountsAsClass<MagicDamageClass>())
                Gift<OrangePendant>(velocity, 0.3f);
            else if (item.CountsAsClass<SummonDamageClass>() && damage > 0 && Player.ownedProjectileCounts[ModContent.ProjectileType<GreenSign>()] < 1)
                Projectile.NewProjectile(source, position, Vector2.Zero, ModContent.ProjectileType<GreenSign>(), damage, 0f, Player.whoAmI);
            return true;

            void Gift<T>(Vector2 speed, float part) where T : ModProjectile
            {
                if (scaled * part >= 1f)
                    Projectile.NewProjectile(source, position, speed, ModContent.ProjectileType<T>(), (int)(scaled * part), 0f, Player.whoAmI);
            }
        }

        // Fungal Symbiote

        /// <summary>Five mushrooms along each swing, from above the head to below the front.</summary>
        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (!Fungal || Player.whoAmI != Main.myPlayer || !item.IsTrueMelee())
                return;
            for (int i = 0; i < 5; i++)
            {
                if (Player.itemAnimation != (int)(Player.itemAnimationMax * (0.9f - i * 0.2f)))
                    continue;
                Vector2 speed = new Vector2(0f, -7f).RotatedBy(MathHelper.PiOver2 * i / 4f * Player.direction * Player.gravDir);
                speed.Y *= Player.gravDir;
                Mushroom(Player.GetSource_ItemUse(item), hitbox.Center.ToVector2(), speed, Player.GetWeaponDamage(item));
                break;
            }
        }

        private void Mushroom(IEntitySource source, Vector2 position, Vector2 speed, int damage) =>
            Projectile.NewProjectile(source, position, speed, ProjectileID.Mushroom, (int)(damage * 0.15f), 0f, Player.whoAmI);

        // What the projectiles leave behind them

        public override void PostUpdate()
        {
            if (crownCooldown > 0)
                crownCooldown--;
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (BloomStone)
                Bloom();
            if (Spine && Player.immune && Main.rand.NextBool(15))
                for (int i = Main.rand.Next(2, 5); i > 0; i--)
                    Cloud(Player.GetSource_FromThis(), Player.Center, HurtCloudDamage);

            bool mushrooms = Fungal && Player.miscCounter % 6 == 0, sigils = MoonCrown && Player.miscCounter % SigilDelay == 0;
            if (!mushrooms && !sigils)
                return;
            int sigil = ModContent.ProjectileType<CrownSigil>();
            int mushroomCount = Player.ownedProjectileCounts[ProjectileID.Mushroom], sigilCount = Player.ownedProjectileCounts[sigil];
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.owner != Player.whoAmI || !proj.friendly || proj.damage <= 0 || proj.npcProj || proj.trap)
                    continue;
                if (mushrooms && mushroomCount < MaxMushrooms && proj.IsTrueMelee())
                {
                    mushroomCount++;
                    Mushroom(proj.GetSource_FromThis(), proj.Center, Vector2.Zero, proj.damage);
                }
                if (sigils && sigilCount < MaxSigils && proj.CountsAsClass<RogueDamageClass>())
                {
                    sigilCount++;
                    Projectile.NewProjectile(proj.GetSource_FromThis(), proj.Center, Vector2.Zero, sigil, TypelessSpyDamage(SigilDamage), 0f, Player.whoAmI);
                }
            }
        }

        // Spy hits

        private void Cloud(IEntitySource source, Vector2 position, int damage)
        {
            int type = Main.rand.Next(new int[] { ModContent.ProjectileType<RadioactiveCloud1>(), ModContent.ProjectileType<RadioactiveCloud2>(), ModContent.ProjectileType<RadioactiveCloud3>() });
            Projectile.NewProjectile(source, position, Main.rand.NextVector2Unit() * Main.rand.NextFloat(5f, 11f), type, TypelessSpyDamage(damage), 0f, Player.whoAmI);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!proj.CountsAsClass<RogueDamageClass>())
                return;
            CalamityMod.Projectiles.CalamityGlobalProjectile calamity = proj.Calamity();
            if (Spine)
            {
                target.AddBuff(BuffID.Venom, 240);
                if (calamity.stealthStrikeHitCount < 5)
                    for (int i = 0; i < 3; i++)
                        if (Main.rand.NextBool(10))
                            Cloud(proj.GetSource_FromThis(), target.Center, CloudDamage);
            }
            if (!FeatherCrown && !MoonCrown || !calamity.stealthStrike || crownCooldown > 0 || calamity.stealthStrikeHitCount >= 5)
                return;
            crownCooldown = MoonCrown ? 60 : 15;
            for (int i = 0; i < 3; i++)
            {
                Vector2 start = target.Center + new Vector2(Main.rand.Next(-200, 201), -Main.screenHeight / 2f - Main.rand.Next(600, 650));
                if (MoonCrown)
                {
                    Projectile flare = Projectile.NewProjectileDirect(proj.GetSource_FromThis(), start, (target.Center - start) / 10f, ProjectileID.LunarFlare, TypelessSpyDamage(FlareDamage), 3f,
                        Player.whoAmI, ai1: target.Center.Y);
                    flare.DamageType = DamageClass.Generic;
                }
                else
                {
                    Projectile feather = Projectile.NewProjectileDirect(proj.GetSource_FromThis(), start, (target.Center - start).SafeNormalize(Vector2.UnitY) * 16f, ModContent.ProjectileType<StickyFeather>(),
                        TypelessSpyDamage(FeatherDamage), 3f, Player.whoAmI);
                    feather.DamageType = DamageClass.Generic;
                    feather.extraUpdates += 3;
                }
            }
        }
    }

    /// <summary>Moonstone Crown: "slightly home into enemies, and capable of infinite pierce".</summary>
    public class CrownSigil : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Magic/MoonSigil";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 250;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Projectile.timeLeft < 52)
            {
                Projectile.alpha = Math.Min(Projectile.alpha + 5, 255);
                Projectile.scale -= 0.013f;
            }
            CalamityUtils.HomeInOnNPC(Projectile, false, 300f, 8f, 20f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
    }

    /// <summary>Clouds of the Corrosive Spine: Irradiated for 2 s, and typeless.</summary>
    public class RadioactiveCloud1 : Corrocloud1
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/Corrocloud1";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Generic;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Irradiated>(), 120);
    }

    public class RadioactiveCloud2 : Corrocloud2
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/Corrocloud2";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Generic;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Irradiated>(), 120);
    }

    public class RadioactiveCloud3 : Corrocloud3
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/Corrocloud3";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Generic;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Irradiated>(), 120);
    }
}
