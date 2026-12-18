using System;
using CalamityMod;
using CalamityMod.Buffs.Potions;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

// Permanent bonuses and potions invented by the wiki (19/11): sprites and values from the pages, wiki recipes.

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    /// <summary>Single-use permanent bonus (like the Life Fruit): a flag saved per character.</summary>
    public abstract class WikiBooster : ModItem
    {
        protected abstract int Rarity { get; }
        protected abstract int SellCopper { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 28;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.UseSound = SoundID.Item2;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = Rarity;
            Item.value = SellCopper * 5;
        }

        public override bool CanUseItem(Player player) => !player.GetModPlayer<WikiBoosterPlayer>().Used.Contains(Name);

        public override bool? UseItem(Player player)
        {
            player.GetModPlayer<WikiBoosterPlayer>().Used.Add(Name);
            OnConsume(player);
            return true;
        }

        protected virtual void OnConsume(Player player)
        {
        }
    }

    /// <summary>Wiki: Bagel Nuts.txt — +25 armor penetration, forever.</summary>
    public class BagelNuts : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellCopper => 1000000;
    }

    /// <summary>Wiki: Chez.txt — +7% crit chance and crit damage, forever.</summary>
    public class Chez : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellCopper => 1000000;
    }

    /// <summary>
    /// Wiki: Ham Pie.txt — +8 defense, +8% damage reduction, defense damage halved, forever;
    /// a one-in-a-thousand chance to give a Meld Blob when eaten.
    /// </summary>
    public class HamPie : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellCopper => 1000000;

        protected override void OnConsume(Player player)
        {
            if (Main.rand.NextBool(1000))
                player.QuickSpawnItem(player.GetSource_ItemUse(Item), ModContent.ItemType<MeldBlob>());
        }
    }

    /// <summary>Wiki: Juzie.txt — +8 life regeneration and regeneration that ramps up 40% faster, forever.</summary>
    public class Juzie : WikiBooster
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 750000;
    }

    /// <summary>Wiki: KEX.txt — +15% attack speed, movement speed and acceleration, forever.</summary>
    public class KEX : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellCopper => 500000;
    }

    public class WikiBoosterPlayer : ModPlayer
    {
        public System.Collections.Generic.HashSet<string> Used = new();

        private bool Has(string name) => Used.Contains(name);

        public override void SaveData(TagCompound tag) => tag["wikiBoosters"] = new System.Collections.Generic.List<string>(Used);

        public override void LoadData(TagCompound tag) => Used = new(tag.GetList<string>("wikiBoosters"));

        public override void CopyClientState(ModPlayer targetCopy) => ((WikiBoosterPlayer)targetCopy).Used = new(Used);

        // Sync: other players see the player's effects (Elder Berry, damage bonus)
        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            if (!((WikiBoosterPlayer)clientPlayer).Used.SetEquals(Used))
                SyncPlayer(-1, Main.myPlayer, false);
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.WikiBoosters);
            packet.Write((byte)Player.whoAmI);
            packet.Write((byte)Used.Count);
            foreach (string name in Used)
                packet.Write(name);
            packet.Send(toWho, fromWho);
        }

        /// <summary>Packet <see cref="CalamityFandom.ExtraPacket.WikiBoosters"/>: relayed by the server to the other clients.</summary>
        public static void Receive(System.IO.BinaryReader reader, int whoAmI)
        {
            int player = reader.ReadByte();
            int count = reader.ReadByte();
            var used = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < count; i++)
                used.Add(reader.ReadString());
            var mp = Main.player[player].GetModPlayer<WikiBoosterPlayer>();
            mp.Used = used;
            if (Main.netMode == NetmodeID.Server)
                mp.SyncPlayer(-1, whoAmI, false);
        }

        public override void PostUpdateEquips()
        {
            if (Has(nameof(BagelNuts)))
                Player.GetArmorPenetration<GenericDamageClass>() += 25;
            if (Has(nameof(Chez)))
                Player.GetCritChance<GenericDamageClass>() += 7;
            if (Has(nameof(HamPie)))
            {
                Player.statDefense += 8;
                Player.endurance += 0.08f;
                Player.Calamity().defenseDamageRatio *= 0.5;
            }
            if (Has(nameof(KEX)))
            {
                Player.GetAttackSpeed<GenericDamageClass>() += 0.15f;
                Player.moveSpeed += 0.15f;
                Player.runAcceleration *= 1.15f;
            }
        }

        public override void UpdateLifeRegen()
        {
            if (!Has(nameof(Juzie)))
                return;
            Player.lifeRegen += 8;
            // Regeneration ramps up 40% faster
            Player.lifeRegenTime += 0.4f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Has(nameof(Chez)))
                modifiers.CritDamage += 0.07f;
        }
    }
}

