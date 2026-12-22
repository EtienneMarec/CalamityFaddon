using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Dusts;
using CalamityMod.Items.Pets;
using CalamityMod.Items.Tools;
using CalamityMod.NPCs.AcidRain;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Items whose effect the wiki invented (docs/DIFF_FANDOM.md), Full Fandom only; Calamity's own item in Calamity++.
    /// - Wiki: Geyser Shell.txt — bullet that releases a Baby Flak Crab homing in on enemies (pet in Calamity).
    /// - Wiki: Momentum Capacitor.txt — speeds up the minions while the attack button is held (runs faster in Calamity).
    /// </summary>
    public class FullFandomOddities : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<GeyserShell>() || entity.type == ModContent.ItemType<MomentumCapacitor>());

        public override void SetDefaults(Item item)
        {
            if (item.type != ModContent.ItemType<GeyserShell>())
                return;
            item.damage = 19;
            item.DamageType = DamageClass.Ranged;
            item.knockBack = 2.1f;
            item.shoot = ModContent.ProjectileType<GeyserFlakCrab>();
            item.shootSpeed = 7f;
            item.ammo = AmmoID.Bullet;
            item.maxStack = Item.CommonMaxStack;
            item.consumable = true;
            item.buffType = item.buffTime = 0;
            item.useStyle = ItemUseStyleID.None;
            item.useTime = item.useAnimation = 0;
            item.UseSound = null;
        }

        /// <summary>28-76 shells per Baby Flak Crab caught (Calamity gives a single pet item, with the page's 5% chance).</summary>
        public override void OnSpawn(Item item, IEntitySource source)
        {
            if (item.type == ModContent.ItemType<GeyserShell>() && source is EntitySource_Caught { Entity: NPC npc } && npc.type == ModContent.NPCType<BabyFlakCrab>())
                item.stack = Main.rand.Next(28, 77);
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

        private delegate bool? orig_UseCapacitor(MomentumCapacitor self, Player player);

        public override void Load()
        {
            MonoModHooks.Add(typeof(MomentumCapacitor).GetMethod(nameof(MomentumCapacitor.UseItem)),
                (orig_UseCapacitor orig, MomentumCapacitor self, Player player) => FandomMode.IsFull ? null : orig(self, player));
            Debug.SelfTest.ExtraChecks.Add(test =>
            {
                bool full = FandomMode.IsFull;
                Item shell = ContentSamples.ItemsByType[ModContent.ItemType<GeyserShell>()];
                bool bullet = shell.ammo == AmmoID.Bullet && shell.consumable && shell.maxStack == 9999 && shell.damage == 19 && shell.buffType == 0;
                test.Expect(bullet == full, $"Geyser Shell: {(full ? "bullet" : "pet")} (ammo {shell.ammo}, damage {shell.damage}, buff {shell.buffType})");
                test.Expect(Math.Abs(CapacitorPlayer.Factor(10) - 1.219f) < 0.001f && CapacitorPlayer.Factor(600) == 5f, "Momentum Capacitor: +2% per frame, 500% at most");
            });
        }
    }

    /// <summary>Momentum Capacitor: frames of use in a row, and the speed they give to the minions.</summary>
    public class CapacitorPlayer : ModPlayer
    {
        private int held;

        public static float Factor(int frames) => Math.Min((float)Math.Pow(1.02, frames), 5f);

        public float MinionSpeed => held > 0 ? Factor(held) : 1f;

        public override void PostUpdate() =>
            held = FandomMode.IsFull && !Player.dead && (Player.itemAnimation > 0 || held > 0 && Player.controlUseItem) && Player.HeldItem.type == ModContent.ItemType<MomentumCapacitor>() ? held + 1 : 0;
    }

    /// <summary>
    /// [choix] The minions travel their own velocity several times per frame: their AI is untouched, and the speed is back to
    /// normal as soon as the item is released (page).
    /// </summary>
    public class CapacitorMinions : GlobalProjectile
    {
        public override void PostAI(Projectile projectile)
        {
            if (!FandomMode.IsFull || !projectile.minion || projectile.owner is < 0 or >= Main.maxPlayers)
                return;
            float speed = Main.player[projectile.owner].GetModPlayer<CapacitorPlayer>().MinionSpeed;
            if (speed <= 1f)
                return;
            Vector2 extra = projectile.velocity * (speed - 1f);
            projectile.position += projectile.tileCollide ? Collision.TileCollision(projectile.position, extra, projectile.width, projectile.height) : extra;
        }
    }

    /// <summary>
    /// Wiki: Geyser Shell.txt — starts slowly, then accelerates without end while homing in: it often misses.
    /// [choix] From 40% of the gun's speed, +4% per frame, 30 at most; the turn is limited, so it misses more the faster it goes.
    /// </summary>
    public class GeyserFlakCrab : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Pets/FlakPet";
        public override LocalizedText DisplayName => Language.GetText("Mods.CalamityMod.NPCs.BabyFlakCrab.DisplayName");

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 7;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
                Projectile.velocity *= 0.4f;
            float speed = Math.Min(Projectile.velocity.Length() * 1.04f, 30f);
            NPC target = Projectile.Center.ClosestNPCAt(800f, false);
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            if (target != null)
                direction = direction.ToRotation().AngleTowards(Projectile.AngleTo(target.Center), 0.05f).ToRotationVector2();
            Projectile.velocity = direction * speed;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            if (Main.rand.NextBool(3))
            {
                Dust steam = Dust.NewDustPerfect(Projectile.Center - direction * 12f, DustID.Cloud, -direction * 2f, 120, default, 1.1f);
                steam.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, (int)CalamityDusts.SulphurousSeaAcid);
        }
    }
}
