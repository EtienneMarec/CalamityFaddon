using System.IO;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.NPCs.ProfanedBirb
{
    /// <summary>
    /// Wiki: Profaned Core Fragment.txt — dropped by Providence on the first kill (Providence's infobox, loot.json). A
    /// single use per world, only after Providence: the fragment flies up glowing then spawns the
    /// Profaned Birb, which can then move in. If the Birb arrived otherwise before (the Birb's page: Providence defeated
    /// and a house are enough), it no longer comes back after its death until the fragment has been used (Trivia).
    /// [choix] 1.5 s rise slowing down, golden dust and light, then a burst and the Birb appears at that spot
    /// (no second Birb if it is already there: the fragment is still consumed and unlocks its return). Same rules
    /// in all modes.
    /// </summary>
    public class ProfanedCoreFragment : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/ProfanedBirb/ProfanedCoreFragment";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 36;
            Item.maxStack = 1;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = Item.useAnimation = 20;
            Item.consumable = true;
            Item.value = 0;
            Item.UseSound = SoundID.Item4;
            Item.shoot = ModContent.ProjectileType<ProfanedCoreFragmentProjectile>();
            Item.shootSpeed = 0f;
            Item.noUseGraphic = true;
        }

        public override bool CanUseItem(Player player) =>
            DownedBossSystem.downedProvidence && !ProfanedBirbSystem.FragmentUsed
            && player.ownedProjectileCounts[Item.shoot] == 0;

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center, new Vector2(0f, -4f), type, 0, 0f, player.whoAmI);
            return false;
        }
    }

    /// <summary>The fragment that flies up then spawns the Profaned Birb.</summary>
    public class ProfanedCoreFragmentProjectile : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/ProfanedBirb/ProfanedCoreFragmentProjectile";

        private const int Duration = 90;

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 36;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Duration;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            Projectile.rotation += 0.05f + 0.25f * (1f - Projectile.timeLeft / (float)Duration);
            float glow = 1f - Projectile.timeLeft / (float)Duration;
            Lighting.AddLight(Projectile.Center, 1.2f * (0.4f + glow), 0.9f * (0.4f + glow), 0.4f * (0.4f + glow));
            if (Main.rand.NextFloat() < 0.3f + glow)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0f, 0f, 0, default, 1.2f + glow);
                d.noGravity = true;
                d.velocity *= 0.5f + glow * 2f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 50; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0f, 0f, 0, default, 2f);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(8f, 8f);
            }
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            ProfanedBirbSystem.FragmentUsed = true;
            int birb = ModContent.NPCType<ProfanedBirb>();
            if (!NPC.AnyNPCs(birb))
            {
                int n = NPC.NewNPC(Projectile.GetSource_FromThis(), (int)Projectile.Center.X, (int)Projectile.Center.Y, birb);
                if (n < Main.maxNPCs && Main.npc[n].active)
                {
                    Main.npc[n].homeless = true;
                    var text = NetworkText.FromKey("Mods.CalamityFandom.NPCs.ProfanedBirb.Arrived");
                    if (Main.netMode == NetmodeID.Server)
                        ChatHelper.BroadcastChatMessage(text, new Color(50, 125, 255));
                    else
                        Main.NewText(text.ToString(), 50, 125, 255);
                }
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// World state: fragment used, and Birb already came once (its return after its death then requires the fragment).
    /// </summary>
    public class ProfanedBirbSystem : ModSystem
    {
        public static bool FragmentUsed;
        public static bool BirbSeen;

        public override void ClearWorld() => FragmentUsed = BirbSeen = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (FragmentUsed)
                tag["fragmentUsed"] = true;
            if (BirbSeen)
                tag["birbSeen"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            FragmentUsed = tag.ContainsKey("fragmentUsed");
            BirbSeen = tag.ContainsKey("birbSeen");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(FragmentUsed);
            writer.Write(BirbSeen);
        }

        public override void NetReceive(BinaryReader reader)
        {
            FragmentUsed = reader.ReadBoolean();
            BirbSeen = reader.ReadBoolean();
        }

        public override void PostUpdateNPCs()
        {
            if (!BirbSeen && NPC.AnyNPCs(ModContent.NPCType<ProfanedBirb>()))
                BirbSeen = true;
        }
    }
}
