using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Tiles.Caelus
{
    /// <summary>
    /// Primordial Rainbow Slime page: "Primordial Ore ... when it is killed with any weapon that is crafted with Miracle
    /// Matter", 20-52 (Expert 40-104). [technique] The weapon is the item of the last hit: the item itself for a melee hit,
    /// the owner's held item for a projectile. A weapon "crafted with Miracle Matter" is the result of a recipe that asks
    /// for Miracle Matter.
    /// </summary>
    public class PrimordialSlimeLoot : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int lastWeapon;
        private static HashSet<int> miracleWeapons;
        private static int slime = -2;

        public static int SlimeType => slime == -2 ? slime = WikiNames.FindNPCs("Primordial Rainbow Slime").FirstOrDefault(t => t > 0, -1) : slime;

        /// <summary>Items made with Miracle Matter (read once from the recipes).</summary>
        public static bool MadeWithMiracleMatter(int item)
        {
            if (miracleWeapons == null)
            {
                int matter = ModContent.ItemType<CalamityMod.Items.Materials.MiracleMatter>();
                miracleWeapons = new HashSet<int>();
                for (int i = 0; i < Recipe.numRecipes; i++)
                    if (Main.recipe[i].requiredItem.Any(r => r.type == matter))
                        miracleWeapons.Add(Main.recipe[i].createItem.type);
            }
            return miracleWeapons.Contains(item);
        }

        public override void Load()
        {
            Common.Debug.SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(SlimeType > 0 && MadeWithMiracleMatter(ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Exoblade>())
                    && !MadeWithMiracleMatter(ItemID.CopperShortsword), "Primordial Rainbow Slime : Primordial Ore seulement avec une arme faite de Miracle Matter");
                t.Expect(WikiNames.FindNPCs("Barocraw").Any(n => n > 0), "Luminous Altar : le Bloody Vein trouve les Barocraws");
            });
        }

        public override void Unload()
        {
            miracleWeapons = null;
            slime = -2;
        }

        // [technique] By internal name: WikiNames must not be read while the content is still loading (its cache would miss
        // the NPCs not yet named)
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            lateInstantiation && entity.ModNPC?.Mod == Mod && entity.ModNPC.Name == "PrimordialRainbowSlime";

        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => lastWeapon = item.type;

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.owner >= 0 && projectile.owner < Main.maxPlayers && projectile.friendly)
                lastWeapon = Main.player[projectile.owner].HeldItem.type;
        }

        public override void OnKill(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !MadeWithMiracleMatter(lastWeapon))
                return;
            int amount = Main.expertMode ? Main.rand.Next(40, 105) : Main.rand.Next(20, 53);
            Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<PrimordialOre>(), amount);
        }
    }
}
