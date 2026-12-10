using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.NPCs.Inventors;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Taming
{
    /// Wiki : Motherbrain.txt
    /// <summary>
    /// Motherbrain : récompense du Taming de la Queen Bee (page Taming, sans page à elle). [validé 10/12, idée de
    /// l'utilisateur] Calamity++ seulement (Full Fandom : souvenir sans effet) : drone « FPV » en forme de grosse abeille,
    /// pour explorer et s'amuser (comme le golf). Utiliser l'objet lâche l'abeille : les touches de déplacement la pilotent,
    /// la caméra la suit, le joueur reste immobile ; clic droit pour la rappeler. Pas d'attaque, pas de limite de portée ni
    /// de batterie (pour l'instant). Sprite de l'objet provisoire (docs/SPRITES.md) ; l'abeille reprend la Giant Bee.
    /// </summary>
    public class Motherbrain : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 24;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = Item.useAnimation = 20;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);
            Item.UseSound = SoundID.Item97;
        }

        public override bool CanUseItem(Player player) =>
            FandomMode.IsPlus && player.GetModPlayer<MotherbrainPlayer>().DroneProjectile == null;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, new Vector2(player.direction * 3f, -3f),
                    ModContent.ProjectileType<MotherbrainDrone>(), 0, 0f, player.whoAmI);
            return true;
        }

        // Full Fandom : souvenir (règle des récompenses du Taming sans page, 31/10)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (FandomMode.IsPlus)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            tooltips.Add(new TooltipLine(Mod, "Souvenir", Language.GetTextValue("Mods.CalamityFandom.Items.Motherbrain.Souvenir")));
        }
    }

    public class MotherbrainDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.QueenBee;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var tamed = new LeadingConditionRule(new TamedCondition());
            tamed.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Motherbrain>()));
            npcLoot.Add(tamed);
        }
    }

    public class MotherbrainPlayer : ModPlayer
    {
        /// <summary>Commandes du joueur, détournées vers l'abeille pendant le pilotage (client du joueur).</summary>
        public bool Left, Right, Up, Down, Recall;

        public Projectile DroneProjectile
        {
            get
            {
                int type = ModContent.ProjectileType<MotherbrainDrone>();
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.owner == Player.whoAmI && p.type == type)
                        return p;
                return null;
            }
        }

        // Pendant le pilotage, le personnage ne bouge plus et n'utilise rien : ses touches vont à l'abeille
        public override void SetControls()
        {
            if (DroneProjectile == null)
            {
                Recall = false;
                return;
            }
            Left = Player.controlLeft;
            Right = Player.controlRight;
            Up = Player.controlUp || Player.controlJump;
            Down = Player.controlDown;
            Recall = Player.controlUseTile && Player.releaseUseTile;
            Player.controlLeft = Player.controlRight = Player.controlUp = Player.controlDown = Player.controlJump = false;
            Player.controlUseItem = Player.controlUseTile = Player.controlHook = Player.controlMount = Player.controlThrow = false;
        }

        // La caméra suit l'abeille
        public override void ModifyScreenPosition()
        {
            Projectile drone = DroneProjectile;
            if (drone != null)
                Main.screenPosition = drone.Center - new Vector2(Main.screenWidth, Main.screenHeight) / 2f;
        }
    }

    /// <summary>L'abeille pilotée : vole librement (inertie), se cogne aux blocs, éclaire un peu, ne touche personne.</summary>
    public class MotherbrainDrone : ModProjectile
    {
        /// <summary>[choix 10/12] Accélération par tick, vitesse max, freinage sans touche.</summary>
        public const float Accel = 0.45f, MaxSpeed = 11f, Drag = 0.94f;
        /// <summary>[validé 10/12] Taille : un peu moins de 2 blocs (32 px) de haut et de long. Dessin de 30 px, collision de
        /// 28 px (passe dans un tunnel de 2 blocs).</summary>
        public const int DrawSize = 30, HitboxSize = 28;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.GiantBee;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = HitboxSize;
            Projectile.friendly = Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            if (Projectile.owner == Main.myPlayer)
            {
                var input = owner.GetModPlayer<MotherbrainPlayer>();
                if (input.Recall)
                {
                    input.Recall = false;
                    Projectile.Kill();
                    return;
                }
                var dir = new Vector2((input.Right ? 1 : 0) - (input.Left ? 1 : 0), (input.Down ? 1 : 0) - (input.Up ? 1 : 0));
                if (dir != Vector2.Zero)
                {
                    Projectile.velocity += Vector2.Normalize(dir) * Accel;
                    if (Projectile.velocity.Length() > MaxSpeed)
                        Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
                }
                else
                    Projectile.velocity *= Drag;
                if (Main.GameUpdateCount % 6 == 0)
                    Projectile.netUpdate = true;
            }
            // Le serveur envoie au pilote le terrain autour de l'abeille (sinon il ne le reçoit qu'autour du personnage)
            if (Main.netMode == NetmodeID.Server)
                Terraria.RemoteClient.CheckSection(Projectile.owner, Projectile.Center);

            // Lumière de miel, battements d'ailes (le flottement n'est que dessiné : il ne déplace pas la collision)
            Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.25f);
            if (Math.Abs(Projectile.velocity.X) > 0.2f)
                Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.rotation = Projectile.velocity.X * 0.04f;
        }

        // Se cogne aux blocs sans disparaître
        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        // Dessin centré sur la collision, à la taille voulue (le dessin par défaut à ×1,6 débordait dans les sols et
        // plafonds plats : retour du 10/12)
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int frameHeight = tex.Height / Main.projFrames[Type];
            var frame = new Rectangle(0, frameHeight * Projectile.frame, tex.Width, frameHeight);
            float scale = DrawSize / (float)Math.Max(tex.Width, frameHeight);
            float bob = (float)Math.Sin(Main.GameUpdateCount * 0.15f) * 1.5f;
            Main.EntitySpriteDraw(tex, Projectile.Center + new Vector2(0f, bob) - Main.screenPosition, frame,
                Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2f, scale,
                Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item97 with { Pitch = -0.3f }, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Bee);
        }
    }
}
