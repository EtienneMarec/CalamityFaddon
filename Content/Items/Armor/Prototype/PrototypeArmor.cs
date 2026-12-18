using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

// Prototype armor (03/12): 6 pieces (Dress, Springs, 4 helmets), wiki recipes (Aquatic Hypercomputer Vault).
// Worn look: Calamity's Hydrothermic armor (one head per helmet; docs/SPRITES.md).
// Choices: docs/decisions.md, "Prototype armor".

namespace CalamityFandom.Content.Items.Armor.Prototype
{
    /// <summary>Magic weapon families targeted by the helmets (classification: docs/decisions.md).</summary>
    public enum MagicKind { None, Wand, Gun, Tome, Unique }

    public abstract class PrototypePiece : StandInArmor
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 50000;

        public static MagicKind KindOf(Item item)
        {
            if (item == null || item.IsAir || item.damage <= 0 || !item.CountsAsClass(DamageClass.Magic))
                return MagicKind.None;
            if (Item.staff[item.type])
                return MagicKind.Wand;
            if (item.noUseGraphic || item.channel || item.useStyle != ItemUseStyleID.Shoot)
                return MagicKind.Unique;
            // Image shape (item size on the server): clearly wider than tall = firearm
            float w = item.width, h = item.height;
            if (!Main.dedServ)
            {
                Main.instance.LoadItem(item.type);
                Texture2D tex = TextureAssets.Item[item.type].Value;
                w = tex.Width;
                h = tex.Height / Math.Max(1, Main.itemAnimations[item.type]?.FrameCount ?? 1);
            }
            return w >= h * 1.2f ? MagicKind.Gun : MagicKind.Tome;
        }
    }

    /// <summary>Helmet: 11 defense, +6% magic crit, damage × 1.15 (× 1.2 for the Knight) on one weapon family.</summary>
    public abstract class PrototypeHelm : PrototypePiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override int Defense => 11;
        public abstract PrototypeHead Head { get; }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 6;
            player.GetModPlayer<PrototypePlayer>().HelmKind = Head;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<PrototypeDress>() && legs.type == ModContent.ItemType<PrototypeSprings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.Items." + Name + ".SetBonus",
                CalamityKeybinds.ArmorSetBonusHotKey.TooltipHotkeyString());
            var pp = player.GetModPlayer<PrototypePlayer>();
            pp.SetWorn = true;
            pp.SetHead = Head;
        }
    }

    public enum PrototypeHead { None, Siberian, Turret, Knight, Headphoned }

    /// <summary>
    /// Wiki: Prototype Armor.txt — mage set (Dress + Springs + a helmet). Set: each hit taken drops a
    /// lightning bolt on enemies (200% of the damage taken, Electrified 6 s). Siberian Helm: wands × 1.15; set bonus
    /// key: the wand in hand orbits you (6 at most, comes back after 20 s, fires with you at half
    /// damage for 50% more mana, -2 defense and -3 regeneration each).
    /// </summary>
    public class PrototypeSiberianHelm : PrototypeHelm
    {
        protected override string Worn => "Hydrothermic/HydrothermicHeadSummon";
        public override PrototypeHead Head => PrototypeHead.Siberian;
    }

    /// <summary>Turret Helm: magic firearms × 1.15; set: bubbles (ammo fired as magic), +2 mana per magic weapon.</summary>
    public class PrototypeTurretHelm : PrototypeHelm
    {
        protected override string Worn => "Hydrothermic/HydrothermicHeadRanged";
        public override PrototypeHead Head => PrototypeHead.Turret;
    }

    /// <summary>Knight Helm: "unique" magic weapons × 1.2; set: fast wheel for 2 s, or big charged jump (key held).</summary>
    public class PrototypeKnightHelm : PrototypeHelm
    {
        protected override string Worn => "Hydrothermic/HydrothermicHeadMelee";
        public override PrototypeHead Head => PrototypeHead.Knight;
    }

    /// <summary>Headphoned Helm: tomes × 1.15 (tooltip; "magic guns" in the stats); set: grazing projectiles.</summary>
    public class PrototypeHeadphonedHelm : PrototypeHelm
    {
        protected override string Worn => "Hydrothermic/HydrothermicHeadMagic";
        public override PrototypeHead Head => PrototypeHead.Headphoned;
    }

    /// <summary>Dress: 16 defense, +12% magic damage and crit, +40 mana, 10% of max mana restored each second.</summary>
    public class PrototypeDress : PrototypePiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Hydrothermic/HydrothermicArmor";
        protected override int Defense => 16;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.GetCritChance(DamageClass.Magic) += 12;
            player.statManaMax2 += 40;
            player.GetModPlayer<PrototypePlayer>().Dress = true;
        }
    }

    /// <summary>Springs: 8 defense, +8% speed, +12% jump speed, +4 jump height, auto jump.</summary>
    public class PrototypeSprings : PrototypePiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "Hydrothermic/HydrothermicSubligar";
        protected override int Defense => 8;

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.08f;
            player.jumpSpeedBoost += 0.6f;
            Player.jumpHeight += 4;
            player.autoJump = true;
        }
    }

    public class PrototypePlayer : ModPlayer
    {
        public bool SetWorn, Dress;
        public PrototypeHead SetHead, HelmKind;
        private float manaAcc;

        // Siberian: orbiting wands (item + time left)
        public readonly List<Item> Wands = new();
        public readonly List<int> WandTimers = new();
        // Knight: wheel and charged jump
        public int WheelTime, WheelCooldown, KeyHeld;
        // Headphoned: graze stacks (time left on each), cooldown
        public readonly List<int> Grazes = new();
        public int GrazeCooldown;

        public override void ResetEffects()
        {
            SetWorn = Dress = false;
            SetHead = HelmKind = PrototypeHead.None;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            var key = CalamityKeybinds.ArmorSetBonusHotKey;
            if (!SetWorn || key == null || Player.dead || Player.CCed)
            {
                KeyHeld = 0;
                return;
            }
            switch (SetHead)
            {
                case PrototypeHead.Siberian when key.JustPressed:
                    SendWand();
                    break;
                case PrototypeHead.Headphoned when key.JustPressed:
                    Graze();
                    break;
                case PrototypeHead.Knight:
                    if (key.Current)
                        KeyHeld++;
                    else if (key.JustReleased)
                    {
                        if (KeyHeld < 60)
                        {
                            if (WheelTime <= 0 && WheelCooldown <= 0)
                            {
                                WheelTime = 120;
                                SoundEngine.PlaySound(SoundID.Item23, Player.Center);
                            }
                        }
                        else if (Player.velocity.Y == 0f)
                        {
                            // Charged jump: distance × 2 to × 4 (one second of charge = +100%), height ∝ speed²
                            float k = 2f + Math.Min(KeyHeld - 60, 120) / 60f;
                            Player.velocity.Y = -(float)Math.Sqrt(0.8f * k * 96f) * Player.gravDir;
                            SoundEngine.PlaySound(SoundID.Item61, Player.Center);
                        }
                        KeyHeld = 0;
                    }
                    break;
            }
        }

        public override void PostUpdateEquips()
        {
            if (Dress)
            {
                manaAcc += Player.statManaMax2 * 0.1f / 60f;
                int add = (int)manaAcc;
                manaAcc -= add;
                Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + add);
            }

            // Siberian: -2 defense, -3 regeneration per wand; back after 20 s or when the set is removed
            for (int i = Wands.Count - 1; i >= 0; i--)
                if (--WandTimers[i] <= 0 || SetHead != PrototypeHead.Siberian)
                    ReturnWand(i);
            Player.statDefense -= 2 * Wands.Count;
            if (Wands.Count > 0)
            {
                int ring = ModContent.ProjectileType<PrototypeWandRing>();
                if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[ring] == 0)
                    Projectile.NewProjectile(Player.GetSource_FromThis("PrototypeSet"), Player.Center, Vector2.Zero, ring, 0, 0f, Player.whoAmI);
            }

            // Turret: +2 mana per magic weapon (ModifyManaCost)
            // Knight: wheel
            if (WheelCooldown > 0)
                WheelCooldown--;
            if (WheelTime > 0)
            {
                if (SetHead != PrototypeHead.Knight)
                    WheelTime = 1;
                if (--WheelTime == 0)
                    WheelCooldown = 60;
                Player.moveSpeed += 0.7f;
                Player.runAcceleration *= 1.5f;
                Player.runSlowdown *= 1.5f;
                Player.GetAttackSpeed(DamageClass.Generic) -= 0.2f;
                Player.jumpHeight = Math.Max(0, Player.jumpHeight - 6);
                Player.jumpSpeedBoost -= 0.4f;
                Player.wingTime = 0;
                Player.rocketTime = 0;
                Player.noFallDmg = false;
                if (Player.mount.Active)
                    Player.mount.Dismount(Player);
                Player.RemoveAllGrapplingHooks();
                if (Player.dashDelay > 0)
                    Player.dashDelay--;
            }
            if (SetHead == PrototypeHead.Knight && KeyHeld >= 60 && Player.velocity.Y == 0f)
            {
                Player.velocity.X *= 0.8f;
                if (Main.rand.NextBool(3))
                    Dust.NewDust(Player.BottomLeft, Player.width, 4, DustID.Electric, 0f, -2f, 0, default, 0.8f);
            }

            // Headphoned: 3-tile circle, stacks that run out one by one after 5 s
            if (GrazeCooldown > 0)
                GrazeCooldown--;
            for (int i = Grazes.Count - 1; i >= 0; i--)
                if (--Grazes[i] <= 0)
                    Grazes.RemoveAt(i);
            if (SetHead == PrototypeHead.Headphoned)
            {
                Player.GetDamage(DamageClass.Magic) += 0.04f * Grazes.Count;
                Player.GetCritChance(DamageClass.Magic) += 2 * Grazes.Count;
                if (Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Unit() * 48f, DustID.BlueTorch, Vector2.Zero, 0, default, 0.8f);
                    d.noGravity = true;
                }
            }
            else
                Grazes.Clear();
        }

        public override void UpdateLifeRegen()
        {
            if (Wands.Count > 0)
                Player.lifeRegen -= 3 * Wands.Count;
        }

        public override void PostUpdate()
        {
            // The wheel: the player spins on themselves
            if (WheelTime > 0)
            {
                Player.fullRotation += Player.velocity.X * 0.06f;
                Player.fullRotationOrigin = Player.Size / 2f;
            }
            else if (Player.fullRotation != 0f && Player.mount.Active == false && Player.sleeping.isSleeping == false)
                Player.fullRotation = 0f;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            MagicKind kind = PrototypePiece.KindOf(item);
            switch (HelmKind)
            {
                case PrototypeHead.Siberian when kind == MagicKind.Wand:
                case PrototypeHead.Turret when kind == MagicKind.Gun:
                case PrototypeHead.Headphoned when kind == MagicKind.Tome:
                    damage *= 1.15f;
                    break;
                case PrototypeHead.Knight when kind == MagicKind.Unique:
                    damage *= 1.2f;
                    break;
            }
        }

        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            if (SetHead == PrototypeHead.Turret && item.CountsAsClass(DamageClass.Magic) && item.mana > 0)
                mult += 2f / item.mana;
        }

        public override void PostItemCheck()
        {
            if (Player.whoAmI != Main.myPlayer || !Player.ItemAnimationJustStarted)
                return;
            Item held = Player.HeldItem;
            if (held.damage <= 0)
                return;
            // Siberian: each wand fires towards the cursor (half damage, 50% more mana)
            for (int i = 0; i < Wands.Count; i++)
            {
                Item wand = Wands[i];
                if (wand.shoot <= ProjectileID.None || !Player.CheckMana(wand, (int)Math.Ceiling(wand.mana * 1.5f), true))
                    continue;
                Vector2 from = PrototypeWandRing.WandPosition(Player, i, Wands.Count);
                Vector2 vel = (Main.MouseWorld - from).SafeNormalize(Vector2.UnitX) * Math.Max(wand.shootSpeed, 6f);
                Projectile.NewProjectile(Player.GetSource_ItemUse(wand), from, vel, wand.shoot, Player.GetWeaponDamage(wand) / 2, wand.knockBack, Player.whoAmI);
            }
            // Turret: 5-6 bubbles per magic firearm shot
            if (SetHead == PrototypeHead.Turret && PrototypePiece.KindOf(held) == MagicKind.Gun)
            {
                int count = Main.rand.Next(5, 7);
                Vector2 dir = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX);
                for (int k = 0; k < count; k++)
                    Projectile.NewProjectile(Player.GetSource_ItemUse(held), Player.Center + dir * 20f,
                        dir.RotatedByRandom(0.5f) * Main.rand.NextFloat(3f, 6f), ModContent.ProjectileType<PrototypeBubble>(),
                        Math.Max(1, Player.GetWeaponDamage(held) / 5), 0f, Player.whoAmI);
            }
        }

        // Set: a hit taken drops lightning on nearby enemies (200% of the damage taken, Electrified 6 s)
        public override void OnHurt(Player.HurtInfo info)
        {
            if (!SetWorn || Player.whoAmI != Main.myPlayer)
                return;
            int damage = info.Damage * 2;
            foreach (NPC npc in Main.npc.Where(n => n.CanBeChasedBy() && n.Distance(Player.Center) < 800f)
                .OrderBy(n => n.Distance(Player.Center)).Take(3).ToList())
            {
                for (int k = 0; k < 30; k++)
                {
                    Dust d = Dust.NewDustPerfect(npc.Center - new Vector2(Main.rand.NextFloat(-6f, 6f), k * 16f), DustID.Electric, Vector2.Zero, 0, default, 1.2f);
                    d.noGravity = true;
                }
                npc.SimpleStrikeNPC(damage, Player.direction, false, 0f, DamageClass.Default);
                npc.AddBuff(BuffID.Electrified, 360);
            }
            SoundEngine.PlaySound(SoundID.Item122, Player.Center);
        }

        private void SendWand()
        {
            Item held = Player.HeldItem;
            if (Wands.Count >= 6 || Player.selectedItem == 58 || PrototypePiece.KindOf(held) != MagicKind.Wand || held.channel)
                return;
            Wands.Add(held.Clone());
            WandTimers.Add(1200);
            held.TurnToAir();
            SoundEngine.PlaySound(SoundID.Item8, Player.Center);
        }

        private void ReturnWand(int i)
        {
            Item wand = Wands[i];
            Wands.RemoveAt(i);
            WandTimers.RemoveAt(i);
            if (Player.whoAmI == Main.myPlayer)
            {
                // Back into the inventory (prefix kept); dropped on the ground if the inventory is full
                Item rest = Player.GetItem(Player.whoAmI, wand, GetItemSettings.InventoryEntityToPlayerInventorySettings);
                if (!rest.IsAir)
                    DropHelper.DropItemClone(Player.GetSource_FromThis("PrototypeWand"), rest, Player.Center);
            }
        }

        private void Graze()
        {
            if (GrazeCooldown > 0)
                return;
            Projectile target = Main.projectile.FirstOrDefault(p => p.active && p.hostile && p.damage > 0 && p.Distance(Player.Center) <= 48f + p.width / 2f);
            if (target == null)
                return;
            GrazeCooldown = 120;
            if (Grazes.Count >= 5)
                Grazes.RemoveAt(0);
            Grazes.Add(300);
            SoundEngine.PlaySound(SoundID.Item93, target.Center);
            for (int k = 0; k < 12; k++)
                Dust.NewDustPerfect(target.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f).noGravity = true;
            // Each graze slows all enemies (4% per stack, 80% of their speed at the lowest)
            int slow = ModContent.BuffType<PrototypeGrazeSlow>();
            foreach (NPC npc in Main.npc)
            {
                if (!npc.active || npc.friendly || npc.lifeMax <= 5)
                    continue;
                int idx = npc.FindBuffIndex(slow);
                int time = Math.Min((idx >= 0 ? npc.buffTime[idx] : 0) + 300, 1500);
                npc.AddBuff(slow, time);
            }
        }

        // Orbiting wands are given back when leaving the world
        public override void SaveData(TagCompound tag)
        {
            if (Wands.Count > 0)
                tag["prototypeWands"] = Wands.Select(ItemIO.Save).ToList();
        }

        public override void LoadData(TagCompound tag)
        {
            Wands.Clear();
            WandTimers.Clear();
            foreach (TagCompound t in tag.GetList<TagCompound>("prototypeWands"))
            {
                Wands.Add(ItemIO.Load(t));
                WandTimers.Add(1);
            }
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            for (int i = Wands.Count - 1; i >= 0; i--)
                ReturnWand(i);
            WheelTime = 0;
        }
    }

    /// <summary>Graze slowdown: 4% per remaining 5 s slice (one stack runs out every 5 s).</summary>
    public class PrototypeGrazeSlow : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Slow;

        public override void SetStaticDefaults() => Main.debuff[Type] = true;
    }

    public class PrototypeGrazeSlowNPC : GlobalNPC
    {
        public override void PostAI(NPC npc)
        {
            int idx = npc.FindBuffIndex(ModContent.BuffType<PrototypeGrazeSlow>());
            if (idx < 0)
                return;
            int stacks = Math.Min(5, (npc.buffTime[idx] + 299) / 300);
            npc.position -= npc.velocity * 0.04f * stacks;
        }
    }

    /// <summary>Turret Helm: all ammo fired counts as magic.</summary>
    public class PrototypeAmmoGlobal : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_ItemUse_WithAmmo && projectile.friendly && projectile.owner >= 0 && projectile.owner < Main.maxPlayers
                && Main.player[projectile.owner].GetModPlayer<PrototypePlayer>().SetHead == PrototypeHead.Turret)
                projectile.DamageType = DamageClass.Magic;
        }
    }

    /// <summary>Draws the Siberian Helm wands in a circle around the player, facing the cursor.</summary>
    public class PrototypeWandRing : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public static Vector2 WandPosition(Player p, int i, int count)
            => p.Center + (MathHelper.TwoPi * i / Math.Max(1, count) + Main.GlobalTimeWrappedHourly * 1.5f).ToRotationVector2() * 64f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.GetModPlayer<PrototypePlayer>().Wands.Count == 0)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.Center = owner.Center;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            var wands = owner.GetModPlayer<PrototypePlayer>().Wands;
            for (int i = 0; i < wands.Count; i++)
            {
                Main.instance.LoadItem(wands[i].type);
                Texture2D tex = TextureAssets.Item[wands[i].type].Value;
                Vector2 pos = WandPosition(owner, i, wands.Count);
                Vector2 aim = Projectile.owner == Main.myPlayer ? Main.MouseWorld : owner.Center + new Vector2(owner.direction, -1f) * 100f;
                // Wands are drawn diagonally (tip at the top right)
                float rot = (aim - pos).ToRotation() + MathHelper.PiOver4;
                Main.EntitySpriteDraw(tex, pos - Main.screenPosition, null, Lighting.GetColor(pos.ToTileCoordinates()), rot, tex.Size() / 2f, 0.9f, SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>
    /// Turret Helm bubble: with ammo (not gel) in the inventory, it fires it at the nearest enemy
    /// (90% chance not to consume it); otherwise it homes on the enemy and pops after 3 s (20% of the weapon's damage).
    /// </summary>
    public class PrototypeBubble : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.scale = 0.7f;
            Projectile.alpha = 80;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            Player owner = Main.player[Projectile.owner];
            NPC target = Projectile.Center.ClosestNPCAt(700f);
            if (++Projectile.ai[0] == 20f && Projectile.owner == Main.myPlayer && target != null)
            {
                Item ammo = FindAmmo(owner);
                if (ammo != null)
                {
                    Vector2 vel = Projectile.SafeDirectionTo(target.Center) * 12f;
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ammo.shoot,
                        Projectile.damage + ammo.damage, ammo.knockBack, Projectile.owner);
                    if (p.WithinBounds(Main.maxProjectiles))
                        Main.projectile[p].DamageType = DamageClass.Magic;
                    if (Main.rand.NextBool(10) && ammo.consumable && --ammo.stack <= 0)
                        ammo.TurnToAir();
                    Projectile.Kill();
                    return;
                }
            }
            if (target != null && Projectile.ai[0] > 20f)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 9f, 0.08f);
        }

        private static Item FindAmmo(Player p)
        {
            for (int i = 54; i < 58; i++)
                if (IsAmmo(p.inventory[i]))
                    return p.inventory[i];
            for (int i = 0; i < 54; i++)
                if (IsAmmo(p.inventory[i]))
                    return p.inventory[i];
            return null;
        }

        private static bool IsAmmo(Item it) => !it.IsAir && it.ammo != AmmoID.None && it.ammo != AmmoID.Gel && it.shoot > ProjectileID.None && it.damage > 0;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item54, Projectile.Center);
            for (int k = 0; k < 6; k++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue);
        }
    }
}
