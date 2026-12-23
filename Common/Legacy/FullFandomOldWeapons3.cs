using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Tools.ClimateChange;
using CalamityMod.Items.Weapons.DraedonsArsenal;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Summon;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Fourth batch of 23/12 of items whose page describes another version: Full Fandom only, same rule as <see cref="FullFandomOldShots"/>.
    /// Projectiles: Content/Legacy/Projectiles/LegacyShots1223d.cs. Tooltips: tools/gen_tooltips.py.
    /// - Wiki: Exoblade.txt — swung sword that fires five beams, one effect per color.
    /// - Wiki: Rusty Beacon Prototype.txt — drone that follows the cursor.
    /// - Wiki: Star Swallower Containment Unit.txt — frog that spits acid (Calamity made it an Aqueous Hunter Drone).
    /// - Wiki: Mutated Truffle.txt — covering that summons a mini Old Duke (Calamity made it a weapon).
    /// - Wiki: Wulfrum Digging Turtle.txt — walking mine, or decoy on right click.
    /// - Wiki: Cosmolight.txt — next dawn, noon, dusk or midnight.
    /// - Wiki: Celestial Jewel.txt — regeneration under debuffs, defense and teleport key (<see cref="OldCoveringsPlayer"/>).
    /// </summary>
    public class FullFandomOldWeapons3 : GlobalItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is Exoblade or RustyBeaconPrototype or AqueousHunterDrone
            or MutatedTruffle or WulfrumDiggingTurtle or Cosmolight or InfectedJewel;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<AqueousHunterDrone>()] = 1f;
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<MutatedTruffle>()] = 0f;
        }

        public override void SetDefaults(Item item)
        {
            switch (item.ModItem)
            {
                case Exoblade:
                    item.shoot = ModContent.ProjectileType<LegacyExoBeam>();
                    item.noUseGraphic = false;
                    item.channel = false;
                    item.UseSound = SoundID.Item1;
                    break;
                case RustyBeaconPrototype:
                    item.shoot = ModContent.ProjectileType<LegacyRustyDrone>();
                    item.buffType = ModContent.BuffType<LegacyRustyDroneBuff>();
                    item.sentry = false;
                    break;
                case AqueousHunterDrone:
                    item.shoot = ModContent.ProjectileType<LegacyStarSwallowerSummon>();
                    item.buffType = ModContent.BuffType<LegacyStarSwallowerBuff>();
                    item.UseSound = SoundID.Item15;
                    item.ArmorPenetration = 0;
                    break;
                case MutatedTruffle:
                    item.accessory = true;
                    item.shoot = ProjectileID.None;
                    item.buffType = 0;
                    item.mana = 0;
                    item.useStyle = ItemUseStyleID.None;
                    item.UseSound = null;
                    break;
                case WulfrumDiggingTurtle:
                    item.shoot = ModContent.ProjectileType<LegacyWulfrumTurtle>();
                    break;
                case Cosmolight:
                    item.channel = false;
                    break;
            }
        }

        public override bool CanUseItem(Item item, Player player) => item.ModItem switch
        {
            Exoblade => player.altFunctionUse != 2,
            MutatedTruffle => false,
            WulfrumDiggingTurtle => player.ownedProjectileCounts[item.shoot] < LegacyWulfrumTurtle.MaxActive,
            Cosmolight => player.altFunctionUse != 2 && !CalamityPlayer.areThereAnyDamnBosses,
            _ => true,
        };

        public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
        {
            if (item.ModItem is not Exoblade)
                return;
            if (Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.TerraBlade, 0f, 0f, 100, new Color(0, 255, 255));
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.owner == player.whoAmI && projectile.ModProjectile is LegacyExobladeSwing swing)
                    swing.Blade = hitbox;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            switch (item.ModItem)
            {
                case Exoblade:
                    // One hitbox per swing: with a held button, the previous swing has no idle frame to end on
                    Projectile swing = Projectile.NewProjectileDirect(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<LegacyExobladeSwing>(), damage, knockback, player.whoAmI);
                    swing.timeLeft = System.Math.Max(2, player.itemAnimationMax);
                    for (int kind = 0; kind < ExobladeEffects.Kinds; kind++)
                    {
                        // Page: fast red beam, slow blue one
                        float speed = kind switch { ExobladeEffects.Red => 1.3f, ExobladeEffects.Blue => 0.6f, _ => 1f };
                        Projectile.NewProjectile(source, position, velocity.RotatedBy((kind - 2) * 0.12f) * speed, type, (int)(damage * 0.5f), knockback / 3f, player.whoAmI, kind);
                    }
                    return false;
                case RustyBeaconPrototype:
                    player.AddBuff(item.buffType, 2);
                    // A single drone: a second one would only repeat the same aura
                    foreach (Projectile projectile in Main.ActiveProjectiles)
                        if (projectile.owner == player.whoAmI && projectile.type == type)
                            projectile.Kill();
                    Projectile.NewProjectile(source, player.Center - Vector2.UnitY * 24f, Vector2.Zero, type, damage, knockback, player.whoAmI);
                    return false;
                case AqueousHunterDrone:
                    Vector2 cursor = player.ClampedMouseWorld();
                    if (Collision.SolidCollision(cursor - new Vector2(19f, 15f), 38, 30))
                        cursor = player.Center;
                    player.AddBuff(item.buffType, 2);
                    int frog = Projectile.NewProjectile(source, cursor, Vector2.Zero, type, damage, knockback, player.whoAmI);
                    if (Main.projectile.IndexInRange(frog))
                        Main.projectile[frog].originalDamage = item.damage;
                    return false;
                case WulfrumDiggingTurtle:
                    bool decoy = player.altFunctionUse == 2;
                    // Calamity does not consume the item on right click, which detonates its own turtles
                    if (decoy && --item.stack <= 0)
                        item.TurnToAir();
                    Projectile.NewProjectile(source, position, decoy ? new Vector2(player.direction * 2f, 0f) : velocity, type, damage, knockback, player.whoAmI, decoy.ToInt());
                    return false;
                default:
                    return true;
            }
        }

        public override bool? UseItem(Item item, Player player)
        {
            if (item.ModItem is not Cosmolight)
                return null;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                (bool day, int time) = NextTime(Main.dayTime, Main.time);
                Main.SkipToTime(time, day);
            }
            return true;
        }

        /// <summary>Next of dawn, noon, dusk and midnight.</summary>
        internal static (bool Day, int Time) NextTime(bool day, double time)
        {
            int half = (int)(day ? Main.dayLength : Main.nightLength) / 2;
            return time < half ? (day, half) : (!day, 0);
        }

        // Runs after Calamity's own effect
        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            OldCoveringsPlayer coverings = player.GetModPlayer<OldCoveringsPlayer>();
            if (item.ModItem is InfectedJewel)
            {
                coverings.Jewel = true;
                player.Calamity().infectedJewel = false;
                if (coverings.Debuffed)
                    player.statDefense += OldCoveringsPlayer.DebuffDefense;
            }
            else if (item.ModItem is MutatedTruffle)
            {
                coverings.Truffle = coverings.TruffleWorn = true;
                if (player.whoAmI != Main.myPlayer)
                    return;
                player.AddBuff(ModContent.BuffType<LegacyMiniOldDukeBuff>(), 3600);
                int duke = ModContent.ProjectileType<LegacyYoungDuke>();
                if (player.ownedProjectileCounts[duke] > 0)
                    return;
                int damage = (int)player.GetTotalDamage<SummonDamageClass>().ApplyTo(item.damage);
                Projectile minion = Projectile.NewProjectileDirect(player.GetSource_Accessory(item), player.Center, Vector2.Zero, duke, damage, 6.5f, player.whoAmI);
                minion.originalDamage = item.damage;
            }
        }

        private static void Check(Debug.SelfTest test)
        {
            static Item Sample<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()];
            Item blade = Sample<Exoblade>(), beacon = Sample<RustyBeaconPrototype>(), frog = Sample<AqueousHunterDrone>(), truffle = Sample<MutatedTruffle>(), turtle = Sample<WulfrumDiggingTurtle>();
            test.Expect(blade.shoot == ModContent.ProjectileType<LegacyExoBeam>() && blade.damage == 1680 && blade.useAnimation == 11 && !blade.noUseGraphic && !blade.noMelee,
                $"Exoblade: swung sword of the page ({blade.damage}, {blade.useAnimation})");
            test.Expect(beacon.shoot == ModContent.ProjectileType<LegacyRustyDrone>() && beacon.mana == 2 && !beacon.sentry, "Rusty Beacon Prototype: drone of the page");
            test.Expect(frog.shoot == ModContent.ProjectileType<LegacyStarSwallowerSummon>() && frog.damage == 24 && frog.useAnimation == 30, $"Star Swallower: frog of the page ({frog.damage}, {frog.useAnimation})");
            test.Expect(truffle.accessory && truffle.damage == 1200 && truffle.shoot == ProjectileID.None, $"Mutated Truffle: covering of the page ({truffle.damage})");
            test.Expect(turtle.shoot == ModContent.ProjectileType<LegacyWulfrumTurtle>() && turtle.damage == 200, $"Wulfrum Digging Turtle: mine of the page ({turtle.damage})");
            test.Expect(NextTime(true, 100) == (true, 27000) && NextTime(true, 27000) == (false, 0) && NextTime(false, 0) == (false, 16200) && NextTime(false, 20000) == (true, 0),
                "Cosmolight: noon, dusk, midnight, dawn");

            // Same precaution as the previous batch: the empty player of the server has no data
            Player saved = Main.player[Main.myPlayer], player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer };
            bool[] before = Main.projectile.Select(p => p.active).ToArray();
            Item held = new(ModContent.ItemType<Exoblade>());
            ItemLoader.Shoot(held, player, new EntitySource_ItemUse_WithAmmo(player, held, 0), new Vector2(3200f, 3200f), Vector2.UnitX * 15f, held.shoot, 1000, 1f);
            List<Projectile> shots = Main.projectile.Where((p, i) => i < before.Length && p.active && !before[i]).ToList();
            int colors = shots.Where(p => p.ModProjectile is LegacyExoBeam).Select(p => (int)p.ai[0]).Distinct().Count(), swings = shots.Count(p => p.ModProjectile is LegacyExobladeSwing);
            NPC dummy = NPC.NewNPCDirect(new EntitySource_WorldEvent(), 3200, 3200, NPCID.Zombie);
            Projectile swingShot = shots.FirstOrDefault(p => p.ModProjectile is LegacyExobladeSwing);
            if (swingShot != null)
                ExobladeEffects.OnHit(swingShot, ExobladeEffects.Orange, dummy, ExobladeEffects.TrueMeleeModifier);
            Projectile blast = Main.projectile.FirstOrDefault(p => p.active && p.ModProjectile is LegacyExoBlast);
            int blastDamage = blast?.damage ?? 0;
            int frozen = LegacyExoFreezeBlast.Freeze(dummy.Center + Vector2.UnitX * 600f), spared = LegacyExoFreezeBlast.Freeze(dummy.Center + Vector2.UnitX * 60000f);
            int irradiated = LegacyRustyDrone.Irradiate(dummy.Center + Vector2.UnitX * 300f, LegacyRustyDrone.NearRadius);
            dummy.active = false;
            foreach (Projectile projectile in Main.projectile.Where((p, i) => i < before.Length && p.active && !before[i]).ToArray())
                projectile.active = false;
            Main.player[Main.myPlayer] = saved;
            test.Expect(colors == ExobladeEffects.Kinds && swings == 1, $"Exoblade: {colors} beam colors and {swings} blade per swing");
            test.Expect(blastDamage == (int)(1000 * ExobladeEffects.BlastShare * ExobladeEffects.TrueMeleeModifier), $"Exoblade: explosion of the blade at 230% ({blastDamage})");
            test.Expect(frozen >= 1 && spared == 0, $"Exoblade: a kill freezes within 40 tiles ({frozen}, {spared})");
            test.Expect(irradiated >= 1, $"Rusty Beacon Prototype: irradiates within 20 tiles near the cursor ({irradiated})");
        }
    }

    /// <summary>Celestial Jewel and Mutated Truffle as their pages describe them.</summary>
    public class OldCoveringsPlayer : ModPlayer
    {
        /// <summary>Page: 11 more defense and 2 more life regeneration while a debuff deals damage.</summary>
        public const int DebuffDefense = 11, Regen = 2, DebuffRegen = 4;

        public static ModKeybind TeleportKey { get; private set; }

        public bool Jewel, Truffle;
        /// <summary>Kept until the buffs of the next frame, which are updated before the accessories.</summary>
        public bool TruffleWorn;
        public bool Debuffed { get; private set; }

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => TeleportKey = KeybindLoader.RegisterKeybind(Mod, "AstralTeleport", "P");

        public override void Unload() => TeleportKey = null;

        public override void ResetEffects()
        {
            TruffleWorn = Truffle;
            Jewel = Truffle = false;
        }

        // Called once the debuffs have set the regeneration
        public override void UpdateLifeRegen()
        {
            Debuffed = Player.lifeRegen < 0;
            if (!Jewel || !Debuffed)
                return;
            Player.lifeRegen += DebuffRegen;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Jewel || Player.dead || CalamityPlayer.areThereAnyDamnBosses || TeleportKey is not { JustPressed: true })
                return;
            // Like a Teleportation Potion: the server picks the place in multiplayer
            if (Main.netMode == NetmodeID.SinglePlayer)
                Player.TeleportationPotion();
            else
                NetMessage.SendData(MessageID.RequestTeleportationByServer);
            SoundEngine.PlaySound(SoundID.Item6, Player.Center);
        }
    }
}
