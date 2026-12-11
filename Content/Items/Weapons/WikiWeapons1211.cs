using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Magic;
using CalamityFandom.Content.Items.Weapons.Ranged;
using CalamityFandom.Content.Projectiles.Weapons1211;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Lot du 11/12 : les trois armes « Mindustry » de l'addon Tales of the Aquatic (dernière étape de l'Aquatic Hypercomputer),
// laissées de côté faute d'image (refusées par le CDN de Fandom, récupérées depuis). Rareté « C4 » (RarityC4), prix
// {{value|0|0|0|0|5}} : 5e pièce inconnue, vente 0 comme le lit gen_stats.py. Recettes du wiki (WikiRecipes).

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki : AAMG _Disperse_.txt — mitrailleuse antiaérienne : croix de tungstène rapides qui traversent les blocs,
    /// +150 % de dégâts aux cibles qui ne touchent pas un bloc solide, Eradication 5 s. [choix] Sans munitions (la page n'en
    /// donne pas), légère dispersion, son une fois sur trois (un tir par image).
    /// </summary>
    public class AAMGDisperse : ModItem
    {
        private int shots;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 1;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.autoReuse = true;
            Item.width = 146;
            Item.height = 60;
            Item.rare = ModContent.RarityType<Rarities.RarityC4>();
            Item.value = 0;
            Item.shoot = ModContent.ProjectileType<TungstenCross>();
            Item.shootSpeed = 30f;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-40f, 0f);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (++shots % 3 == 0)
                SoundEngine.PlaySound(SoundID.Item11 with { Volume = 0.5f, MaxInstances = 3 }, position);
            Vector2 muzzle = Vector2.Normalize(velocity) * 60f;
            if (Collision.CanHit(position, 0, 0, position + muzzle, 0, 0))
                position += muzzle;
            Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.04f), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// Wiki : OPFT _Sublimate_.txt — lance-flammes à ozone : long rayon qui traverse 8 blocs ou ennemis, Eradication 5 s.
    /// Clic droit : Cyanocharged 10 s (autre image, contour et yeux verts) : rayon qui traverse tout, 500 % des dégâts, plus
    /// dur à orienter vers le haut et le bas ; Cyanocharge Cooldown 1 min. [choix] Consomme du gel (lance-flammes) ; le
    /// temps de recharge commence à la fin de la charge ; « plus dur à orienter » = la visée tourne lentement (0,035 rad par
    /// image) ; la lueur verte = yeux verts, lumière et poussière vertes autour du joueur. Le « tank équipé » de la page
    /// est une capture du joueur : pas repris.
    /// </summary>
    public class OPFTSublimate : ModItem
    {
        public static Asset<Texture2D> ChargedTexture;

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            if (!Main.dedServ)
                ChargedTexture = ModContent.Request<Texture2D>(Texture + "_Cyanocharged");
        }

        public override void Unload() => ChargedTexture = null;

        public override void SetDefaults()
        {
            Item.damage = 1280;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item34;
            Item.width = 132;
            Item.height = 54;
            Item.rare = ModContent.RarityType<Rarities.RarityC4>();
            Item.value = 0;
            Item.shoot = ModContent.ProjectileType<SublimateBeam>();
            Item.shootSpeed = 20f;
            Item.useAmmo = AmmoID.Gel;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-40f, 0f);

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player) =>
            player.altFunctionUse != 2 || (!player.HasBuff<CyanochargeCooldown>() && !player.HasBuff<Cyanocharged>());

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                player.AddBuff(ModContent.BuffType<Cyanocharged>(), Cyanocharged.Duration);
                SoundEngine.PlaySound(SoundID.Item92, player.Center);
            }
            var sp = player.GetModPlayer<WeaponPlayer1211>();
            if (player.HasBuff<Cyanocharged>())
            {
                velocity = sp.SublimateAim.ToRotationVector2() * velocity.Length();
                damage *= 5;
            }
            Vector2 muzzle = Vector2.Normalize(velocity) * 56f;
            if (Collision.CanHit(position, 0, 0, position + muzzle, 0, 0))
                position += muzzle;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, player.HasBuff<Cyanocharged>() ? 1f : 0f);
            return false;
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if (ChargedTexture == null || !Main.LocalPlayer.HasBuff<Cyanocharged>())
                return true;
            Texture2D tex = ChargedTexture.Value;
            float s = scale * frame.Width / tex.Width;
            spriteBatch.Draw(tex, position, null, drawColor, 0f, tex.Size() / 2f, s, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Image Cyanocharged de l'OPFT dans la main : la texture de l'objet est échangée le temps de dessiner l'arme.</summary>
    public class SublimateHeldSwap : PlayerDrawLayer
    {
        private static Asset<Texture2D> saved;

        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.HeldItem);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) =>
            drawInfo.drawPlayer.HeldItem.type == ModContent.ItemType<OPFTSublimate>() && OPFTSublimate.ChargedTexture != null;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            int type = ModContent.ItemType<OPFTSublimate>();
            saved = TextureAssets.Item[type];
            if (drawInfo.drawPlayer.HasBuff<Cyanocharged>())
                TextureAssets.Item[type] = OPFTSublimate.ChargedTexture;
        }

        public static void Restore()
        {
            if (saved != null)
                TextureAssets.Item[ModContent.ItemType<OPFTSublimate>()] = saved;
            saved = null;
        }
    }

    public class SublimateHeldRestore : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => true;

        protected override void Draw(ref PlayerDrawSet drawInfo) => SublimateHeldSwap.Restore();
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki : HPST _Malign_.txt — tome de sort chauffé : tenu, un anneau autour du joueur blesse au contact (1600) et donne
    /// Malicious Ring aux joueurs dedans (régénération et dégâts magiques doublés) ; utilisé, un anneau autour du curseur
    /// tire des éclairs à tête chercheuse (400, Eradication 5 s). [choix] Anneaux à la taille des GIF du wiki ; l'anneau du
    /// curseur dure jusqu'à l'utilisation suivante (2 s) et tire un éclair toutes les 20 images vers l'ennemi le plus
    /// proche (50 blocs) ; contact de l'anneau du joueur toutes les 20 images par ennemi.
    /// </summary>
    public class HPSTMalign : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1600;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 120;
            Item.useTime = Item.useAnimation = 120;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item117;
            Item.width = 32;
            Item.height = 50;
            Item.rare = ModContent.RarityType<Rarities.RarityC4>();
            Item.value = 0;
            Item.shoot = ModContent.ProjectileType<MalignCursorRing>();
            Item.shootSpeed = 1f;
        }

        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer || player.ownedProjectileCounts[ModContent.ProjectileType<MalignPlayerRing>()] > 0)
                return;
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<MalignPlayerRing>(),
                player.GetWeaponDamage(Item), player.GetWeaponKnockback(Item), player.whoAmI);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Un seul anneau au curseur : l'utilisation suivante le relance
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == player.whoAmI && p.type == type)
                    p.Kill();
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage / 4, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Wiki : HPST _Malign_.txt (buff Malicious Ring, sans page) — régénération et dégâts magiques doublés.</summary>
    public class MaliciousRing : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<WeaponPlayer1211>().MaliciousRing = true;
            player.GetDamage(DamageClass.Magic) *= 2f;
        }
    }

    /// <summary>Wiki : OPFT _Sublimate_.txt (buff Cyanocharged, sans page) — 10 s.</summary>
    public class Cyanocharged : ModBuff
    {
        public const int Duration = 600;

        public override void SetStaticDefaults() => Main.buffNoSave[Type] = true;
    }

    /// <summary>Wiki : OPFT _Sublimate_.txt (debuff Cyanocharge Cooldown, sans page) — 1 min sans Cyanocharge.</summary>
    public class CyanochargeCooldown : ModBuff
    {
        public const int Duration = 3600;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    public class WeaponPlayer1211 : ModPlayer
    {
        public bool MaliciousRing;
        /// <summary>Direction de tir de l'OPFT chargé : suit le curseur lentement (« plus dur à orienter »).</summary>
        public float SublimateAim;
        private bool wasCharged;

        /// <summary>[choix] Vitesse de rotation de la visée chargée (rad/image).</summary>
        public const float ChargedTurnRate = 0.035f;

        public override void ResetEffects() => MaliciousRing = false;

        public override void UpdateLifeRegen()
        {
            if (MaliciousRing && Player.lifeRegen > 0)
                Player.lifeRegen *= 2;
        }

        public override void NaturalLifeRegen(ref float regen)
        {
            if (MaliciousRing)
                regen *= 2f;
        }

        public override void PostUpdate()
        {
            bool charged = Player.HasBuff<Cyanocharged>();
            if (Player.whoAmI == Main.myPlayer)
            {
                float target = (Main.MouseWorld - Player.MountedCenter).ToRotation();
                SublimateAim = charged ? SublimateAim.AngleTowards(target, ChargedTurnRate) : target;
                if (wasCharged && !charged)
                    Player.AddBuff(ModContent.BuffType<CyanochargeCooldown>(), CyanochargeCooldown.Duration);
            }
            wasCharged = charged;
            if (charged)
            {
                Lighting.AddLight(Player.Center, 0.1f, 0.6f, 0.35f);
                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GreenTorch, 0f, 0f, 100, default, 1.1f);
                    d.noGravity = true;
                    d.velocity *= 0.3f;
                }
            }
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (Player.HasBuff<Cyanocharged>())
                drawInfo.colorEyes = new Color(80, 255, 160);
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1211
{
    /// <summary>Croix de tungstène de l'AAMG : traverse les blocs ; ×2,5 sur une cible qui ne touche aucun bloc solide.</summary>
    public class TungstenCross : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.45f);
        }

        /// <summary>« Touching a solid block » : un bloc solide dans la hitbox élargie de 2 px.</summary>
        public static bool TouchesSolid(Entity e) =>
            Collision.SolidCollision(e.position - new Vector2(2f), e.width + 4, e.height + 4);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!TouchesSolid(target))
                modifiers.SourceDamage *= 2.5f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<Eradication>(), 300);
    }

    /// <summary>
    /// Rayon de l'OPFT : traverse 8 blocs et 8 ennemis (ai[0] = 0), ou tout (ai[0] = 1, Cyanocharged). Eradication 5 s.
    /// </summary>
    public class SublimateBeam : ModProjectile
    {
        public const int MaxTiles = 8;
        private int tilesPassed;
        private Point lastTile = new(-1, -1);
        private bool Charged => Projectile.ai[0] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 8;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 40;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Charged)
                Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, Charged ? new Vector3(0.1f, 0.7f, 0.4f) : new Vector3(0.7f, 0.2f, 0.6f));
            if (Charged)
                return;
            Point t = Projectile.Center.ToTileCoordinates();
            if (t != lastTile)
            {
                lastTile = t;
                Tile tile = Framing.GetTileSafely(t);
                if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType] && ++tilesPassed > MaxTiles)
                    Projectile.Kill();
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<Eradication>(), 300);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Charged ? ModContent.Request<Texture2D>(Texture.Replace("SublimateBeam", "CyanochargedBeam"), AssetRequestMode.ImmediateLoad).Value
                : TextureAssets.Projectile[Type].Value;
            // L'image : éclat à gauche, pointe à droite ; la pointe est au centre du projectile
            var origin = new Vector2(tex.Width - 8, tex.Height / 2f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * 0.9f, Projectile.rotation,
                origin, 1f, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Anneau autour du joueur qui tient le HPST : contact (dégâts de l'arme), Malicious Ring aux joueurs dedans.</summary>
    public class MalignPlayerRing : ModProjectile
    {
        public const float Radius = 41f;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 82;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<HPSTMalign>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.Center = owner.MountedCenter;
            Projectile.damage = owner.GetWeaponDamage(owner.HeldItem);
            // Chaque client se donne le buff s'il est dans un anneau
            Player me = Main.LocalPlayer;
            if (Main.netMode != NetmodeID.Server && me.active && !me.dead && Vector2.Distance(me.Center, Projectile.Center) <= Radius)
                me.AddBuff(ModContent.BuffType<MaliciousRing>(), 2);
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.6f, 0.15f, 0.5f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 c = Projectile.Center;
            var closest = new Vector2(MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom));
            return Vector2.Distance(c, closest) <= Radius;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * 0.85f;
    }

    /// <summary>Anneau au curseur : suit la souris, tire un éclair chercheur toutes les 20 images ; ne blesse pas lui-même.</summary>
    public class MalignCursorRing : ModProjectile
    {
        public const int FireEvery = 20;
        public const float Range = 50 * 16f;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 8;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 54;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.Center = Main.MouseWorld;
                if (Main.GameUpdateCount % 10 == 0)
                    Projectile.netUpdate = true;
                if (++Projectile.ai[0] >= FireEvery)
                {
                    Projectile.ai[0] = 0;
                    NPC target = null;
                    float best = Range;
                    foreach (NPC n in Main.ActiveNPCs)
                    {
                        float d = Vector2.Distance(n.Center, Projectile.Center);
                        if (d < best && n.CanBeChasedBy(Projectile))
                        {
                            best = d;
                            target = n;
                        }
                    }
                    if (target != null)
                    {
                        Vector2 v = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 6f;
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<MalignBolt>(),
                            Projectile.damage, Projectile.knockBack, Projectile.owner, target.whoAmI);
                        SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.6f }, Projectile.Center);
                    }
                }
            }
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.6f, 0.15f, 0.5f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * 0.85f;
    }

    /// <summary>Éclair chercheur du HPST (ai[0] = cible) : Eradication 5 s.</summary>
    public class MalignBolt : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (!target.CanBeChasedBy(Projectile))
            {
                target = null;
                float best = MalignCursorRing.Range;
                foreach (NPC n in Main.ActiveNPCs)
                {
                    float d = Vector2.Distance(n.Center, Projectile.Center);
                    if (d < best && n.CanBeChasedBy(Projectile))
                    {
                        best = d;
                        target = n;
                        Projectile.ai[0] = n.whoAmI;
                    }
                }
            }
            if (target != null)
            {
                Vector2 want = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.08f);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.15f, 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<Eradication>(), 300);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}
