using System;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Items.Pets;
using CalamityMod.Tiles.DraedonStructures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs
{
    /// <summary>
    /// Page Cyber Draedon.txt (the NPC itself comes from WikiData/enemies.json) — stands still, slashes, dashes. Its damage is a part of the player's life, and its own life follows
    /// the progress of the world. Its slashes fly 40 blocks under half life.
    /// </summary>
    public class CyberDraedon : GlobalNPC
    {
        private int timer;
        private bool half, spoke;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => lateInstantiation && npc.ModNPC is WikiEnemy { Name: "CyberDraedon" };

        private static int Life()
        {
            int expert = Main.expertMode ? 1 : 0;
            int[] life = DownedBossSystem.downedYharon ? new[] { 200000, 260000 }
                : DownedBossSystem.downedProvidence ? new[] { 100000, 120000 }
                : NPC.downedGolemBoss ? new[] { 40000, 60000 }
                : Main.hardMode ? new[] { 10000, 16000 } : new[] { 3000, 5000 };
            return life[expert];
        }

        public override void SetDefaults(NPC npc)
        {
            npc.aiStyle = -1;
            if (!Main.gameMenu)
                npc.lifeMax = Life();
        }

        public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment) => npc.lifeMax = Life();

        /// <summary>Damage as a part of the life of the player, whatever their defense.</summary>
        public static void Percent(Player target, ref Player.HurtModifiers modifiers, float part) =>
            modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => info.Damage = Math.Max(1, (int)(target.statLifeMax2 * part));

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) =>
            Percent(target, ref modifiers, Main.expertMode ? 0.1f : 0.05f);

        private static void Say(string text)
        {
            if (!Main.dedServ)
                Main.NewText(text, new Color(155, 255, 255));
        }

        public override bool PreAI(NPC npc)
        {
            npc.TargetClosest();
            Player player = Main.player[npc.target];
            if (!spoke)
            {
                spoke = true;
                Say("Organic breach detected. Preparing extermination.");
            }
            if (!player.active || player.dead)
            {
                npc.velocity.X *= 0.9f;
                if (timer >= 0)
                    Say("Threat detained. Returning to normal operation.");
                timer = -1;
                npc.EncourageDespawn(60);
                return false;
            }
            if (!half && npc.life < npc.lifeMax / 2)
            {
                half = true;
                Say("Most interesting- a worthy research subject.");
                Say("Disabling laser inhibitors.");
            }
            npc.spriteDirection = npc.direction;
            timer++;
            switch (timer)
            {
                case 50 or 95: // slash: a short lunge
                    npc.velocity.X = npc.direction * 9f;
                    SoundEngine.PlaySound(SoundID.Item71, npc.Center);
                    if (half && Main.netMode != NetmodeID.MultiplayerClient)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, new Vector2(npc.direction * 16f, 0f), ModContent.ProjectileType<EnemyShot>(), 10, 0f, Main.myPlayer,
                            (int)EnemyShot.Look.Slash);
                    break;
                case 145: // dash
                    npc.velocity = new Vector2(npc.direction * 17f, player.Center.Y < npc.Center.Y - 100f ? -10f : -3f);
                    SoundEngine.PlaySound(SoundID.Item74, npc.Center);
                    break;
                case >= 190:
                    timer = 0;
                    break;
            }
            if (timer < 145 || timer > 170)
                npc.velocity.X *= 0.9f;
            // A step of one block does not stop it
            Collision.StepUp(ref npc.position, ref npc.velocity, npc.width, npc.height, ref npc.stepSpeed, ref npc.gfxOffY);
            return false;
        }

        public override void Load() => SelfTest.ExtraChecks.Add(t =>
            t.Expect(ModContent.TryFind("CalamityFandom/CyberDraedon", out ModNPC npc) && ContentSamples.NpcsByNetId[npc.Type].TryGetGlobalNPC(out CyberDraedon _), "Cyber Draedon : comportement de sa page"));
    }

    /// <summary>"Inserting the Bloody Vein into a Lab Hologram Projector, causing the projector to explode".</summary>
    public class CyberDraedonSummon : GlobalTile
    {
        public override void RightClick(int i, int j, int type)
        {
            Player player = Main.LocalPlayer;
            if (type != ModContent.TileType<LabHologramProjector>() || player.HeldItem.type != ModContent.ItemType<BloodyVein>())
                return;
            int draedon = ModContent.Find<ModNPC>("CalamityFandom/CyberDraedon").Type;
            if (NPC.AnyNPCs(draedon))
                return;
            if (--player.HeldItem.stack <= 0)
                player.HeldItem.TurnToAir();
            Vector2 at = new Vector2(i, j) * 16f;
            WorldGen.KillTile(i, j, noItem: true);
            SoundEngine.PlaySound(SoundID.Item14, at);
            for (int k = 0; k < 40; k++)
                Dust.NewDustPerfect(at, k % 2 == 0 ? DustID.Smoke : DustID.Electric, Main.rand.NextVector2Circular(8f, 8f), 0, default, 1.6f).noGravity = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendData(MessageID.TileManipulation, number: 0, number2: i, number3: j);
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: draedon);
            }
            else
                NPC.NewNPC(player.GetSource_TileInteraction(i, j), (int)at.X, (int)at.Y, draedon, Target: player.whoAmI);
        }

        public override void SetStaticDefaults() =>
            NPCID.Sets.MPAllowedEnemies[ModContent.Find<ModNPC>("CalamityFandom/CyberDraedon").Type] = true;
    }
}
