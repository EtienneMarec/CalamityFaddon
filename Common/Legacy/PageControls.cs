using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Content.Items.Lot1201b;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Mounts;
using CalamityMod.Items.Potions.Food;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Rogue;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Crystyl Crusher in Full Fandom: left click fires the beam and right click swings, as on its page. Calamity did the opposite
    /// afterwards, so its own code runs with both buttons exchanged.
    /// </summary>
    public class CrystylCrusherButtons : ModSystem
    {
        private delegate void orig_HoldItem(CrystylCrusher self, Player player);
        private delegate void orig_UseAnimation(CrystylCrusher self, Player player);
        private delegate bool? orig_UseItem(CrystylCrusher self, Player player);
        private delegate void orig_AI(CrystylCrusherRay self);

        public override void Load()
        {
            static MethodInfo Of<T>(string name) => typeof(T).GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            MonoModHooks.Add(Of<CrystylCrusher>(nameof(ModItem.HoldItem)), (orig_HoldItem orig, CrystylCrusher self, Player player) =>
            {
                using (new Swap(player))
                    orig(self, player);
                // HoldItem creates the beam itself
                if (FandomMode.IsFull)
                    self.Item.shoot = 0;
            });
            MonoModHooks.Add(Of<CrystylCrusher>(nameof(ModItem.UseAnimation)), (orig_UseAnimation orig, CrystylCrusher self, Player player) =>
            {
                using (new Swap(player))
                    orig(self, player);
            });
            MonoModHooks.Add(Of<CrystylCrusher>(nameof(ModItem.UseItem)), (orig_UseItem orig, CrystylCrusher self, Player player) =>
            {
                using (new Swap(player))
                    return orig(self, player);
            });
            MonoModHooks.Add(Of<CrystylCrusherRay>(nameof(ModProjectile.AI)), (orig_AI orig, CrystylCrusherRay self) =>
            {
                using (new Swap(Main.player[self.Projectile.owner]))
                    orig(self);
            });
            SelfTest.ExtraChecks.Add(Check);
        }

        /// <summary>In Full Fandom, shows Calamity the left button as the right one, until disposed.</summary>
        private readonly struct Swap : System.IDisposable
        {
            private readonly Player player;
            private readonly bool right;
            private readonly int alt;

            public Swap(Player player)
            {
                CalamityPlayer calamity = player.Calamity();
                this.player = player;
                right = calamity.mouseRight;
                alt = player.altFunctionUse;
                if (!FandomMode.IsFull)
                    return;
                calamity.mouseRight = player.controlUseItem && !player.controlUseTile;
                player.altFunctionUse = alt == 2 ? 0 : 2;
            }

            public void Dispose()
            {
                player.Calamity().mouseRight = right;
                player.altFunctionUse = alt;
            }
        }

        private static void Check(SelfTest test)
        {
            Item item = new(ModContent.ItemType<CrystylCrusher>());
            Player player = new() { altFunctionUse = 2 };
            item.ModItem.UseAnimation(player);
            test.Expect(item.useStyle == ItemUseStyleID.Swing == FandomMode.IsFull && player.altFunctionUse == 2, "Crystyl Crusher : clic droit = pioche en Full Fandom");
        }
    }

    /// <summary>
    /// Exo Box: "holding the Exo Chair Speed Up key will double its speed" (both modes, same key as the Plague Station and the Flame Cube).
    /// Calamity only has the key that halves it.
    /// </summary>
    public class ExoChairSpeedUp : ModPlayer
    {
        public override void PreUpdateMovement()
        {
            if (Player.whoAmI == Main.myPlayer && Player.Calamity().ExoChair && PlagueThroneMount.SpeedUp?.Current == true)
                Player.velocity *= 2f;
        }
    }

    /// <summary>Full Fandom shows the lines of the page; the other modes keep Calamity's and add the key.</summary>
    public class ExoChairTooltip : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => !FandomMode.IsFull && entity.type == ModContent.ItemType<ExoThrone>();

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            int last = tooltips.FindLastIndex(line => line.Name.StartsWith("Tooltip"));
            string key = PlagueThroneMount.SpeedUp?.GetAssignedKeys().FirstOrDefault() ?? "[NONE]";
            if (last >= 0)
                tooltips.Insert(last, new TooltipLine(Mod, "ExoChairSpeedUp", $"Hold {key} while sitting in the throne to move much faster"));
        }
    }

    /// <summary>Hadal Stew in Full Fandom: 120 life, 150 mana and Well Fed for 60 minutes (Calamity: 100 life and 4 minutes of Exquisitely Stuffed).</summary>
    public class HadalStewPage : GlobalItem
    {
        private static readonly (int Type, int Duration) Calamity = (HadalStew.BuffType, HadalStew.BuffDuration);

        public override void Load()
        {
            if (FandomMode.IsFull)
                (HadalStew.BuffType, HadalStew.BuffDuration) = (BuffID.WellFed, CalamityUtils.MinutesToFrames(60));
            SelfTest.ExtraChecks.Add(test =>
            {
                Item stew = new(ModContent.ItemType<HadalStew>());
                bool full = FandomMode.IsFull;
                test.Expect(stew.healLife == (full ? 120 : 100) && stew.healMana == (full ? 150 : 0) && HadalStew.BuffType == BuffID.WellFed == full, $"Hadal Stew : {stew.healLife} PV, {stew.healMana} mana");
            });
        }

        public override void Unload() => (HadalStew.BuffType, HadalStew.BuffDuration) = Calamity;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.type == ModContent.ItemType<HadalStew>();

        public override void SetDefaults(Item item)
        {
            item.healLife = 120;
            item.healMana = 150;
        }
    }

    /// <summary>Defective Sphere in Full Fandom: stacks up to 5, "the amount of spheres thrown depends on the amount of stacks" (stealth strikes aside).</summary>
    public class DefectiveSpherePage : GlobalItem
    {
        public override void Load() => SelfTest.ExtraChecks.Add(test =>
        {
            Item sphere = new(ModContent.ItemType<DefectiveSphere>());
            test.Expect(sphere.maxStack == (FandomMode.IsFull ? 5 : 1), $"Defective Sphere : pile de {sphere.maxStack}");
        });

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.type == ModContent.ItemType<DefectiveSphere>();

        public override void SetDefaults(Item item) => item.maxStack = 5;

        public override bool CanUseItem(Item item, Player player)
        {
            int thrown = player.ownedProjectileCounts[ModContent.ProjectileType<SphereSpiked>()] + player.ownedProjectileCounts[ModContent.ProjectileType<SphereBladed>()]
                + player.ownedProjectileCounts[ModContent.ProjectileType<SphereYellow>()] + player.ownedProjectileCounts[ModContent.ProjectileType<SphereBlue>()];
            return player.Calamity().StealthStrikeAvailable() || thrown < item.stack;
        }
    }
}
