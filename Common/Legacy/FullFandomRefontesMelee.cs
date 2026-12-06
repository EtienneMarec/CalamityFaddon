using System;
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
    /// Lot du 06/12 (171) :
    /// - Wiki : Feralthorn Claymore.txt — deux piliers d'épines sortent du sol près du joueur à chaque coup (une épine lancée
    ///   depuis l'ennemi chez Calamity), Venom 5 s.
    /// - Wiki : Mantis Claws.txt — griffes qu'on balance très vite (plus de projectile tenu ni de clic droit), petite
    ///   explosion visuelle à chaque coup.
    /// Lot du 06/12 (172) :
    /// - Wiki : Greentide.txt — épée sans projectile ; à chaque coup, des dents tombent du ciel vers le curseur (Poisoned et
    ///   Venom 5 s).
    /// - Wiki : Hellkite.txt — grande épée qu'on balance (plus d'épée tenue ni de clic droit) ; geyser de flammes sur chaque
    ///   ennemi touché (100 % des dégâts de base), On Fire! 5 s.
    /// Lot du 06/12 (173) :
    /// - Wiki : Mirror Blade.txt — épée qu'on balance (plus d'épée tenue ni de clic droit) qui tire des éclats s'incurvant
    ///   vers le joueur ; chaque coup d'épée fixe ses dégâts à dégâts de base + dégâts de contact de l'ennemi (750 au plus).
    /// </summary>
    public class FullFandomRefontesMelee : GlobalItem
    {
        public const int DepthCrusherHammer = 70;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<AbyssBlade>() || entity.type == ModContent.ItemType<DepthCrusher>()
            || entity.type == ModContent.ItemType<Basher>() || entity.type == ModContent.ItemType<FallenPaladinsHammer>()
            || entity.type == ModContent.ItemType<GalaxySmasher>() || entity.type == ModContent.ItemType<FeralthornClaymore>()
            || entity.type == ModContent.ItemType<MantisClaws>() || entity.type == ModContent.ItemType<Greentide>()
            || entity.type == ModContent.ItemType<Hellkite>() || entity.type == ModContent.ItemType<MirrorBlade>());

        public const int MirrorBladeMaxDamage = 750;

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
            else if (item.type == ModContent.ItemType<MantisClaws>() || item.type == ModContent.ItemType<Greentide>() || item.type == ModContent.ItemType<Hellkite>())
                Swing(item);
            else if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.shoot = ModContent.ProjectileType<LegacyMirrorBlast>();
                item.shootSpeed = 9f;
            }
        }

        // Depth Crusher : clic droit pour frapper sans casser les murs
        public override bool AltFunctionUse(Item item, Player player) => item.type == ModContent.ItemType<DepthCrusher>();

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<DepthCrusher>())
                item.hammer = player.altFunctionUse == 2 ? 0 : DepthCrusherHammer;
            // Mantis Claws : pas de clic droit (charge de l'arme actuelle)
            if (item.type == ModContent.ItemType<MantisClaws>() || item.type == ModContent.ItemType<Hellkite>() || item.type == ModContent.ItemType<MirrorBlade>())
                return player.altFunctionUse != 2;
            return true;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.67f), knockback, player.whoAmI);
                return false;
            }
            // Mirror Blade : un éclat (le Shoot de l'arme actuelle, qui gère son bouclier d'éclats, n'est pas appelé)
            if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            return true;
        }

        public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
        {
            if (item.type == ModContent.ItemType<MantisClaws>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
            if (item.type == ModContent.ItemType<Greentide>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, Main.rand.NextBool() ? 33 : 89);
            if (item.type == ModContent.ItemType<Hellkite>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 174);
            if ((item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>()) && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
        }

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Mirror Blade (2.0.1.005) : dégâts de l'arme = dégâts de base + dégâts de contact de l'ennemi touché, 750 au plus
            // (jusqu'au prochain coup ; base = valeur de l'infobox, WikiStats)
            if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                int baseDamage = ContentSamples.ItemsByType[item.type].damage;
                item.damage = Math.Clamp(target.damage + baseDamage, baseDamage, Math.Max(baseDamage, MirrorBladeMaxDamage));
            }
            if (item.type == ModContent.ItemType<FallenPaladinsHammer>() || item.type == ModContent.ItemType<GalaxySmasher>())
                return;
            if (item.type == ModContent.ItemType<FeralthornClaymore>())
            {
                target.AddBuff(BuffID.Venom, 300);
                FeralthornThorns(item, player, damageDone);
                return;
            }
            if (item.type == ModContent.ItemType<MantisClaws>())
            {
                MantisExplosion(item, player, target.Center);
                return;
            }
            if (item.type == ModContent.ItemType<Greentide>())
            {
                GreentideTeeth(item, player, 3);
                return;
            }
            if (item.type == ModContent.ItemType<Hellkite>())
            {
                target.AddBuff(BuffID.OnFire, 300);
                HellkiteGeyser(item, player, target);
                return;
            }
            if (item.type == ModContent.ItemType<Basher>())
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.Irradiated>(), 300);
            else
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
        {
            if (item.type == ModContent.ItemType<FeralthornClaymore>())
            {
                target.AddBuff(BuffID.Venom, 300);
                FeralthornThorns(item, player, hurtInfo.Damage);
            }
            if (item.type == ModContent.ItemType<MantisClaws>())
                MantisExplosion(item, player, target.Center);
            if (item.type == ModContent.ItemType<Greentide>())
                GreentideTeeth(item, player, 4);
            if (item.type == ModContent.ItemType<Hellkite>())
            {
                target.AddBuff(BuffID.OnFire, 300);
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, target.position);
            }
            if (item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        /// <summary>Feralthorn Claymore : deux piliers d'épines (25 % des dégâts infligés) qui sortent du sol de part et d'autre du joueur.</summary>
        private static void FeralthornThorns(Item item, Player player, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            var source = player.GetSource_ItemUse(item);
            int type = ModContent.ProjectileType<LegacyThornBase>();
            int damage = (int)(damageDone * 0.25f);
            Projectile.NewProjectile(source, player.position.X + 40f + Main.rand.Next(0, 151), player.position.Y + 36f, 0f, -18f, type, damage, 0f, player.whoAmI);
            Projectile.NewProjectile(source, player.position.X - 40f + Main.rand.Next(-150, 1), player.position.Y + 36f, 0f, -18f, type, damage, 0f, player.whoAmI);
        }

        /// <summary>Mantis Claws : petite explosion purement visuelle (FuckYou sans dégâts) sur l'ennemi touché.</summary>
        private static void MantisExplosion(Item item, Player player, Vector2 position)
        {
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), position, Vector2.Zero, ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.FuckYou>(), 0, 0f,
                    player.whoAmI, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
        }

        /// <summary>
        /// Greentide : dents qui tombent du ciel (600 px au-dessus, de plus en plus haut) vers le curseur, chacune aux dégâts
        /// pleins de l'arme (3 au toucher d'un ennemi, 4 d'un joueur, comme dans le code de 2.0.1.005).
        /// </summary>
        private static void GreentideTeeth(Item item, Player player, int count)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Vector2 mouse = Main.MouseWorld;
            float speed = 18f;
            float knockback = player.GetWeaponKnockback(item, item.knockBack);
            int damage = player.CalcIntDamage<MeleeDamageClass>(item.damage);
            for (int i = 0; i < count; i++)
            {
                Vector2 spawn = new Vector2(player.Center.X + Main.rand.Next(201) * -player.direction + (mouse.X - player.position.X), player.MountedCenter.Y - 600f);
                spawn.X = (spawn.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                spawn.Y -= 100 * i;
                Vector2 toMouse = mouse - spawn;
                toMouse.Y = Math.Max(Math.Abs(toMouse.Y), 20f);
                Vector2 velocity = toMouse.SafeNormalize(Vector2.UnitY) * speed;
                velocity.Y += Main.rand.Next(-180, 181) * 0.02f;
                Projectile.NewProjectile(player.GetSource_ItemUse(item), spawn, velocity, ModContent.ProjectileType<LegacyGreenWater>(), damage, knockback, player.whoAmI, 0f, Main.rand.Next(10));
            }
        }

        /// <summary>
        /// Hellkite : geyser de flammes sur l'ennemi touché, qui lui inflige 100 % des dégâts de base (sans critique ni recul,
        /// page et code de 2.0.1.005).
        /// </summary>
        private static void HellkiteGeyser(Item item, Player player, NPC target)
        {
            player.ApplyDamageToNPC(target, player.CalcIntDamage<MeleeDamageClass>(item.damage), 0f, 0, false);
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, target.position);
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            for (int i = 0; i < 40; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 200, default, 1.7f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.noGravity = true;
                d.velocity.Y -= 6f;
                d.velocity *= 3f;
                d.velocity += drift * Main.rand.NextFloat();
                Dust d2 = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 100, default, 0.8f);
                d2.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d2.velocity.Y -= 6f;
                d2.velocity *= 2f;
                d2.noGravity = true;
                d2.fadeIn = 1f;
                d2.color = Color.Crimson * 0.5f;
                d2.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 0, default, 2f);
                d.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                d.noGravity = true;
                d.velocity.Y -= 6f;
                d.velocity *= 0.5f;
                d.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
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
            // Infobulle « Maj » et texte d'ambiance de l'arme actuelle (Mirror Blade) : absents de la page
            tooltips.RemoveAll(l => l.Mod == "CalamityMod" && (l.Name.StartsWith("CalamityMod:HoldShift") || l.Name == "CalamityMod:FlavorTooltip"));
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
        private delegate void orig_FeralthornOnHitNPC(FeralthornClaymore self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void orig_FeralthornOnHitPvp(FeralthornClaymore self, Player player, Player target, Player.HurtInfo hurtInfo);
        private delegate void orig_GreentideOnHitNPC(Greentide self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void orig_GreentideOnHitPvp(Greentide self, Player player, Player target, Player.HurtInfo hurtInfo);

        public override void Load()
        {
            // Le Basher actuel refuse toute utilisation (CanUseItem => false : tout passe par son projectile tenu)
            MonoModHooks.Add(typeof(Basher).GetMethod(nameof(Basher.CanUseItem)),
                (orig_BasherCanUseItem orig, Basher self, Player player) => FandomMode.IsFull || orig(self, player));
            // Feralthorn Claymore : en Full Fandom, ses épines de 2.0.1.005 remplacent celle de l'arme actuelle (FullFandomRefontesMelee)
            MonoModHooks.Add(typeof(FeralthornClaymore).GetMethod(nameof(FeralthornClaymore.OnHitNPC)),
                (orig_FeralthornOnHitNPC orig, FeralthornClaymore self, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hit, damageDone);
                });
            MonoModHooks.Add(typeof(FeralthornClaymore).GetMethod(nameof(FeralthornClaymore.OnHitPvp)),
                (orig_FeralthornOnHitPvp orig, FeralthornClaymore self, Player player, Player target, Player.HurtInfo hurtInfo) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hurtInfo);
                });
            // Greentide : en Full Fandom, ses dents de 2.0.1.005 remplacent les rangées de dents de l'arme actuelle
            MonoModHooks.Add(typeof(Greentide).GetMethod(nameof(Greentide.OnHitNPC)),
                (orig_GreentideOnHitNPC orig, Greentide self, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hit, damageDone);
                });
            MonoModHooks.Add(typeof(Greentide).GetMethod(nameof(Greentide.OnHitPvp)),
                (orig_GreentideOnHitPvp orig, Greentide self, Player player, Player target, Player.HurtInfo hurtInfo) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hurtInfo);
                });
        }

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<DepthCrusher>()] = [ModContent.BuffType<CrushDepth>()];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MantisClaws>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Greentide>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MirrorBlade>()] = [];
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
