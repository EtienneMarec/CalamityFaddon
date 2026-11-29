using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Rarities;
using CalamityMod.TileEntities;
using CalamityMod.Tiles.DraedonSummoner;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

// Lot BJ (29/11) : outils du wiki. Sources pas encore dans le jeu (TODO avec elles) : Exodygen (Gem of Exodygen), la
// Plaguebringer Goliath « Mucormycotic » (Psy Rod), Stiriatic Ore (que l'Abysscent Pickaxe sert à miner).

namespace CalamityFandom.Content.Items.Tools
{
    /// <summary>
    /// Wiki : Gem of Exodygen.txt — rend 50 PV et 50 mana à chaque utilisation, sans être consommée ni recharge ; pas
    /// utilisable par les soins rapides. [choix] use 20 (absent de l'infobox).
    /// </summary>
    public class GemofExodygen : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 35;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = 0;
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            player.Heal(50);
            int mana = Math.Min(50, player.statManaMax2 - player.statMana);
            player.statMana += mana;
            player.ManaEffect(50);
            return true;
        }
    }

    /// <summary>
    /// Wiki : Psy Rod.txt — téléporte au curseur comme la Rod of Discord (Chaos State 5 s) et fait jaillir un grand cercle de
    /// champignons lumineux qui infligent 2 % de la vie de l'ennemi touché. [choix] 16 champignons ; 2 % de la vie max,
    /// au plus 1000 contre les boss ; pas d'utilisation sous Chaos State.
    /// </summary>
    public class PsyRod : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 48;
            Item.useTime = Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item8;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 8);
        }

        public override bool CanUseItem(Player player)
        {
            if (player.HasBuff(BuffID.ChaosState))
                return false;
            Vector2 pos = Main.MouseWorld - new Vector2(player.width / 2f, player.height);
            return !Collision.SolidCollision(pos, player.width, player.height);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer || player.itemAnimation != player.itemAnimationMax)
                return null;
            Vector2 pos = Main.MouseWorld - new Vector2(player.width / 2f, player.height);
            player.Teleport(pos, TeleportationStyleID.RodOfDiscord);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, player.whoAmI, pos.X, pos.Y, TeleportationStyleID.RodOfDiscord);
            player.AddBuff(BuffID.ChaosState, 300);
            for (int i = 0; i < 16; i++)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, (i / 16f * MathHelper.TwoPi).ToRotationVector2() * 9f,
                    ModContent.ProjectileType<Projectiles.WikiBJ.PsyMushroom>(), 1, 0f, player.whoAmI);
            return true;
        }
    }

    /// <summary>
    /// Wiki : Abysscent Pickaxe.txt — pioche 325 % (de quoi miner la Stiriatic Ore), +5 de portée. Rareté « C2 » → 0.
    /// </summary>
    public class AbysscentPickaxe : WikiTool
    {
        protected override int Pick => 325;
        protected override int Damage => 132;
        protected override int Use => 8;
        protected override int ToolSpeed => 4;
        protected override float Knockback => 6.5f;
        protected override int Rare => ItemRarityID.White;
        protected override int Sell => 500000;
        protected override int TileBoost => 5;
    }

    /// <summary>
    /// Wiki : Ripper Shark.txt — pioche rare de pré-Hardmode, pêchée dans la couche la plus basse de l'Abyss ; Crush Depth
    /// 9 s (50 %). [choix] Puissance 59 (« relativement faible », comme la Reaver Shark) ; 1 prise sur 50 dans la couche 4.
    /// </summary>
    public class RipperShark : WikiTool
    {
        protected override int Pick => 59;
        protected override int Damage => 105;
        protected override int Use => 17;
        protected override int ToolSpeed => 12;
        protected override float Knockback => 10f;
        protected override int Rare => ModContent.RarityType<PureGreen>();
        protected override int Sell => 80000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.crit = 26;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.CrushDepth>(), 540);
        }
    }

    /// <summary>
    /// Wiki : The Codseeker.txt — canne à pêche (puissance 95) dont le bouchon est un cadavre de Yharim ; pêche dans la lave ;
    /// la ligne ne casse pas, mais à chaque lancer (1 sur 222) elle redevient une Wood Fishing Pole avec un cri.
    /// </summary>
    public class TheCodseeker : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.CanFishInLava[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.WoodFishingPole);
            Item.fishingPole = 95;
            Item.useTime = Item.useAnimation = 7;
            Item.width = 38;
            Item.height = 57;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 90);
            Item.shoot = ModContent.ProjectileType<Projectiles.WikiBJ.CodseekerBobber>();
            Item.shootSpeed = 15f;
        }

        public override void HoldItem(Player player) => player.accFishingLine = true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Main.rand.NextBool(222))
            {
                SoundEngine.PlaySound(SoundID.ScaryScream, player.Center);
                Item.ChangeItemType(ItemID.WoodFishingPole);
                return false;
            }
            return true;
        }

        public override void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
        {
            lineOriginOffset = new Vector2(30f, -26f);
            lineColor = new Color(230, 200, 90);
        }
    }

    /// <summary>
    /// Wiki : Romulus.txt — canne à pêche (puissance 20, Plaguebringer Goliath) : posé, il quitte l'inventaire, s'assoit et
    /// pêche seul, sans appât, dans l'eau la plus proche ; clic gauche : on le reprend ; clic droit : on retire ses poissons ;
    /// 500 dégâts au total et il meurt. [choix] Eau cherchée à moins de 25 blocs ; une prise toutes les 15 s ; 99 au plus ;
    /// poissons communs selon la profondeur de l'eau ; on récupère aussi ses poissons en le reprenant.
    /// </summary>
    public class Romulus : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 59;
            Item.height = 48;
            Item.useTime = Item.useAnimation = 7;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.maxStack = 1;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(copper: 40);
            Item.shoot = ModContent.ProjectileType<Projectiles.WikiBJ.RomulusFisher>();
            Item.shootSpeed = 6f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Wiki : Honey Cooling Cell.txt — se pose sur The Codebreaker ; des abeilles, guêpes et abeilles de la peste amies
    /// (10, 20 et 35 de dégâts fixes) apparaissent près de lui quand des ennemis sont proches : une toutes les 20 images par
    /// ennemi présent. [choix] Ennemis à moins de 50 blocs, 30 abeilles au plus ; la cellule est perdue si on casse la
    /// machine.
    /// </summary>
    public class HoneyCoolingCell : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 42;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 20);
        }

        public override bool? UseItem(Player player) => true;

        public override bool ConsumeItem(Player player)
        {
            Point p = Main.MouseWorld.ToTileCoordinates();
            Tile tile = CalamityUtils.ParanoidTileRetrieval(p.X, p.Y);
            float range = ((Player.tileRangeX + Player.tileRangeY) / 2f + player.blockRange) * 16f;
            if (player.whoAmI != Main.myPlayer || !player.WithinRange(Main.MouseWorld, range) || !tile.HasTile || tile.TileType != ModContent.TileType<CodebreakerTile>())
                return false;
            var te = CalamityUtils.FindTileEntity<TECodebreaker>(p.X, p.Y, CodebreakerTile.Width, CodebreakerTile.Height, CodebreakerTile.SheetSquare);
            if (te == null || HoneyCellSystem.Cells.Contains(te.Position))
                return false;
            HoneyCellSystem.Add(te.Position);
            SoundEngine.PlaySound(SoundID.Item37, player.Center);
            return true;
        }
    }

    public class HoneyCellSystem : ModSystem
    {
        public static readonly HashSet<Point16> Cells = new();
        private static int timer;

        public static void Add(Point16 pos)
        {
            Cells.Add(pos);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
                packet.Write((byte)CalamityFandom.ExtraPacket.HoneyCell);
                packet.Write(pos.X);
                packet.Write(pos.Y);
                packet.Send();
            }
        }

        public static void Receive(BinaryReader reader) => Cells.Add(new Point16(reader.ReadInt16(), reader.ReadInt16()));

        public override void ClearWorld() => Cells.Clear();

        public override void SaveWorldData(TagCompound tag) => tag["honeyCells"] = Cells.Select(c => new Vector2(c.X, c.Y)).ToList();

        public override void LoadWorldData(TagCompound tag)
        {
            Cells.Clear();
            foreach (Vector2 v in tag.GetList<Vector2>("honeyCells"))
                Cells.Add(new Point16((int)v.X, (int)v.Y));
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Cells.Count == 0 || ++timer < 20)
                return;
            timer = 0;
            Cells.RemoveWhere(c => !Main.tile[c.X, c.Y].HasTile || Main.tile[c.X, c.Y].TileType != ModContent.TileType<CodebreakerTile>());
            int bee = ProjectileID.Bee, wasp = ProjectileID.Wasp;
            int plague = ModContent.TryFind<ModProjectile>("CalamityMod", "PlagueBeeSmall", out var pb) ? pb.Type : ProjectileID.GiantBee;
            int alive = Main.projectile.Count(p => p.active && p.owner == Main.myPlayer && (p.type == bee || p.type == wasp || p.type == plague) && p.ai[2] == 7f);
            foreach (Point16 c in Cells)
            {
                Vector2 center = new Vector2(c.X * 16 + 40, c.Y * 16 + 64);
                int enemies = Main.npc.Count(n => n.CanBeChasedBy() && n.Distance(center) < 800f);
                for (int i = 0; i < enemies && alive < 30; i++, alive++)
                {
                    int r = Main.rand.Next(3);
                    int type = r == 0 ? bee : r == 1 ? wasp : plague;
                    int p = Projectile.NewProjectile(new EntitySource_WorldEvent(), center, Main.rand.NextVector2Circular(4f, 4f), type, r == 0 ? 10 : r == 1 ? 20 : 35, 0f, Main.myPlayer, 0f, 0f, 7f);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].DamageType = DamageClass.Default;
                }
            }
        }
    }

    public class WikiTools1129Fishing : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!attempt.inLava && !attempt.inHoney && !attempt.crate && Player.Calamity().ZoneAbyssLayer4 && Main.rand.NextBool(50))
                itemDrop = ModContent.ItemType<RipperShark>();
        }

        /// <summary>Romulus : clic gauche pour le reprendre, clic droit pour retirer ses poissons (joueur local, sur lui).</summary>
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.mapFullscreen)
                return;
            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.owner != Player.whoAmI || p.ModProjectile is not Projectiles.WikiBJ.RomulusFisher rom || !p.Hitbox.Contains(Main.MouseWorld.ToPoint()))
                    continue;
                Player.mouseInterface = true;
                if (Main.mouseRight && Main.mouseRightRelease)
                    rom.Withdraw(Player);
                else if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    rom.Withdraw(Player);
                    Player.QuickSpawnItem(Player.GetSource_FromThis(), ModContent.ItemType<Romulus>());
                    p.Kill();
                }
                break;
            }
        }
    }
}

