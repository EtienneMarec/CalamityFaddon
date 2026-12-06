using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Melee;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Armes de mêlée que Calamity a refaites après 2.0.1.005 : même règle que <see cref="FullFandomRefontes"/> (Full Fandom
    /// seulement, fonctionnement de 2.0.1.005 que décrit la page ; Calamity++ garde l'arme actuelle ; stats : WikiStats).
    /// Projectiles dans Content/Legacy/Projectiles/Melee/LegacyMeleeRefontes1206.cs. Infobulle de la page.
    /// Lot du 06/12 (168) :
    /// - Wiki : Abyss Blade.txt — épée (plus d'épée lancée) qui tire des tridents courts (67 % des dégâts, Crush Depth 2 s,
    ///   explosent) ; l'épée inflige Crush Depth 5 s.
    /// - Wiki : Depth Crusher.txt — marteau (70 %) qu'on balance, Crush Depth 3 s ; clic droit : sans casser les murs.
    /// Lot du 06/12 (169) :
    /// - Wiki : Basher.txt — épée qu'on balance (plus de projectile tenu ni de clic droit), Irradiated 5 s.
    /// Lot du 06/12 (170) :
    /// - Wiki : Fallen Paladin_s Hammer.txt — marteau-boomerang à courte portée qui traverse les blocs, Brimstone Flames 4 s,
    ///   petite explosion (On Fire! 3 s) à chaque coup.
    /// - Wiki : Galaxy Smasher.txt — marteau-boomerang très rapide, God Slayer Inferno 8 s et 5 lasers Nebula à chaque coup.
    /// </summary>
    public class FullFandomRefontesMelee : GlobalItem
    {
        public const int DepthCrusherHammer = 70;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<AbyssBlade>() || entity.type == ModContent.ItemType<DepthCrusher>()
            || entity.type == ModContent.ItemType<Basher>() || entity.type == ModContent.ItemType<FallenPaladinsHammer>()
            || entity.type == ModContent.ItemType<GalaxySmasher>());

        /// <summary>Épée ou outil qu'on balance (2.0.1.005) à la place d'une arme lancée ou tenue.</summary>
        private static void Swing(Item item)
        {
            item.useStyle = ItemUseStyleID.Swing;
            item.noMelee = false;
            item.noUseGraphic = false;
            item.useTurn = true;
            item.channel = false;
            item.UseSound = SoundID.Item1;
            item.shoot = ProjectileID.None;
            item.shootSpeed = 0f;
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyDepthOrb>();
                item.shootSpeed = 9f;
            }
            else if (item.type == ModContent.ItemType<DepthCrusher>())
            {
                Swing(item);
                item.hammer = DepthCrusherHammer;
            }
            else if (item.type == ModContent.ItemType<Basher>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 1.05f;
            }
            else if (item.type == ModContent.ItemType<FallenPaladinsHammer>())
                item.shoot = ModContent.ProjectileType<LegacyFallenPaladinsHammer>();
            else if (item.type == ModContent.ItemType<GalaxySmasher>())
                item.shoot = ModContent.ProjectileType<LegacyGalaxySmasher>();
        }

        // Depth Crusher : clic droit pour frapper sans casser les murs
        public override bool AltFunctionUse(Item item, Player player) => item.type == ModContent.ItemType<DepthCrusher>();

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<DepthCrusher>())
                item.hammer = player.altFunctionUse == 2 ? 0 : DepthCrusherHammer;
            return true;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.67f), knockback, player.whoAmI);
                return false;
            }
            return true;
        }

        public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
        {
            if ((item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>()) && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
        }

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.type == ModContent.ItemType<FallenPaladinsHammer>() || item.type == ModContent.ItemType<GalaxySmasher>())
                return;
            if (item.type == ModContent.ItemType<Basher>())
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.Irradiated>(), 300);
            else
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            if (!Language.Exists(key))
                return;
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }

    /// <summary>
    /// Débuffs annoncés dans l'infobulle par Calamity (CalamityItemSets.ExtraDebuffTooltip_Enemy) : en Full Fandom, ceux des
    /// armes de 2.0.1.005 (la config de mode demande un rechargement : réglé une fois au chargement).
    /// </summary>
    public class FullFandomRefontesMeleeSets : ModSystem
    {
        private delegate bool orig_BasherCanUseItem(Basher self, Player player);

        // Le Basher actuel refuse toute utilisation (CanUseItem => false : tout passe par son projectile tenu)
        public override void Load() =>
            MonoModHooks.Add(typeof(Basher).GetMethod(nameof(Basher.CanUseItem)),
                (orig_BasherCanUseItem orig, Basher self, Player player) => FandomMode.IsFull || orig(self, player));

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<DepthCrusher>()] = [ModContent.BuffType<CrushDepth>()];
        }
    }

    /// <summary>
    /// Basher en Full Fandom : Calamity fait apparaître son projectile tenu (BasherHoldout) dès qu'on tient l'arme et qu'il
    /// n'y en a pas (CalamityPlayer.PostUpdateMiscEffects) ; on en compte un avant (PostUpdateEquips) pour qu'il ne vienne pas.
    /// </summary>
    public class FullFandomRefontesMeleePlayer : ModPlayer
    {
        public override void PostUpdateEquips()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Basher>())
            {
                int holdout = ModContent.ProjectileType<CalamityMod.Projectiles.Melee.BasherHoldout>();
                Player.ownedProjectileCounts[holdout] = System.Math.Max(1, Player.ownedProjectileCounts[holdout]);
            }
        }
    }
}
