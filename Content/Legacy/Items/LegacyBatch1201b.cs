// Adapté de Calamity Mod (objets retirés avant 2.0.1.005), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Items.Armor.Reaver;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

// Lot du 01/12 (14) : portages (tools/legacy_extract.py) : Frigid Bar (2021-03), Frostspark Bullet (2021-12), Reaver Helmet et
// Reaver Mask (2020-12) ; valeurs du wiki, recettes du wiki.

namespace CalamityFandom.Content.Legacy.Items.Materials
{
    /// <summary>
    /// Wiki : Frigid Bar.txt — barre de Hardmode (« Cold to the touch ») lâchée par Cryogen (15-25 / 20-40, WikiLoot) ; se pose.
    /// Code de 2021-03 (CryoBar), valeurs du wiki ; vendue par The General.
    /// </summary>
    public class FrigidBar : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.FrigidBarTile>());
            Item.width = 30;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 60);
            Item.rare = ItemRarityID.Pink;
        }
    }
}

namespace CalamityFandom.Content.Legacy.Tiles
{
    public class FrigidBarTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1000;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            DustType = DustID.Ice;
            AddMapEntry(new Color(229, 141, 246), Language.GetText("MapObject.MetalBar"));
        }
    }
}

namespace CalamityFandom.Content.Legacy.Items.Ammo
{
    /// <summary>
    /// Wiki : Frostspark Bullet.txt — balle qui gèle (Glacial State) et explose en électricité (un tiers des dégâts autour) ;
    /// On Fire! et Frostburn ; les ennemis insensibles au gel prennent plus de dégâts. Durées de l'infobox (Glacial State 4 s,
    /// On Fire! 8 s ; Frostburn 4 s comme le code de 2021-12). [choix] Insensibles au gel (boss compris) : +25 %.
    /// </summary>
    public class FrostsparkBullet : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.damage = 8;
            Item.DamageType = DamageClass.Ranged;
            Item.width = Item.height = 8;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.knockBack = 1.25f;
            Item.value = Item.sellPrice(copper: 120);
            Item.rare = ItemRarityID.Orange;
            Item.shoot = ModContent.ProjectileType<Projectiles.Ranged.FrostsparkBulletProj>();
            Item.shootSpeed = 14f;
            Item.ammo = AmmoID.Bullet;
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    public class FrostsparkBulletProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            AIType = ProjectileID.Bullet;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.15f, 0.05f, 0.3f);
            if (++Projectile.localAI[0] > 4f && Main.rand.NextBool())
            {
                var d = Dust.NewDustPerfect(Projectile.Center, DustID.MagicMirror, Projectile.velocity * 0.7f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesFromEdge(Projectile, 0, lightColor);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(1f, 1f, 1f, 0f);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // Insensible au gel : plus de dégâts
            if (target.boss || target.buffImmune[ModContent.BuffType<GlacialState>()])
                modifiers.SourceDamage *= 1.25f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 480);
            target.AddBuff(BuffID.Frostburn, 240);
            target.AddBuff(ModContent.BuffType<GlacialState>(), 240);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            // Explosion électrique : un tiers des dégâts autour
            Projectile.damage /= 3;
            Projectile.Resize(24, 24);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            for (int i = Main.rand.Next(10, 20); i > 0; i--)
            {
                var d = Dust.NewDustDirect(Projectile.Center - Projectile.velocity / 2f, 0, 0, Main.rand.NextBool() ? DustID.Ice : DustID.Torch, 0f, 0f, 100, default, 2f);
                d.velocity *= 2f;
                d.noGravity = true;
            }
        }
    }
}

