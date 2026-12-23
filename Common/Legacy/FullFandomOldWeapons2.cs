using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Items.Weapons.Melee;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod.Items.Ammo;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Projectiles.BaseProjectiles;
using CalamityMod.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Third batch of 23/12 of weapons and ammo whose page describes another version: Full Fandom only, same rule as <see cref="FullFandomOldShots"/>.
    /// Projectiles: Content/Legacy/Projectiles/LegacyShots1223c.cs. Tooltips: tools/gen_tooltips.py.
    /// - Wiki: Terra Arrow.txt — speeds up, then splits into two homing arrows.
    /// - Wiki: Terra Bullet.txt — splits into two to four homing shards.
    /// - Wiki: Icy Bullet.txt — three hits, then three to five ice shards.
    /// - Wiki: Stream Gouge.txt — spear whose clone turns into a portal that sends more clones.
    /// - Wiki: Heavenly Gale.txt — twenty arrows from above the cursor that gust sideways.
    /// - Wiki: Subsuming Vortex.txt — vortex around the player while held.
    /// - Wiki: The Maelstrom.txt — more damage at point-blank range (<see cref="GaleAndMaelstromShots"/>).
    /// </summary>
    public class FullFandomOldWeapons2 : GlobalItem
    {
        public const int GaleArrows = 20;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is SproutingArrow or DryadsTear or HailstormBullet
            or StreamGouge or HeavenlyGale or SubsumingVortex;

        public override void SetDefaults(Item item)
        {
            switch (item.ModItem)
            {
                case SproutingArrow:
                    item.shoot = ModContent.ProjectileType<LegacyTerraArrow>();
                    break;
                case DryadsTear:
                    item.shoot = ModContent.ProjectileType<LegacyTerraBullet>();
                    break;
                case HailstormBullet:
                    item.shoot = ModContent.ProjectileType<LegacyIcyBullet>();
                    break;
                case StreamGouge:
                    item.shoot = ModContent.ProjectileType<LegacyStreamGouge>();
                    item.channel = false;
                    break;
                case HeavenlyGale:
                    item.noUseGraphic = false;
                    break;
                case SubsumingVortex:
                    item.shoot = ModContent.ProjectileType<LegacySubsumingField>();
                    item.channel = true;
                    break;
            }
        }

        public override Vector2? HoldoutOffset(int type) => type == ModContent.ItemType<HeavenlyGale>() ? new Vector2(-40f, 0f) : null;

        // Calamity only channels the right click
        public override void HoldItem(Item item, Player player)
        {
            if (item.ModItem is SubsumingVortex)
                item.channel = true;
        }

        public override bool CanUseItem(Item item, Player player) => player.altFunctionUse != 2 || item.ModItem is not SubsumingVortex;

        // Calamity forbids Shoot for this bow, which it fires from its held projectile
        public override bool? UseItem(Item item, Player player)
        {
            if (item.ModItem is not HeavenlyGale)
                return null;
            if (player.whoAmI == Main.myPlayer && player.PickAmmo(item, out int type, out float speed, out int damage, out float knockback, out int ammo))
                Rain(player, new EntitySource_ItemUse_WithAmmo(player, item, ammo), Main.MouseWorld, type, speed, damage, knockback);
            return true;
        }

        private static void Rain(Player player, IEntitySource source, Vector2 cursor, int type, float speed, int damage, float knockback)
        {
            if (type == ProjectileID.WoodenArrowFriendly)
                type = ModContent.ProjectileType<LegacyGildedArrow>();
            for (int i = 0; i < GaleArrows; i++)
            {
                Vector2 position = cursor + new Vector2(Main.rand.NextFloat(-260f, 260f), -Main.rand.NextFloat(620f, 900f));
                Vector2 velocity = new(Main.rand.NextFloat(-0.6f, 0.6f), System.Math.Max(8f, speed) * Main.rand.NextFloat(0.85f, 1.15f));
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.ModItem is not SubsumingVortex)
                return true;
            // Calamity fires three small vortices on left click
            Projectile.NewProjectile(source, position, Vector2.Zero, item.shoot, damage, knockback, player.whoAmI);
            return false;
        }

        private static void Check(Debug.SelfTest test)
        {
            static int Shot<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()].shoot;
            test.Expect(Shot<SproutingArrow>() == ModContent.ProjectileType<LegacyTerraArrow>() && Shot<DryadsTear>() == ModContent.ProjectileType<LegacyTerraBullet>()
                && Shot<HailstormBullet>() == ModContent.ProjectileType<LegacyIcyBullet>() && Shot<StreamGouge>() == ModContent.ProjectileType<LegacyStreamGouge>()
                && Shot<SubsumingVortex>() == ModContent.ProjectileType<LegacySubsumingField>(), "Old weapons, third batch: projectiles of the pages");
            Item vortex = ContentSamples.ItemsByType[ModContent.ItemType<SubsumingVortex>()];
            test.Expect(vortex.damage == 1020 && vortex.mana == 78 && vortex.useTime == 60, $"Subsuming Vortex: values of the page ({vortex.damage}, {vortex.mana}, {vortex.useTime})");
            test.Expect(!BaseIdleHoldoutProjectile.ItemProjectileRelationship.ContainsKey(ModContent.ItemType<HeavenlyGale>()), "Heavenly Gale: no longer held as a charged bow");

            // Calamity reads its own data on the owner of each projectile: the empty player of the server has none
            Player saved = Main.player[Main.myPlayer], player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer };
            bool[] before = Main.projectile.Select(p => p.active).ToArray();
            Item gale = new(ModContent.ItemType<HeavenlyGale>());
            Rain(player, new EntitySource_ItemUse_WithAmmo(player, gale, ItemID.WoodenArrow), new Vector2(3200f, 3200f), ProjectileID.WoodenArrowFriendly, 15f, 100, 1f);
            Projectile[] rain = Main.projectile.Where((p, i) => i < before.Length && p.active && !before[i]).ToArray();
            int gilded = rain.Count(p => p.type == ModContent.ProjectileType<LegacyGildedArrow>() && p.velocity.Y > 0f && p.GetGlobalProjectile<GaleAndMaelstromShots>().FromGale);
            foreach (Projectile projectile in rain)
                projectile.active = false;
            Main.player[Main.myPlayer] = saved;
            test.Expect(gilded == GaleArrows, $"Heavenly Gale: {gilded} gilded arrows fall per use");
        }
    }

    /// <summary>The Heavenly Gale no longer shows up as Calamity's charged bow as soon as it is in hand.</summary>
    public class HeavenlyGaleHoldout : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void PostSetupContent() => BaseIdleHoldoutProjectile.ItemProjectileRelationship.Remove(ModContent.ItemType<HeavenlyGale>());
    }

    /// <summary>Debuffs of every arrow shot by the Heavenly Gale, and point-blank damage of The Maelstrom.</summary>
    public class GaleAndMaelstromShots : GlobalProjectile
    {
        /// <summary>Calamity's old point-blank bonus: +50% at the muzzle, down to nothing after 18 frames.</summary>
        public const float PointBlankBonus = 0.5f, PointBlankFrames = 18f;

        public bool FromGale;
        private int age;

        public override bool InstancePerEntity => true;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.arrow;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
            => FromGale = source is EntitySource_ItemUse_WithAmmo { Item: { ModItem: HeavenlyGale } };

        public override void PostAI(Projectile projectile)
        {
            if (projectile.numUpdates == -1)
                age++;
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (projectile.ModProjectile is TheMaelstromShark && age < PointBlankFrames)
                modifiers.SourceDamage *= 1f + PointBlankBonus * (1f - age / PointBlankFrames);
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (FromGale)
                GravitonomyPike.Inflict(target);
        }
    }
}
