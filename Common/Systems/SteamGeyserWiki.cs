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
    /// Wiki: Steam Geyser.txt — Calamity's Steam Geysers (Sulphurous Sea) "shoot steam upwards when directly below a
    /// player": the steam no longer comes out at regular intervals but when a player is right above; it deals
    /// {{dv|30|48}} damage, inflicts Poisoned for 2 s (3 s in Calamity) and "will launch the player upwards".
    /// [choix, to be validated] Both modes; "right above": the player within the geyser's width (2 blocks, plus one on
    /// each side), up to 20 blocks higher, with no block in between; jet like Calamity's (one puff every
    /// three ticks), not during a boss (like Calamity); launch: vertical speed of 12 upwards.
    /// [technique] Calamity creates its puffs in NearbyEffects with a WorldEvent source without context: they are
    /// removed on creation, and ours carry the "WikiSteamGeyser" context.
    /// </summary>
    public class SteamGeyserWiki : GlobalTile
    {
        public const string Context = "WikiSteamGeyser";
        public const float Launch = 12f;

        public static bool IsGeyser(int type) => type == ModContent.TileType<SteamGeyser1>()
            || type == ModContent.TileType<SteamGeyser2>() || type == ModContent.TileType<SteamGeyser3>();

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(t =>
        {
            // A puff without context (Calamity's timer) disappears at once; ours, with the context, stays
            int steam = ModContent.ProjectileType<HotSteam>();
            // (checked one at a time: the slot freed by the first puff is reused by the second)
            int theirs = Projectile.NewProjectile(new EntitySource_WorldEvent(), Vector2.Zero, Vector2.Zero, steam, 10, 0f);
            bool removed = !Main.projectile[theirs].active;
            Main.projectile[theirs].active = false;
            int ours = Projectile.NewProjectile(new EntitySource_WorldEvent(Context), Vector2.Zero, Vector2.Zero, steam, 10, 0f);
            bool kept = Main.projectile[ours].active;
            Main.projectile[ours].active = false;
            t.Expect(removed && kept && IsGeyser(ModContent.TileType<SteamGeyser2>()),
                $"Steam Geyser : jet de Calamity retiré ({removed}), jet déclenché par le joueur gardé ({kept})");
        });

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
            // Same exit point as Calamity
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
            // Calamity's periodic puffs: replaced by those of SteamGeyserWiki
            if (source is EntitySource_WorldEvent { Context: null })
                projectile.active = false;
        }

        public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info)
        {
            // Calamity just applied Poisoned for 3 s: 2 s according to the page
            int b = target.FindBuffIndex(BuffID.Poisoned);
            if (b >= 0 && target.buffTime[b] == 180)
                target.buffTime[b] = 120;
            target.velocity.Y = Math.Min(target.velocity.Y, -SteamGeyserWiki.Launch);
        }
    }
}
