using System;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using CalamityFandom.Common.WikiData;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

// Batch BI (29/11): 14 wiki "coverings" (infobox values, effects from the prose). Sources not in the game yet
// (TODO with them): Exodygen (Exo Gel), The Forbidden Lantern (Shattered Module), Pathogen, Carcinogen, Hydrogen, Oxygen,
// Ionogen, Phytogen (their souls); Elemental and Archmage quests not done.

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>Wiki: The Progression.txt — +10% max mana; each damage taken gives back half as mana (Storm Weaver, 10%).</summary>
    public class TheProgression : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<Turquoise>();
        protected override int SellCopper => 240000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statManaMax2 += player.statManaMax / 10;
            player.GetModPlayer<WikiCoverings1129Player>().Progression = true;
        }
    }

    /// <summary>
    /// [technique] The Progression: `gen_loot.py` only reads the first infobox of a page and the Storm Weaver's loot
    /// is on the second ("Unarmored"); added by hand, 10% on the head (not in the bag), kept in Full Fandom.
    /// </summary>
    public class TheProgressionDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
            => entity.type == ModContent.NPCType<CalamityMod.NPCs.StormWeaver.StormWeaverHead>();

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var rule = ItemDropRule.Common(ModContent.ItemType<TheProgression>(), 10);
            npcLoot.Add(rule);
            WikiLoot.Keep.Add(rule);
        }
    }

    /// <summary>
    /// Orbits (Elementary / Calamitous Orbit): 5 essence minions, one slot each, that fire fast bolts
    /// ignoring defense; Vaporfied at 10%.
    /// </summary>
    public abstract class EssenceOrbitCovering : WikiCovering
    {
        /// <summary>Damage of a bolt, frames between two bolts, Vaporfied duration.</summary>
        public abstract int BoltDamage { get; }
        public abstract int BoltDelay { get; }
        public abstract int VaporTicks { get; }

        protected void KeepOrbiters(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            int type = ModContent.ProjectileType<Projectiles.WikiBI.EssenceOrbiter>();
            player.AddBuff(ModContent.BuffType<Buffs.EssenceOrbitBuff>(), 2);
            for (int i = 0; i < 5; i++)
            {
                if (Main.projectile.Any(p => p.active && p.owner == player.whoAmI && p.type == type && (int)p.ai[0] == i))
                    continue;
                int p = Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, type,
                    (int)player.GetTotalDamage<SummonDamageClass>().ApplyTo(BoltDamage), 0f, player.whoAmI, i, BoltDelay, VaporTicks);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = BoltDamage;
            }
        }
    }

    /// <summary>
    /// Wiki: Elementary Orbit.txt — +10% max life and mana; 5 essence minions (1 slot each), fast bolts,
    /// ~55 DPS without defense, Vaporfied 1.5 s (10%). [choix] 11 damage every 12 frames per minion.
    /// </summary>
    public class ElementaryOrbit : EssenceOrbitCovering
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellCopper => 500000;
        public override int BoltDamage => 11;
        public override int BoltDelay => 12;
        public override int VaporTicks => 90;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += player.statLifeMax / 10;
            player.statManaMax2 += player.statManaMax / 10;
            KeepOrbiters(player);
        }
    }

    /// <summary>
    /// Wiki: Calamitous Orbit.txt — 5 essence minions (1 slot each), ~44 DPS, Vaporfied 10% (1 s in the infobox,
    /// 4 s in the text: infobox). [choix] 11 damage every 15 frames. Recipe in a `Crafting recipe` template (Ancient
    /// Minipulator): not in the registers, no source.
    /// </summary>
    public class CalamitousOrbit : EssenceOrbitCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 20000;
        public override int BoltDamage => 11;
        public override int BoltDelay => 15;
        public override int VaporTicks => 60;

        public override void UpdateAccessory(Player player, bool hideVisual) => KeepOrbiters(player);
    }

    /// <summary>
    /// Wiki: Bloodred Alliance.txt — 15 defense, +20% damage, +2 minions, +25% regeneration, max life and mana,
    /// -25% contact damage taken, healing potions +20%; a Blood Demon that hits fast (200 per hit, Bleeding).
    /// [choix] One hit every 10 frames; enemy Bleeding = Calamity's Heavy Bleeding. Rarity "C2" → 0.
    /// </summary>
    public class BloodredAlliance : WikiCovering
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 2000000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.defense = 15;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.2f;
            player.maxMinions += 2;
            player.statLifeMax2 += player.statLifeMax / 4;
            player.statManaMax2 += player.statManaMax / 4;
            player.GetModPlayer<WikiCoverings1129Player>().Bloodred = true;
            Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<Projectiles.WikiBI.BloodDemon>(), ModContent.BuffType<Buffs.BloodDemonBuff>(), 200);
        }
    }

    /// <summary>
    /// Wiki: Exo Gel.txt — Expert (Exodygen): +50 defense, +200 HP, +2 minions, +1 luck, +50 stealth, infinite flight,
    /// infinite breath underwater, -25% mana cost, a little light. [choix] "+50 stealth" = +50% max
    /// stealth; infinite flight = wings always full (wings needed).
    /// </summary>
    public class ExoGel : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Expert;
        protected override int SellCopper => 10000000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.defense = 50;
            Item.expert = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += 200;
            player.maxMinions += 2;
            player.luck += 1f;
            player.Calamity().rogueStealthMax += 0.5f;
            player.wingTime = player.wingTimeMax;
            player.gills = true;
            player.manaCost -= 0.25f;
            Lighting.AddLight(player.Center, 0.4f, 0.4f, 0.4f);
        }
    }

    /// <summary>
    /// Wiki: Treasured Family Pendant.txt — +50% acceleration and deceleration, +8% damage reduction applied
    /// after everything else, a little light; 1 underground gold chest out of 30. [choix] Added to gold chests at
    /// world generation (new worlds only).
    /// </summary>
    public class TreasuredFamilyPendant : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 10000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<WikiCoverings1129Player>().Pendant = true;
            Lighting.AddLight(player.Center, 0.5f, 0.4f, 0.2f);
        }
    }

    /// <summary>
    /// Wiki: Lul.txt — "lul": invulnerable to almost everything (not to drowning or Yharon's Infernadoes). No source.
    /// [technique] Damage that goes through Player.Hurt is cancelled; drowning does not go through it.
    /// </summary>
    public class Lul : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 0;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Lul = true;
    }

    /// <summary>
    /// Wiki: Shattered Module.txt — -8% damage; all attacks inflict Shattered Mechanism 1 s (not before it
    /// ends): -50% knockback resistance and the enemy is immobilized; weaker against bosses (no knockback
    /// change). [choix] Bosses are not immobilized, only slowed; "-50% resistance" = knockback x1.5.
    /// </summary>
    public class ShatteredModule : WikiCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 20000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) -= 0.08f;
            player.GetModPlayer<WikiCoverings1129Player>().Shattered = true;
        }
    }

    /// <summary>Elemental quest souls (Quest rarity): quest items that can be worn.</summary>
    public abstract class ElementalSoul : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Quest;
        protected override int SellCopper => 50000;
    }

    /// <summary>
    /// Wiki: Soul of Pathogen.txt — a stream of blood drains the nearest player or town NPC and heals the wearer,
    /// until it dies. [choix] Town NPCs only (no other players), within 50 blocks: 2 HP every 20 frames.
    /// </summary>
    public class SoulofPathogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Pathogen = true;
    }

    /// <summary>Wiki: Soul of Carcinogen.txt — the player has a cigarette in the mouth. [choix] Smoke near the head.</summary>
    public class SoulofCarcinogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!hideVisual && Main.rand.NextBool(12))
                Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 10f, -14f), DustID.Smoke, new Vector2(0f, -0.8f), 120, default, 0.7f).noGravity = true;
        }
    }

    /// <summary>Wiki: Soul of Hydrogen.txt — lava and honey touched by the player turn into water.</summary>
    public class SoulofHydrogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Point a = (player.position - new Vector2(16f)).ToTileCoordinates(), b = (player.BottomRight + new Vector2(16f)).ToTileCoordinates();
            for (int x = a.X; x <= b.X; x++)
                for (int y = a.Y; y <= b.Y; y++)
                {
                    if (!WorldGen.InWorld(x, y, 1))
                        continue;
                    Tile t = Main.tile[x, y];
                    if (t.LiquidAmount > 0 && (t.LiquidType == LiquidID.Lava || t.LiquidType == LiquidID.Honey))
                    {
                        t.LiquidType = LiquidID.Water;
                        WorldGen.SquareTileFrame(x, y);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.sendWater(x, y);
                    }
                }
        }
    }

    /// <summary>
    /// Wiki: Soul of Oxygen.txt — using a summon weapon launches gusts of wind that push hard, without damage.
    /// [choix] 3 gusts towards the cursor; not bosses.
    /// </summary>
    public class SoulofOxygen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Oxygen = true;
    }

    /// <summary>
    /// Wiki: Soul of Ionogen.txt — in flight, lightning sometimes strikes the player and hurts the NPCs on screen around them (base
    /// damage of the held item); not underground. [choix] Once every 3 s of flight; the player is not hurt.
    /// </summary>
    public class SoulofIonogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Ionogen = true;
    }

    /// <summary>Wiki: Soul of Phytogen.txt — mining an ore gives +20% pickaxe damage for 10 s.</summary>
    public class SoulofPhytogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Phytogen = true;
    }

    public class WikiCoverings1129Player : ModPlayer
    {
        public bool Progression, Bloodred, Pendant, Lul, Shattered, Pathogen, Oxygen, Ionogen, Phytogen;
        public int PhytoTime, IonoTimer, DrainTimer;

        public override void ResetEffects() => Progression = Bloodred = Pendant = Lul = Shattered = Pathogen = Oxygen = Ionogen = Phytogen = false;

        public override void PostUpdateRunSpeeds()
        {
            if (Pendant)
            {
                Player.runAcceleration *= 1.5f;
                Player.runSlowdown *= 1.5f;
            }
        }

        public override void UpdateLifeRegen()
        {
            if (Bloodred && Player.lifeRegen > 0)
                Player.lifeRegen += Player.lifeRegen / 4;
        }

        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            if (Bloodred)
                healValue = (int)(healValue * 1.2f);
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (Bloodred)
                modifiers.FinalDamage *= 0.75f;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Pendant)
                modifiers.FinalDamage *= 0.92f;
        }

        public override bool FreeDodge(Player.HurtInfo info) => Lul;

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Progression)
                return;
            int mana = info.Damage / 2;
            Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + mana);
            if (Player.whoAmI == Main.myPlayer)
                Player.ManaEffect(mana);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Shatter(target);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => Shatter(target);

        private void Shatter(NPC target)
        {
            int buff = ModContent.BuffType<Buffs.ShatteredMechanism>();
            if (Shattered && !target.HasBuff(buff))
                target.AddBuff(buff, 60);
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (PhytoTime > 0 && item.pick > 0)
                damage *= 1.2f;
        }

        public override void PostUpdate()
        {
            if (PhytoTime > 0)
                PhytoTime--;
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Oxygen && Player.itemAnimation == Player.itemAnimationMax && Player.itemAnimationMax > 0 && Player.HeldItem.CountsAsClass(DamageClass.Summon))
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Player.SafeDirectionTo(Main.MouseWorld).RotatedBy(i * 0.25f) * 12f,
                        ModContent.ProjectileType<Projectiles.WikiBI.OxygenGust>(), 0, 0f, Player.whoAmI);
            if (Ionogen && Player.velocity.Y != 0f && Player.wingTime < Player.wingTimeMax && (Player.ZoneOverworldHeight || Player.ZoneSkyHeight))
            {
                if (++IonoTimer >= 180)
                {
                    IonoTimer = 0;
                    Lightning();
                }
            }
            if (Pathogen && ++DrainTimer >= 20)
            {
                DrainTimer = 0;
                Drain();
            }
        }

        private void Lightning()
        {
            SoundEngine.PlaySound(SoundID.Thunder, Player.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDustPerfect(Player.Center - new Vector2(Main.rand.NextFloat(-8f, 8f), i * 20f), DustID.Electric, Vector2.Zero, 0, default, 1.4f).noGravity = true;
            int damage = Player.HeldItem.damage;
            if (damage <= 0)
                return;
            var screen = new Rectangle((int)Player.Center.X - Main.screenWidth / 2, (int)Player.Center.Y - Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            foreach (NPC n in Main.ActiveNPCs)
                if (n.CanBeChasedBy() && screen.Intersects(n.Hitbox))
                {
                    n.SimpleStrikeNPC(damage, 0, false, 0f, DamageClass.Default);
                    n.AddBuff(BuffID.Electrified, 60);
                }
        }

        private void Drain()
        {
            NPC victim = Main.npc.Where(n => n.active && n.townNPC && n.Distance(Player.Center) < 800f).OrderBy(n => n.Distance(Player.Center)).FirstOrDefault();
            if (victim == null)
                return;
            victim.SimpleStrikeNPC(2, 0, false, 0f, DamageClass.Default, true);
            Player.Heal(2);
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(Vector2.Lerp(victim.Center, Player.Center, i / 8f), DustID.Blood, Vector2.Zero, 0, default, 1f).noGravity = true;
        }
    }

    /// <summary>Soul of Phytogen: an ore mined by the local player starts the 10 s bonus.</summary>
    public class PhytogenTile : GlobalTile
    {
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail || effectOnly || Main.netMode == NetmodeID.Server || !TileID.Sets.Ore[type])
                return;
            Player p = Main.LocalPlayer;
            var mp = p.GetModPlayer<WikiCoverings1129Player>();
            if (mp.Phytogen && p.Distance(new Vector2(i * 16 + 8, j * 16 + 8)) < 400f)
                mp.PhytoTime = 600;
        }
    }

    /// <summary>Treasured Family Pendant: 1 underground gold chest out of 30 (new worlds).</summary>
    public class PendantChests : ModSystem
    {
        public override void PostWorldGen()
        {
            foreach (Chest chest in Main.chest)
            {
                if (chest == null || chest.y < Main.worldSurface)
                    continue;
                Tile t = Main.tile[chest.x, chest.y];
                if (t.TileType != TileID.Containers || t.TileFrameX / 36 != 1 || !WorldGen.genRand.NextBool(30))
                    continue;
                for (int s = 0; s < Chest.maxItems; s++)
                    if (chest.item[s].IsAir)
                    {
                        chest.item[s].SetDefaults(ModContent.ItemType<TreasuredFamilyPendant>());
                        break;
                    }
            }
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Accessory minion buffs: kept up by the accessory only (they drop when it is removed).</summary>
    public class EssenceOrbitBuff : ModBuff
    {
        public override string Texture => "CalamityMod/Items/Materials/EssenceofSunlight";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
    }

    public class BloodDemonBuff : EssenceOrbitBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Bleeding;
    }

    /// <summary>Shattered Mechanism (Shattered Module): immobilizes for 1 s (bosses: slowed), knockback x1.5 except bosses.</summary>
    public class ShatteredMechanism : WikiDebuff
    {
        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            if (npc.boss)
                npc.velocity *= 0.9f;
            else
                npc.GetGlobalNPC<ExoFreezeNPC>().Frozen = true;
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Electric, 0f, 0f, 0, default, 0.7f).noGravity = true;
        }
    }

    public class ShatteredMechanismNPC : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (!npc.boss && npc.HasBuff(ModContent.BuffType<ShatteredMechanism>()))
                modifiers.Knockback *= 1.5f;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.WikiBI
{
    /// <summary>Essence minion: ai[0] = spot (0-4), ai[1] = frames between two bolts, ai[2] = Vaporfied duration.</summary>
    public class EssenceOrbiter : Weapons1119m.WikiMinion
    {
        private static readonly string[] Textures = { "EssenceofSunlight", "EssenceofEleum", "EssenceofHavoc", "AscendantSpiritEssence", "UnholyEssence" };

        public override string Texture => "CalamityMod/Items/Materials/EssenceofSunlight";
        protected override int BuffType => ModContent.BuffType<Buffs.EssenceOrbitBuff>();

        public override void AI()
        {
            if (!KeepAlive())
                return;
            float angle = Projectile.ai[0] / 5f * MathHelper.TwoPi + Main.GlobalTimeWrappedHourly * 1.5f;
            Projectile.Center = Owner.Center + angle.ToRotationVector2() * 70f;
            Projectile.velocity = Vector2.Zero;
            NPC target = Projectile.Center.MinionHoming(800f, Owner);
            if (target != null && Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] >= Projectile.ai[1])
            {
                Projectile.localAI[0] = 0f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 18f, ModContent.ProjectileType<OrbitBolt>(),
                    Projectile.damage, 0f, Projectile.owner, Projectile.ai[2], Projectile.ai[0]);
            }
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>("CalamityMod/Items/Materials/" + Textures[(int)Projectile.ai[0] % 5]).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, 0f, tex.Size() / 2f, 0.8f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Essence bolt: ignores defense, Vaporfied for ai[0] frames (10%).</summary>
    public class OrbitBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private static readonly int[] Dusts = { DustID.GoldFlame, DustID.IceTorch, DustID.RedTorch, DustID.PurpleTorch, DustID.Shadowflame };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = false;
        }

        public override void AI() => Dust.NewDustPerfect(Projectile.Center, Dusts[(int)Projectile.ai[1] % 5], Vector2.Zero, 0, default, 1f).noGravity = true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DefenseEffectiveness *= 0f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(10))
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Vaporfied>(), (int)Projectile.ai[0]);
        }
    }

    /// <summary>Blood Demon (Bloodred Alliance): rushes at the target and hits it fast (200, Heavy Bleeding).</summary>
    public class BloodDemon : Weapons1119m.WikiMinion
    {
        protected override int BuffType => ModContent.BuffType<Buffs.BloodDemonBuff>();
        protected override float Slots => 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (!KeepAlive())
                return;
            NPC target = Projectile.Center.MinionHoming(900f, Owner);
            if (target == null)
                Idle();
            else
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 16f, 0.15f);
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HeavyBleeding>(), 180);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, 0f, tex.Size() / 2f, 0.6f,
                Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Gust of wind (Soul of Oxygen): pushes enemies that are not bosses hard, without damage.</summary>
    public class OxygenGust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(12f, 12f), DustID.Cloud, Projectile.velocity * 0.3f, 150, default, 1f).noGravity = true;
            foreach (NPC n in Main.ActiveNPCs)
                if (!n.friendly && !n.boss && n.knockBackResist > 0f && n.Hitbox.Intersects(Projectile.Hitbox) && Projectile.localAI[0] != n.whoAmI + 1)
                {
                    n.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 14f * n.knockBackResist + new Vector2(0f, -3f);
                    n.netUpdate = true;
                }
        }
    }

    public class WikiCoverings1129Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                Mod cal = ModLoader.GetMod("CalamityMod");
                foreach (string n in new[] { "EssenceofSunlight", "EssenceofEleum", "EssenceofHavoc", "AscendantSpiritEssence", "UnholyEssence" })
                    t.Expect(cal.FileExists("Items/Materials/" + n + ".rawimg") || cal.FileExists("Items/Materials/" + n + ".png"), $"texture d'essence {n}");
                var rates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.StormWeaver.StormWeaverHead>(), false))
                    r.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                t.Expect(rates.Any(r => r.itemId == ModContent.ItemType<Items.Accessories.TheProgression>()), "le Storm Weaver lâche The Progression");
            });
        }
    }
}
