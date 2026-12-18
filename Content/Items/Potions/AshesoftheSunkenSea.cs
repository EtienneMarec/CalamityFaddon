using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Buffs;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Potions
{
    /// <summary>
    /// Wiki: Ashes of the Sunken Sea.txt — Sunken Power 2 min (+20% speed, +10% damage, -50% crit,
    /// -20 defense), then Sunken Withdrawal (+10 defense, -30% speed, -20% damage, -30% crit, mining
    /// twice as slow). Taking more removes the withdrawal, which comes back in full at the end of the new effect. Dropped by
    /// Sunken Sea enemies in Hardmode. Choices: `docs/decisions.md`, batch of 30/11.
    /// </summary>
    public class AshesoftheSunkenSea : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 20;
            Item.useTurn = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Orange;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.UseSound = SoundID.Item2;
            Item.consumable = true;
            Item.buffType = ModContent.BuffType<SunkenPower>();
            Item.buffTime = 2 * 60 * 60;
            Item.value = Item.sellPrice(gold: 50);
        }

        public override bool? UseItem(Player player)
        {
            player.ClearBuff(ModContent.BuffType<SunkenWithdrawal>());
            return null;
        }
    }

    /// <summary>
    /// [choix] Sunken Sea enemies (Calamity, not critters) drop the ashes 1 time in 50 in Hardmode (the page gives
    /// neither a chance nor a list).
    /// </summary>
    public class AshesoftheSunkenSeaDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            ModContent.GetModNPC(entity.type) is { } modNPC && modNPC.GetType().Namespace == "CalamityMod.NPCs.SunkenSea"
            && !NPCID.Sets.CountsAsCritter[entity.type] && entity.catchItem <= 0;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var rule = ItemDropRule.ByCondition(new Conditions.IsHardmode(), ModContent.ItemType<AshesoftheSunkenSea>(), 50);
            npcLoot.Add(rule);
            WikiLoot.Keep.Add(rule);
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    using global::CalamityFandom.Content.Items.Potions;

    /// <summary>
    /// Wiki: Ashes of the Sunken Sea.txt (Sunken Power buff). [technique] The page's screen blur is not done
    /// (no blur shader in tModLoader without writing one).
    /// </summary>
    public class SunkenPower : ModBuff
    {
        public override void SetStaticDefaults() => Main.buffNoSave[Type] = false;

        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += 0.2f;
            player.GetDamage<GenericDamageClass>() += 0.1f;
            player.GetCritChance<GenericDamageClass>() -= 50f;
            player.statDefense -= 20;
            // When the effect ends: the withdrawal
            if (player.buffTime[buffIndex] <= 1)
                player.AddBuff(ModContent.BuffType<SunkenWithdrawal>(), SunkenWithdrawal.Duration);
        }
    }

    /// <summary>
    /// Wiki: Ashes of the Sunken Sea.txt (Sunken Withdrawal debuff). [choix] 1 hour (infobox; the text says 2 hours).
    /// </summary>
    public class SunkenWithdrawal : ModBuff
    {
        public const int Duration = 60 * 60 * 60;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 10;
            player.moveSpeed -= 0.3f;
            player.GetDamage<GenericDamageClass>() -= 0.2f;
            player.GetCritChance<GenericDamageClass>() -= 30f;
            player.pickSpeed += 0.5f;
        }
    }

    /// <summary>
    /// Wiki: Stamina Meter.txt (Panic Attack, 9 s): slides more (horizontal friction greatly reduced), no more dash; cracked
    /// purple screen (Common/Stamina/StaminaUI.cs). Dashes are cut in StaminaPlayer.PostUpdateEquips.
    /// </summary>
    public class PanicAttack : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.runSlowdown *= 0.15f;
    }
}
