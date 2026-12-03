using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Lot1203
{
    /// <summary>
    /// Wiki : Voidseer Mole.txt — PNJ amical du Void (4e couche de l'Abysse) : 7500 PV, 25 défense, pas de recul, pas
    /// d'IA. Insensible à tout sauf aux marteaux (tout outil qui casse les murs, Fallen Paladin's Hammer, Pwnagehammer,
    /// Triactis' True Paladinian Mage-Hammer of Might, Paladin's Hammer). Clic droit : une réplique, pas de service. Tuée,
    /// elle lâche le Void Biscuit et ne revient plus.
    /// [choix] Apparition : poids 0,05 dans le Void tant qu'elle n'a pas été tuée et qu'il n'y en a pas déjà une ; les
    /// projectiles comptent s'ils viennent d'un de ces marteaux (en main du joueur). Void Biscuit : objet sans page, A/B
    /// en attente (`docs/OBJETS_CITES.md`, section 9) : TODO, rien n'est lâché pour l'instant.
    /// </summary>
    public class VoidseerMole : ModNPC
    {
        private static readonly string[] NamedHammers = { "FallenPaladinsHammer", "Pwnagehammer", "TriactisTruePaladinianMageHammerofMight" };

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 70;
            NPC.lifeMax = 7500;
            NPC.damage = 0;
            NPC.defense = 25;
            NPC.knockBackResist = 0f;
            NPC.friendly = false;
            NPC.chaseable = false;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.rarity = 2;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => !VoidseerMoleSystem.Killed && spawnInfo.Player.Calamity().ZoneAbyssLayer4 && !NPC.AnyNPCs(Type) ? 0.05f : 0f;

        public override void AI()
        {
            NPC.velocity = Vector2.Zero;
            NPC.TargetClosest(false);
            Lighting.AddLight(NPC.Center, 0.15f, 0.1f, 0.25f);
        }

        public static bool IsHammer(Item item)
            => item != null && !item.IsAir && (item.hammer > 0 || item.ModItem is { Mod.Name: "CalamityMod" } m && System.Array.IndexOf(NamedHammers, m.Name) >= 0);

        public override bool? CanBeHitByItem(Player player, Item item) => IsHammer(item) ? null : false;

        public override bool? CanBeHitByProjectile(Projectile projectile)
            => projectile.friendly && projectile.owner >= 0 && projectile.owner < Main.maxPlayers && IsHammer(Main.player[projectile.owner].HeldItem) ? null : false;

        public override bool CanChat() => true;

        private static string Line(string key) => Language.GetTextValue("Mods.CalamityFandom.NPCs.VoidseerMole.Dialogue." + key);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 4; i++)
                chat.Add(Line("Any" + i));
            chat.Add(Line(DownedBossSystem.downedBossRush ? "BossRushDone" : "BossRushNotDone"));
            if (!NPC.downedBoss3)
            {
                chat.Add(Line("Skeletron0"));
                chat.Add(Line("Skeletron1"));
            }
            if (DownedBossSystem.downedPrimordialWyrm)
            {
                chat.Add(Line("Wyrm0"));
                chat.Add(Line("Wyrm1"));
            }
            return chat;
        }

        public override void OnKill()
        {
            VoidseerMoleSystem.Killed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
            // TODO : Void Biscuit (objet sans page, proposition A/B dans docs/OBJETS_CITES.md)
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.3f)), 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>La Voidseer Mole ne revient pas une fois tuée.</summary>
    public class VoidseerMoleSystem : ModSystem
    {
        public static bool Killed;

        public override void ClearWorld() => Killed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Killed)
                tag["voidseerMoleKilled"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Killed = tag.GetBool("voidseerMoleKilled");

        public override void NetSend(System.IO.BinaryWriter writer) => writer.Write(Killed);

        public override void NetReceive(System.IO.BinaryReader reader) => Killed = reader.ReadBoolean();
    }
}
