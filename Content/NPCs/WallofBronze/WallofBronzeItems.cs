using System;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Rarities;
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

// Lot BH (29/11) : objets de The Wall of Bronze (The WOBbler, Large Father, Heavy Metal Trash Can) et l'Ancient Console.

namespace CalamityFandom.Content.Items.Tools
{
    /// <summary>
    /// Wiki : The WOBbler.txt — hamaxe (The Wall of Bronze) ; clic droit : lance un petit glacier qui tombe, glisse au sol,
    /// rebondit sur les murs et disparaît au bout de 6 s (Frozen 5 s). [choix] « toolspeed 40 » contredit le reste : cadence
    /// 4 ; hache 200 % et marteau 200 (absents). Frozen des ennemis = Exo Freeze du mod (gel des PNJ).
    /// </summary>
    public class TheWOBbler : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 550;
            Item.DamageType = DamageClass.Melee;
            Item.axe = 200 / 5;
            Item.hammer = 200;
            Item.useAnimation = 8;
            Item.useTime = 4;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.knockBack = 20f;
            Item.UseSound = SoundID.Item1;
            Item.width = 42;
            Item.height = 40;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(silver: 30, copper: 24);
            Item.shootSpeed = 10f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.axe = Item.hammer = 0;
                Item.shoot = ModContent.ProjectileType<Projectiles.WikiBG.WOBGlacier>();
                Item.useAnimation = Item.useTime = 30;
                return player.ownedProjectileCounts[Item.shoot] < 3;
            }
            Item.axe = 200 / 5;
            Item.hammer = 200;
            Item.shoot = ProjectileID.None;
            Item.useAnimation = 8;
            Item.useTime = 4;
            return true;
        }
    }

    /// <summary>
    /// Wiki : Large Father.txt — foreuse (The Wall of Bronze), deuxième pioche la plus rapide ; clic droit : un grand coup
    /// en arc qui frappe fort et creuse une large zone devant le joueur. [choix] Pioche 250 %, cadence 2 (la Crystyl
    /// Crusher, la plus rapide, est à 1) ; zone de 7×7 blocs devant le joueur ; coup lent (30 images).
    /// </summary>
    public class LargeFather : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 465;
            Item.DamageType = DamageClass.Melee;
            Item.pick = 250;
            Item.useAnimation = 15;
            Item.useTime = 2;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 18f;
            Item.UseSound = SoundID.Item23;
            Item.width = 62;
            Item.height = 36;
            Item.tileBoost = 2;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(silver: 30, copper: 24);
            Item.shoot = ModContent.ProjectileType<Projectiles.WikiBG.LargeFatherDrill>();
            Item.shootSpeed = 40f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.useStyle = ItemUseStyleID.Swing;
                Item.channel = false;
                Item.noMelee = false;
                Item.noUseGraphic = false;
                Item.useAnimation = Item.useTime = 30;
                Item.shoot = ProjectileID.None;
                Item.pick = 0;
                Item.UseSound = SoundID.Item1;
            }
            else
            {
                Item.useStyle = ItemUseStyleID.Shoot;
                Item.channel = true;
                Item.noMelee = true;
                Item.noUseGraphic = true;
                Item.useAnimation = 15;
                Item.useTime = 2;
                Item.shoot = ModContent.ProjectileType<Projectiles.WikiBG.LargeFatherDrill>();
                Item.pick = 250;
                Item.UseSound = SoundID.Item23;
            }
            return true;
        }

        public override bool? UseItem(Player player)
        {
            if (player.altFunctionUse != 2 || player.whoAmI != Main.myPlayer || player.itemAnimation != player.itemAnimationMax)
                return null;
            // Creuse 7×7 blocs devant le joueur (règles de minage normales, puissance 250)
            Point c = (player.Center + new Vector2(player.direction * 72f, 0f)).ToTileCoordinates();
            for (int x = c.X - 3; x <= c.X + 3; x++)
                for (int y = c.Y - 3; y <= c.Y + 3; y++)
                    if (WorldGen.InWorld(x, y, 2) && Main.tile[x, y].HasTile && !Main.tileContainer[Main.tile[x, y].TileType])
                        player.PickTile(x, y, 250);
            return true;
        }
    }
}

namespace CalamityFandom.Content.Items.Pets
{
    /// <summary>Wiki : Heavy Metal Trash Can.txt — familier : une mini Hitori qui suit le joueur (The Wall of Bronze, Expert).</summary>
    public class HeavyMetalTrashCan : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<Projectiles.Pets.MiniBocchi>();
        protected override int PetBuff => ModContent.BuffType<Buffs.MiniBocchiBuff>();
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 1200;
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class MiniBocchiBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/MiniBocchiBuff";
        protected override int PetType => ModContent.ProjectileType<Projectiles.Pets.MiniBocchi>();
    }
}

