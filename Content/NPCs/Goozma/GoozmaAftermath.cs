using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Goozma (04/12): "Aftermath", "Resistances" and "Notes" from the page. Choices: docs/decisions.md, "Goozma : après le
// combat, Flahium, boss vaincus".

namespace CalamityFandom.Content.NPCs.Goozma
{
    /// <summary>
    /// "All crafting recipes that involve Gel no longer require Gel": each recipe that asks for Gel (with at
    /// least one other ingredient) gets a copy without Gel, available once Goozma is defeated (full version).
    /// </summary>
    public class GoozmaGelRecipes : ModSystem
    {
        /// <summary>Gel-free copies created (for the self-test).</summary>
        public static int Copies;

        // [technique] Systems are loaded by full name: "Content" comes after "Common", so after WikiRecipes
        // (the wiki recipes are already in place).
        public override void PostAddRecipes()
        {
            Copies = 0;
            var after = new Condition(Language.GetText("Mods.CalamityFandom.Conditions.GoozmaDowned"), () => GoozmaSystem.Downed);
            int count = Recipe.numRecipes;
            for (int i = 0; i < count; i++)
            {
                Recipe r = Main.recipe[i];
                if (r.Disabled || r.createItem.IsAir || r.requiredItem.Count < 2 || !r.requiredItem.Any(it => it.type == ItemID.Gel))
                    continue;
                Recipe copy = Recipe.Create(r.createItem.type, r.createItem.stack);
                foreach (Item it in r.requiredItem)
                    if (it.type != ItemID.Gel)
                        copy.AddIngredient(it.type, it.stack);
                foreach (int g in r.acceptedGroups)
                    copy.acceptedGroups.Add(g);
                foreach (int t in r.requiredTile)
                    copy.AddTile(t);
                foreach (Condition c in r.Conditions)
                    copy.AddCondition(c);
                copy.AddCondition(after);
                copy.DisableDecraft();
                copy.Register();
                Copies++;
            }
        }
    }

    /// <summary>
    /// "Goozma and its four diabolical slime vassals only take 1% damage from any item crafted with Flahium Bars":
    /// items with a recipe that asks for a Flahium Bar, and their projectiles.
    /// </summary>
    public class GoozmaFlahiumResistance : GlobalNPC
    {
        private static HashSet<int> flahiumItems;

        public static HashSet<int> FlahiumItems
        {
            get
            {
                if (flahiumItems == null)
                {
                    flahiumItems = new HashSet<int>();
                    int bar = WikiRecipes.ResolveItem("Flahium Bar");
                    if (bar > 0)
                        for (int i = 0; i < Recipe.numRecipes; i++)
                            if (!Main.recipe[i].Disabled && Main.recipe[i].requiredItem.Any(it => it.type == bar))
                                flahiumItems.Add(Main.recipe[i].createItem.type);
                }
                return flahiumItems;
            }
        }

        public override void Unload() => flahiumItems = null;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && (entity.ModNPC is GoozmaBoss || entity.ModNPC is GoozmaVassal);

        public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (FlahiumItems.Contains(item.type))
                modifiers.FinalDamage *= 0.01f;
        }

        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (projectile.TryGetGlobalProjectile(out GoozmaItemSource src) && FlahiumItems.Contains(src.Item))
                modifiers.FinalDamage *= 0.01f;
        }
    }

    /// <summary>Item that fired the projectile (directly or through a parent projectile).</summary>
    public class GoozmaItemSource : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public int Item;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_ItemUse use && use.Item != null)
                Item = use.Item.type;
            else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out GoozmaItemSource p))
                Item = p.Item;
        }
    }
}
