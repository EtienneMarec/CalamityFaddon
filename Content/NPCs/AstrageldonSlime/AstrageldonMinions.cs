using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.SummonItems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.AstrageldonSlime
{
    /// <summary>
    /// Nova Slime (Astrageldon Slime.txt, no page): falls in waves during the fight, then lives on the surface of the Astral Infection
    /// once the boss is beaten. [choix] Astral Slime of Calamity tinted gold, 800 HP and 80 damage; during the fight
    /// (ai3 = 1) it bursts after 10 s and gives neither loot nor money.
    /// </summary>
    public class NovaSlime : ModNPC
    {
        public override string Texture => "CalamityMod/NPCs/Astral/AstralSlime";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<AstralInfectionDebuff>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 31;
            NPC.aiStyle = NPCAIStyleID.Slime;
            AIType = NPCID.CorruptSlime;
            AnimationType = NPCID.BlueSlime;
            NPC.lifeMax = 800;
            NPC.damage = 80;
            NPC.defense = 20;
            NPC.knockBackResist = 0.3f;
            NPC.value = Item.buyPrice(silver: 30);
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.NovaSlime.Bestiary"));

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => AstrageldonSystem.Downed && spawnInfo.Player.Calamity().ZoneAstral && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.PlayerInTown ? 0.12f : 0f;

        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, 0.5f, 0.35f, 0.1f);
            if (NPC.ai[3] != 1f)
                return;
            NPC.value = 0f;
            NPC.SpawnedFromStatue = true;
            if (++NPC.localAI[3] < 600 && NPC.AnyNPCs(ModContent.NPCType<AstrageldonSlime>()))
                return;
            for (int i = 0; i < 20 && !Main.dedServ; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.YellowStarDust);
            NPC.active = false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 2 * 60);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            var origin = new Vector2(NPC.frame.Width / 2f, NPC.frame.Height);
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, 4f), NPC.frame, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.4f).MultiplyRGB(new Color(255, 200, 110))),
                NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Interstellar Corruption (Astrageldon Slime.txt, no page): border of the arena and Nova Slimers. "Rod of Discord should
    /// not be relied on as the debuff would instantly kill players inflicted by it": with Chaos State, death.
    /// [choix] Otherwise 30 life lost per second. Astral Infection icon.
    /// </summary>
    public class InterstellarCorruption : ModBuff
    {
        public override string Texture => "CalamityMod/Buffs/DamageOverTime/AstralInfectionDebuff";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<InterstellarPlayer>().Corrupted = true;
    }

    public class InterstellarPlayer : ModPlayer
    {
        public bool Corrupted;

        public override void ResetEffects() => Corrupted = false;

        public override void UpdateBadLifeRegen()
        {
            if (!Corrupted)
                return;
            if (Player.lifeRegen > 0)
                Player.lifeRegen = 0;
            Player.lifeRegenTime = 0;
            Player.lifeRegen -= 60;
        }

        public override void PostUpdateBuffs()
        {
            if (Corrupted && Player.whoAmI == Main.myPlayer && !Player.dead && Player.HasBuff(BuffID.ChaosState))
                Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.NPCs.AstrageldonSlime.Discord", Player.name)), 9999, 0);
        }
    }

    /// <summary>
    /// Astral Chunk.txt: "Summons the Astrageldon Slime when used in the astral infection during daytime". [choix] At night it still
    /// summons Astrum Aureus (Calamity), in both modes. Once the first phase has been beaten: directly the second one, right
    /// click for the first one. Locked after the Moon Lord if the boss was never beaten: Astrum Aureus at any time again.
    /// </summary>
    public class AstrageldonSummon : ModSystem
    {
        private delegate bool orig_CanUse(AstralChunk self, Player player);
        private delegate bool? orig_Use(AstralChunk self, Player player);

        public static bool Calls(Player player) => Main.dayTime && player.ZoneOverworldHeight && !AstrageldonSystem.Locked;

        public override void Load()
        {
            MonoModHooks.Add(typeof(AstralChunk).GetMethod(nameof(AstralChunk.CanUseItem)), (orig_CanUse orig, AstralChunk self, Player player) =>
            {
                if (NPC.AnyNPCs(ModContent.NPCType<AstrageldonSlime>()))
                    return false;
                if (!Calls(player))
                    return player.altFunctionUse != 2 && orig(self, player);
                return orig(self, player);
            });
            MonoModHooks.Add(typeof(AstralChunk).GetMethod(nameof(AstralChunk.UseItem)), (orig_Use orig, AstralChunk self, Player player) =>
            {
                if (!Calls(player))
                    return orig(self, player);
                Summon(player, AstrageldonSystem.Phase1Beaten && player.altFunctionUse != 2);
                return true;
            });
        }

        private static void Summon(Player player, bool secondPhase)
        {
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (player.whoAmI != Main.myPlayer)
                return;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Spawn(player, secondPhase);
                return;
            }
            ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.AstrageldonSummon);
            packet.Write(secondPhase);
            packet.Send();
        }

        /// <summary>Server or single player: the boss falls from the sky.</summary>
        public static void Spawn(Player player, bool secondPhase)
        {
            int type = ModContent.NPCType<AstrageldonSlime>();
            if (NPC.AnyNPCs(type) || !player.active || player.dead || !Calls(player) || !player.Calamity().ZoneAstral)
                return;
            int i = NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.Center.X, (int)player.Center.Y - 700, type, Target: player.whoAmI,
                ai0: secondPhase && AstrageldonSystem.Phase1Beaten ? 1f : 0f);
            if (i >= Main.maxNPCs)
                return;
            CalamityUtils.BossAwakenMessage(i);
            NetMessage.SendData(MessageID.SyncNPC, number: i);
        }
    }

    public class AstralChunkItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.type == ModContent.ItemType<AstralChunk>();
        public override bool AltFunctionUse(Item item, Player player) => AstrageldonSystem.Phase1Beaten && AstrageldonSummon.Calls(player);
    }
}
