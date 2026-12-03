using System;
using CalamityMod;
using CalamityMod.NPCs.ExoMechs.Ares;
using CalamityMod.NPCs.ExoMechs.Thanatos;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using CalamityFandom.Content.Buffs;

// Lot du 03/12 : XB-∞ Hekate (épée, recette du wiki) et P.G.D.R. (Exo Mechs, Thanatos vaincu en dernier).
// Choix : docs/decisions.md, « XB-∞ Hekate et P.G.D.R. ».

namespace CalamityFandom.Content.Items.Weapons.Lot1203
{
    /// <summary>
    /// Wiki : XB-_ Hekate.txt — épée de mêlée (1060, 16 d'usage, recul 6, automatique), amélioration de la Hellkite. Chaque
    /// coup inflige Exo Freeze et fait jaillir un geyser de flammes exo sur la cible : 120 % des dégâts de base de l'arme,
    /// jamais critique, la cible seule, non modifiable.
    /// </summary>
    public class XBHekate : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 45;
            Item.scale = 1.6f;
            Item.damage = 1060;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 16;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 50);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, Main.rand.NextBool() ? DustID.CursedTorch : DustID.IceTorch);
                d.noGravity = true;
                d.scale = 1.4f;
            }
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ExoFreeze>(), 30);
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Bottom, Vector2.Zero, ModContent.ProjectileType<HekateGeyser>(),
                    (int)(Item.damage * 1.2f), 0f, player.whoAmI, target.whoAmI);
        }
    }

    /// <summary>Geyser de flammes exo : frappe sa cible seule (ai[0]) une fois, dégâts fixes, jamais critique.</summary>
    public class HekateGeyser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 24;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (target.active)
                Projectile.Bottom = target.Bottom;
            Color[] exo = { new(250, 70, 70), new(90, 255, 140), new(90, 200, 255), new(255, 220, 90) };
            for (int k = 0; k < 4; k++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-14f, 14f), 0f), DustID.RainbowMk2,
                    new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(6f, 12f)), 0, exo[Main.rand.Next(4)], 1.3f);
                d.noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.8f);
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // « cannot be modified by any means » : dégâts de base, sans critique ni bonus
            modifiers.DisableCrit();
        }
    }

    /// <summary>
    /// Wiki : P_G_D_R_.txt — Portable Gamma Disintegration Ray : arme à distance (100, 60 d'usage, 4 % de critique) qui
    /// charge un rayon mortel ; plus la charge est longue, plus il fait mal (3000 % au bout de 3 s, tiré tout seul et
    /// toujours critique) ; relâché plus tôt, le rayon est plus fin et bien plus faible.
    /// Butin des Exo Mechs quand Thanatos est vaincu en dernier.
    /// </summary>
    public class PGDR : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 49;
            Item.height = 17;
            Item.damage = 100;
            Item.DamageType = DamageClass.Ranged;
            Item.crit = 0;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = Item.useAnimation = 60;
            Item.knockBack = 0f;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<PGDRHeld>();
            Item.shootSpeed = 30f;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>Le P.G.D.R. tenu en main pendant la charge (ai[0] = temps de charge).</summary>
    public class PGDRHeld : ModProjectile
    {
        public const int FullCharge = 180;
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1203/PGDR";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<PGDR>())
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction);
                if (aim != Projectile.velocity.SafeNormalize(Vector2.Zero))
                    Projectile.netUpdate = true;
                Projectile.velocity = aim;
            }
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            Projectile.rotation = dir.ToRotation();
            Projectile.Center = owner.MountedCenter + dir * 22f;
            owner.ChangeDir(dir.X >= 0 ? 1 : -1);
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            owner.itemRotation = (dir * owner.direction).ToRotation();
            Projectile.timeLeft = 2;

            float charge = ++Projectile.ai[0];
            if (charge == 1f)
                SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Item/MoonLordLaserCharge") { Volume = 0.7f }, owner.Center);
            // Particules qui convergent vers le canon, de plus en plus serrées
            Vector2 muzzle = Projectile.Center + dir * 26f;
            float progress = Math.Min(charge / FullCharge, 1f);
            if (Main.rand.NextFloat() < 0.3f + progress)
            {
                Vector2 from = muzzle + Main.rand.NextVector2Unit() * (60f - 40f * progress);
                Dust d = Dust.NewDustPerfect(from, DustID.GreenTorch, (muzzle - from) * 0.12f, 0, default, 1f + progress);
                d.noGravity = true;
            }
            Lighting.AddLight(muzzle, 0.2f * progress, 1f * progress, 0.3f * progress);

            if (Projectile.owner != Main.myPlayer)
                return;
            bool full = charge >= FullCharge;
            if (full || !owner.channel)
            {
                // 100 % à 3000 % selon la charge ; pleine charge : toujours critique
                float mult = 1f + 29f * progress;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), muzzle, dir, ModContent.ProjectileType<PGDRDeathray>(),
                    (int)(Projectile.damage * mult), 0f, Projectile.owner, full ? 1f : 0f, progress);
                SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Item/TeslaCannonFire"), owner.Center);
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Player owner = Main.player[Projectile.owner];
            SpriteEffects fx = owner.direction < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, 1f, fx);
            return false;
        }
    }

    /// <summary>
    /// Rayon gamma : traverse les blocs sur 150 cases pendant 1/3 s, chaque ennemi touché une fois. ai[0] = 1 : pleine charge
    /// (critique assuré) ; ai[1] = charge (0-1), qui règle la largeur.
    /// </summary>
    public class PGDRDeathray : ModProjectile
    {
        public const float Length = 2400f;
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1203/PGDRBeam";

        public float Width => 8f + 40f * Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            DelegateMethods.v3_1 = new Vector3(0.3f, 1f, 0.4f);
            Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * Length, Width, DelegateMethods.CastLight);
            if (Projectile.timeLeft == 20)
                for (int k = 0; k < 40; k++)
                {
                    Vector2 at = Projectile.Center + Projectile.velocity * Main.rand.NextFloat(Length * 0.5f);
                    Dust d = Dust.NewDustPerfect(at, DustID.GreenTorch, Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-4f, 4f), 0, default, 1.6f);
                    d.noGravity = true;
                }
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity * Length, Width, ref _);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[0] == 1f)
                modifiers.SetCrit();
        }

        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * Length, Width, DelegateMethods.CutTiles);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float fade = Projectile.timeLeft / 20f;
            Vector2 scale = new(Width / tex.Width * fade, Length / tex.Height);
            Vector2 start = Projectile.Center - Main.screenPosition;
            float rot = Projectile.rotation - MathHelper.PiOver2;
            // Le corps du rayon (l'image du Gamma Laser étirée), puis un cœur blanc
            Main.EntitySpriteDraw(tex, start, null, new Color(120, 255, 140, 0) * fade, rot, new Vector2(tex.Width / 2f, 0f), scale, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, start, null, new Color(255, 255, 255, 0) * fade, rot, new Vector2(tex.Width / 2f, 0f), scale * new Vector2(0.4f, 1f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Butin : Thanatos, quand c'est le dernier Exo Mech en vie (comme la Spine of Thanatos).</summary>
    public class PGDRDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<ThanatosHead>();

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
            => npcLoot.Add(ItemDropRule.ByCondition(DropHelper.If(() => AresBody.CanDropLoot(), desc: "Thanatos defeated last"),
                ModContent.ItemType<PGDR>()));
    }
}
