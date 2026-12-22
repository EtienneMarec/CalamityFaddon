using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Archivist
{
    /// <summary>
    /// Wiki: Archivist.txt — town NPC (7,500 HP, 25 defense, knockback resistance 35%) always named Eddwig. He is there from
    /// the creation of the world, talks about the topics of the page ("Ask about...") and fixes broken items (ArchivistUI).
    /// He throws Autonomous Seeking Turtles at enemies.
    /// [choix] In a world created before him, he arrives as soon as a house is free. Turtles: 30 damage, one per second.
    /// </summary>
    [AutoloadHead]
    public class Archivist : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 60;
            NPCID.Sets.AttackAverageChance[Type] = 15;
            NPCID.Sets.HatOffsetY[Type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 25;
            NPC.lifeMax = 7500;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.65f;
            AnimationType = NPCID.Guide;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface);
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Archivist.Bestiary"));
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => true;

        public override List<string> SetNPCNameList() => new() { "Eddwig" };

        public static string Line(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Archivist.Dialogue." + key, args);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            void Add(string key, int count)
            {
                for (int i = 0; i < count; i++)
                    chat.Add(Line(key + i));
            }
            if (NPC.homeless)
            {
                Add("Homeless", 2);
                return chat;
            }
            if (Main.bloodMoon)
            {
                Add("BloodMoon", 2);
                return chat;
            }
            Add(Main.dayTime ? "Day" : "Night", 3);
            if (Main.hardMode)
                Add("Hardmode", 2);
            if (DownedBossSystem.downedCalamitasClone)
                Add("CalamitasClone", 1);
            if (DownedBossSystem.downedDoG)
                Add("DevourerofGods", 1);
            int tavernkeep = NPC.FindFirstNPC(NPCID.DD2Bartender);
            if (tavernkeep >= 0)
                chat.Add(Line("Tavernkeep", Main.npc[tavernkeep].GivenName));
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("Mods.CalamityFandom.NPCs.Archivist.AskButton");
            button2 = Language.GetTextValue("Mods.CalamityFandom.NPCs.Archivist.FixButton");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName) => ArchivistUI.Open(NPC.whoAmI, !firstButton);

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 30;
            knockback = 3f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 60;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<AutonomousSeekingTurtle>();
            attackDelay = 10;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 7f;
            gravityCorrection = 2f;
            randomOffset = 1f;
        }
    }

    /// <summary>
    /// Wiki: Archivist.txt — the turtle he defends himself with: a Wulfrum Digging Turtle with a blue color scheme.
    /// [choix] Falls, walks, then hops toward the closest enemy (30 blocks) and explodes on contact or after 8 s (80 px).
    /// </summary>
    public class AutonomousSeekingTurtle : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Tools/WulfrumDiggingTurtle";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 480;
        }

        public override void AI()
        {
            bool grounded = Projectile.localAI[0] > 0f;
            if (grounded)
                Projectile.localAI[0]--;
            NPC target = null;
            float best = 480f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                float distance = npc.Distance(Projectile.Center);
                if (distance < best && npc.CanBeChasedBy(Projectile))
                    (best, target) = (distance, npc);
            }
            if (target != null)
            {
                int side = Math.Sign(target.Center.X - Projectile.Center.X);
                Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, side * 5f, 0.08f);
                if (grounded)
                {
                    Projectile.velocity.Y = target.Center.Y < Projectile.Center.Y - 60f ? -9f : -5f;
                    Projectile.localAI[0] = 0f;
                }
            }
            else if (grounded)
                Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, Projectile.spriteDirection * 1.5f, 0.1f);
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
            if (Math.Abs(Projectile.velocity.X) > 0.1f)
                Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            Projectile.rotation = grounded ? 0f : Projectile.velocity.Y * 0.04f * Projectile.spriteDirection;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Y > 0f && Projectile.velocity.Y != oldVelocity.Y)
                Projectile.localAI[0] = 3f;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = Projectile.spriteDirection = -Math.Sign(oldVelocity.X);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 25; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Main.rand.NextVector2Circular(6f, 6f)).noGravity = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.Resize(160, 160);
            Projectile.Damage();
        }

        public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(110, 170, 255));
    }

    /// <summary>
    /// Wiki: Derelict Brick.txt — broken phone found in the Starter Bag, without effect until the Archivist fixes it.
    /// </summary>
    public class DerelictBrick : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 24;
            Item.rare = ItemRarityID.Gray;
            Item.value = 0;
            Item.maxStack = 1;
        }
    }

    /// <summary>Wiki: Starter Bag.txt — one Derelict Brick in the bag.</summary>
    public class StarterBagBrick : GlobalItem
    {
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ModContent.ItemType<CalamityMod.Items.TreasureBags.MiscGrabBags.StarterBag>())
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<DerelictBrick>()));
        }
    }

    /// <summary>Wiki: Archivist.txt — "spawns immediately upon starting the world".</summary>
    public class ArchivistWorld : ModSystem
    {
        public override void PostWorldGen()
        {
            int who = NPC.NewNPC(new Terraria.DataStructures.EntitySource_WorldGen(), Main.spawnTileX * 16 + 32, Main.spawnTileY * 16, ModContent.NPCType<Archivist>());
            Main.npc[who].homeless = true;
            Main.npc[who].homeTileX = Main.spawnTileX;
            Main.npc[who].homeTileY = Main.spawnTileY;
        }
    }
}
