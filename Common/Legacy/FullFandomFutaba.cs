using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod.Items.Accessories.Vanity;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Wiki: Oracle Headphones.txt — in Full Fandom, a summon weapon that calls a picture of Futaba (Calamity: a costume to wear).
    /// Damage, mana and use time come from the stats of the page.
    /// </summary>
    public class FullFandomFutaba : GlobalItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is OracleHeadphones;

        public override void SetDefaults(Item item)
        {
            item.accessory = false;
            item.vanity = false;
            item.DamageType = DamageClass.Summon;
            item.useStyle = ItemUseStyleID.HoldUp;
            item.noMelee = true;
            item.autoReuse = true;
            item.UseSound = SoundID.Item44;
            item.shoot = ModContent.ProjectileType<Futaba>();
            item.buffType = ModContent.BuffType<FutabaBuff>();
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(item.buffType, 2);
            Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = item.damage;
            return false;
        }

        private static void Check(Debug.SelfTest test)
        {
            Item headphones = ContentSamples.ItemsByType[ModContent.ItemType<OracleHeadphones>()];
            test.Expect(headphones.damage == 78 && headphones.mana == 8 && !headphones.accessory && headphones.CountsAsClass(DamageClass.Summon)
                && headphones.shoot == ModContent.ProjectileType<Futaba>() && headphones.useStyle != ItemUseStyleID.None,
                $"Oracle Headphones: summon weapon of the page ({headphones.damage} damage, {headphones.mana} mana)");

            // One step of the minion next to an enemy: it dashes at it
            Player saved = Main.player[Main.myPlayer], player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer, active = true };
            player.Center = new Vector2(3200f, 3200f);
            player.AddBuff(ModContent.BuffType<FutabaBuff>(), 60);
            NPC[] others = Main.npc.Where(n => n.active).ToArray();
            foreach (NPC npc in others)
                npc.active = false;
            NPC zombie = Main.npc[NPC.NewNPC(new EntitySource_WorldEvent(), 3500, 3200, NPCID.Zombie)];
            Projectile futaba = Projectile.NewProjectileDirect(new EntitySource_WorldEvent(), player.Center, Vector2.Zero, ModContent.ProjectileType<Futaba>(), 78, 8f, player.whoAmI);
            futaba.ModProjectile.AI();
            bool alive = futaba.active;
            float speed = futaba.velocity.X;
            futaba.active = false;
            zombie.active = false;
            foreach (NPC npc in others)
                npc.active = true;
            Main.player[Main.myPlayer] = saved;
            test.Expect(alive && speed > 15f, $"Oracle Headphones: Futaba dashes at the enemy ({alive}, {speed:0.#})");
        }
    }
}
