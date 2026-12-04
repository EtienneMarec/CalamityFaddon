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
    /// Wiki : Profaned Core Fragment.txt — lâché par Providence au premier kill (infobox de Providence, loot.json). Une
    /// seule utilisation par monde, seulement après Providence : le fragment s'envole en brillant puis fait apparaître le
    /// Profaned Birb, qui peut alors emménager. Si le Birb est arrivé autrement avant (la page du Birb : Providence vaincue
    /// et une maison suffisent), il ne revient plus après sa mort tant que le fragment n'a pas été utilisé (Trivia).
    /// [choix] Montée de 1,5 s en ralentissant, poussière dorée et lumière, puis éclat et apparition du Birb à cet endroit
    /// (pas de second Birb s'il est déjà là : le fragment est quand même consommé et débloque son retour). Mêmes règles
    /// dans tous les modes.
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

    /// <summary>Le fragment qui s'envole puis fait apparaître le Profaned Birb.</summary>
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
    /// État du monde : fragment utilisé, et Birb déjà venu une fois (son retour après sa mort demande alors le fragment).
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
