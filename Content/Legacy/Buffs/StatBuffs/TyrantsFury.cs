// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod.Items.Weapons.Melee;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.StatBuffs
{
    /// <summary>
    /// Wiki: Tyrant_s Fury.txt — +30% melee damage and +10% melee critical strike chance; 50% chance on
    /// each hit of the Tyrant Yharim's Ultisword (3 s; Calamity's Blighted Cleaver) or the True Tyrant's Ultisword
    /// (5 s; Defiled Greatsword). The old code gave it on every hit: 50% according to the page.
    /// </summary>
    public class TyrantsFury : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Melee) += 0.3f;
            player.GetCritChance(DamageClass.Melee) += 10;
        }
    }

    /// <summary>Hits of the two Ultiswords (the sword itself, like the old code).</summary>
    public class TyrantsFuryItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
            => entity.type == ModContent.ItemType<BlightedCleaver>() || entity.type == ModContent.ItemType<DefiledGreatsword>();

        private static void Fury(Item item, Player player)
        {
            if (Main.rand.NextBool(2))
                player.AddBuff(ModContent.BuffType<TyrantsFury>(), item.type == ModContent.ItemType<DefiledGreatsword>() ? 300 : 180);
        }

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) => Fury(item, player);

        public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo) => Fury(item, player);
    }
}