namespace CalamityFandom.Content.Projectiles.Pets
{
    /// <summary>Mini Bocchi : au sol ; trop loin, elle vole pour rattraper le joueur.</summary>
    public class MiniBocchi : WikiPet
    {
        protected override int PetBuff => ModContent.BuffType<Buffs.MiniBocchiBuff>();
        protected override bool Flying => false;
    }
}

namespace CalamityFandom.Content.Projectiles.WikiBG
{
    /// <summary>Glacier de The WOBbler : gravité, glisse, rebondit sur les murs, 6 s ; Frozen 5 s.</summary>
    public class WOBGlacier : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/WallofBronze/WOBGlacier";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 360;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 14f);
            if (Projectile.velocity.Y == 0f)
                Projectile.velocity.X *= 0.995f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = 0f;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Buffs.ExoFreeze>(), 300);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice);
        }
    }

    /// <summary>Foreuse du Large Father (IA de foreuse de Terraria).</summary>
    public class LargeFatherDrill : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Tools/LargeFather";

        public override void SetStaticDefaults() => ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.ownerHitCheck = true;
            Projectile.aiStyle = ProjAIStyleID.Drill;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation - MathHelper.PiOver2 * 0f + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f) - MathHelper.PiOver2,
                tex.Size() / 2f, 1f, Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Placeables
{
    /// <summary>
    /// Wiki : Ancient Console.txt — meuble 3×3 du Brimstone Crag (pioche 300, ni explosifs) : clic droit avec une Bloody Vein en
    /// main pour invoquer The Wall of Bronze ; la veine reste ensuite dans la console, qui l'invoque d'un simple clic droit.
    /// Une nouvelle console se pêche dans le Brimstone Crag après Yharon. [choix] 1 prise sur 20 dans la lave du Crag, Yharon
    /// vaincu ou apprivoisé ; pas de console posée dans les mondes existants (génération du monde pas faite).
    /// </summary>
    public class AncientConsole : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.AncientConsoleTile>());
            Item.width = Item.height = 48;
            Item.useTime = Item.useAnimation = 14;
            Item.rare = ItemRarityID.Cyan;
            Item.value = 0;
        }
    }

    public class AncientConsoleFishing : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!attempt.inLava || !Player.Calamity().ZoneCalamity || attempt.crate || !Main.rand.NextBool(20))
                return;
            if (CalamityMod.DownedBossSystem.downedYharon || TamingSystem.Tamed.Contains("Jungle Dragon, Yharon"))
                itemDrop = ModContent.ItemType<AncientConsole>();
        }
    }
}

namespace CalamityFandom.Content.Tiles
{
    /// <summary>Ancient Console posée : style 0 vide, style 1 avec la Bloody Vein.</summary>
    public class AncientConsoleTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileSpelunker[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(128, 128, 158), Language.GetText("Mods.CalamityFandom.Items.AncientConsole.DisplayName"));
            DustType = DustID.Iron;
            HitSound = SoundID.Tink;
            MinPick = 300;
        }

        public override bool CanExplode(int i, int j) => false;

        public override bool CanDrop(int i, int j) => true;

        private static Point Origin(int i, int j)
        {
            Tile t = Main.tile[i, j];
            return new Point(i - (t.TileFrameX % 54) / 18, j - t.TileFrameY / 18);
        }

        private static bool Loaded(int i, int j) => Main.tile[i, j].TileFrameX >= 54;

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = Loaded(i, j) ? ModContent.ItemType<Items.Placeables.AncientConsole>() : ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>();
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int type = ModContent.NPCType<NPCs.WallofBronze.TheWallofBronze>();
            if (NPC.AnyNPCs(type))
                return false;
            Point o = Origin(i, j);
            if (!Loaded(i, j))
            {
                if (player.HeldItem.type != ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>())
                    return false;
                if (--player.HeldItem.stack <= 0)
                    player.HeldItem.TurnToAir();
                for (int x = 0; x < 3; x++)
                    for (int y = 0; y < 3; y++)
                        Main.tile[o.X + x, o.Y + y].TileFrameX += 54;
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendTileSquare(-1, o.X, o.Y, 3, 3);
            }
            SoundEngine.PlaySound(SoundID.Item113, new Vector2(i * 16, j * 16));
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            // La veine retombe quand on casse une console chargée
            if (frameX >= 54)
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 48, 48, ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>());
        }
    }

    public class WallofBronzeChecks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                foreach (string name in new[] { "Large Father", "A M S", "The WOBbler", "Omega Healing Potion" })
                    t.Expect(Common.WikiData.WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<NPCs.WallofBronze.TheWallofBronze>() && a.what.Contains(name)),
                        $"butin du wiki : {name} (The Wall of Bronze)");
                t.Expect(TamingSystem.Get(NPCs.WallofBronze.TheWallofBronze.TamingKey) != null, "The Wall of Bronze apprivoisable");
                t.Expect(Common.WikiData.WikiRecipes.ResolveItem("Abandoned Bronze Plating") > 0, "Abandoned Bronze Plating (pioche sur le mur)");
            });
        }
    }
}
