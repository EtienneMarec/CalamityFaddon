using System;
using CalamityMod.CalPlayer;
using CalamityMod.Projectiles.Environment;
using CalamityMod.Tiles.Abyss;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Common.Systems
{
    /// <summary>
    /// Wiki : Steam Geyser.txt — les Steam Geysers de Calamity (Sulphurous Sea) « shoot steam upwards when directly below a
    /// player » : la vapeur ne sort plus à intervalles réguliers mais quand un joueur est juste au-dessus ; elle fait
    /// {{dv|30|48}} dégâts, inflige Poisoned 2 s (3 s chez Calamity) et « will launch the player upwards ».
    /// [choix, à valider] Les deux modes ; « juste au-dessus » : le joueur dans la largeur du geyser (2 blocs, plus un de
    /// chaque côté), jusqu'à 20 blocs plus haut, sans bloc entre les deux ; jet comme celui de Calamity (une bouffée sur
    /// trois ticks), pas pendant un boss (comme Calamity) ; propulsion : vitesse verticale de 12 vers le haut.
    /// [technique] Calamity crée ses bouffées dans NearbyEffects avec une source WorldEvent sans contexte : elles sont
    /// supprimées à leur création, et les nôtres portent le contexte « WikiSteamGeyser ».
    /// </summary>
    public class SteamGeyserWiki : GlobalTile
    {
        public const string Context = "WikiSteamGeyser";
        public const float Launch = 12f;

        public static bool IsGeyser(int type) => type == ModContent.TileType<SteamGeyser1>()
            || type == ModContent.TileType<SteamGeyser2>() || type == ModContent.TileType<SteamGeyser3>();

        public override void NearbyEffects(int i, int j, int type, bool closer)
        {
            if (Main.gamePaused || !IsGeyser(type) || CalamityPlayer.areThereAnyDamnBosses)
                return;
            Tile t = Main.tile[i, j];
            if (t.TileFrameX % 36 != 0 || t.TileFrameY % 36 != 0)
                return;
            Player player = Main.LocalPlayer;
            if (!player.active || player.dead)
                return;
            // Même point de sortie que Calamity
            Vector2 spawn = new(i * 16f + 24f, j * 16f - 4f);
            bool above = player.Bottom.Y <= j * 16f && player.Bottom.Y >= j * 16f - 20 * 16f
                && player.Right.X >= i * 16f - 16f && player.Left.X <= i * 16f + 48f;
            if (!above || !Collision.CanHitLine(spawn, 1, 1, player.position, player.width, player.height) || !Main.rand.NextBool(3))
                return;
            Vector2 velocity = -Vector2.UnitY.RotatedByRandom(0.11f) * Main.rand.NextFloat(4.8f, 8.1f);
            velocity.Y -= Main.rand.Next(3, 6);
            Projectile.NewProjectile(new EntitySource_WorldEvent(Context), spawn, velocity, ModContent.ProjectileType<HotSteam>(),
                Dv.ProjDamage(30, 48, 48, 48), 0f);
        }
    }

    public class SteamGeyserSteam : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ModContent.ProjectileType<HotSteam>();

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            // Bouffées périodiques de Calamity : remplacées par celles de SteamGeyserWiki
            if (source is EntitySource_WorldEvent { Context: null })
                projectile.active = false;
        }

        public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info)
        {
            // Calamity vient de mettre Poisoned 3 s : 2 s d'après la page
            int b = target.FindBuffIndex(BuffID.Poisoned);
            if (b >= 0 && target.buffTime[b] == 180)
                target.buffTime[b] = 120;
            target.velocity.Y = Math.Min(target.velocity.Y, -SteamGeyserWiki.Launch);
        }
    }
}
