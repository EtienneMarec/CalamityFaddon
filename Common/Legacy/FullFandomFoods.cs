using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.Items.Pets;
using CalamityMod.Items.SummonItems;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.NPCs.AquaticScourge;
using CalamityMod.NPCs.PlaguebringerGoliath;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Items whose nature the wiki changed (docs/DIFF_FANDOM.md): something to eat or drink in Full Fandom, Calamity's own item
    /// in Calamity++.
    /// - Wiki: Seafood.txt — food, Well Fed 15 minutes (Aquatic Scourge summon in Calamity: see <see cref="ChumFrenzy"/>).
    /// - Wiki: Forgotten Dragon Egg.txt — food, Exquisitely Stuffed until death (pet Akato in Calamity).
    /// - Wiki: The Syringe.txt — potion, Plagued Wrath 30 minutes (rogue weapon in Calamity).
    /// - Wiki: Wulfrum Screwdriver.txt — potion, Wulfrum Screwdriver debuff 8 minutes (shortsword in Calamity).
    /// </summary>
    public class FullFandomFoods : GlobalItem
    {
        /// <summary>"Until the player dies": longer than any play session.</summary>
        public const int UntilDeath = 60 * 60 * 60 * 1000;

        private static bool IsFood(int type) => type == ModContent.ItemType<Seafood>() || type == ModContent.ItemType<ForgottenDragonEgg>();
        private static bool IsPotion(int type) => type == ModContent.ItemType<TheSyringe>() || type == ModContent.ItemType<WulfrumScrewdriver>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && (IsFood(entity.type) || IsPotion(entity.type));

        public override void SetStaticDefaults()
        {
            if (FandomMode.IsFull)
                ItemID.Sets.SortingPriorityBossSpawns[ModContent.ItemType<Seafood>()] = -1;
        }

        public override void SetDefaults(Item item)
        {
            int value = item.value, rare = item.rare;
            if (IsFood(item.type))
            {
                bool egg = item.type == ModContent.ItemType<ForgottenDragonEgg>();
                item.DefaultToFood(item.width, item.height, egg ? BuffID.WellFed3 : BuffID.WellFed, egg ? UntilDeath : 60 * 60 * 15);
                item.maxStack = egg ? 1 : 999;
            }
            else
            {
                bool syringe = item.type == ModContent.ItemType<TheSyringe>();
                item.useStyle = ItemUseStyleID.DrinkLiquid;
                item.UseSound = SoundID.Item3;
                item.useTime = item.useAnimation = 17;
                item.useTurn = item.consumable = true;
                item.maxStack = Item.CommonMaxStack;
                item.buffType = syringe ? ModContent.BuffType<PlaguedWrath>() : ModContent.BuffType<WulfrumScrewdriverDebuff>();
                item.buffTime = 60 * 60 * (syringe ? 30 : 8);
            }
            item.value = value;
            item.rare = rare;
            item.damage = -1;
            item.knockBack = 0f;
            item.crit = 0;
            item.shoot = ProjectileID.None;
            item.shootSpeed = 0f;
            item.DamageType = DamageClass.Default;
            item.noUseGraphic = item.noMelee = item.autoReuse = false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == ModContent.ItemType<ForgottenDragonEgg>())
                tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name == "BuffTime");
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                at = tooltips.Count;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }

        // Calamity only allows Seafood in the Sulphurous Sea, and using it calls the boss
        public override void Load()
        {
            MonoModHooks.Add(typeof(Seafood).GetMethod(nameof(Seafood.CanUseItem)), (orig_CanUseSeafood orig, Seafood self, Player player) => FandomMode.IsFull || orig(self, player));
            MonoModHooks.Add(typeof(Seafood).GetMethod(nameof(Seafood.UseItem)), (orig_UseSeafood orig, Seafood self, Player player) => FandomMode.IsFull ? null : orig(self, player));
            Debug.SelfTest.ExtraChecks.Add(test =>
            {
                bool full = FandomMode.IsFull;
                foreach (var (type, buff, stack) in new[]
                {
                    (ModContent.ItemType<Seafood>(), BuffID.WellFed, 999),
                    (ModContent.ItemType<ForgottenDragonEgg>(), BuffID.WellFed3, 1),
                    (ModContent.ItemType<TheSyringe>(), ModContent.BuffType<PlaguedWrath>(), 9999),
                    (ModContent.ItemType<WulfrumScrewdriver>(), ModContent.BuffType<WulfrumScrewdriverDebuff>(), 9999),
                })
                {
                    Item item = ContentSamples.ItemsByType[type];
                    bool changed = item.buffType == buff && item.consumable && item.damage <= 0 && item.shoot == ProjectileID.None && item.maxStack == stack;
                    test.Expect(changed == full, $"{item.Name}: {(full ? "food or potion" : "Calamity's item")} (buff {item.buffType}, stack {item.maxStack})");
                }
                bool potions = Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<PlaguebringerGoliath>(), false)
                    .Any(r => r is CommonDrop { amountDroppedMinimum: 15, amountDroppedMaximum: 30 } drop && drop.itemId == ModContent.ItemType<TheSyringe>());
                test.Expect(potions == full, $"The Plaguebringer Goliath: 15-30 Syringes in Full Fandom only ({potions})");
            });
        }

        private delegate bool orig_CanUseSeafood(Seafood self, Player player);
        private delegate bool? orig_UseSeafood(Seafood self, Player player);
    }

    /// <summary>The Syringe is a potion: 15-30 at 50% (page), on top of the single one among Calamity's weapon drops.</summary>
    public class SyringeLoot : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (FandomMode.IsFull && npc.type == ModContent.NPCType<PlaguebringerGoliath>())
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TheSyringe>(), 2, 15, 30));
        }
    }

    /// <summary>
    /// Wiki: Aquatic Scourge.txt — 20 Chum Buckets in the Sulphurous Sea at once call the boss and disappear. Both modes.
    /// [choix] Buckets used as bait and stacks dropped in the water both count.
    /// </summary>
    public class ChumFrenzy : ModSystem
    {
        private const int Needed = 20;
        private const float Range = 16f * 120f;

        public override void PostUpdateEverything()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 20 != 0 || BossRushEvent.BossRushActive)
                return;
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead || !player.Calamity().ZoneSulphur)
                    continue;
                var thrown = Main.projectile.Where(p => p.active && p.type == ProjectileID.ChumBucket && p.wet && p.WithinRange(player.Center, Range)).ToList();
                var dropped = Main.item.Where(i => i.active && i.type == ItemID.ChumBucket && i.wet && i.WithinRange(player.Center, Range)).ToList();
                if (thrown.Count + dropped.Sum(i => i.stack) < Needed || NPC.AnyNPCs(ModContent.NPCType<AquaticScourgeHead>()))
                    continue;
                foreach (Projectile bucket in thrown)
                    bucket.Kill();
                foreach (Item bucket in dropped)
                {
                    bucket.TurnToAir();
                    if (Main.dedServ)
                        NetMessage.SendData(MessageID.SyncItem, -1, -1, null, bucket.whoAmI);
                }
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<AquaticScourgeHead>());
                return;
            }
        }
    }

    /// <summary>Wulfrum Screwdriver debuff: every projectile of the player goes through one more enemy.</summary>
    public class ScrewdriverPierce : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (!projectile.friendly || projectile.hostile || projectile.penetrate <= 0 || projectile.owner is < 0 or >= Main.maxPlayers)
                return;
            if (Main.player[projectile.owner].HasBuff(ModContent.BuffType<WulfrumScrewdriverDebuff>()))
            {
                projectile.penetrate++;
                projectile.maxPenetrate++;
            }
        }
    }
}