namespace CalamityFandom.Content.Items.Potions
{
    /// <summary>
    /// Wiki: Draconic Elixir.txt — Draconic Surge 8 min: +20% flight time, +15% flight speed and acceleration,
    /// +16 defense; with the Silva or Auric armor, Calamity's resurrection also heals to half HP, removes the buff,
    /// gives Draconic Surge Cooldown 60 s (no new elixir) and 30 s of Potion Sickness.
    /// </summary>
    public class DraconicElixir : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 44;
            Item.scale = 0.7f;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.useTurn = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(silver: 40);
            Item.buffType = ModContent.BuffType<Buffs.DraconicSurge>();
            Item.buffTime = 8 * 3600;
        }

        public override bool CanUseItem(Player player) => !player.HasBuff<Buffs.DraconicSurgeCooldown>();
    }

    /// <summary>
    /// Wiki: Potion of Triboluminescence.txt — Triboluminescence 15 min: effects of the Hunter, Spelunker, Dangersense
    /// and Omniscience (Calamity) potions.
    /// </summary>
    public class PotionofTriboluminescence : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 38;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.useTurn = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(silver: 80);
            Item.buffType = ModContent.BuffType<Buffs.Triboluminescence>();
            Item.buffTime = 15 * 3600;
        }
    }

    /// <summary>
    /// Wiki: Stratus Beverage.txt — alcohol: 2 min of Stratus Beverage, -33% damage but projectile weapons also fire
    /// two homing Stratus stars (weapon damage, the player's strongest class).
    /// </summary>
    public class StratusBeverage : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.useTurn = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
            Item.value = Item.sellPrice(gold: 10);
            Item.buffType = ModContent.BuffType<Buffs.StratusBeverageDebuff>();
            Item.buffTime = 2 * 3600;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class DraconicSurge : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 16;
            player.GetModPlayer<DraconicPlayer>().Surge = true;
        }
    }

    public class DraconicSurgeCooldown : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    public class DraconicPlayer : ModPlayer
    {
        public bool Surge;
        private bool wasReviving;

        public override void ResetEffects() => Surge = false;

        public override void PostUpdateEquips()
        {
            if (!Surge)
                return;
            Player.wingTimeMax = (int)(Player.wingTimeMax * 1.2f);
        }

        public override void PostUpdateRunSpeeds()
        {
            if (!Surge || Player.velocity.Y == 0f || Player.wingTime <= 0f)
                return;
            Player.maxRunSpeed *= 1.15f;
            Player.runAcceleration *= 1.15f;
        }

        public override void PostUpdate()
        {
            // Calamity's Silva / Auric resurrection: its countdown starts
            var cal = Player.Calamity();
            bool reviving = (cal.silvaSet || cal.auricSet) && cal.silvaCountdown < CalamityMod.Items.Armor.Silva.SilvaArmor.ReviveDuration && cal.silvaCountdown > 0;
            if (reviving && !wasReviving && Surge && Player.whoAmI == Main.myPlayer)
            {
                int heal = Player.statLifeMax2 / 2 - Player.statLife;
                if (heal > 0)
                {
                    Player.statLife += heal;
                    Player.HealEffect(heal);
                }
                Player.ClearBuff(ModContent.BuffType<DraconicSurge>());
                Player.AddBuff(ModContent.BuffType<DraconicSurgeCooldown>(), 3600);
                int sick = Player.FindBuffIndex(BuffID.PotionSickness);
                if (sick >= 0)
                    Player.buffTime[sick] += 1800;
                else
                    Player.AddBuff(BuffID.PotionSickness, 1800);
            }
            wasReviving = reviving;
        }
    }

    public class Triboluminescence : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.detectCreature = true;
            player.findTreasure = true;
            player.dangerSense = true;
            ModContent.GetInstance<Omniscience>().Update(player, ref buffIndex);
        }
    }

    public class StratusBeverageDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage<GenericDamageClass>() -= 0.33f;
            player.GetModPlayer<StratusDrinkPlayer>().Active = true;
        }
    }

    public class StratusDrinkPlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;
    }

    /// <summary>Two extra Stratus stars for each weapon that fires projectiles (Stratus Beverage).</summary>
    public class StratusDrinkShots : GlobalItem
    {
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!player.GetModPlayer<StratusDrinkPlayer>().Active || item.shoot <= ProjectileID.None || item.damage <= 0)
                return true;
            for (int i = -1; i <= 1; i += 2)
            {
                int p = Projectile.NewProjectile(source, position, velocity.RotatedBy(0.2f * i).SafeNormalize(Vector2.UnitX) * 10f,
                    ModContent.ProjectileType<StratusDrinkStar>(), damage, knockback, player.whoAmI);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].DamageType = player.GetBestClass();
            }
            return true;
        }
    }

    /// <summary>Stratus star of the Stratus Beverage: the Zweihandromeda's, which homes on enemies.</summary>
    public class StratusDrinkStar : Projectiles.Melee.StratusStar
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Melee/StratusStar";

        public override void AI()
        {
            base.AI();
            CalamityUtils.HomeInOnNPC(Projectile, true, 600f, 12f, 20f);
        }
    }
}
