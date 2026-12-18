using System;
using System.Collections.Generic;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Summon;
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

// Batch of 01/12 (8): wiki items that blocked recipes (reports/recipes.md): Plague Station, Regeterrence, Deck of
// Souls, Skyalcon Spallation.

namespace CalamityFandom.Content.Items.Lot1201b
{
    /// <summary>
    /// Wiki: Plague Station.txt — summons a flying throne (like the Cosmic Car Key's UFO): 51 mph horizontally and
    /// vertically, near-instant acceleration; "Exo Chair Speed Up" held: × 1.5, "Exo Chair Slow Down": × 0.75;
    /// goes through liquids and cobwebs. Dropped by The Plaguebringer Goliath (WikiLoot).
    /// [technique] "Slow Down": Calamity's key; "Speed Up": this mod's key (Calamity has none).
    /// 51 mph ≈ 10 px per frame (1 px per frame ≈ 5.11 mph; 20 before 04/12, conversion error).
    /// </summary>
    public class PlagueStation : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 1);
            Item.UseSound = SoundID.Item79;
            Item.mountType = ModContent.MountType<PlagueThroneMount>();
        }
    }

    public class PlagueChairBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<PlagueThroneMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }

    public class PlagueThroneMount : ModMount
    {
        public static ModKeybind SpeedUp;

        public override void Load()
        {
            SpeedUp = KeybindLoader.RegisterKeybind(Mod, "ExoChairSpeedUp", "LeftShift");
        }

        public override void Unload() => SpeedUp = null;

        public override void SetStaticDefaults()
        {
            MountData.buff = ModContent.BuffType<PlagueChairBuff>();
            MountData.heightBoost = 14;
            MountData.fallDamage = 0f;
            MountData.runSpeed = 10f;
            MountData.dashSpeed = 10f;
            MountData.acceleration = 1f;
            MountData.flightTimeMax = int.MaxValue;
            MountData.fatigueMax = int.MaxValue;
            MountData.jumpHeight = 10;
            MountData.jumpSpeed = 10f;
            MountData.blockExtraJumps = true;
            MountData.usesHover = true;
            MountData.totalFrames = 1;
            MountData.playerYOffsets = new[] { 14 };
            MountData.xOffset = 0;
            MountData.yOffset = -6;
            MountData.playerHeadOffset = 14;
            MountData.bodyFrame = 3;
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 12;
            MountData.standingFrameStart = 0;
            MountData.runningFrameCount = 1;
            MountData.runningFrameDelay = 12;
            MountData.runningFrameStart = 0;
            MountData.flyingFrameCount = 1;
            MountData.flyingFrameDelay = 12;
            MountData.flyingFrameStart = 0;
            MountData.inAirFrameCount = 1;
            MountData.inAirFrameDelay = 12;
            MountData.inAirFrameStart = 0;
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameStart = 0;
            MountData.idleFrameLoop = true;
            MountData.swimFrameCount = 1;
            MountData.swimFrameDelay = 12;
            MountData.swimFrameStart = 0;
            if (!Main.dedServ)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }

        public override void UpdateEffects(Player player)
        {
            float speed = 10f;
            if (CalamityKeybinds.ExoChairSlowdownHotkey?.Current == true)
                speed *= 0.75f;
            if (SpeedUp?.Current == true)
                speed *= 1.5f;
            Vector2 want = Vector2.Zero;
            if (player.controlLeft) want.X -= 1f;
            if (player.controlRight) want.X += 1f;
            if (player.controlUp || player.controlJump) want.Y -= 1f;
            if (player.controlDown) want.Y += 1f;
            player.velocity = Vector2.Lerp(player.velocity, want * speed, 0.35f);
            player.gravity = 0f;
            player.maxFallSpeed = speed;
            player.ignoreWater = true;
            player.webbed = false;
            player.stickyBreak = 0;
            player.noFallDmg = true;
            if (Main.rand.NextBool(4))
                Dust.NewDustPerfect(player.Bottom + new Vector2(Main.rand.NextFloat(-8f, 8f), 10f), DustID.GreenTorch, new Vector2(0f, 2f), 0, default, 1.2f).noGravity = true;
        }
    }

    /// <summary>
    /// Wiki: Regeterrence.txt — Revengeance covering: doubles life, half of which becomes soul cartridges; a hit
    /// taken opens a cartridge (reduced damage, bloody fireballs); the "Destroy" key crushes one (stronger balls,
    /// more stealth); 20 s to repair a crushed cartridge. Balls: Abyssal Flames and Vulnerability Hex 5 s.
    /// Dropped by the Hemogoblin Shark and the Blood Eel (20% in Revengeance, TODO: missing).
    /// [choix] 4 cartridges each worth one eighth of the doubled life (so max life stays the same, plus 4 buffers);
    /// an open cartridge halves the hit and also repairs in 20 s; 4 balls (8 at 200% when crushing) at 300 +
    /// 50% of the hit; crushing gives back 25% stealth.
    /// </summary>
    public class Regeterrence : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 40;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.HotPink>();
            Item.value = Item.sellPrice(platinum: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (CalamityWorld.revenge)
                player.GetModPlayer<RegeterrencePlayer>().Equipped = true;
        }
    }

    public class RegeterrencePlayer : ModPlayer
    {
        public const int Canisters = 4, RepairTime = 20 * 60;
        public static ModKeybind Destroy;

        public bool Equipped;
        public readonly int[] Repair = new int[Canisters];

        public override void Load() => Destroy = KeybindLoader.RegisterKeybind(Mod, "RegeterrenceDestroy", "X");
        public override void Unload() => Destroy = null;

        public override void ResetEffects() => Equipped = false;

        public int Intact
        {
            get
            {
                int n = 0;
                foreach (int r in Repair)
                    if (r <= 0)
                        n++;
                return n;
            }
        }

        private bool Open(bool crushed)
        {
            for (int i = 0; i < Canisters; i++)
                if (Repair[i] <= 0)
                {
                    Repair[i] = RepairTime;
                    return true;
                }
            return false;
        }

        public override void PostUpdateEquips()
        {
            if (!Equipped)
                return;
            // Doubled life, half of it in cartridges: max life does not change (the cartridges are the buffers)
            for (int i = 0; i < Canisters; i++)
                if (Repair[i] > 0)
                    Repair[i]--;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Equipped && Intact > 0)
                modifiers.FinalDamage *= 0.5f;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Equipped || !Open(false))
                return;
            Fireballs(4, 300 + info.Damage / 2);
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Equipped || Destroy == null || !Destroy.JustPressed || Intact <= 0 || !Open(true))
                return;
            Fireballs(8, (300 + Player.statLifeMax2 / 10) * 2);
            var cal = Player.Calamity();
            cal.rogueStealth = Math.Min(cal.rogueStealthMax, cal.rogueStealth + cal.rogueStealthMax * 0.25f);
            SoundEngine.PlaySound(SoundID.NPCDeath39, Player.Center);
        }

        private void Fireballs(int n, int damage)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ModContent.ItemType<Regeterrence>())), Player.Center,
                    (MathHelper.TwoPi * i / n).ToRotationVector2() * 9f, ModContent.ProjectileType<RegeterrenceFireball>(), damage, 2f, Player.whoAmI);
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (!Equipped || Main.gameMenu || drawInfo.shadow != 0f)
                return;
            // Cartridges above the head: red = intact
            for (int i = 0; i < Canisters; i++)
            {
                Vector2 pos = Player.Top + new Vector2((i - 1.5f) * 10f, -14f);
                Dust d = Dust.NewDustPerfect(pos, DustID.Blood, Vector2.Zero, Repair[i] <= 0 ? 0 : 200, default, 0.8f);
                d.noGravity = true;
                d.fadeIn = 0f;
            }
        }
    }

    /// <summary>Bloody fireball (Regeterrence): homing, Abyssal Flames and Vulnerability Hex 5 s.</summary>
    public class RegeterrenceFireball : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 10)
                CalamityUtils.HomeInOnNPC(Projectile, true, 800f, 12f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<AbyssalFlames>(), 300);
            target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), 300);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>
    /// Wiki: Deck of Souls.txt — fast talismans without gravity that stick to enemies (3 at most per enemy) and release
    /// homing souls (50% of base damage). Stealth strike: talisman at 80%, more souls once stuck
    /// (40% each), and souls that stay along its path (80%). [choix] One soul every 40 frames for 6 s (two
    /// on a stealth strike); one path soul every 6 frames. Item image: the talisman's (the wiki does not have
    /// the icon, `docs/SPRITES.md`).
    /// </summary>
    public class DeckofSouls : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 22;
            Item.damage = 93;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(silver: 12);
            Item.shoot = ModContent.ProjectileType<PhantomTalisman>();
            Item.shootSpeed = 18f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            var proj = Projectile.NewProjectileDirect(source, position, velocity, type, stealth ? (int)(damage * 0.8f) : damage, knockback, player.whoAmI);
            if (stealth)
                proj.Calamity().stealthStrike = true;
            return false;
        }
    }

    /// <summary>Talisman: flies straight, sticks to the first enemy (ai[0] = 1, ai[1] = enemy) and releases souls.</summary>
    public class PhantomTalisman : ModProjectile
    {
        private Vector2 offset;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private int BaseDamage => (int)(Projectile.damage / (Projectile.Calamity().stealthStrike ? 0.8f : 1f));

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
            {
                NPC t = Main.npc[(int)Projectile.ai[1]];
                if (!t.active)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = t.Center + offset;
                Projectile.velocity = Vector2.Zero;
                if (Main.myPlayer == Projectile.owner && ++Projectile.localAI[0] % 40 == 0)
                {
                    bool stealth = Projectile.Calamity().stealthStrike;
                    for (int i = 0; i < (stealth ? 2 : 1); i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 8f, ModContent.ProjectileType<LostSoul>(),
                            (int)(BaseDamage * (stealth ? 0.4f : 0.5f)), 0f, Projectile.owner);
                }
                return;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.Calamity().stealthStrike && Main.myPlayer == Projectile.owner && ++Projectile.localAI[1] % 6 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LostSoul>(),
                    (int)(BaseDamage * 0.8f), 0f, Projectile.owner, 1f);
        }

        public override bool? CanHitNPC(NPC target) => Projectile.ai[0] == 1f ? false : null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int stuck = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == Type && p.ai[0] == 1f && (int)p.ai[1] == target.whoAmI)
                    stuck++;
            if (stuck >= 3)
            {
                Projectile.Kill();
                return;
            }
            Projectile.ai[0] = 1f;
            Projectile.ai[1] = target.whoAmI;
            offset = Projectile.Center - target.Center;
            Projectile.timeLeft = 360;
            Projectile.netUpdate = true;
        }
    }

    /// <summary>Lost soul: homes on enemies; ai[0] = 1: path soul, which stays in place for a while.</summary>
    public class LostSoul : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f && Projectile.localAI[0]++ < 60)
                Projectile.velocity *= 0.9f;
            else
                CalamityUtils.HomeInOnNPC(Projectile, true, 700f, 11f, 15f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 220, 255, 180);
    }

    /// <summary>
    /// Wiki: Skyalcon Spallation.txt — minion: a drone that fires lasers (Miracle Blight). Upgrade of the Calamari's Lament
    /// and last of the Squirrel Baron Staff. [choix] The page has no infobox: 420 damage, 10 mana, rarity 15, sells for
    /// 30 gold, one slot; one laser every 20 frames, Miracle Blight 3 s.
    /// </summary>
    public class SkyalconSpallation : WikiMinionStaff
    {
        protected override int Damage => 420;
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
        protected override int SellCopper => 300000;
        protected override int BuffType => ModContent.BuffType<SkyalconDroneBuff>();
        protected override int MinionType => ModContent.ProjectileType<SkyalconDrone>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 82;
            Item.height = 72;
        }
    }

    public class SkyalconDrone : WikiMinion
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int BuffType => ModContent.BuffType<SkyalconDroneBuff>();

        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (!KeepAlive())
                return;
            Idle();
            Lighting.AddLight(Projectile.Center, 0.4f, 0.8f, 1f);
            if (Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), DustID.Electric, Vector2.Zero, 0, default, 0.7f).noGravity = true;
            NPC target = Projectile.Center.MinionHoming(1000f, Owner);
            if (target != null && Main.myPlayer == Projectile.owner && ++Projectile.ai[0] % 20 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.5f }, Projectile.Center);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 16f, ModContent.ProjectileType<SkyalconLaser>(),
                    Projectile.damage, 1f, Projectile.owner);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Item[ModContent.ItemType<SkyalconSpallation>()].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, 0f, tex.Size() / 2f, 0.45f, SpriteEffects.None);
            return false;
        }
    }

    public class SkyalconLaser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.extraUpdates = 1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<MiracleBlight>(), 180);

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.6f) % 1f, 1f, 0.7f), Projectile.velocity.ToRotation(), new Vector2(1f, 0.5f), new Vector2(30f, 3f), SpriteEffects.None);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    using global::CalamityFandom.Content.Items.Lot1201b;

    public class SkyalconDroneBuff : WikiMinionBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Lot1201b/PlagueChairBuff";
        protected override int MinionType => ModContent.ProjectileType<SkyalconDrone>();
    }
}
