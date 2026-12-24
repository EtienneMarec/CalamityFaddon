using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityFandom.Content.Legacy.Projectiles.Summon;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Projectiles.BaseProjectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Weapon of Calamity whose page describes the 2022 version: it fires like it did then in Full Fandom. Calamity++ keeps Calamity's.
    /// </summary>
    public abstract class OldWeapon<T> : GlobalItem where T : ModItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => OldWeapons.Items.Add(() => ModContent.ItemType<T>());

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is T;

        /// <summary>What a stealth strike had in 2022, divided by what Calamity already gives it.</summary>
        protected virtual float StealthDamage => 1f;
        protected virtual float StealthSpeed => 1f;
        protected virtual float StealthKnockback => 1f;

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (!player.Calamity().StealthStrikeAvailable())
                return;
            damage = (int)(damage * StealthDamage);
            velocity *= StealthSpeed;
            knockback *= StealthKnockback;
        }

        /// <summary>Shot of the 2022 weapon; true: a plain projectile is fired on top.</summary>
        protected virtual bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) => true;

        // Never lets Calamity's own Shoot run
        public sealed override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Fire(item, player, source, position, velocity, type, damage, knockback))
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// <see cref="OldWeapon{T}"/> whose class has gained methods since 2022 (weapon held by a projectile, magazine, right click...): they are
    /// switched off, the ones written here decide alone.
    /// </summary>
    public abstract class OldGun<T> : OldWeapon<T> where T : ModItem
    {
        private delegate bool AskPlayer(T self, Player player);
        private delegate bool AskAmmo(T self, Item ammo, Player player);
        private delegate void Act(T self, Player player);
        private delegate void Style(T self, Player player, Rectangle heldItemFrame);
        private delegate float Speed(T self, Player player);
        private delegate void Stats(T self, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback);

        /// <summary>Chance not to consume ammo.</summary>
        protected virtual float AmmoSaved => 0f;

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player) => Main.rand.NextFloat() >= AmmoSaved;

        public override void Load()
        {
            base.Load();
            Replace(nameof(ModItem.CanUseItem), (AskPlayer _, T _, Player _) => true);
            Replace(nameof(ModItem.AltFunctionUse), (AskPlayer _, T _, Player _) => false);
            Replace(nameof(ModItem.CanConsumeAmmo), (AskAmmo _, T _, Item _, Player _) => true);
            Replace(nameof(ModItem.HoldItem), (Act _, T _, Player _) => { });
            Replace(nameof(ModItem.UseItemFrame), (Act _, T _, Player _) => { });
            Replace(nameof(ModItem.UseAnimation), (Act _, T _, Player _) => { });
            Replace(nameof(ModItem.UseStyle), (Style _, T _, Player _, Rectangle _) => { });
            Replace(nameof(ModItem.UseTimeMultiplier), (Speed _, T _, Player _) => 1f);
            Replace(nameof(ModItem.UseSpeedMultiplier), (Speed _, T _, Player _) => 1f);
            Replace(nameof(ModItem.ModifyShootStats), (Stats _, T _, Player _, ref Vector2 _, ref Vector2 _, ref int _, ref int _, ref float _) => { });
        }

        protected static void Replace(string method, Delegate with)
        {
            if (typeof(T).GetMethod(method, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) is { } current)
                MonoModHooks.Add(current, with);
        }
    }

    /// <summary><see cref="OldGun{T}"/> for a weapon that hits with its blade: what Calamity does on a hit is switched off too.</summary>
    public abstract class OldSword<T> : OldGun<T> where T : ModItem
    {
        private delegate void HitNPC(T self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void HitPlayer(T self, Player player, Player target, Player.HurtInfo hurtInfo);
        private delegate void ModifyHit(T self, Player player, NPC target, ref NPC.HitModifiers modifiers);
        private delegate void Effects(T self, Player player, Rectangle hitbox);
        private delegate void Hitbox(T self, Player player, ref Rectangle hitbox, ref bool noHitbox);

        public override void Load()
        {
            base.Load();
            Replace(nameof(ModItem.OnHitNPC), (HitNPC _, T _, Player _, NPC _, NPC.HitInfo _, int _) => { });
            Replace(nameof(ModItem.OnHitPvp), (HitPlayer _, T _, Player _, Player _, Player.HurtInfo _) => { });
            Replace(nameof(ModItem.ModifyHitNPC), (ModifyHit _, T _, Player _, NPC _, ref NPC.HitModifiers _) => { });
            Replace(nameof(ModItem.MeleeEffects), (Effects _, T _, Player _, Rectangle _) => { });
            Replace(nameof(ModItem.UseItemHitbox), (Hitbox _, T _, Player _, ref Rectangle _, ref bool _) => { });
        }
    }

    /// <summary>Fires every weapon of <see cref="OldWeapon{T}"/> during the self-test, with and without a stealth strike.</summary>
    public class OldWeapons : ModSystem
    {
        internal static readonly List<Func<int>> Items = new();

        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        public override void Unload() => Items.Clear();

        private static void Check(SelfTest test)
        {
            if (!FandomMode.IsFull)
            {
                test.Expect(Items.Count == 0, "weapons of 2022: Full Fandom only");
                return;
            }
            Player saved = Main.player[Main.myPlayer];
            Vector2 screen = Main.screenPosition;
            NPC[] others = Main.npc.Where(n => n.active).ToArray();
            foreach (NPC npc in others)
                npc.active = false;
            Vector2 start = new(Main.maxTilesX * 8f, 3200f);
            int fine = 0;
            foreach (int type in Items.Select(t => t()))
            {
                Item item = new(type);
                string name = item.ModItem.Name;
                try
                {
                    int normal = FireOnce(item, start, false), stealth = FireOnce(item, start, true);
                    // A gun may fire its own ammo, a sword may only act when its blade hits
                    bool legacy = item.useAmmo > 0 || item.shoot == ProjectileID.None || ProjectileLoader.GetProjectile(item.shoot) is { Mod.Name: "CalamityFandom" };
                    if (legacy && normal > 0 && (stealth > 0 || !item.CountsAsClass<RogueDamageClass>()))
                        fine++;
                    else
                        test.Expect(false, $"{name}, weapon of 2022: {normal} damage, stealth strike {stealth}, own projectile {legacy}");
                }
                catch (Exception e)
                {
                    test.Expect(false, $"{name}, weapon of 2022: {e.GetType().Name} {e.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("CalamityFandom"))?.Trim()}");
                }
            }
            foreach (NPC npc in others)
                npc.active = true;
            Main.player[Main.myPlayer] = saved;
            Main.screenPosition = screen;
            test.Expect(fine == Items.Count, $"weapons of 2022: {fine} of {Items.Count} fire and hit");
        }

        /// <summary>
        /// Uses the weapon once at a large target 7 blocks away and returns the damage dealt in four seconds. The button is held for two seconds; the
        /// second use is the stealth strike of Spy weapons, the right click of the others.
        /// </summary>
        internal static int FireOnce(Item item, Vector2 start, bool stealth)
        {
            foreach (Projectile projectile in Main.projectile)
                projectile.active = false;
            Player player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer, active = true, Center = start, selectedItem = 0 };
            player.inventory[0] = item;
            if (item.Calamity().UsesCharge)
                item.Calamity().Charge = item.Calamity().MaxCharge;
            player.statLife = player.statLifeMax2 = 500;
            player.statMana = player.statManaMax2 = 400;
            // The staffs that need several minion slots
            player.maxMinions = 10;
            player.maxTurrets = 3;
            if (stealth)
            {
                player.Calamity().wearingRogueArmor = true;
                player.Calamity().rogueStealthMax = player.Calamity().rogueStealth = 1f;
            }
            NPC target = Main.npc[NPC.NewNPC(new EntitySource_WorldEvent(), (int)start.X, (int)start.Y, NPCID.TargetDummy)];
            target.width = target.height = 80;
            target.Center = start + new Vector2(120f, 0f);
            // The cursor is on the target
            Main.screenPosition = target.Center;
            // A minion summoned exactly at the center of its target would have no direction to take
            if (item.CountsAsClass(DamageClass.Summon))
                Main.screenPosition += new Vector2(-24f, -16f);
            Main.mouseX = Main.mouseY = 0;
            target.immortal = false;
            target.life = target.lifeMax = 10000000;
            target.damage = 1;
            Vector2 position = player.Center, velocity = new(item.shootSpeed, 0f);
            int type = item.shoot, damage = item.damage;
            float knockback = item.knockBack;
            player.channel = true;
            player.itemAnimation = player.itemAnimationMax = player.itemTime = player.itemTimeMax = item.useAnimation;
            if (stealth && !item.CountsAsClass<RogueDamageClass>() && ItemLoader.AltFunctionUse(item, player))
                player.altFunctionUse = 2;
            if (item.useAmmo > 0)
            {
                player.inventory[54] = new Item(ContentSamples.ItemsByType.Values.First(i => i.ammo == item.useAmmo).type, 999);
                player.PickAmmo(item, out type, out float speed, out damage, out knockback, out _, true);
                velocity = new(speed, 0f);
            }
            ItemLoader.HoldItem(item, player);
            ItemLoader.ModifyShootStats(item, player, ref position, ref velocity, ref type, ref damage, ref knockback);
            if (item.shoot > ProjectileID.None || item.useAmmo > 0)
                ItemLoader.Shoot(item, player, new EntitySource_ItemUse_WithAmmo(player, item, 0), position, velocity, type, damage, knockback);
            // The rocks of Roxcalibur rise far above the target: it is put on their way
            if (item.ModItem is Roxcalibur)
                target.Center = start + new Vector2(75f, -135f);
            // The turret only lays its mines next to blocks, and there are none here
            if (item.ModItem is DreadmineStaff)
                Projectile.NewProjectile(new EntitySource_WorldEvent(), target.Center + new Vector2(-60f, 0f), Vector2.Zero, ModContent.ProjectileType<LegacyDreadmine>(), damage, knockback, Main.myPlayer);
            BaseIdleHoldoutProjectile.CheckForEveryHoldout(player);
            // The blade itself deals nothing here: only what it causes is counted
            if (!item.noMelee && ItemLoader.CanHitNPC(item, player, target) != false)
                ItemLoader.OnHitNPC(item, player, target, new NPC.HitInfo { SourceDamage = damage, Damage = damage, Knockback = knockback, HitDirection = 1 }, damage);
            for (int tick = 0; tick < 240; tick++)
            {
                player.channel = tick < 120;
                player.itemAnimation = Math.Max(0, player.itemAnimation - 1);
                // Counted again by the minions of the player at every frame
                player.slotsMinions = 0f;
                player.numMinions = 0;
                for (int i = 0; i < Main.maxProjectiles; i++)
                    if (Main.projectile[i].active)
                        Main.projectile[i].Update(i);
                target.velocity = Vector2.Zero;
                for (int i = 0; i < target.immune.Length; i++)
                    target.immune[i] = Math.Max(0, target.immune[i] - 1);
            }
            int dealt = target.lifeMax - target.life;
            // Grand Dad only changes its target
            if (target.knockBackResist > 1f)
                dealt++;
            foreach (Projectile projectile in Main.projectile)
                projectile.active = false;
            foreach (NPC npc in Main.ActiveNPCs)
                npc.active = false;
            return dealt;
        }
    }
}