namespace CalamityFandom.Content.Legacy.Items.Armor
{
    /// <summary>
    /// Wiki : Reaver Helmet.txt — casque d'invocateur Reaver (avec le Reaver Scale Mail et les Reaver Cuisses de Calamity) : +5 %
    /// dégâts des sbires, +2 sbires, recul des sbires, +10 % vitesse, nage libre ; ensemble : +16 % dégâts des sbires et un
    /// orbe Reaver qui lâche du gaz de spores quand des ennemis sont proches. Code de 2020-12.
    /// </summary>
    [AutoloadEquip(EquipType.Head)]
    public class ReaverHelmet : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 22;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.defense = 3;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ReaverScaleMail>() && legs.type == ModContent.ItemType<ReaverCuisses>();

        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadowSubtle = true;
            player.armorEffectDrawOutlines = true;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.ReaverLegacy.SummonSet");
            player.GetDamage(DamageClass.Summon) += 0.16f;
            player.GetModPlayer<ReaverLegacyPlayer>().Orb = true;
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[ModContent.ProjectileType<Projectiles.Summon.ReaverOrb>()] < 1)
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, -Vector2.UnitY, ModContent.ProjectileType<Projectiles.Summon.ReaverOrb>(),
                    (int)player.GetTotalDamage(DamageClass.Summon).ApplyTo(80), 0f, player.whoAmI, 50f);
        }

        public override void UpdateEquip(Player player)
        {
            player.ignoreWater = true;
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.GetKnockback(DamageClass.Summon) += 1f;
            player.maxMinions += 2;
            player.moveSpeed += 0.1f;
        }
    }

    /// <summary>
    /// Wiki : Reaver Mask.txt — masque de mage Reaver : +15 % dégâts magiques, -12 % mana, +5 % critique magique, +10 % vitesse,
    /// nage libre, +80 mana ; ensemble : +5 % dégâts magiques et les projectiles magiques lâchent du gaz de spores sur un
    /// ennemi touché. [choix] Gaz : 3 nuages (Spore Gas du jeu) à 30 % des dégâts du coup, une fois par 30 images.
    /// </summary>
    [AutoloadEquip(EquipType.Head)]
    public class ReaverMask : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 22;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.defense = 7;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ReaverScaleMail>() && legs.type == ModContent.ItemType<ReaverCuisses>();

        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadowSubtle = true;
            player.armorEffectDrawOutlines = true;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.ReaverLegacy.MagicSet");
            player.GetDamage(DamageClass.Magic) += 0.05f;
            player.GetModPlayer<ReaverLegacyPlayer>().Burst = true;
        }

        public override void UpdateEquip(Player player)
        {
            player.ignoreWater = true;
            player.GetDamage(DamageClass.Magic) += 0.15f;
            player.GetCritChance(DamageClass.Magic) += 5;
            player.manaCost *= 0.88f;
            player.moveSpeed += 0.1f;
            player.statManaMax2 += 80;
        }
    }

    public class ReaverLegacyPlayer : ModPlayer
    {
        public bool Orb, Burst;
        private int burstCooldown;

        public override void ResetEffects()
        {
            Orb = Burst = false;
            if (burstCooldown > 0)
                burstCooldown--;
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Burst || burstCooldown > 0 || !proj.CountsAsClass(DamageClass.Magic) || Player.whoAmI != Main.myPlayer
                || proj.type is >= ProjectileID.SporeGas and <= ProjectileID.SporeGas3)
                return;
            burstCooldown = 30;
            for (int i = 0; i < 3; i++)
            {
                int p = Projectile.NewProjectile(Player.GetSource_FromThis(), target.Center, Main.rand.NextVector2Circular(2f, 2f), ProjectileID.SporeGas + Main.rand.Next(3),
                    Math.Max(1, damageDone * 3 / 10), 0f, Player.whoAmI);
                if (Main.projectile.IndexInRange(p))
                {
                    Main.projectile[p].DamageType = DamageClass.Magic;
                    Main.projectile[p].usesLocalNPCImmunity = true;
                    Main.projectile[p].localNPCHitCooldown = 30;
                }
            }
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Summon
{
    using global::CalamityFandom.Content.Legacy.Items.Armor;

    /// <summary>Orbe Reaver : au-dessus du joueur, lâche 4 à 8 nuages de spores quand un ennemi est à 600 px (puis attend 50 images).</summary>
    public class ReaverOrb : ModProjectile
    {
        public override void SetStaticDefaults() => ProjectileID.Sets.MinionSacrificable[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 50;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 2;
            Projectile.alpha = 50;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.GetModPlayer<ReaverLegacyPlayer>().Orb)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Lighting.AddLight(Projectile.Center, 0f, (255 - Projectile.alpha) / 255f, 0f);
            Projectile.Center = player.Center + new Vector2(0f, player.gfxOffY - 60f * player.gravDir);
            Projectile.rotation = player.gravDir == -1f ? MathHelper.Pi : 0f;
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0]--;
                return;
            }
            bool found = false;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy(Projectile) && Projectile.Distance(npc.Center) < 600f && Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
                {
                    found = true;
                    break;
                }
            if (!found)
                return;
            for (int u = Main.rand.Next(4, 9); u > 0; u--)
            {
                int spore = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(4f, 0f), CalamityUtils.RandomVelocity(100f, 90f, 120f),
                    ProjectileID.SporeGas + Main.rand.Next(3), Projectile.damage, 1.5f, Projectile.owner);
                if (Main.projectile.IndexInRange(spore))
                {
                    Main.projectile[spore].DamageType = DamageClass.Summon;
                    Main.projectile[spore].usesLocalNPCImmunity = true;
                    Main.projectile[spore].localNPCHitCooldown = 30;
                }
            }
            SoundEngine.PlaySound(SoundID.Item77, Projectile.position);
            Projectile.ai[0] = 50f;
        }
    }
}