namespace CalamityFandom.Content.Projectiles.WikiBJ
{
    /// <summary>Champignon de la Psy Rod : 2 % de la vie max de l'ennemi (1000 au plus contre un boss), sans défense.</summary>
    public class PsyMushroom : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.GlowingMushroom;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.1f, 0.3f, 0.8f);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            float pct = target.lifeMax * 0.02f;
            if (target.boss)
                pct = Math.Min(pct, 1000f);
            modifiers.SourceDamage.Base += pct;
            modifiers.DefenseEffectiveness *= 0f;
        }
    }

    public class CodseekerBobber : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.BobberWooden);
            AIType = ProjectileID.BobberWooden;
        }
    }

    /// <summary>Romulus posé : tombe, s'assoit, pêche dans l'eau proche ; meurt après 500 dégâts d'ennemis.</summary>
    public class RomulusFisher : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Tools/Romulus";

        private readonly List<int> catches = new();
        private int hurt, hurtCooldown;

        private static readonly int[] Shallow = { ItemID.Bass, ItemID.Trout, ItemID.Salmon, ItemID.AtlanticCod, ItemID.Tuna, ItemID.RedSnapper, ItemID.Flounder, ItemID.Shrimp };
        private static readonly int[] Deep = { ItemID.ArmoredCavefish, ItemID.SpecularFish, ItemID.Stinkfish, ItemID.Bass, ItemID.NeonTetra, ItemID.Damselfish };

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 34;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.scale = 0.6f;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.velocity.X *= 0.9f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 10f);
            if (hurtCooldown > 0)
                hurtCooldown--;
            else
                foreach (NPC n in Main.ActiveNPCs)
                    if (!n.friendly && n.damage > 0 && n.Hitbox.Intersects(Projectile.Hitbox))
                    {
                        hurt += n.damage;
                        hurtCooldown = 30;
                        CombatText.NewText(Projectile.Hitbox, Color.OrangeRed, n.damage);
                        if (hurt >= 500)
                        {
                            Withdraw(owner);
                            SoundEngine.PlaySound(SoundID.NPCDeath1, Projectile.Center);
                            Projectile.Kill();
                        }
                        break;
                    }
            if (Projectile.owner != Main.myPlayer || ++Projectile.ai[0] < 900 || catches.Count >= 99)
                return;
            Projectile.ai[0] = 0f;
            Point water = FindWater();
            if (water == Point.Zero)
                return;
            int[] pool = water.Y > Main.worldSurface ? Deep : Shallow;
            catches.Add(Main.rand.NextBool(20) ? ItemID.WoodenCrate : Main.rand.Next(pool));
            Dust.NewDust(water.ToWorldCoordinates() - new Vector2(8f), 16, 16, DustID.Water);
        }

        private Point FindWater()
        {
            Point c = Projectile.Center.ToTileCoordinates();
            Point best = Point.Zero;
            float bestDist = float.MaxValue;
            for (int x = c.X - 25; x <= c.X + 25; x++)
                for (int y = c.Y - 10; y <= c.Y + 25; y++)
                {
                    if (!WorldGen.InWorld(x, y, 2))
                        continue;
                    Tile t = Main.tile[x, y];
                    if (t.LiquidAmount > 0 && t.LiquidType == LiquidID.Water)
                    {
                        float d = (x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            best = new Point(x, y);
                        }
                    }
                }
            return best;
        }

        public void Withdraw(Player player)
        {
            foreach (var g in catches.GroupBy(i => i))
                player.QuickSpawnItem(player.GetSource_FromThis(), g.Key, g.Count());
            catches.Clear();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Bottom - Main.screenPosition, null, lightColor, 0f, new Vector2(tex.Width / 2f, tex.Height), Projectile.scale, SpriteEffects.None);
            if (catches.Count > 0)
                Utils.DrawBorderString(Main.spriteBatch, catches.Count.ToString(), Projectile.Top - Main.screenPosition - new Vector2(0f, 30f), Color.White, 0.8f, 0.5f, 0.5f);
            return false;
        }
    }

    public class WikiTools1129Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(ModContent.TryFind<ModProjectile>("CalamityMod", "PlagueBeeSmall", out _), "Honey Cooling Cell : abeille de la peste de Calamity (PlagueBeeSmall)");
                t.Expect(ItemID.Sets.CanFishInLava[ModContent.ItemType<Items.Tools.TheCodseeker>()], "The Codseeker pêche dans la lave");
            });
        }
    }
}
