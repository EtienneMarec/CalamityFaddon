using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Buffs;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Potions
{
    /// <summary>
    /// Wiki : Ashes of the Sunken Sea.txt — Sunken Power 2 min (+20 % de vitesse, +10 % de dégâts, -50 % de critique,
    /// -20 défense), puis Sunken Withdrawal (+10 défense, -30 % de vitesse, -20 % de dégâts, -30 % de critique, minage
    /// deux fois plus lent). En reprendre retire le manque, qui revient entier à la fin du nouvel effet. Lâchées par les
    /// ennemis du Sunken Sea en Hardmode. Choix : `docs/decisions.md`, lot du 30/11.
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
    /// [choix] Les ennemis du Sunken Sea (Calamity, hors bestioles) lâchent les cendres 1 fois sur 50 en Hardmode (la page ne
    /// donne ni chance ni liste).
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
    /// Wiki : Ashes of the Sunken Sea.txt (buff Sunken Power). [technique] Le flou d'écran de la page n'est pas fait
    /// (pas de shader de flou dans tModLoader sans en écrire un).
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
            // À la fin de l'effet : le manque
            if (player.buffTime[buffIndex] <= 1)
                player.AddBuff(ModContent.BuffType<SunkenWithdrawal>(), SunkenWithdrawal.Duration);
        }
    }

    /// <summary>
    /// Wiki : Ashes of the Sunken Sea.txt (debuff Sunken Withdrawal). [choix] 1 heure (infobox ; le texte dit 2 heures).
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
    /// Wiki : Stamina Meter.txt (Panic Attack, 9 s) : glisse plus (frottement horizontal très réduit), plus de dash ; écran
    /// violet fissuré (Common/Stamina/StaminaUI.cs). Les dashs sont coupés dans StaminaPlayer.PostUpdateEquips.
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
