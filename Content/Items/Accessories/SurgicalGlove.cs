using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Surgical Glove.txt — covering invented by the wiki, dropped by the Plaguebringer Goliath (WikiLoot):
    /// +12% melee speed and damage, +3% crit, +8% true melee damage (does not stack with
    /// the Titan Glove and its upgrades, Notes), immunity to the Plague; melee attacks and their projectiles
    /// inflict the Plague (25%: 6 s, 37.5%: 4 s, 37.5%: 2 s, Notes). Rarity 8, sells for 12 gold.
    /// </summary>
    public class SurgicalGlove : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 34;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 12);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed(DamageClass.Melee) += 0.12f;
            player.GetDamage(DamageClass.Melee) += 0.12f;
            player.GetCritChance(DamageClass.Melee) += 3;
            // [choix] "Titan Glove and its upgrades" = the Titan Glove's knockback effect (kbGlove), which all
            // its upgrades give
            if (!player.kbGlove)
                player.GetDamage(ModContent.GetInstance<TrueMeleeDamageClass>()) += 0.08f;
            player.buffImmune[ModContent.BuffType<Plague>()] = true;
            player.GetModPlayer<SurgicalGlovePlayer>().Equipped = true;
        }
    }

    public class SurgicalGlovePlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Infect(item.DamageType, target);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => Infect(proj.DamageType, target);

        private void Infect(DamageClass type, NPC target)
        {
            if (!Equipped || !type.CountsAsClass(DamageClass.Melee))
                return;
            float roll = Main.rand.NextFloat();
            int seconds = roll < 0.25f ? 6 : roll < 0.625f ? 4 : 2;
            target.AddBuff(ModContent.BuffType<Plague>(), seconds * 60);
        }
    }
}
