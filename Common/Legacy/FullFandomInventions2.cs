using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.Pets;
using CalamityMod.Items.Fishing.BrimstoneCragCatches;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Pets;
using CalamityMod.Items.Placeables.Furniture;
using CalamityMod.Items.Tools;
using CalamityMod.NPCs.PrimordialWyrm;
using CalamityMod.Projectiles.Pets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Items whose use the wiki invented (docs/DIFF_FANDOM.md), third part; Full Fandom only.
    /// - Wiki: Disgusting Meat.txt — crafting material of the Tainted Potions (removes the permanent upgrades in Calamity).
    /// - Wiki: Wulfrum Lure.txt — fishing pole charged by an orb (furniture that attracts Wulfrum enemies in Calamity).
    /// - Wiki: Wulfrum Treasure Pinger.txt — furniture that marks the chests (ore detector in Calamity).
    /// - Wiki: Chaotic Fish.txt — grab bag caught in the lava of the Brimstone Crag (quest fish in Calamity).
    /// - Wiki: Abyss Shell Fossil.txt — its snail attracts the Adult Eidolon Wyrm in the Abyss (SnailHunt below).
    /// </summary>
    public class FullFandomInventions2 : GlobalItem
    {
        private static int Meat => ModContent.ItemType<DisgustingMeat>();
        private static int Lure => ModContent.ItemType<WulfrumLureItem>();
        private static int Pinger => ModContent.ItemType<WulfrumTreasurePinger>();
        private static int Fish => ModContent.ItemType<Havocfish>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && entity.ModItem != null &&
            (entity.type == Meat || entity.type == Lure || entity.type == Pinger || entity.type == Fish);

        public override void SetDefaults(Item item)
        {
            if (item.type == Meat)
                MakeMaterial(item, ItemRarityID.Blue, Item.sellPrice(copper: 32));
            else if (item.type == Fish)
            {
                MakeMaterial(item, ItemRarityID.Green, Item.sellPrice(silver: 10));
                item.questItem = false;
                item.uniqueStack = false;
            }
            else if (item.type == Pinger)
            {
                item.DefaultToPlaceableTile(ModContent.TileType<TreasurePingerTile>());
                item.holdStyle = 0;
                item.noMelee = false;
                item.rare = ItemRarityID.Blue;
                item.value = 0;
            }
            else
            {
                item.createTile = -1;
                item.consumable = false;
                item.maxStack = 1;
                item.autoReuse = false;
                item.useTurn = false;
                item.useStyle = ItemUseStyleID.Swing;
                item.useTime = item.useAnimation = 7;
                item.UseSound = SoundID.Item1;
                item.fishingPole = WolfRamPlayer.Power;
                item.shoot = ModContent.ProjectileType<WolfRamBobber>();
                item.shootSpeed = 12f;
                item.rare = ItemRarityID.Orange;
                item.value = Item.sellPrice(silver: 78);
            }
        }

        private static void MakeMaterial(Item item, int rarity, int value)
        {
            item.useStyle = ItemUseStyleID.None;
            item.useTime = item.useAnimation = 0;
            item.UseSound = null;
            item.consumable = false;
            item.buffType = item.buffTime = 0;
            item.maxStack = Item.CommonMaxStack;
            item.rare = rarity;
            item.value = value;
        }

        public override bool CanRightClick(Item item) => item.type == Fish;

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == Fish)
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<EssenceofHavoc>(), 1, 5, 10));
        }

        public override bool AltFunctionUse(Item item, Player player) => item.type == Lure;

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type != Lure || player.altFunctionUse != 2)
                return item.type != Meat;
            if (player.whoAmI == Main.myPlayer)
                player.GetModPlayer<WolfRamPlayer>().Charge();
            return false;
        }

        public override void HoldItem(Item item, Player player)
        {
            if (item.type == Lure)
                item.fishingPole = player.GetModPlayer<WolfRamPlayer>().Charged ? WolfRamPlayer.ChargedPower : WolfRamPlayer.Power;
        }

        private delegate bool orig_QuestCondition(Havocfish self);
        private delegate void orig_Style(WulfrumTreasurePinger self, Player player, Rectangle frame);
        private delegate void orig_Frame(WulfrumTreasurePinger self, Player player);
        private delegate bool? orig_Use(WulfrumTreasurePinger self, Player player);

        public override void Load()
        {
            // The fish is no longer asked by the Angler: Calamity only gives it as his quest fish
            MonoModHooks.Add(typeof(Havocfish).GetProperty(nameof(Havocfish.QuestCondition)).GetGetMethod(),
                (orig_QuestCondition orig, Havocfish self) => !FandomMode.IsFull && orig(self));
            // The furniture is placed like any other: no scan, no detector held in both hands
            Type pinger = typeof(WulfrumTreasurePinger);
            MonoModHooks.Add(pinger.GetMethod(nameof(WulfrumTreasurePinger.UseItem)),
                (orig_Use orig, WulfrumTreasurePinger self, Player player) => FandomMode.IsFull ? null : orig(self, player));
            foreach (string name in new[] { nameof(WulfrumTreasurePinger.HoldStyle), nameof(WulfrumTreasurePinger.UseStyle) })
                MonoModHooks.Add(pinger.GetMethod(name), (orig_Style orig, WulfrumTreasurePinger self, Player player, Rectangle frame) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, frame);
                });
            foreach (string name in new[] { nameof(WulfrumTreasurePinger.HoldItemFrame), nameof(WulfrumTreasurePinger.UseItemFrame) })
                MonoModHooks.Add(pinger.GetMethod(name), (orig_Frame orig, WulfrumTreasurePinger self, Player player) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player);
                });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            Item meat = new(Meat), lure = new(Lure), pinger = new(Pinger), fish = new(Fish);
            test.Expect((meat.useStyle == ItemUseStyleID.None && meat.maxStack == 9999 && meat.value == 160) == full, "Disgusting Meat: material in Full Fandom only");
            test.Expect((lure.fishingPole == 30 && lure.createTile == -1 && lure.maxStack == 1) == full, $"Wulfrum Lure: fishing pole in Full Fandom only (power {lure.fishingPole})");
            test.Expect((pinger.createTile == ModContent.TileType<TreasurePingerTile>() && pinger.consumable) == full, "Wulfrum Treasure Pinger: furniture in Full Fandom only");
            bool opens = ItemLoader.CanRightClick(fish) && Main.ItemDropsDB.GetRulesForItemID(Fish).Count > 0;
            test.Expect((opens && !fish.questItem && fish.maxStack == 9999) == full, "Chaotic Fish: grab bag in Full Fandom only");
            bool hard = Main.hardMode;
            Main.hardMode = true;
            test.Expect(((Havocfish)fish.ModItem).QuestCondition != full, "Chaotic Fish: asked by the Angler outside Full Fandom only");
            Main.hardMode = hard;
        }
    }

    /// <summary>
    /// Wulfrum Lure of the wiki: 30 fishing power, 70 once charged; the charge lasts 5 casts.
    /// The page names a Blood Orb, then an Energy Orb: [choix] both charge the pole, only the Energy Orb gives the pulses.
    /// </summary>
    public class WolfRamPlayer : ModPlayer
    {
        public const int Power = 30, ChargedPower = 70, Casts = 5;

        private int casts;
        private bool energy;

        public bool Charged => casts > 0;

        public bool Pulses => casts > 0 && energy;

        public void Charge()
        {
            if (Charged)
                return;
            energy = Player.ConsumeItem(AcrobaticsPlayer.Orb);
            if (!energy && !Player.ConsumeItem(ModContent.ItemType<BloodOrb>()))
                return;
            casts = Casts;
            SoundEngine.PlaySound(WulfrumTreasurePinger.RechargeBeepSound, Player.Center);
        }

        public void OnReeled()
        {
            if (casts > 0 && --casts == 0)
                SoundEngine.PlaySound(WulfrumTreasurePinger.ScanBeepBreakSound with { Volume = 0.5f }, Player.Center);
        }

        /// <summary>Chaotic Fish.txt: 8% in the lava of the Brimstone Crag, in Hardmode.</summary>
        public static bool CatchesChaoticFish(Player player) =>
            FandomMode.IsFull && Main.hardMode && player.Calamity().ZoneCalamity && Main.rand.Next(100) < 8;

        public override void SaveData(TagCompound tag)
        {
            if (casts > 0)
                tag["casts"] = energy ? casts : -casts;
        }

        public override void LoadData(TagCompound tag)
        {
            int saved = tag.GetInt("casts");
            casts = Math.Abs(saved);
            energy = saved > 0;
        }
    }

    /// <summary>
    /// Bobber of the Wulfrum Lure. [choix] In the water, a charged one releases a pulse every second: 20 damage, 10 blocks around.
    /// </summary>
    public class WolfRamBobber : ModProjectile
    {
        public override LocalizedText DisplayName => Language.GetText("Mods.CalamityMod.Items.Placeables.WulfrumLureItem.DisplayName");

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.BobberWooden);
            Projectile.width = Projectile.height = 14;
        }

        public override void PostAI()
        {
            if (Projectile.owner != Main.myPlayer || !Projectile.wet || ++Projectile.localAI[2] < 60f)
                return;
            Projectile.localAI[2] = 0f;
            if (Main.player[Projectile.owner].GetModPlayer<WolfRamPlayer>().Pulses)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<WolfRamPulse>(), 20, 0f, Projectile.owner);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Main.player[Projectile.owner].GetModPlayer<WolfRamPlayer>().OnReeled();
        }
    }

    public class WolfRamPulse : ModProjectile
    {
        private const int Radius = 160, Time = 20;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        public override LocalizedText DisplayName => Language.GetText("Mods.CalamityMod.Items.Placeables.WulfrumLureItem.DisplayName");

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2 * Radius;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Time;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private float Reach => Radius * (1f - Projectile.timeLeft / (float)Time);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            CalamityUtils.CircularHitboxCollision(Projectile.Center, Reach, targetHitbox);

        public override bool PreDraw(ref Color lightColor)
        {
            TreasurePing.DrawRing(Projectile.Center, Reach, Color.GreenYellow * (Projectile.timeLeft / (float)Time));
            return false;
        }
    }

    /// <summary>
    /// Wiki: Wulfrum Treasure Pinger.txt — right click with an Energy Orb: radio waves every 5 seconds for 30 seconds, which
    /// mark the chests they reach. The sprite is 36 × 38: it is drawn whole over the 2 × 2 tiles.
    /// </summary>
    public class TreasurePingerTile : ModTile
    {
        public override string Texture => "CalamityFandom/Common/Legacy/TreasurePingerTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(194, 255, 67), CalamityUtils.GetItemName<WulfrumTreasurePinger>());
            RegisterItemDrop(ModContent.ItemType<WulfrumTreasurePinger>());
            DustType = DustID.Tungsten;
        }

        private static Vector2 Antenna(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            return new Vector2((i - tile.TileFrameX / 18 + 1) * 16f, (j - tile.TileFrameY / 18) * 16f);
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = AcrobaticsPlayer.Orb;
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            Vector2 position = Antenna(i, j);
            int type = ModContent.ProjectileType<TreasurePing>();
            // Still powered
            if (Main.projectile.Any(p => p.active && p.type == type && p.DistanceSQ(position) < 16f) || !player.ConsumeItem(AcrobaticsPlayer.Orb))
                return true;
            Projectile.NewProjectile(new EntitySource_TileInteraction(player, i, j), position, Vector2.Zero, type, 0, 0f, player.whoAmI);
            return true;
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 18 || tile.TileFrameY != 18)
                return false;
            Texture2D texture = ModContent.Request<Texture2D>("CalamityFandom/Common/Legacy/TreasurePingerTile_Full").Value;
            Vector2 offset = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            // Bottom of the sprite on the ground, centered
            Vector2 at = new Vector2(i * 16 - texture.Width / 2, (j + 1) * 16 + 2 - texture.Height) - Main.screenPosition.Floor() + offset;
            spriteBatch.Draw(texture, at, Lighting.GetColor(i, j));
            return false;
        }
    }

    /// <summary>
    /// Signal of the Wulfrum Treasure Pinger: a wave every 5 seconds, a mark above each chest it reaches, gone after 30 seconds.
    /// [choix] The wave travels 100 blocks in 5 seconds. Locked chests count.
    /// </summary>
    public class TreasurePing : ModProjectile
    {
        private const int Wave = 300, Range = 100;

        private readonly HashSet<Point> marked = new();
        private readonly List<Point> pending = new();

        public override string Texture => "CalamityFandom/Common/Legacy/PingerSignal";
        public override LocalizedText DisplayName => Language.GetText("Mods.CalamityMod.Items.Tools.WulfrumTreasurePinger.DisplayName");

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = Range * 16 + 800;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 6 * Wave;
        }

        private float Reach => Projectile.ai[0] % Wave * Range * 16f / Wave;

        /// <summary>Top left corners of the chests around a point.</summary>
        public static List<Point> ChestsAround(Vector2 center, int range)
        {
            var found = new List<Point>();
            Point at = center.ToTileCoordinates();
            for (int x = Math.Max(at.X - range, 1); x < Math.Min(at.X + range, Main.maxTilesX - 2); x++)
                for (int y = Math.Max(at.Y - range, 1); y < Math.Min(at.Y + range, Main.maxTilesY - 2); y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && TileID.Sets.BasicChest[tile.TileType] && tile.TileFrameX % 36 == 0 && tile.TileFrameY % 36 == 0)
                        found.Add(new Point(x, y));
                }
            return found;
        }

        public override void AI()
        {
            if (Main.dedServ)
                return;
            if (Projectile.ai[0] % Wave == 0f)
            {
                SoundEngine.PlaySound(WulfrumTreasurePinger.ScanBeepSound, Projectile.Center);
                pending.Clear();
                pending.AddRange(ChestsAround(Projectile.Center, Range));
            }
            Projectile.ai[0]++;
            foreach (Point chest in pending)
                if (Projectile.Distance(chest.ToWorldCoordinates(16f, 16f)) <= Reach)
                    marked.Add(chest);
            Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawRing(Projectile.Center, Reach, Color.GreenYellow * (1f - Reach / (Range * 16f)));
            Texture2D popup = TextureAssets.Projectile[Type].Value;
            float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 4f) * 3f;
            foreach (Point chest in marked)
                if (TileID.Sets.BasicChest[Main.tile[chest].TileType])
                    Main.EntitySpriteDraw(popup, chest.ToWorldCoordinates(16f, -8f + bob) - Main.screenPosition, null, Color.White, 0f, new Vector2(popup.Width / 2f, popup.Height), 1f, SpriteEffects.None);
            return false;
        }

        /// <summary>Circle of small squares, one every 12 pixels.</summary>
        public static void DrawRing(Vector2 center, float radius, Color color)
        {
            int points = Math.Max(8, (int)(radius * MathHelper.TwoPi / 12f));
            for (int k = 0; k < points; k++)
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, center + (MathHelper.TwoPi * k / points).ToRotationVector2() * radius - Main.screenPosition,
                    new Rectangle(0, 0, 4, 4), color with { A = 0 }, 0f, new Vector2(2f), 1f, SpriteEffects.None);
        }
    }

    /// <summary>
    /// Wiki: Abyss Shell Fossil.txt — brought into the Abyss, the snail attracts the Adult Eidolon Wyrm: it charges into the snail
    /// to eat it, without hurting the player, then fights. Full Fandom only.
    /// </summary>
    public class SnailHuntPlayer : ModPlayer
    {
        private int cooldown;

        public override void PostUpdate()
        {
            if (!FandomMode.IsFull || Main.netMode == NetmodeID.MultiplayerClient || Player.dead || cooldown-- > 0)
                return;
            cooldown = 60;
            if (!Player.Calamity().ZoneAbyss || NPC.AnyNPCs(ModContent.NPCType<PrimordialWyrmHead>()) || SnailHunt.FindSnail(Player.whoAmI) is not Projectile snail)
                return;
            // [choix] From 100 blocks away, on a random side
            Vector2 from = snail.Center + new Vector2(1600f * (Main.rand.NextBool() ? 1f : -1f), Main.rand.NextFloat(200f, 600f));
            int wyrm = NPC.NewNPC(Player.GetSource_FromThis(), (int)from.X, (int)from.Y, ModContent.NPCType<PrimordialWyrmHead>(), 1, Target: Player.whoAmI);
            if (wyrm >= Main.maxNPCs)
                return;
            Main.npc[wyrm].GetGlobalNPC<SnailHunt>().Start(Main.npc[wyrm]);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Announcement.HasAwoken", Main.npc[wyrm].TypeName), 175, 75, 255);
            else
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", Main.npc[wyrm].GetTypeNetName()), new Color(175, 75, 255));
        }
    }

    public class SnailHunt : GlobalNPC
    {
        private const float Speed = 32f;

        private int time;

        public override bool InstancePerEntity => true;

        public bool Hunting => time > 0;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<PrimordialWyrmHead>()
            || entity.type == ModContent.NPCType<PrimordialWyrmBody>() || entity.type == ModContent.NPCType<PrimordialWyrmBodyAlt>() || entity.type == ModContent.NPCType<PrimordialWyrmTail>();

        public static Projectile FindSnail(int owner)
        {
            int type = ModContent.ProjectileType<EidolonSnail>();
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.type == type && projectile.owner == owner)
                    return projectile;
            return null;
        }

        /// <summary>[choix] 10 seconds at most, then the wyrm turns to the player.</summary>
        public void Start(NPC head)
        {
            time = 600;
            head.netUpdate = true;
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write((short)time);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => time = binaryReader.ReadInt16();

        public override bool PreAI(NPC npc)
        {
            // The first frame is Calamity's: it creates the body
            if (time <= 0 || npc.type != ModContent.NPCType<PrimordialWyrmHead>() || time-- == 600)
                return true;
            Projectile snail = npc.HasValidTarget ? FindSnail(npc.target) : null;
            if (snail == null)
            {
                time = 0;
                npc.netUpdate = true;
                return true;
            }
            npc.Opacity = Math.Min(npc.Opacity + 0.1f, 1f);
            npc.velocity = Vector2.Lerp(npc.velocity, npc.SafeDirectionTo(snail.Center) * Speed, 0.15f);
            npc.rotation = npc.velocity.ToRotation() + MathHelper.PiOver2;
            npc.direction = npc.spriteDirection = npc.velocity.X > 0f ? 1 : -1;
            // The owner of the pet removes it, the others see it go
            if (npc.Distance(snail.Center) < 90f && snail.owner == Main.myPlayer)
            {
                Main.player[snail.owner].ClearBuff(ModContent.BuffType<EidolonSnailBuff>());
                snail.Kill();
                SoundEngine.PlaySound(SoundID.NPCDeath13, npc.Center);
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(snail.position, snail.width, snail.height, DustID.Blood, npc.velocity.X * 0.3f, npc.velocity.Y * 0.3f);
            }
            return false;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            NPC head = npc.realLife >= 0 ? Main.npc[npc.realLife] : npc;
            return !head.active || !head.TryGetGlobalNPC(out SnailHunt hunt) || !hunt.Hunting;
        }
    }
}
