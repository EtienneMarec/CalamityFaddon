using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Seashatter armor (03/12) : 4 pièces, amélioration de la Mollusk armor (recettes du wiki, Aquatic Hypercomputer Vault).
// Rendu porté : celui de la Mollusk armor de Calamity (le wiki n'a que les icônes et un aperçu, docs/SPRITES.md).
// Choix : docs/decisions.md, « Seashatter armor ».

namespace CalamityFandom.Content.Items.Armor.Seashatter
{
    public abstract class SeashatterPiece : StandInArmor
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 100000;

        /// <summary>Immergé : dans un liquide, ou avec la Sunken Lantern (page).</summary>
        public static bool Submerged(Player p) => p.wet || p.GetModPlayer<SeashatterPlayer>().Lantern;

        protected static bool IsSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<SeashatterBreastplate>() && legs.type == ModContent.ItemType<SeashatterLeggings>()
            && (head.type == ModContent.ItemType<SeashatterConchHelmet>() || head.type == ModContent.ItemType<SeashatterSnailMask>());

        protected static void CommonSetBonus(Player player)
        {
            player.GetModPlayer<SeashatterPlayer>().SetWorn = true;
        }
    }

    /// <summary>
    /// Wiki : Seashatter Armor.txt — ensemble (défense 45 avec la poitrine et les jambières, +15 % de dégâts, +13 % de
    /// critique, +12 % de vitesse, nage libre, respiration infinie) ; touche du bonus d'ensemble : Sunken Lantern (sbire)
    /// qui fait agir comme sous l'eau, onde de lumière toutes les 2-3 s (130 dégâts sans type, Shine 1 s), lumière d'une
    /// Wisp in a Bottle mais vue réduite à un cercle d'environ 6 cases.
    /// Conch Helmet : 9 défense, +16 % de dégâts, +1 % de critique ; ensemble : +15 % de vitesse d'attaque, critique × 0,75
    /// (arrondi au-dessus), 3 ondes sonores (80) toutes les 4 s ; immergé : dégâts × 1,15, +10 % de vitesse, -8 défense,
    /// -2 % de critique.
    /// </summary>
    public class SeashatterConchHelmet : SeashatterPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "Mollusk/MolluskShellmet";
        protected override int Defense => 9;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.16f;
            player.GetCritChance(DamageClass.Generic) += 1;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) => IsSet(head, body, legs);

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.Items.SeashatterConchHelmet.SetBonus",
                CalamityKeybinds.ArmorSetBonusHotKey.TooltipHotkeyString());
            CommonSetBonus(player);
            var sp = player.GetModPlayer<SeashatterPlayer>();
            sp.Conch = true;
            player.GetAttackSpeed(DamageClass.Generic) += 0.15f;
            if (Submerged(player))
            {
                player.GetDamage(DamageClass.Generic) *= 1.15f;
                player.GetAttackSpeed(DamageClass.Generic) += 0.10f;
                player.statDefense -= 8;
                player.GetCritChance(DamageClass.Generic) -= 2;
            }
        }
    }

    /// <summary>
    /// Snail Mask : 32 défense, +6 % de dégâts, +3 % de critique ; ensemble : +12 % de réduction des dégâts, +800 aggro,
    /// -50 PV max, -15 % de dégâts reçus de dos ; immergé : +20 défense, -2 de régénération, -6 % de dégâts, -3 % de critique.
    /// </summary>
    public class SeashatterSnailMask : SeashatterPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "Mollusk/MolluskShellmet";
        protected override int Defense => 32;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.06f;
            player.GetCritChance(DamageClass.Generic) += 3;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) => IsSet(head, body, legs);

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.Items.SeashatterSnailMask.SetBonus",
                CalamityKeybinds.ArmorSetBonusHotKey.TooltipHotkeyString());
            CommonSetBonus(player);
            player.GetModPlayer<SeashatterPlayer>().Snail = true;
            player.endurance += 0.12f;
            player.aggro += 800;
            player.statLifeMax2 -= 50;
            if (Submerged(player))
            {
                player.statDefense += 20;
                player.lifeRegen -= 2;
                player.GetDamage(DamageClass.Generic) -= 0.06f;
                player.GetCritChance(DamageClass.Generic) -= 3;
            }
        }
    }

    /// <summary>Breastplate : 26 défense, +8 % de dégâts et de critique, respiration infinie sous l'eau.</summary>
    public class SeashatterBreastplate : SeashatterPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Mollusk/MolluskShellplate";
        protected override int Defense => 26;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.GetCritChance(DamageClass.Generic) += 8;
            player.gills = true;
        }
    }

    /// <summary>Leggings (« Scalecrosses » dans l'infobox) : 19 défense, +7 % de dégâts, +5 % de critique, +12 % de vitesse, nage libre.</summary>
    public class SeashatterLeggings : SeashatterPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "Mollusk/MolluskShelleggings";
        protected override int Defense => 19;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.07f;
            player.GetCritChance(DamageClass.Generic) += 5;
            player.moveSpeed += 0.12f;
            player.ignoreWater = true;
        }
    }

    public class SeashatterPlayer : ModPlayer
    {
        public bool SetWorn, Conch, Snail;
        private bool lanternOn;
        private int waveTimer;

        public bool Lantern => SetWorn && lanternOn;

        public override void ResetEffects()
        {
            if (!SetWorn)
                lanternOn = false;
            SetWorn = Conch = Snail = false;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (SetWorn && CalamityKeybinds.ArmorSetBonusHotKey?.JustPressed == true)
            {
                lanternOn = !lanternOn;
                SoundEngine.PlaySound(lanternOn ? SoundID.Item29 : SoundID.MenuClose, Player.Center);
            }
        }

        public override void PostUpdateEquips()
        {
            int lantern = ModContent.ProjectileType<SunkenLantern>();
            if (Lantern)
            {
                Player.AddBuff(ModContent.BuffType<SunkenLanternBuff>(), 2);
                // Vue réduite à un petit cercle (comme l'Obstructed du jeu)
                Player.headcovered = true;
                if (Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[lantern] == 0)
                    Projectile.NewProjectile(Player.GetSource_FromThis("SeashatterSet"), Player.Center, Vector2.Zero, lantern, 130, 0f, Player.whoAmI);
            }
            // Conch : 3 ondes sonores toutes les 4 s vers les ennemis proches
            if (Conch && Player.whoAmI == Main.myPlayer && ++waveTimer >= 240)
            {
                NPC target = Player.Center.ClosestNPCAt(600f);
                if (target != null)
                    for (int k = 0; k < 3; k++)
                        Projectile.NewProjectile(Player.GetSource_FromThis("SeashatterSet"), Player.Center,
                            Player.SafeDirectionTo(target.Center) * (10f + k * 1.5f), ModContent.ProjectileType<SeashatterSoundWave>(), 80, 1f, Player.whoAmI);
                waveTimer = target != null ? 0 : 200;
            }
        }

        // Conch : « Critical strikes are 25% less often » (× 0,75, arrondi au-dessus)
        public override void ModifyWeaponCrit(Item item, ref float crit)
        {
            if (Conch)
                crit = MathF.Ceiling(crit * 0.75f);
        }

        // Snail Mask : -15 % des coups reçus de dos
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Snail && modifiers.HitDirection != 0 && modifiers.HitDirection == Player.direction)
                modifiers.FinalDamage *= 0.85f;
        }
    }

    public class SunkenLanternBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>Sunken Lantern : flotte au-dessus du joueur, éclaire, onde de lumière toutes les 2-3 s (130, Shine 1 s).</summary>
    public class SunkenLantern : ModProjectile
    {
        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = false;

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 38;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.GetModPlayer<SeashatterPlayer>().Lantern)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Vector2 home = owner.Center + new Vector2(-owner.direction * 30f, -50f + (float)Math.Sin(Main.GameUpdateCount / 20f) * 4f);
            Projectile.Center = Vector2.Lerp(Projectile.Center, home, 0.15f);
            // Lumière d'une Wisp in a Bottle
            Lighting.AddLight(Projectile.Center, 0.9f, 1.1f, 1.4f);
            if (Projectile.owner == Main.myPlayer && --Projectile.ai[0] <= 0f)
            {
                Projectile.ai[0] = Main.rand.Next(120, 181);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
                    ModContent.ProjectileType<SunkenLanternWave>(), 130, 0f, Projectile.owner);
                Projectile.netUpdate = true;
            }
        }
    }

    /// <summary>Onde de lumière bleutée : anneau qui grandit (12 cases), 130 dégâts sans type ni critique, ennemis éclairés 1 s.</summary>
    public class SunkenLanternWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public float Radius => 192f * (1f - Projectile.timeLeft / 30f);

        public override void AI()
        {
            for (int k = 0; k < 10; k++)
            {
                Vector2 at = Projectile.Center + Main.rand.NextVector2Unit() * Radius;
                Dust d = Dust.NewDustPerfect(at, DustID.BlueFairy, Vector2.Zero, 100, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            return Vector2.Distance(closest, Projectile.Center) <= Radius;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.GetGlobalNPC<SeashatterShineNPC>().Shine = 60;

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Onde sonore du Conch Helmet : 80 dégâts sans type ni critique.</summary>
    public class SeashatterSoundWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            for (int k = -2; k <= 2; k++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + side * k * 5f, DustID.Water, Vector2.Zero, 80, new Color(150, 220, 255), 1.1f);
                d.noGravity = true;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();
    }

    /// <summary>« Shine » sur les ennemis : éclairés 1 s.</summary>
    public class SeashatterShineNPC : GlobalNPC
    {
        public int Shine;

        public override bool InstancePerEntity => true;

        public override void PostAI(NPC npc)
        {
            if (Shine <= 0)
                return;
            Shine--;
            Lighting.AddLight(npc.Center, 0.8f, 0.95f, 1.2f);
        }
    }
}
