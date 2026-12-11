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
            !FandomMode.IsFull && player.GetModPlayer<MotherbrainPlayer>().DroneProjectile == null;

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
            if (!FandomMode.IsFull)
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
        /// <summary>[choix 11/12] Mode FPV : vitesse d'inclinaison et retour à plat (rad/tick), inclinaison max (~57°),
        /// gravité, poussée (haut / sans touche = vol stationnaire à plat / bas), freinage de l'air, vitesse max.</summary>
        public const float TiltRate = 0.06f, LevelRate = 0.08f, MaxTilt = 1f, Gravity = 0.25f,
            ThrustUp = 0.55f, ThrustDown = 0.08f, AirDrag = 0.985f, FpvMaxSpeed = 16f;
        /// <summary>[choix 11/12] Mode acro : vitesse de rotation (rad/tick), sans limite ni retour à plat.</summary>
        public const float AcroRate = 0.09f;

        /// <summary>Inclinaison du mode FPV (envoyée avec le projectile pour que les autres la voient).</summary>
        private ref float Tilt => ref Projectile.ai[0];
        /// <summary>Mode de pilotage (envoyé avec le projectile) : 0 simple, 1 FPV (angle), 2 acro.</summary>
        private bool Fpv => Projectile.ai[1] != 0f;
        private bool Acro => Projectile.ai[1] == 2f;
        /// <summary>[choix 10/12] Minage lent : un coup de pioche toutes les 30 ticks sur le bloc qu'elle pousse, avec la
        /// meilleure pioche du joueur (35 au moins, comme la Copper Pickaxe) : la terre cède en ~1,5 s.</summary>
        public const int MineEvery = 30, MinPickPower = 35;
        /// <summary>[choix 10/12] Une porte ouverte par l'abeille se referme quand elle s'en éloigne de 4 blocs.</summary>
        public const float DoorCloseDistance = 4 * 16f;

        private int mineTimer;
        private readonly System.Collections.Generic.List<Point> openedDoors = new();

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
                Projectile.ai[1] = FandomClientConfig.Instance.MotherbrainControls switch
                {
                    FandomClientConfig.DroneControls.FPV => 1f,
                    FandomClientConfig.DroneControls.Acro => 2f,
                    _ => 0f,
                };
                Vector2 dir = Fpv ? FlyFpv(input) : FlySimple(input);
                PushBlocks(owner, dir);
                CloseDoorsBehind();
                if (Main.GameUpdateCount % 6 == 0)
                    Projectile.netUpdate = true;
            }
            // Le serveur envoie au pilote le terrain autour de l'abeille (sinon il ne le reçoit qu'autour du personnage)
            if (Main.netMode == NetmodeID.Server)
                Terraria.RemoteClient.CheckSection(Projectile.owner, Projectile.Center);

            // Lumière de miel, battements d'ailes (le flottement n'est que dessiné : il ne déplace pas la collision)
            Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.25f);
            float facing = Fpv ? (float)Math.Sin(Tilt) : Projectile.velocity.X;
            if (Math.Abs(facing) > (Fpv ? 0.05f : 0.2f))
                Projectile.spriteDirection = Projectile.direction = Math.Sign(facing);
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.rotation = Fpv ? Tilt : Projectile.velocity.X * 0.04f;
        }

        /// <summary>Pilotage simple : les touches poussent l'abeille dans leur direction. Renvoie le sens poussé.</summary>
        private Vector2 FlySimple(MotherbrainPlayer input)
        {
            var dir = new Vector2((input.Right ? 1 : 0) - (input.Left ? 1 : 0), (input.Down ? 1 : 0) - (input.Up ? 1 : 0));
            if (dir != Vector2.Zero)
            {
                Projectile.velocity += Vector2.Normalize(dir) * Accel;
                if (Projectile.velocity.Length() > MaxSpeed)
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
            }
            else
                Projectile.velocity *= Drag;
            return dir;
        }

        /// <summary>Pilotage FPV [validé 11/12, demande de l'utilisateur] : gauche/droite inclinent l'abeille (elle revient à
        /// plat quand on lâche), haut/bas règlent la poussée, qui part du dessus de l'abeille ; la gravité agit. Sans touche,
        /// la poussée tient l'abeille en l'air à plat, et inclinée elle avance en perdant de l'altitude. Acro [validé 11/12] :
        /// gauche/droite la font tourner sans limite ni retour à plat (saltos possibles).</summary>
        private Vector2 FlyFpv(MotherbrainPlayer input)
        {
            int roll = (input.Right ? 1 : 0) - (input.Left ? 1 : 0);
            if (Acro)
                Tilt = MathHelper.WrapAngle(Tilt + roll * AcroRate);
            else if (roll != 0)
                Tilt = MathHelper.Clamp(Tilt + roll * TiltRate, -MaxTilt, MaxTilt);
            else
                Tilt -= Math.Sign(Tilt) * Math.Min(Math.Abs(Tilt), LevelRate);
            float thrust = input.Up ? ThrustUp : input.Down ? ThrustDown : Gravity;
            Projectile.velocity += new Vector2((float)Math.Sin(Tilt), -(float)Math.Cos(Tilt)) * thrust;
            Projectile.velocity.Y += Gravity;
            Projectile.velocity *= AirDrag;
            if (Projectile.velocity.Length() > FpvMaxSpeed)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * FpvMaxSpeed;
            // Sens poussé (minage, portes) : celui de la poussée quand on accélère, sinon vers le bas en descente
            float sin = (float)Math.Sin(Tilt), cos = (float)Math.Cos(Tilt);
            int dy = input.Up ? (cos > 0.2f ? -1 : cos < -0.2f ? 1 : 0) : input.Down ? 1 : 0;
            return new Vector2(Math.Abs(sin) > 0.2f ? Math.Sign(sin) : 0, dy);
        }

        // Se cogne aux blocs sans disparaître
        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        /// <summary>Bloc devant l'abeille dans le sens où on la pousse : porte fermée → ouverte ; bloc solide → miné
        /// lentement. [validé 10/12, demande de l'utilisateur]</summary>
        private void PushBlocks(Player owner, Vector2 dir)
        {
            Point? target = null;
            int doorDir = 0;
            foreach (Point t in FrontTiles(dir))
            {
                Tile tile = Framing.GetTileSafely(t);
                if (!tile.HasTile)
                    continue;
                if (dir.X != 0 && (tile.TileType == TileID.ClosedDoor || TileLoader.OpenDoorID(tile) >= 0))
                {
                    doorDir = Math.Sign(dir.X);
                    if (WorldGen.OpenDoor(t.X, t.Y, doorDir))
                    {
                        openedDoors.Add(t);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 0, t.X, t.Y, doorDir);
                    }
                    return;
                }
                if (target == null && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType] && !tile.IsActuated)
                    target = t;
            }
            if (target == null)
            {
                mineTimer = 0;
                return;
            }
            if (++mineTimer < MineEvery)
                return;
            mineTimer = 0;
            int power = Math.Max(MinPickPower, owner.GetBestPickaxe()?.pick ?? 0);
            owner.PickTile(target.Value.X, target.Value.Y, power);
        }

        /// <summary>Cases juste devant le bord de la collision, dans chaque axe où l'on pousse.</summary>
        private System.Collections.Generic.IEnumerable<Point> FrontTiles(Vector2 dir)
        {
            Vector2 c = Projectile.Center;
            float edge = HitboxSize / 2f + 4f;
            foreach (float side in new[] { -HitboxSize / 2f + 2f, 0f, HitboxSize / 2f - 2f })
            {
                if (dir.X != 0)
                    yield return new Vector2(c.X + Math.Sign(dir.X) * edge, c.Y + side).ToTileCoordinates();
                if (dir.Y != 0)
                    yield return new Vector2(c.X + side, c.Y + Math.Sign(dir.Y) * edge).ToTileCoordinates();
            }
        }

        private void CloseDoorsBehind()
        {
            for (int i = openedDoors.Count - 1; i >= 0; i--)
            {
                Point d = openedDoors[i];
                if (Vector2.Distance(d.ToWorldCoordinates(), Projectile.Center) < DoorCloseDistance)
                    continue;
                if (WorldGen.CloseDoor(d.X, d.Y) && Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 1, d.X, d.Y);
                openedDoors.RemoveAt(i);
            }
        }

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
