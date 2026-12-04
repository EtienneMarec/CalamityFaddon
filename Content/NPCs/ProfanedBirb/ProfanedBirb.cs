using System.Collections.Generic;
using CalamityMod;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.ProfanedBirb
{
    /// <summary>
    /// Wiki : Profaned Birb.txt — animal de ville de Godseeker Mode (1 000 PV, 60 de défense) toujours nommé Providence :
    /// arrive dans une maison libre après Providence (ou tout de suite avec le Profaned Core Fragment ; après sa mort, ne
    /// revient que si le fragment a été utilisé). Bouton « Snacks » : lui donner un Gummy Worm donne Provi's Blessing
    /// 20 min (le timer repart à chaque fois) ; « Pet » la fait rougir. Plumes au coup et à la mort. Répliques de la page,
    /// dont celles avec la Starborn Princess (présente, ou dans la même maison).
    /// [choix] Pas de logement partagé ni de place pour dormir (règles de Terraria pour les PNJ du mod) ; « Pet » = une
    /// réplique qui rougit et un cœur, sans l'animation des animaux de Terraria (une seule image sur le wiki). Elle ne se
    /// défend pas (la page n'en parle pas).
    /// </summary>
    [AutoloadHead]
    public class ProfanedBirb : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.HatOffsetY[Type] = 12;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 24;
            NPC.height = 26;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 0;
            NPC.defense = 60;
            NPC.lifeMax = 1000;
            NPC.HitSound = SoundID.NPCHit46;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface);

        public override List<string> SetNPCNameList() => new() { "Providence" };

        /// <summary>Après Providence ; une fois venu, il ne revient après sa mort que si le Profaned Core Fragment a été utilisé.</summary>
        public override bool CanTownNPCSpawn(int numTownNPCs) =>
            DownedBossSystem.downedProvidence && (!ProfanedBirbSystem.BirbSeen || ProfanedBirbSystem.FragmentUsed);

        private static string Line(string key) => Language.GetTextValue("Mods.CalamityFandom.NPCs.ProfanedBirb.Dialogue." + key);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 6; i++)
                chat.Add(Line("Any" + i));
            if (NPC.Center.Y > Main.UnderworldLayer * 16f)
                chat.Add(Line("Underworld"), 3.0);
            if (Terraria.GameContent.Events.BirthdayParty.PartyIsUp)
                chat.Add(Line("Party"), 2.0);
            if (Main.bloodMoon)
            {
                chat.Add(Line("BloodMoon0"), 2.0);
                chat.Add(Line("BloodMoon1"), 2.0);
            }
            if (DownedBossSystem.downedDoG)
                chat.Add(Line("DoG"));
            int princess = NPC.FindFirstNPC(ModContent.NPCType<StarbornPrincess.StarbornPrincess>());
            if (princess >= 0)
            {
                NPC p = Main.npc[princess];
                bool sameHouse = !NPC.homeless && !p.homeless && p.homeTileX == NPC.homeTileX && p.homeTileY == NPC.homeTileY;
                for (int i = 0; i < 4; i++)
                    chat.Add(Line((sameHouse ? "SameHouse" : "Princess") + i), 1.5);
            }
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("Mods.CalamityFandom.NPCs.ProfanedBirb.Snacks");
            button2 = Language.GetTextValue("UI.PetTheAnimal");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            Player player = Main.LocalPlayer;
            if (!firstButton)
            {
                Main.npcChatText = Line("Petted");
                Terraria.GameContent.UI.EmoteBubble.NewBubble(Terraria.GameContent.UI.EmoteID.EmotionLove, new Terraria.GameContent.UI.WorldUIAnchor(NPC), 120);
                return;
            }
            if (player.ConsumeItem(ItemID.GummyWorm))
            {
                player.AddBuff(ModContent.BuffType<ProvisBlessing>(), 20 * 60 * 60);
                Main.npcChatText = Line("Fed");
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item2, NPC.Center);
            }
            else
                Main.npcChatText = Line("NoSnack");
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int count = NPC.life <= 0 ? 30 : 6;
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GoldFlame, hit.HitDirection * 2f, -2f, 0, default, 1.3f);
                d.noGravity = Main.rand.NextBool();
            }
        }
    }

    /// <summary>
    /// Wiki : Provi's Blessing.txt — +10 % de dégâts, +8 défense, +2 serviteurs, +4 de temps de vol ; avec le Profaned Soul
    /// Artifact : +5 %, +8, +2 et régénération ; avec le Profaned Soul Crystal une fois les Exo Mechs et Supreme Calamitas
    /// vaincus : +15 %, +16, +4 et régénération (cumulés avec la base). Messages de l'infobulle selon l'état du Crystal.
    /// [choix] « +4 wing time » = 4 secondes ; régénération +2 PV/s ; Artifact et Crystal ne se cumulent pas (le Crystal
    /// purifié l'emporte, sinon l'Artifact).
    /// </summary>
    public class ProvisBlessing : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/NPCs/ProfanedBirb/ProvisBlessing";

        public static bool CrystalPurified => DownedBossSystem.downedExoMechs && DownedBossSystem.downedCalamitas;

        public override void Update(Player player, ref int buffIndex)
        {
            CalamityPlayer cal = player.Calamity();
            float damage = 0.10f;
            int defense = 8, minions = 2;
            if (cal.profanedCrystal && CrystalPurified)
            {
                damage += 0.15f;
                defense += 16;
                minions += 4;
                player.lifeRegen += 4;
            }
            else if (cal.pSoulArtifact)
            {
                damage += 0.05f;
                defense += 8;
                minions += 2;
                player.lifeRegen += 4;
            }
            player.GetDamage(DamageClass.Generic) += damage;
            player.statDefense += defense;
            player.maxMinions += minions;
            player.wingTimeMax += 4 * 60;
        }

        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            CalamityPlayer cal = Main.LocalPlayer.Calamity();
            string key = null;
            if (cal.profanedCrystal)
                key = CrystalPurified ? "Crystal" : DownedBossSystem.downedExoMechs || DownedBossSystem.downedCalamitas ? "CrystalHalf" : "CrystalDefiled";
            else if (cal.pSoulArtifact)
                key = "Artifact";
            if (key != null)
                tip += "\n" + Language.GetTextValue("Mods.CalamityFandom.Buffs.ProvisBlessing." + key);
        }
    }
}
