using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Projectiles.Weapons1119m;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 01/12 (11): wiki coverings: Determination Breaker, Brain of the Legendary, Jewel Core, Void Artifact, Butcher's
// Glove. Missing sources: the Esserwyrm (Jewel Core).

namespace CalamityFandom.Content.Items.Accessories.Lot1201
{
    /// <summary>
    /// Wiki: Determination Breaker.txt (historical content, wiki recipe) — no more invincibility after a hit; touching
    /// lava kills instantly.
    /// </summary>
    public class DeterminationBreaker : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 80);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<CoveringsPlayer1201>().Determination = true;
    }

    /// <summary>
    /// Wiki: Brain of the Legendary.txt (historical content) — +25 defense, +20% damage, +25% damage reduction, Rage +2 s,
    /// +20% max life, +50% mining speed, +4 minions, minions have a 5% chance of Confused, +40% summon damage,
    /// Little Blood Demons (40 contact damage) for each minion slot, Adrenaline damage +20%.
    /// [choix] One Little Blood Demon per max minion slot ("for every minion slot"), which takes no slot; they circle the player and rush at the nearest enemy.
    /// </summary>
    public class BrainoftheLegendary : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 44;
            Item.accessory = true;
            Item.defense = 25;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.2f;
            player.endurance += 0.25f;
            player.statLifeMax2 += player.statLifeMax / 5;
            player.pickSpeed -= 0.5f;
            player.maxMinions += 4;
            player.GetDamage(DamageClass.Summon) += 0.4f;
            var cal = player.Calamity();
            cal.RageDuration += 120;
            if (cal.adrenalineModeActive)
                player.GetDamage(DamageClass.Generic) += 0.2f;
            var mp = player.GetModPlayer<CoveringsPlayer1201>();
            mp.Brain = true;
            mp.Demons = Math.Max(mp.Demons, player.maxMinions);
        }
    }

    /// <summary>Wiki: Jewel Core.txt (historical content) — 20% chance of Evercold 3 s on each attack. Dropped by the Esserwyrm (TODO).</summary>
    public class JewelCore : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 48;
            Item.accessory = true;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(gold: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<CoveringsPlayer1201>().Jewel = true;
    }

    /// <summary>
    /// Wiki: Void Artifact.txt (historical content) — +100% max life, "elementals" no longer attack them, an ally (Void Man)
    /// throws void orbs that inflict Nullified (= Envoidment) 3 s. [choix] "Elementals": Granite Elementals, Sand
    /// Elementals and Cosmic Elementals no longer deal damage to them; the prose's "double xp" matches nothing in
    /// Terraria (not done); an orb every 40 frames at 200 damage.
    /// </summary>
    public class VoidArtifact : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 52;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += player.statLifeMax;
            player.GetModPlayer<CoveringsPlayer1201>().Void = true;
        }
    }

    /// <summary>
    /// Wiki: Butcher's Glove.txt — a melee hit causes bleeding for 3 s (30 HP/s); each hit adds to the bleeding up to a
    /// threshold (150 base); at the threshold, blood explosion (8 blocks, goes through everything, 150 fixed damage, then the rest of the bleeding
    /// × 1.5 at once); the slower the weapon, the stronger the bleeding and the lower the threshold. "Machete" key: machete on
    /// a chain (little gravity, does not hurt); it pulls the player towards what it touches; on an enemy, the player goes through it and
    /// causes a stronger explosion (12 blocks, 750 × melee bonus, Vulnerability Hex 2 s); holding up to 2 s
    /// increases damage, duration and speed; pressing again brings it back; on return, Weak Hands 2 s (no more machete). Revengeance.
    /// [choix] Bleeding per hit = 30 × (use time / 20); threshold = 150 × 20 / use time (at least 60).
    /// </summary>
    public class ButchersGlove : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 40;
            Item.accessory = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (CalamityWorld.revenge)
                player.GetModPlayer<CoveringsPlayer1201>().Butcher = true;
        }
    }

    public class CoveringsPlayer1201 : ModPlayer
    {
        public bool Determination, Brain, Jewel, Void, Butcher;
        public int Demons, MacheteCharge;
        public static ModKeybind MacheteKey;

        public override void Load() => MacheteKey = KeybindLoader.RegisterKeybind(Mod, "ButcherMachete", "Q");
        public override void Unload() => MacheteKey = null;

        public override void ResetEffects()
        {
            Determination = Brain = Jewel = Void = Butcher = false;
            Demons = 0;
        }

        public override void PostUpdateEquips()
        {
            if (Determination)
            {
                Player.immuneTime = Math.Min(Player.immuneTime, 0);
                if (Player.lavaWet && !Player.dead && Player.whoAmI == Main.myPlayer)
                    Player.KillMe(PlayerDeathReason.ByOther(2), 9999, 0);
            }
            if (Player.whoAmI != Main.myPlayer)
                return;
            Summon(Brain, ModContent.ProjectileType<LittleBloodDemon>(), Demons, 40);
            Summon(Void, ModContent.ProjectileType<VoidManAlly>(), 1, 200);
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (Determination)
                Player.immuneTime = 0;
        }

        private void Summon(bool on, int type, int count, int damage)
        {
            int have = Player.ownedProjectileCounts[type];
            if (!on || have >= count)
                return;
            for (int i = have; i < count; i++)
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, type, damage, 2f, Player.whoAmI, i);
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot)
        {
            // Void Artifact: "elementals" no longer attack them
            if (Void && (npc.type is NPCID.GraniteFlyer or NPCID.SandElemental || npc.type == ModContent.NPCType<Legacy.NPCs.NormalNPCs.CosmicElemental>()))
                return false;
            return true;
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, item.DamageType, item.useAnimation);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) =>
            OnAnyHit(target, proj.DamageType, Player.HeldItem.useAnimation);

        private void OnAnyHit(NPC target, DamageClass type, int useTime)
        {
            if (Jewel && Main.rand.NextBool(5))
                target.AddBuff(ModContent.BuffType<Evercold>(), 180);
            if (Butcher && type.CountsAsClass(DamageClass.Melee))
                target.GetGlobalNPC<ButcherBleed>().Add(target, Player, useTime);
            if (Brain && type.CountsAsClass(DamageClass.Summon) && Main.rand.NextBool(20))
                target.AddBuff(BuffID.Confused, 180);
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Butcher || MacheteKey == null)
                return;
            int machete = ModContent.ProjectileType<ButcherMachete>();
            if (MacheteKey.JustPressed && Player.ownedProjectileCounts[machete] > 0)
            {
                // Pressing again: the machete comes back at once
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.owner == Player.whoAmI && p.type == machete)
                        p.ai[0] = 2f;
                return;
            }
            if (MacheteKey.Current && !Player.HasBuff<WeakHands>() && Player.ownedProjectileCounts[machete] == 0)
                MacheteCharge = Math.Min(120, MacheteCharge + 1);
            if (MacheteKey.JustReleased && MacheteCharge > 0)
            {
                float power = 1f + MacheteCharge / 120f;
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX) * 16f * power,
                    machete, 0, 0f, Player.whoAmI, 0f, power);
                MacheteCharge = 0;
            }
        }
    }

    /// <summary>Butcher's Glove bleeding: builds up to the threshold, then blood explosion.</summary>
    public class ButcherBleed : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public float Stored;
        public int Timer, Owner = -1;

        public void Add(NPC npc, Player player, int useTime)
        {
            float slow = Math.Max(0.5f, useTime / 20f);
            Stored += 30f * slow;
            Timer = 180;
            Owner = player.whoAmI;
            float threshold = Math.Max(60f, 150f / slow);
            if (Stored >= threshold && Main.myPlayer == player.whoAmI)
            {
                Projectile.NewProjectile(player.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<ButcherSanguineExplosion>(), 150, 0f, player.whoAmI, 8 * 16f);
                npc.SimpleStrikeNPC((int)(Stored * 1.5f), 0, false, 0f, null, false, 0, true);
                Stored = 0f;
            }
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (Timer <= 0)
                return;
            Timer--;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= 60;
            if (damage < 10)
                damage = 10;
            if (Timer == 0)
                Stored = 0f;
        }
    }

    /// <summary>Blood explosion (ai[0] = radius; ai[1] = 1: the strong one, with Vulnerability Hex).</summary>
    public class ButcherSanguineExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 4;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Vector2 c = Projectile.Center;
            Projectile.width = Projectile.height = (int)(Projectile.ai[0] * 2f);
            Projectile.Center = c;
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = -0.4f, Volume = 1.2f }, c);
            for (int i = 0; i < 50; i++)
                Dust.NewDustPerfect(c, DustID.Blood, Main.rand.NextVector2Circular(Projectile.ai[0] / 12f, Projectile.ai[0] / 12f), 0, default, 2f);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[1] > 0f)
                target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), (int)(120 * Projectile.ai[1]));
        }
    }

    /// <summary>Machete on a chain: ai[0] = 0 thrown, 1 hooked (block), 2 returning; ai[1] = power (1 to 2).</summary>
    public class ButcherMachete : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BladeofGrass;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private Player Owner => Main.player[Projectile.owner];

        public override bool? CanDamage() => Projectile.ai[0] == 0f ? null : false;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetMaxDamage(1);

        public override void AI()
        {
            Player p = Owner;
            Projectile.rotation += 0.4f;
            switch (Projectile.ai[0])
            {
                case 0:
                    Projectile.velocity.Y += 0.08f;
                    if (Projectile.Distance(p.Center) > 600f)
                        Projectile.ai[0] = 2f;
                    break;
                case 1:
                    // Hooked to a block: pulls the player like a grappling hook
                    Projectile.velocity = Vector2.Zero;
                    p.velocity = p.SafeDirectionTo(Projectile.Center) * 16f;
                    p.fallStart = (int)(p.position.Y / 16f);
                    if (p.Distance(Projectile.Center) < 40f)
                        Projectile.ai[0] = 2f;
                    break;
                default:
                    Projectile.tileCollide = false;
                    Projectile.velocity = Projectile.SafeDirectionTo(p.Center) * 22f;
                    if (Projectile.Distance(p.Center) < 30f)
                    {
                        p.AddBuff(ModContent.BuffType<WeakHands>(), 120);
                        Projectile.Kill();
                    }
                    break;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[0] = 1f;
                SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            }
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // On an enemy: the player is thrown through it, strong blood explosion
            Player p = Owner;
            p.velocity = p.SafeDirectionTo(target.Center) * 24f;
            p.immune = true;
            p.immuneTime = Math.Max(p.immuneTime, 30);
            if (Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ButcherSanguineExplosion>(),
                    (int)(p.GetTotalDamage(DamageClass.Melee).ApplyTo(750) * Projectile.ai[1]), 0f, Projectile.owner, 12 * 16f, Projectile.ai[1]);
            Projectile.ai[0] = 2f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player p = Owner;
            Vector2 to = Projectile.Center - p.MountedCenter;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, p.MountedCenter - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(120, 120, 130),
                to.ToRotation(), new Vector2(0f, 0.5f), new Vector2(to.Length(), 2f), SpriteEffects.None);
            return true;
        }
    }

    /// <summary>Little Blood Demon: circles the player and rushes at the nearby enemy (contact 40); takes no minion slot.</summary>
    public class LittleBloodDemon : ModProjectile
    {
        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.scale = 0.6f;
        }

        protected virtual bool Keep(CoveringsPlayer1201 mp) => mp.Brain && Projectile.ai[0] < mp.Demons;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            var mp = owner.GetModPlayer<CoveringsPlayer1201>();
            if (owner.dead || !Keep(mp))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            NPC target = Projectile.Center.MinionHoming(600f, owner);
            if (target != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 14f, 0.08f);
            else
            {
                Vector2 spot = owner.Center + (Main.GlobalTimeWrappedHourly * 2f + Projectile.ai[0] * 0.8f).ToRotationVector2() * 70f;
                Projectile.velocity = (spot - Projectile.Center) * 0.15f;
            }
            Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
        }
    }

    /// <summary>Void Man (Void Artifact): floats near the player and throws void orbs (Nullified / Envoidment 3 s).</summary>
    public class VoidManAlly : LittleBloodDemon
    {
        protected override bool Keep(CoveringsPlayer1201 mp) => mp.Void;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0.8f;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            var mp = owner.GetModPlayer<CoveringsPlayer1201>();
            if (owner.dead || !Keep(mp))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Vector2 spot = owner.Center + new Vector2(-owner.direction * 50f, -50f);
            Projectile.velocity = (spot - Projectile.Center) * 0.12f;
            Projectile.spriteDirection = owner.direction;
            NPC target = Projectile.Center.MinionHoming(800f, owner);
            if (target != null && Main.myPlayer == Projectile.owner && ++Projectile.localAI[0] % 40 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 10f, ModContent.ProjectileType<VoidOrb>(),
                    Projectile.damage, 1f, Projectile.owner);
        }
    }

    public class VoidOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 800f, 10f, 15f);
            Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, Color.Black, 1.4f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Envoidment>(), 180);
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Weak Hands (Butcher's Glove): no more machete for 2 s.</summary>
    public class WeakHands : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Weak;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>
    /// Wiki: Envoidment.txt (Void Artifact's "Nullified") — defense and damage reduction at 0; after 3 s, life loss
    /// that rises by one point per frame (1 HP/s at first, 900 HP/s at most after 15 s).
    /// </summary>
    public class Envoidment : WikiDebuff
    {
        public override int NPCDefenseLoss(NPC npc, int buffTime) => npc.defense;

        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            npc.Calamity().DR = 0f;
            var g = npc.GetGlobalNPC<EnvoidmentNPC>();
            g.Time++;
            if (g.Time > 180)
            {
                int loss = Math.Min(900, g.Time - 180);
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= loss * 2;
            }
        }
    }

    public class EnvoidmentNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int Time;

        public override void ResetEffects(NPC npc)
        {
            if (!npc.HasBuff(ModContent.BuffType<Envoidment>()))
                Time = 0;
        }
    }
}
