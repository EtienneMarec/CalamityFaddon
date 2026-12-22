using CalamityFandom.Common.Shortstrike;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Wulfrum Leech Dagger.txt — consumable shortsword invented by the Fandom (stack of 999): always 1 damage, no
    /// crit, and each hit removes 0.5% of the enemy's max life ignoring defense and reduction (like Calamity's
    /// Coldheart Icicle); only the head of worms, not target dummies. Shortflurry: unconsumable for 3 s ("unconsumable"
    /// effect of the Shortstrike page).
    /// </summary>
    public class WulfrumLeechDagger : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.DamageType = ModContent.GetInstance<CalamityMod.TrueMeleeDamageClass>();
            Item.useAnimation = Item.useTime = 56;
            Item.width = Item.height = 24;
            Item.damage = 1;
            Item.knockBack = 0f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.consumable = true;
            Item.maxStack = 999;
            Item.shoot = ModContent.ProjectileType<WulfrumLeechDaggerProj>();
            Item.shootSpeed = 2f;
            Item.value = Item.sellPrice(silver: 10);
            Item.rare = ItemRarityID.Blue;
        }

        // "Shortflurry attacks make the weapon unconsumable for 3 seconds"
        public override bool ConsumeItem(Player player) => !player.GetModPlayer<ShortstrikePlayer>().Unconsumable;

        // "does not benefit from increased damage or critical strike chance"
        public override void ModifyWeaponCrit(Player player, ref float crit) => crit = 0f;
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    using global::CalamityFandom.Content.Items.Weapons.Melee;

    /// <summary>Wulfrum Leech Dagger thrust: 1 damage, then 0.5% of max life removed separately.</summary>
    public class WulfrumLeechDaggerProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<WulfrumLeechDagger>();
        protected override int DustType => DustID.Iron;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
            modifiers.SetMaxDamage(1);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Worm heads only; neither target dummies nor what cannot take damage
            bool segment = target.realLife >= 0 && target.realLife != target.whoAmI;
            if (Projectile.owner != Main.myPlayer || segment || target.immortal || target.dontTakeDamage || target.type == NPCID.TargetDummy || !target.active)
                return;
            target.SimpleStrikeNPC(System.Math.Max(1, target.lifeMax / 200), Main.player[Projectile.owner].direction);
        }
    }
}
