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
    /// Wiki: Tyrant_s Fury.txt — +30 % de dégâts de mêlée et +10 % de chances de critique de mêlée ; 50 % de chances à
    /// chaque coup de la Tyrant Yharim's Ultisword (3 s ; Blighted Cleaver de Calamity) ou de la True Tyrant's Ultisword
    /// (5 s ; Defiled Greatsword). Le vieux code le donnait à chaque coup : 50 % d'après la page.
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

    /// <summary>Coups des deux Ultiswords (l'épée elle-même, comme le vieux code).</summary>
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
