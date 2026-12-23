using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Weapons with an invented mechanic (docs/DIFF_FANDOM.md); Full Fandom only.
    /// - Wiki: Clockwork Bow.txt — fires Cogs (ammo sold by the Steampunker) with a large spread; a Precision Blast every 50 hits; twice the
    ///   damage, knockback and velocity within 100 blocks of the Steampunker.
    /// - Wiki: Violence.txt — hits give Violence Points; at 2,500, the next hit deals 425 times the damage and is a critical strike.
    /// </summary>
    public class FullFandomMechanics : GlobalItem
    {
        private static int Bow => ModContent.ItemType<ClockworkBow>();
        private static int Fork => ModContent.ItemType<Violence>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ItemID.Cog || entity.ModItem != null && (entity.type == Bow || entity.type == Fork));

        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.Cog)
            {
                item.ammo = ItemID.Cog;
                item.shoot = ModContent.ProjectileType<BowCog>();
            }
            else if (item.type == Bow)
            {
                item.useAmmo = ItemID.Cog;
                item.shoot = ModContent.ProjectileType<BowCog>();
                item.useTime = item.useAnimation = 5;
                item.UseSound = SoundID.Item5 with { Volume = 0.6f };
                item.channel = item.noUseGraphic = false;
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type != ItemID.Cog)
                ReplaceTooltip(Mod, item, tooltips, Main.LocalPlayer.GetModPlayer<MechanicPlayer>().ViolencePoints);
        }

        /// <summary>Replaces the item's tooltip by the wiki's, from Mods.CalamityFandom.FullFandomRefontes.</summary>
        internal static void ReplaceTooltip(Mod mod, Item item, List<TooltipLine> tooltips, params object[] args)
        {
            string text = Language.GetTextValue("Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip", args);
            ReplaceTooltip(mod, tooltips, text.Split('\n'));
        }

        /// <summary>
        /// Replaces the description lines, and removes the details of the debuffs that Calamity adds for its own text (Left Control).
        /// </summary>
        internal static void ReplaceTooltip(Mod mod, List<TooltipLine> tooltips, string[] lines)
        {
            static bool IsText(TooltipLine line) => line.Mod == "Terraria" && line.Name.StartsWith("Tooltip");

            int at = tooltips.FindIndex(IsText);
            if (at < 0)
                at = tooltips.Count;
            tooltips.RemoveAll(IsText);
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(mod, "Tooltip" + i, lines[i]));
            tooltips.RemoveAll(l => l.Name.Contains("AltExpandTooltip"));
        }

        /// <summary>Placing a Cog must not fire it.</summary>
        public override bool CanShoot(Item item, Player player) => item.type != ItemID.Cog;

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (item.type != Bow)
                return;
            velocity = velocity.RotatedByRandom(MathHelper.ToRadians(15f)); // [choix] "large spread"
            if (!Main.npc.Any(n => n.active && n.type == NPCID.Steampunker && player.WithinRange(n.Center, 1600f)))
                return;
            damage *= 2;
            knockback *= 2f;
            velocity *= 2f;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type != Bow)
                return true;
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<BowCog>(), damage, knockback, player.whoAmI);
            return false;
        }

        private delegate bool orig_CanUseItem(ClockworkBow self, Player player);
        private delegate bool orig_CanConsumeAmmo(ClockworkBow self, Item ammo, Player player);

        public override void Load()
        {
            // Both rely on the holdout that Calamity's bow uses
            MonoModHooks.Add(typeof(ClockworkBow).GetMethod(nameof(ClockworkBow.CanUseItem)), (orig_CanUseItem orig, ClockworkBow self, Player player) => FandomMode.IsFull || orig(self, player));
            MonoModHooks.Add(typeof(ClockworkBow).GetMethod(nameof(ClockworkBow.CanConsumeAmmo)), (orig_CanConsumeAmmo orig, ClockworkBow self, Item ammo, Player player) => FandomMode.IsFull || orig(self, ammo, player));
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            Item bow = ContentSamples.ItemsByType[Bow], cog = ContentSamples.ItemsByType[ItemID.Cog];
            int cogShot = ModContent.ProjectileType<BowCog>();
            test.Expect((bow.useAmmo == ItemID.Cog && cog.ammo == ItemID.Cog && bow.shoot == cogShot && !bow.channel) == full, $"Clockwork Bow: {(full ? "Cogs" : "arrows")} as ammo (use time {bow.useTime})");
            Projectile fork = ContentSamples.ProjectilesByType[ModContent.ProjectileType<ViolenceThrownProjectile>()];
            test.Expect(fork.TryGetGlobalProjectile(out ViolencePointsProjectile _) == full, "Violence: Violence Points in Full Fandom only");
        }
    }

    public class MechanicPlayer : ModPlayer
    {
        public const int MaxViolence = 2500, CogHitsPerBlast = 50;

        public int ViolencePoints, CogHits;
    }

    /// <summary>
    /// Cog of the Clockwork Bow. The page's formula for the stacked damage (base damage to the power of the hits) is out of any scale.
    /// [choix] Hit number n stacks 2 x n / 50 of its damage, so the blast deals 51 times the damage of a cog.
    /// </summary>
    public class BowCog : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Cog;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }

        public override void AI() => Projectile.rotation += 0.25f * (Projectile.velocity.X < 0f ? -1 : 1);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            MechanicPlayer data = player.GetModPlayer<MechanicPlayer>();
            if (++data.CogHits < MechanicPlayer.CogHitsPerBlast)
                return;
            data.CogHits = 0;
            Vector2 velocity = player.SafeDirectionTo(target.Center) * 20f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), player.Center, velocity, ModContent.ProjectileType<PrecisionBolt>(), Projectile.damage * 51, Projectile.knockBack, Projectile.owner);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Copper);
        }
    }

    /// <summary>[choix] 10 points per hit of the spinning fork; Calamity's thrown javelin (right click) neither gives nor uses points.</summary>
    public class ViolencePointsProjectile : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            FandomMode.IsFull && entity.type == ModContent.ProjectileType<ViolenceThrownProjectile>();

        private static bool Spinning(Projectile projectile) => projectile.ai[2] != 0f;

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!Spinning(projectile) || Main.player[projectile.owner].GetModPlayer<MechanicPlayer>().ViolencePoints < MechanicPlayer.MaxViolence)
                return;
            modifiers.SourceDamage *= 425f;
            modifiers.SetCrit();
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Spinning(projectile))
                return;
            Player player = Main.player[projectile.owner];
            MechanicPlayer data = player.GetModPlayer<MechanicPlayer>();
            if (data.ViolencePoints >= MechanicPlayer.MaxViolence)
            {
                data.ViolencePoints = 0;
                SoundEngine.PlaySound(SoundID.Item14, target.Center);
                for (int i = 0; i < 40; i++)
                    Dust.NewDustPerfect(target.Center, DustID.Torch, Main.rand.NextVector2Circular(14f, 14f), Scale: 2.5f).noGravity = true;
                return;
            }
            data.ViolencePoints += 10;
            if (data.ViolencePoints >= MechanicPlayer.MaxViolence)
                CombatText.NewText(player.Hitbox, Color.OrangeRed, Language.GetTextValue("Mods.CalamityFandom.FullFandomRefontes.Violence.Ready"), true);
        }
    }
}
