using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.NPCs.HiveMind;
using CalamityMod.NPCs.Perforator;
using CalamityMod.NPCs.SulphurousSea;
using CalamityMod.Projectiles.Boss;
using CalamityFandom.Content.Items.Accessories.Lot1130;
using CalamityFandom.Content.Items.Pets.Lot1130;
using CalamityFandom.Content.NPCs.Umbrus;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.World
{
    // Sources that the wiki only describes in a sentence: fishing, bug net, bottles on Ares' plasma, Grimesand.
    // Same in every mode. Choices: docs/decisions.md, "Sources written in prose".

    /// <summary>Wiki: Eternal Pillow.txt (Sulphurous Sea after Providence), Esserfish.txt (Sky Abyss after Umbrus, 60%).</summary>
    public class WikiFishing : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (attempt.inLava || attempt.inHoney || attempt.crate || npcSpawn > 0 || itemDrop == attempt.questFish)
                return;
            if (UmbrusSystem.Downed && Content.Biomes.SkyAbyssSystem.Layer(Player.Center.ToTileCoordinates()) > 0
                && WikiSources.Item("Esserfish") is > 0 and int fish && Main.rand.NextFloat() < 0.6f)
                itemDrop = fish;
            else if (attempt.veryrare && Player.Calamity().ZoneSulphur && DownedBossSystem.downedProvidence && Main.rand.NextBool(4))
                itemDrop = ModContent.ItemType<EternalPillow>();
        }
    }

    /// <summary>Wiki: Disgusting Seawater.txt — a Microbial Cluster caught with a Bug Net.</summary>
    public class MicrobialClusterCatch : GlobalNPC
    {
        public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => npc.type == ModContent.NPCType<MicrobialCluster>();

        public override void SetStaticDefaults() => Main.npcCatchable[ModContent.NPCType<MicrobialCluster>()] = true;

        public override void SetDefaults(NPC npc) => npc.catchItem = ModContent.ItemType<DisgustingSeawater>();
    }

    /// <summary>Wiki: Exoplasm.txt — blocks touched by Ares' plasma fireballs stay charged for a while; a Bottle collects them.</summary>
    public class ExoplasmBlocks : ModSystem
    {
        private const int Lifetime = 60 * 10;

        /// <summary>Charged blocks and the update at which they cool down (local to each client: only the plasma decides).</summary>
        private static readonly Dictionary<Point, uint> Charged = new();

        public override void ClearWorld() => Charged.Clear();

        public static void Touch(Vector2 center, int radius)
        {
            Point tile = center.ToTileCoordinates();
            for (int x = tile.X - radius; x <= tile.X + radius; x++)
                for (int y = tile.Y - radius; y <= tile.Y + radius; y++)
                    if (WorldGen.InWorld(x, y, 10) && WorldGen.SolidOrSlopedTile(x, y))
                        Charged[new Point(x, y)] = Main.GameUpdateCount + Lifetime;
        }

        public static bool Collect(Point tile) => Charged.Remove(tile, out uint end) && end > Main.GameUpdateCount;

        public override void PostUpdateProjectiles()
        {
            if (Charged.Count == 0)
                return;
            List<Point> cold = null;
            foreach (var (tile, end) in Charged)
            {
                if (end <= Main.GameUpdateCount)
                    (cold ??= new()).Add(tile);
                else if (!Main.dedServ && Main.rand.NextBool(40))
                {
                    var dust = Dust.NewDustDirect(tile.ToWorldCoordinates(0f, 0f), 16, 16, DustID.TerraBlade, 0f, -1f, 150, default, 0.9f);
                    dust.noGravity = true;
                }
            }
            if (cold != null)
                foreach (Point tile in cold)
                    Charged.Remove(tile);
        }
    }

    public class ExoplasmFireball : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) =>
            projectile.type == ModContent.ProjectileType<AresPlasmaFireball>();

        public override void PostAI(Projectile projectile) => ExoplasmBlocks.Touch(projectile.Center, 0);

        public override void OnKill(Projectile projectile, int timeLeft) => ExoplasmBlocks.Touch(projectile.Center, 2);
    }

    public class ExoplasmBottle : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type == ItemID.Bottle;

        public override bool CanUseItem(Item item, Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            Point tile = Main.MouseWorld.ToTileCoordinates();
            if (!player.IsInTileInteractionRange(tile.X, tile.Y, TileReachCheckSettings.Simple) || WikiSources.Item("Exoplasm") is not (> 0 and int exoplasm)
                || !ExoplasmBlocks.Collect(tile))
                return true;
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item3, player.Center);
            player.QuickSpawnItem(player.GetSource_ItemUse(item), exoplasm);
            if (--item.stack <= 0)
                item.TurnToAir();
            return false;
        }
    }

    /// <summary>
    /// Wiki: Grimesand.txt — generated on the floating islands by <see cref="WikiOres"/> once a Shadow Orb or a Crimson
    /// Heart is broken. A non-boss enemy that touches it explodes into purple particles (10%: a piece of Fearmonger armor).
    /// </summary>
    public class GrimesandContact : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        private bool exploded;

        /// <summary>Enemies only: no boss, boss part (they are worth nothing), town NPC, critter or target dummy.</summary>
        public static bool Explodes(NPC npc) => npc.active && !npc.friendly && !npc.townNPC && !npc.boss && !npc.dontTakeDamage && !npc.immortal
            && npc.lifeMax > 5 && npc.damage > 0 && npc.catchItem <= 0 && npc.realLife < 0 && npc.value > 0f && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type];

        public override void PostAI(NPC npc)
        {
            if (exploded || Main.netMode == NetmodeID.MultiplayerClient || (Main.GameUpdateCount + npc.whoAmI) % 6 != 0 || !Explodes(npc)
                || !GrimesandSystem.Touches(npc.Hitbox))
                return;
            exploded = true;
            npc.StrikeInstantKill();
        }

        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (npc.life > 0 || Main.dedServ || !Explodes(npc) && !exploded || !GrimesandSystem.Touches(npc.Hitbox))
                return;
            for (int i = 0; i < 40; i++)
            {
                var dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Shadowflame, 0f, 0f, 100, default, 1.6f);
                dust.velocity = Main.rand.NextVector2Circular(7f, 7f);
                dust.noGravity = true;
            }
        }

        public override void OnKill(NPC npc)
        {
            if (!exploded || !Main.rand.NextBool(10))
                return;
            string piece = Main.rand.Next(new[] { "FearmongerGreathelm", "FearmongerPlateMail", "FearmongerGreaves" });
            if (ModContent.TryFind<ModItem>("CalamityMod", piece, out var armor))
                Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, armor.Type);
        }
    }

    /// <summary>A Shadow Scale dropped onto Grimesand summons The Hive Mind, a Tissue Sample summons The Perforators.</summary>
    public class GrimesandOffering : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type is ItemID.ShadowScale or ItemID.TissueSample;

        public override void PostUpdate(Item item)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || item.velocity.Y != 0f || Main.GameUpdateCount % 10 != 0 || !GrimesandSystem.Touches(item.Hitbox))
                return;
            int boss = item.type == ItemID.ShadowScale ? ModContent.NPCType<HiveMind>() : ModContent.NPCType<PerforatorHive>();
            Player player = Main.player[Player.FindClosest(item.position, item.width, item.height)];
            if (!player.active || player.dead || player.Distance(item.Center) > 1600f || NPC.AnyNPCs(boss))
                return;
            if (--item.stack <= 0)
                item.TurnToAir();
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
            NPC.SpawnOnPlayer(player.whoAmI, boss);
        }
    }

    public class GrimesandSystem : ModSystem
    {
        private static int tile = -1;

        public override void PostSetupContent() => tile = WikiOres.TileOf("Grimesand");

        /// <summary>This rectangle is in, or resting on, a Grimesand block.</summary>
        public static bool Touches(Rectangle box)
        {
            if (tile < 0)
                return false;
            int left = (box.Left - 1) >> 4, right = (box.Right + 1) >> 4, top = (box.Top - 1) >> 4, bottom = (box.Bottom + 1) >> 4;
            for (int x = Math.Max(left, 1); x <= Math.Min(right, Main.maxTilesX - 2); x++)
                for (int y = Math.Max(top, 1); y <= Math.Min(bottom, Main.maxTilesY - 2); y++)
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == tile)
                        return true;
            return false;
        }
    }

    public class WikiSources : ModSystem
    {
        /// <summary>Material generated from a page (WikiData/items.json), or -1.</summary>
        public static int Item(string name) => ModContent.TryFind<ModItem>("CalamityFandom", name, out var item) ? item.Type : -1;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (string name in new[] { "Esserfish", "Exoplasm" })
                test.Expect(Item(name) > 0, $"{name}: the item given by its source exists");
            test.Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<MicrobialCluster>()].catchItem == ModContent.ItemType<DisgustingSeawater>(),
                "Microbial Cluster: a Bug Net gives the Disgusting Seawater");
            test.Expect(WikiOres.TileOf("Grimesand") > 0, "Grimesand: block found");
            test.Expect(GrimesandContact.Explodes(Sample(NPCID.Zombie)) && !GrimesandContact.Explodes(Sample(NPCID.EyeofCthulhu))
                && !GrimesandContact.Explodes(Sample(NPCID.Bunny)) && !GrimesandContact.Explodes(Sample(NPCID.Guide)) && !GrimesandContact.Explodes(Sample(NPCID.GolemFistLeft)),
                "Grimesand: explodes enemies, not bosses, their parts, critters or town NPCs");
        });

        private static NPC Sample(int type)
        {
            var npc = new NPC();
            npc.SetDefaults(type);
            npc.active = true;
            return npc;
        }
    }
}
