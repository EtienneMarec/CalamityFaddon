using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Materials;
using CalamityMod.Items.SummonItems;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Projectiles.Typeless;
using CalamityMod.Systems;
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

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Items whose effect the wiki invented (docs/DIFF_FANDOM.md), second part; Full Fandom only.
    /// - Wiki: Death Whistle.txt — weapon that plays music notes (Temporal Sadness, Confused; not on bosses).
    /// - Wiki: Warloks_ Moon Fist.txt — melee accessory (summon weapon in Calamity).
    /// - Wiki: Wulfrum Scaffold Kit.txt — jets the player upwards on a pillar of 40 temporary blocks per scrap, 5 blocks per second.
    /// - Wiki: Quiver of Nihility.txt — shadow arrow and void particles behind each arrow, 30% more arrow damage.
    /// - Wiki: Relic of Ruin.txt — circle of 12 homing profaned arrows.
    /// - Wiki: Dimensional Soul Artifact.txt — a purely visual orbital.
    /// - Wiki: Baroclaw.txt — 10 defense; the item or its key summons two claws that hold an enemy for 5 seconds.
    /// </summary>
    public class FullFandomInventions : GlobalItem
    {
        private static int Whistle => ModContent.ItemType<DeathWhistle>();
        private static int MoonFist => ModContent.ItemType<WarloksMoonFist>();
        private static int Scaffold => ModContent.ItemType<WulfrumScaffoldKit>();
        private static int Quiver => ModContent.ItemType<QuiverofNihility>();
        private static int Relic => ModContent.ItemType<RelicofRuin>();
        private static int Claw => ModContent.ItemType<Baroclaw>();
        private static int Artifact => ModContent.ItemType<CrushingEgo>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.ModItem != null &&
            (entity.type == Whistle || entity.type == MoonFist || entity.type == Scaffold || entity.type == Quiver || entity.type == Relic || entity.type == Artifact || entity.type == Claw);

        public override void SetDefaults(Item item)
        {
            if (item.type == Whistle)
            {
                item.DamageType = DamageClass.Generic; // classless weapon that costs mana (page)
                item.UseSound = SoundID.ScaryScream with { Volume = 0.35f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
                item.noMelee = true;
                item.autoReuse = true;
                item.shoot = ModContent.ProjectileType<WhistleNote>();
            }
            else if (item.type == MoonFist)
            {
                item.DamageType = DamageClass.Default;
                item.damage = -1;
                item.mana = 0;
                item.knockBack = 0f;
                item.shoot = ProjectileID.None;
                item.buffType = 0;
                item.useStyle = ItemUseStyleID.None;
                item.useTime = item.useAnimation = 0;
                item.UseSound = null;
                item.autoReuse = item.noUseGraphic = false;
                item.accessory = true;
            }
            else if (item.type == Scaffold)
            {
                item.channel = false;
                item.shoot = ProjectileID.None;
                item.useStyle = ItemUseStyleID.HoldUp;
                item.noUseGraphic = false;
            }
            else if (item.type == Claw)
            {
                item.damage = 15;
                item.DamageType = DamageClass.Generic;
                item.noMelee = true;
                item.useStyle = ItemUseStyleID.HoldUp;
                item.useTime = item.useAnimation = 25;
                item.UseSound = SoundID.Item1;
            }
            else if (item.type == Relic)
            {
                item.DamageType = DamageClass.Generic;
                item.mana = 0;
                item.shoot = ModContent.ProjectileType<RuinArrow>();
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                at = tooltips.Count;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue("Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip").Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }

        // Death Whistle: left click plays notes. [choix] Right click still calls Meatmetal Sans: the page of the boss has another item for it
        // (Suspicious Looking Fan Theory), which has no page and does not exist.
        public override bool AltFunctionUse(Item item, Player player) => item.type == Whistle;

        public override bool CanShoot(Item item, Player player) => item.type != Whistle || player.altFunctionUse != 2;

        public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult)
        {
            if (item.type == Whistle && player.altFunctionUse == 2)
                mult = 0f;
        }

        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            InventionPlayer data = player.GetModPlayer<InventionPlayer>();
            if (item.type == MoonFist)
            {
                data.MoonFist = true;
                player.GetDamage<MeleeDamageClass>() += 0.25f;
                player.GetAttackSpeed<MeleeDamageClass>() += 0.25f;
                player.GetCritChance<MeleeDamageClass>() += 5;
                player.GetDamage<TrueMeleeDamageClass>() += player.HasBuff<MoonFistFury>() ? 1.1f : 0.5f;
                player.kbGlove = true;
                player.lavaMax += 420;
            }
            else if (item.type == Quiver)
            {
                data.Nihility = true;
                player.arrowDamage *= 1.3f;
            }
            else if (item.type == Artifact)
                data.Orbital = !hideVisual;
            else if (item.type == Claw)
            {
                data.Claws = item;
                player.statDefense += 10;
            }
        }

        public override void UpdateVanity(Item item, Player player)
        {
            if (item.type == Artifact)
                player.GetModPlayer<InventionPlayer>().Orbital = true;
        }

        public override bool? UseItem(Item item, Player player)
        {
            if (item.type == Claw)
                player.GetModPlayer<InventionPlayer>().SummonClaws(item);
            if (item.type != Scaffold)
                return null;
            if (player.whoAmI == Main.myPlayer && player.ConsumeItem(ModContent.ItemType<WulfrumMetalScrap>()))
                player.GetModPlayer<InventionPlayer>().StartJet();
            SoundEngine.PlaySound(SoundID.Item65, player.Center);
            return true;
        }

        private delegate bool orig_CanUse<T>(T self, Player player);
        private delegate bool? orig_Use<T>(T self, Player player);
        private delegate void orig_Accessory<T>(T self, Player player, bool hideVisual);
        private delegate bool orig_Shoot<T>(T self, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback);
        private delegate void orig_Draw<T>(T self, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale);

        public override void Load()
        {
            MonoModHooks.Add(typeof(DeathWhistle).GetMethod(nameof(DeathWhistle.CanUseItem)), (orig_CanUse<DeathWhistle> orig, DeathWhistle self, Player player) =>
                FandomMode.IsFull && player.altFunctionUse != 2 || orig(self, player));
            MonoModHooks.Add(typeof(DeathWhistle).GetMethod(nameof(DeathWhistle.UseItem)), (orig_Use<DeathWhistle> orig, DeathWhistle self, Player player) =>
                FandomMode.IsFull && player.altFunctionUse != 2 ? null : orig(self, player));
            MonoModHooks.Add(typeof(WulfrumScaffoldKit).GetMethod(nameof(WulfrumScaffoldKit.CanUseItem)), (orig_CanUse<WulfrumScaffoldKit> orig, WulfrumScaffoldKit self, Player player) =>
                FandomMode.IsFull ? !player.noBuilding && player.gravDir > 0f && !player.mount.Active && player.HasItem(ModContent.ItemType<WulfrumMetalScrap>()) : orig(self, player));
            // The gauge of stored scrap means nothing here.
            MonoModHooks.Add(typeof(WulfrumScaffoldKit).GetMethod(nameof(WulfrumScaffoldKit.PostDrawInInventory)),
                (orig_Draw<WulfrumScaffoldKit> orig, WulfrumScaffoldKit self, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, spriteBatch, position, frame, drawColor, itemColor, origin, scale);
                });
            MonoModHooks.Add(typeof(QuiverofNihility).GetMethod(nameof(QuiverofNihility.UpdateAccessory)), (orig_Accessory<QuiverofNihility> orig, QuiverofNihility self, Player player, bool hideVisual) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hideVisual);
            });
            MonoModHooks.Add(typeof(Baroclaw).GetMethod(nameof(Baroclaw.UpdateAccessory)), (orig_Accessory<Baroclaw> orig, Baroclaw self, Player player, bool hideVisual) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hideVisual);
            });
            MonoModHooks.Add(typeof(CrushingEgo).GetMethod(nameof(CrushingEgo.UpdateAccessory)), (orig_Accessory<CrushingEgo> orig, CrushingEgo self, Player player, bool hideVisual) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hideVisual);
            });
            MonoModHooks.Add(typeof(RelicofRuin).GetMethod(nameof(RelicofRuin.Shoot)),
                (orig_Shoot<RelicofRuin> orig, RelicofRuin self, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) =>
                {
                    if (!FandomMode.IsFull)
                        return orig(self, player, source, position, velocity, type, damage, knockback);
                    for (int i = 0; i < RuinArrow.Count; i++)
                        Projectile.NewProjectile(source, player.Center, RuinArrow.Direction(i) * velocity.Length() / RuinArrow.Updates, ModContent.ProjectileType<RuinArrow>(), damage, knockback, player.whoAmI);
                    return false;
                });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            Item whistle = ContentSamples.ItemsByType[Whistle], fist = ContentSamples.ItemsByType[MoonFist], kit = ContentSamples.ItemsByType[Scaffold], relic = ContentSamples.ItemsByType[Relic];
            test.Expect((whistle.shoot == ModContent.ProjectileType<WhistleNote>() && whistle.damage == 140) == full, $"Death Whistle: {(full ? "weapon" : "summoning item")} (damage {whistle.damage}, shoot {whistle.shoot})");
            test.Expect(fist.accessory == full && fist.damage > 0 != full, $"Warloks' Moon Fist: {(full ? "accessory" : "weapon")} (damage {fist.damage})");
            test.Expect(kit.channel != full, "Wulfrum Scaffold Kit: jet in Full Fandom only");
            test.Expect((relic.shoot == ModContent.ProjectileType<RuinArrow>() && relic.mana == 0) == full, "Relic of Ruin: profaned arrows in Full Fandom only");

            Item claw = ContentSamples.ItemsByType[Claw];
            test.Expect(claw.accessory && claw.damage > 0 == full && claw.useStyle > 0 == full, $"Baroclaw: {(full ? "usable, summons claws" : "thorns accessory")} (damage {claw.damage})");

            Player player = new() { whoAmI = Main.maxPlayers };
            float before = player.arrowDamage.ApplyTo(100f);
            Item quiver = ContentSamples.ItemsByType[Quiver].Clone();
            ItemLoader.UpdateAccessory(quiver, player, true);
            test.Expect(player.Calamity().voidField != full && Math.Abs(player.arrowDamage.ApplyTo(100f) / before - (full ? 1.3f : 1f)) < 0.001f, "Quiver of Nihility: void fields replaced by 30% arrow damage in Full Fandom only");
            ItemLoader.UpdateAccessory(ContentSamples.ItemsByType[Artifact].Clone(), player, true);
            test.Expect(player.Calamity().crushingEgo != full, "Dimensional Soul Artifact: no effect but its orbital in Full Fandom only");
        }
    }

    /// <summary>Effects of the accessories above, and the jet of the Wulfrum Scaffold Kit.</summary>
    public class InventionPlayer : ModPlayer
    {
        /// <summary>5 blocks per second (page).</summary>
        private const float JetSpeed = 5f * 16f / 60f;

        public bool MoonFist, Nihility, Orbital;
        public Item Claws;
        private static ModKeybind clawKey;
        private int jetBlocks, lastRow;

        /// <summary>[choix] J by default.</summary>
        public override void Load() => clawKey = KeybindLoader.RegisterKeybind(Mod, "Baroclaw", "J");

        public override void Unload() => clawKey = null;

        public override void ResetEffects()
        {
            MoonFist = Nihility = Orbital = false;
            Claws = null;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (clawKey.JustPressed && Claws != null)
                SummonClaws(Claws);
        }

        /// <summary>One pair of claws at a time, at the cursor.</summary>
        public void SummonClaws(Item item)
        {
            int type = ModContent.ProjectileType<BaroclawPair>();
            if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[type] == 0)
                Projectile.NewProjectile(Player.GetSource_ItemUse(item), Main.MouseWorld, Vector2.Zero, type, Player.GetWeaponDamage(item), 0f, Player.whoAmI, -1f);
        }

        public override void UpdateDead() => jetBlocks = 0;

        public void StartJet()
        {
            jetBlocks = WulfrumScaffoldKit.TilesPerScrap;
            lastRow = FeetRow;
        }

        /// <summary>First row of tiles entirely below the player.</summary>
        private int FeetRow => (int)Math.Ceiling((Player.position.Y + Player.height) / 16f - 0.01f);

        public override void PreUpdateMovement()
        {
            if (jetBlocks <= 0)
                return;
            Player.velocity.Y = -JetSpeed;
            Player.fallStart = (int)(Player.position.Y / 16f);
        }

        /// <summary>
        /// Fills each row the player has just left, under the feet; every 40 blocks, another scrap is consumed (page).
        /// [choix] The jet lasts as long as the button is held, and ends on a ceiling or without scrap.
        /// </summary>
        public override void PostUpdate()
        {
            if (jetBlocks > 0 && Player.whoAmI == Main.myPlayer)
            {
                for (int row = lastRow - 1; row >= FeetRow && jetBlocks > 0; row--)
                {
                    jetBlocks--;
                    lastRow = row;
                    PlaceBlock(new Point((int)(Player.Center.X / 16f), row));
                }
                if (jetBlocks == 0 && Player.ConsumeItem(ModContent.ItemType<WulfrumMetalScrap>()))
                    jetBlocks = WulfrumScaffoldKit.TilesPerScrap;
                bool held = Player.controlUseItem && Player.HeldItem.type == ModContent.ItemType<WulfrumScaffoldKit>();
                if (!held || Player.velocity.Y > -JetSpeed * 0.5f || Player.mount.Active || Player.grappling[0] >= 0)
                    jetBlocks = 0;
                if (jetBlocks > 0)
                    Player.itemTime = Player.itemAnimation = 2;
                for (int i = 0; i < 2; i++)
                    Dust.NewDustPerfect(Player.Bottom + new Vector2(Main.rand.NextFloat(-8f, 8f), 0f), DustID.Electric, new Vector2(0f, Main.rand.NextFloat(3f, 6f)), 0, default, 0.7f).noGravity = true;
            }
            int orbital = ModContent.ProjectileType<CosmiliteOrbital>();
            if (Orbital && Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[orbital] == 0)
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, orbital, 0, 0f, Player.whoAmI);
        }

        /// <summary>Calamity's temporary pipes, for 10 seconds instead of 6 (page).</summary>
        private class JetPipeManager : WulfrumPipeManager
        {
            public override TemporaryTile Setup(Point pos)
            {
                TemporaryTile tile = base.Setup(pos);
                tile.timeleft = 10 * 60;
                return tile;
            }
        }

        private static readonly JetPipeManager JetPipes = new();

        private static void PlaceBlock(Point tile)
        {
            if (!WorldGen.InWorld(tile.X, tile.Y, 10) || Main.tile[tile].HasTile)
                return;
            if (!WorldGen.PlaceTile(tile.X, tile.Y, WulfrumScaffoldKit.PlacedTileType, mute: true, forced: true))
                return;
            TempTilesManagerSystem.AddTemporaryTile(tile, JetPipes);
            NetMessage.SendTileSquare(-1, tile.X, tile.Y);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (MoonFist && item.CountsAsClass<MeleeDamageClass>())
                MoonFistHit(target, item.IsTrueMelee());
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (MoonFist && proj.CountsAsClass<MeleeDamageClass>())
                MoonFistHit(target, proj.IsTrueMelee());
        }

        /// <summary>[choix] Nightwither for 4 seconds, Moon Fist buff for 5 seconds.</summary>
        private void MoonFistHit(NPC target, bool trueMelee)
        {
            if (trueMelee)
                Player.AddBuff(ModContent.BuffType<MoonFistFury>(), 5 * 60);
            if (!target.active)
                return;
            target.AddBuff(ModContent.BuffType<Nightwither>(), 4 * 60);
            if (!Main.rand.NextBool(10) || target.boss || target.realLife >= 0 || NPCID.Sets.ShouldBeCountedAsBoss[target.type] || target.immortal || target.dontTakeDamage || target.friendly)
                return;
            NPC.HitInfo kill = target.CalculateHitInfo(target.life, 0);
            kill.InstantKill = true;
            target.StrikeNPC(kill);
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendStrikeNPC(target, kill);
        }
    }

    /// <summary>Wiki: Warloks_ Moon Fist.txt (Moon Fist buff) — "Increased melee damage": 60% more true melee damage, added by the accessory.</summary>
    public class MoonFistFury : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/MoonFistFury";
    }

    /// <summary>Quiver of Nihility: every arrow shot by its wearer is followed by a shadow arrow.</summary>
    public class NihilityArrows : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (!FandomMode.IsFull || !projectile.arrow || source is not EntitySource_ItemUse_WithAmmo || projectile.owner != Main.myPlayer || Main.netMode == NetmodeID.Server)
                return;
            if (Main.player[projectile.owner].GetModPlayer<InventionPlayer>().Nihility)
                Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, projectile.velocity, ModContent.ProjectileType<NihilityArrow>(), projectile.damage, projectile.knockBack, projectile.owner, projectile.identity);
        }
    }

    /// <summary>
    /// Shadow arrow: same damage as the arrow it follows, homes in aggressively after 2.67 seconds (160 frames). [choix] It goes through blocks,
    /// otherwise it would hit a wall before homing; it keeps its course when the arrow is gone.
    /// </summary>
    public class NihilityArrow : ModProjectile
    {
        private const int MaxParticles = 40;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 480;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            int time = (int)Projectile.localAI[0]++;
            if (time < 160)
            {
                Projectile parent = Main.projectile.FirstOrDefault(p => p.active && p.owner == Projectile.owner && p.identity == (int)Projectile.ai[0] && p.arrow);
                if (parent != null && Projectile.localAI[1] == 0f && parent.velocity != Vector2.Zero)
                {
                    Projectile.velocity = parent.velocity * parent.MaxUpdates;
                    Projectile.Center = parent.Center - parent.velocity.SafeNormalize(Vector2.Zero) * 36f - Projectile.velocity;
                }
                else
                    Projectile.localAI[1] = 1f;
            }
            else
            {
                NPC target = Projectile.Center.ClosestNPCAt(1200f, true);
                float speed = Math.Max(Projectile.velocity.Length(), 16f);
                if (target != null)
                    Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards(Projectile.AngleTo(target.Center), 0.2f).ToRotationVector2() * speed;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (time % 12 == 6 && Projectile.owner == Main.myPlayer && Main.player[Projectile.owner].ownedProjectileCounts[ModContent.ProjectileType<VoidParticle>()] < MaxParticles)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(1f, 1f), ModContent.ProjectileType<VoidParticle>(), Math.Max(1, Projectile.damage / 4), 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 center = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 4; i++)
                Main.EntitySpriteDraw(texture, center + (MathHelper.PiOver2 * i).ToRotationVector2() * 2f, null, new Color(160, 40, 220, 0), Projectile.rotation, texture.Size() / 2f, 1f, SpriteEffects.None);
            Main.EntitySpriteDraw(texture, center, null, Color.Black, Projectile.rotation, texture.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Void particle: homes in very slowly, gone after 16 seconds. [choix] A quarter of the arrow's damage, 40 per player at most; purple and
    /// black squares, like the missing textures the page compares them to.
    /// </summary>
    public class VoidParticle : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 960;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            NPC target = Projectile.Center.ClosestNPCAt(800f, true);
            Vector2 wanted = target == null ? Vector2.Zero : Projectile.SafeDirectionTo(target.Center) * 2f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, 0.03f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 corner = Projectile.Center - Main.screenPosition - new Vector2(5f);
            float opacity = Math.Min(1f, Projectile.timeLeft / 60f);
            for (int i = 0; i < 4; i++)
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, corner + new Vector2(i % 2, i / 2) * 5f, new Rectangle(0, 0, 1, 1), (i is 0 or 3 ? new Color(200, 0, 220) : Color.Black) * opacity, 0f, Vector2.Zero, 5f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Death Whistle.txt — a string of music notes; Temporal Sadness and Confused do not work on bosses.
    /// [choix] 3 seconds each; the notes alternate and sway, goes through 2 enemies like Calamity's melter notes.
    /// </summary>
    public class WhistleNote : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Magic/MelterNote1";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.ai[1] = Main.rand.Next(2);

        public override void AI()
        {
            float time = Projectile.ai[0]++;
            Projectile.velocity = Projectile.velocity.RotatedBy(Math.Cos(time * 0.2f) * 0.05f);
            Projectile.rotation = (float)Math.Sin(time * 0.15f) * 0.3f;
            Lighting.AddLight(Projectile.Center, 0.25f, 0.15f, 0.4f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.boss || NPCID.Sets.ShouldBeCountedAsBoss[target.type] || target.realLife >= 0 && Main.npc[target.realLife].boss)
                return;
            target.AddBuff(ModContent.BuffType<TemporalSadness>(), 180);
            target.AddBuff(BuffID.Confused, 180);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Magic/MelterNote" + (Projectile.ai[1] == 0f ? 1 : 2)).Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, texture.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Relic of Ruin.txt — 12 arrows in a circle, grouped in pairs of varying widths, that speed up and slow down together, home in on
    /// nearby enemies and stop on the first enemy or block; Ichor and Marked for Death. [choix] Debuffs for 5 seconds, homing within 20 blocks.
    /// </summary>
    public class RuinArrow : ModProjectile
    {
        public const int Count = 12;
        public const int Updates = 3;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.HolyArrow;

        /// <summary>Direction of arrow i: six pairs 60 degrees apart, 8 to 38 degrees wide.</summary>
        public static Vector2 Direction(int i)
        {
            int pair = i / 2;
            return MathHelper.ToRadians(-90f + pair * 60f + (i % 2 == 0 ? -1f : 1f) * (4f + pair * 3f)).ToRotationVector2();
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = Updates - 1;
            Projectile.timeLeft = 180 * Updates;
        }

        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
                Projectile.localAI[1] = Projectile.velocity.Length();
            float frame = Projectile.localAI[0]++ / Updates;
            float pulse = 0.04f + 0.96f * (float)Math.Pow(Math.Cos(frame * MathHelper.Pi / 40f), 4);
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitY);
            NPC target = Projectile.Center.ClosestNPCAt(320f, false);
            if (target != null && frame > 8f)
                direction = direction.ToRotation().AngleTowards(Projectile.AngleTo(target.Center), 0.12f).ToRotationVector2();
            Projectile.velocity = direction * Projectile.localAI[1] * pulse;
            Projectile.rotation = direction.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(6))
                Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, -direction, 100, default, 1.1f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 300);
            target.AddBuff(ModContent.BuffType<MarkedforDeath>(), 300);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 90, 120);
    }

    /// <summary>Wiki: Dimensional Soul Artifact.txt — "a purely visual orbital chunk of Cosmilite".</summary>
    public class CosmiliteOrbital : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Materials/CosmiliteBar";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 13;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead || !player.GetModPlayer<InventionPlayer>().Orbital)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.ai[0] += 0.04f;
            Projectile.Center = player.MountedCenter + new Vector2((float)Math.Cos(Projectile.ai[0]) * 56f, (float)Math.Sin(Projectile.ai[0]) * 40f);
            Projectile.rotation += 0.03f;
            Projectile.frame = (int)(Main.GameUpdateCount / 6 % 13);
            Lighting.AddLight(Projectile.Center, 0.4f, 0.1f, 0.45f);
            if (Main.rand.NextBool(8))
                Dust.NewDustPerfect(Projectile.Center, DustID.ShadowbeamStaff, Vector2.Zero, 100, default, 0.9f).noGravity = true;
        }
    }

    /// <summary>
    /// Wiki: Baroclaw.txt — two claws that open near the cursor, catch the nearest enemy and drag it back to where they appeared; it is
    /// free after 5 seconds. Enemies that minions cannot target cannot be caught. Sprite cut out of the page's animation.
    /// [choix] Reach of 50 blocks; a hit every half second while the enemy is held (the animation shows repeated hits).
    /// </summary>
    public class BaroclawPair : ModProjectile
    {
        private const int OpenTime = 15, HoldTime = 300;

        private Vector2 anchor, caughtAt;

        public override string Texture => "CalamityFandom/Content/Projectiles/BaroclawPair";

        private ref float Target => ref Projectile.ai[0];

        /// <summary>0: opening and chasing; then the frames since the enemy was caught.</summary>
        private ref float Held => ref Projectile.ai[1];

        public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.netImportant = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void SendExtraAI(System.IO.BinaryWriter writer) => writer.WriteVector2(anchor);

        public override void ReceiveExtraAI(System.IO.BinaryReader reader) => anchor = reader.ReadVector2();

        public override bool? CanHitNPC(NPC target) => Held > 0f && target.whoAmI == (int)Target ? null : false;

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f && anchor == Vector2.Zero)
                anchor = Projectile.Center;
            if (Target < 0f)
            {
                if (Projectile.localAI[0] < OpenTime || Projectile.owner != Main.myPlayer)
                    return;
                NPC nearest = Projectile.Center.ClosestNPCAt(800f, true);
                if (nearest == null)
                    return;
                Target = nearest.whoAmI;
                Projectile.netUpdate = true;
            }
            NPC npc = Main.npc[(int)Target];
            if (!npc.active || Held == 0f && !npc.CanBeChasedBy(Projectile))
            {
                Projectile.Kill();
                return;
            }
            if (Held == 0f)
            {
                Projectile.Center = Projectile.Center.MoveTowards(npc.Center, 24f);
                if (Projectile.Distance(npc.Center) > 4f)
                    return;
                SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.3f }, Projectile.Center);
                Projectile.timeLeft = HoldTime;
                caughtAt = npc.position;
            }
            Held++;
            Projectile.Center = Projectile.Center.MoveTowards(anchor, 10f);
            npc.Center = Projectile.Center;
            npc.velocity = Vector2.Zero;
            // Never leaves an enemy that cannot go through blocks stuck inside of them
            if (Projectile.timeLeft == 1 && !npc.noTileCollide && Collision.SolidCollision(npc.position, npc.width, npc.height))
                npc.position = caughtAt;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            bool caught = Held > 0f;
            int frame = caught ? 0 : (int)MathHelper.Clamp(Projectile.localAI[0] / (OpenTime / 3f), 0f, 2f);
            Rectangle source = texture.Frame(1, 3, 0, frame);
            float gap = caught ? Math.Max(48f, Main.npc[(int)Target].width * 0.5f + 20f) : 80f;
            float opacity = Math.Min(1f, Math.Min(Projectile.localAI[0] / 8f, Projectile.timeLeft / 10f));
            for (int side = -1; side <= 1; side += 2)
                Main.EntitySpriteDraw(texture, Projectile.Center + new Vector2(side * gap, 0f) - Main.screenPosition, source, lightColor * opacity, 0f, source.Size() / 2f, 1f, side < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }
}
