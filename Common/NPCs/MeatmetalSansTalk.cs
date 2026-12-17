using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: Ravager.txt (Behavior, Phase 1.5) — Full Fandom: Meatmetal Sans talks (dialogue box at the top of the screen)
    /// at the start and after each hit; while it talks, the player has Listening (no attacks). The whole fight:
    /// Aichmomania (only true melee and Spy weapons). On the 12th hit, the attacks stop and it gives its
    /// speech; hitting it afterwards starts phase 2, sparing it for 15 s makes it say you made the right choice... then it
    /// covers the screen with projectiles that kill (the page's death messages). Rod of Discord used more than 3 times during
    /// the fight: same betrayal. Choices: docs/decisions.md, "Meatmetal Sans : dialogues et phase 1.5".
    /// </summary>
    public class MeatmetalSansTalk : GlobalNPC
    {
        public const int LineTicks = 150;
        public const int SpareTicks = 15 * 60;
        public const float Range = 3000f;

        public override bool InstancePerEntity => true;

        private readonly Queue<string> lines = new();
        private string current;
        private int lineTimer;
        private int lastHits = -1;
        private bool speechQueued, spareQueued;
        private int spareTimer;
        /// <summary>Betrayal in progress (or done): no more attacks, no more speech.</summary>
        public bool Betrayed;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && MeatmetalSans.IsSans(entity);

        public static int Hits(NPC npc) => MeatmetalSans.HitsToKill - npc.life;

        /// <summary>Phase 1.5: 12 hits, neither hit again, nor betrayal.</summary>
        public static bool InPhaseOneAndHalf(NPC npc) => Hits(npc) == MeatmetalSans.PhaseOneHits;

        /// <summary>Regular attacks stop during phase 1.5 and the betrayal.</summary>
        public bool Paused(NPC npc) => InPhaseOneAndHalf(npc) || Betrayed;

        public bool Talking => current != null;

        public string Current => current == null ? null : Language.GetTextValue("Mods.CalamityFandom.MeatmetalSansTalk." + current);

        public float Shown => Math.Min(1f, lineTimer / (LineTicks * 0.5f));

        private void Say(params string[] keys)
        {
            foreach (string k in keys)
                lines.Enqueue(k);
        }

        public override bool PreAI(NPC npc)
        {
            if (!FandomMode.IsFull)
                return true;
            int hits = Hits(npc);
            if (lastHits < 0)
            {
                // "He will begin by saying "Terrarian... I remember you're genocides...""
                Say("Opener");
                lastHits = hits;
            }
            else if (hits != lastHits)
            {
                lastHits = hits;
                if (hits < MeatmetalSans.PhaseOneHits)
                    // [choix] the page's only fight lines: the post-Providence one, otherwise "..."
                    Say(hits == 1 && CalamityMod.DownedBossSystem.downedProvidence ? "Providence" : "Dots");
                else if (hits == MeatmetalSans.PhaseOneHits && !speechQueued)
                {
                    speechQueued = true;
                    for (int i = 0; i < 17; i++)
                        if (i != 7 || NPC.downedFishron)
                            Say("Speech" + i);
                }
            }
            // Current line
            if (current == null && lines.Count > 0)
            {
                current = lines.Dequeue();
                lineTimer = 0;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.MenuTick with { Pitch = -0.5f }, npc.Center);
            }
            if (current != null && ++lineTimer >= LineTicks)
                current = null;

            // Phase 1.5: after the speech, 15 s without hitting it = sparing it
            if (InPhaseOneAndHalf(npc) && speechQueued && !Talking && lines.Count == 0 && !Betrayed)
            {
                if (!spareQueued && ++spareTimer >= SpareTicks)
                {
                    spareQueued = true;
                    for (int i = 0; i < 8; i++)
                        Say("Spare" + i);
                }
                else if (spareQueued)
                    Betray(npc);
            }

            // Listening while it talks; Aichmomania the whole fight (each client for its player)
            if (Main.netMode != NetmodeID.Server && !Main.LocalPlayer.dead && Main.LocalPlayer.Distance(npc.Center) < Range)
            {
                Main.LocalPlayer.AddBuff(ModContent.BuffType<Aichmomania>(), 2);
                if (Talking)
                    Main.LocalPlayer.AddBuff(ModContent.BuffType<Listening>(), 2);
                var sans = Main.LocalPlayer.GetModPlayer<SansPlayer>();
                sans.Near = npc.whoAmI;
                if (sans.DiscordUses > 3 && !Betrayed)
                    Betray(npc);
            }
            return true;
        }

        /// <summary>"he will cover the entire screen with projectiles, which quickly kill the player".</summary>
        public void Betray(NPC npc)
        {
            Betrayed = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Player p in Main.ActivePlayers)
            {
                if (p.dead || p.Distance(npc.Center) > Range)
                    continue;
                for (int ring = 0; ring < 3; ring++)
                    for (int i = 0; i < 40; i++)
                    {
                        Vector2 from = p.Center + (MathHelper.TwoPi * i / 40f + ring * 0.08f).ToRotationVector2() * (900f + ring * 250f);
                        Projectile.NewProjectile(npc.GetSource_FromAI(), from, (p.Center - from).SafeNormalize(Vector2.Zero) * 12f,
                            ModContent.ProjectileType<SansBetrayalBone>(), 1, 0f, Main.myPlayer);
                    }
            }
        }
    }

    /// <summary>Betrayal bone: kills instantly, with one of the page's death messages.</summary>
    public class SansBetrayalBone : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) { }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (target.whoAmI != Main.myPlayer || target.dead)
                return;
            string key = "Mods.CalamityFandom.MeatmetalSansTalk.Death" + Main.rand.Next(5);
            target.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey(key, target.name)), 9999, 0);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 d = Projectile.rotation.ToRotationVector2() * 18f;
            DrawBone(Projectile.Center - d, Projectile.Center + d, 8f, Color.White);
            return false;
        }
    }

    /// <summary>Listening: Meatmetal Sans is talking, you cannot attack.</summary>
    public class Listening : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Silenced;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<SansPlayer>().Listening = true;
    }

    /// <summary>Aichmomania: only true melee and Spy weapons.</summary>
    public class Aichmomania : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Cursed;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<SansPlayer>().Aichmomania = true;
    }

    public class SansPlayer : ModPlayer
    {
        public bool Listening, Aichmomania;
        /// <summary>Sans in range (-1: none), to count the Rod of Discord uses.</summary>
        public int Near = -1;
        public int DiscordUses;

        public override void ResetEffects()
        {
            Listening = Aichmomania = false;
            if (Near >= 0 && (!Main.npc[Near].active || !MeatmetalSans.IsSans(Main.npc[Near])))
            {
                Near = -1;
                DiscordUses = 0;
            }
        }

        /// <summary>True melee: Calamity's "true melee" class, or a melee weapon that hits without a projectile.</summary>
        public static bool Allowed(Item item) => item.damage <= 0 || item.IsTrueMelee() || item.CountsAsClass<CalamityMod.RogueDamageClass>()
            || item.CountsAsClass(DamageClass.Melee) && !item.noMelee && item.shoot <= ProjectileID.None;
    }

    public class SansItemRules : GlobalItem
    {
        public override bool CanUseItem(Item item, Player player)
        {
            var sans = player.GetModPlayer<SansPlayer>();
            if (sans.Listening && item.damage > 0)
                return false;
            if (sans.Aichmomania && !SansPlayer.Allowed(item))
                return false;
            return true;
        }

        // "a Rod of Discord can be used to teleport out of said box. Doing this more than 3 times ... betrayal kill"
        public override bool? UseItem(Item item, Player player)
        {
            if ((item.type == ItemID.RodofDiscord || item.type == ItemID.RodOfHarmony) && player.whoAmI == Main.myPlayer && player.GetModPlayer<SansPlayer>().Near >= 0)
                player.GetModPlayer<SansPlayer>().DiscordUses++;
            return null;
        }
    }

    /// <summary>Sans' dialogue box at the top of the screen (text typed letter by letter).</summary>
    public class SansDialogueUI : ModSystem
    {
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int at = layers.FindIndex(l => l.Name == "Vanilla: Inventory");
            if (at < 0)
                return;
            layers.Insert(at, new LegacyGameInterfaceLayer("CalamityFandom: Sans Dialogue", () =>
            {
                foreach (NPC n in Main.ActiveNPCs)
                {
                    if (!MeatmetalSans.IsSans(n) || n.Distance(Main.LocalPlayer.Center) > MeatmetalSansTalk.Range)
                        continue;
                    var talk = n.GetGlobalNPC<MeatmetalSansTalk>();
                    string text = talk.Current;
                    if (text == null)
                        continue;
                    text = text[..(int)(text.Length * talk.Shown)];
                    Rectangle box = new(Main.screenWidth / 2 - 360, 80, 720, 90);
                    Texture2D px = TextureAssets.MagicPixel.Value;
                    Main.spriteBatch.Draw(px, box, Color.White);
                    Main.spriteBatch.Draw(px, new Rectangle(box.X + 4, box.Y + 4, box.Width - 8, box.Height - 8), Color.Black);
                    string wrapped = string.Join("\n", Utils.WordwrapString(text, FontAssets.MouseText.Value, 660, 3, out _));
                    Utils.DrawBorderString(Main.spriteBatch, "* " + wrapped.TrimEnd('\n'), new Vector2(box.X + 24, box.Y + 18), Color.White, 1f);
                    break;
                }
                return true;
            }, InterfaceScaleType.UI));
        }
    }
}
