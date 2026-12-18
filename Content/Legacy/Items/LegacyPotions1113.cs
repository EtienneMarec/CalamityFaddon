// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Legacy.Buffs.Potions;
using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// Calamitas' Brew: removed before 2.0.1.005 (last monthly version 2022-10), wiki recipes.

namespace CalamityFandom.Content.Legacy.Items.Potions
{
    /// <summary>
    /// Wiki: Calamitas_ Brew.txt — Abyssal Weapon buff 15 min: +5% movement speed, melee and spy hits
    /// inflict Abyssal Flames (6 s one time in four, otherwise 4 s or 2 s with equal chances).
    /// </summary>
    public class CalamitasBrew : LegacyBuffPotion
    {
        protected override int Buff => ModContent.BuffType<AbyssalWeapon>();
        protected override int Seconds => 900;
        protected override int Rarity => ItemRarityID.Lime;
        protected override (int, int) Size => (30, 34);
    }
}

namespace CalamityFandom.Content.Legacy.Buffs.Potions
{
    public class AbyssalWeapon : LegacyPotionBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += 0.05f;
            player.GetModPlayer<AbyssalWeaponPlayer>().Active = true;
        }
    }

    /// <summary>Abyssal Flames on melee and spy hits (weapons and projectiles); flames around the blade.</summary>
    public class AbyssalWeaponPlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;

        private void Inflict(NPC target)
        {
            if (!Active)
                return;
            float roll = Main.rand.NextFloat();
            int seconds = roll < 0.25f ? 6 : roll < 0.625f ? 4 : 2;
            target.AddBuff(ModContent.BuffType<AbyssalFlames>(), seconds * 60);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.CountsAsClass(DamageClass.Melee) || item.CountsAsClass<RogueDamageClass>())
                Inflict(target);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (proj.CountsAsClass(DamageClass.Melee) || proj.CountsAsClass<RogueDamageClass>())
                Inflict(target);
        }

        public override void MeleeEffects(Item item, Microsoft.Xna.Framework.Rectangle hitbox)
        {
            if (Active && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, ModContent.DustType<CalamityMod.Dusts.BrimstoneFlame>(),
                    Player.velocity.X * 0.2f + Player.direction * 3f, Player.velocity.Y * 0.2f, 100, default, 0.75f);
        }
    }
}
