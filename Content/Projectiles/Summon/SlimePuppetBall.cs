using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod.Items.Weapons.Summon;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Projectiles.Summon
{
    /// <summary>
    /// Rework of the "Slime Puppet Staff" page (Calamity item) in Full Fandom ([choix] 31/10, Calamity++ keeps Calamity's weapon): "Summons a
    /// slime ball that follows your cursor. Slime balls will connect to eachother when close". Button held: the ball
    /// follows the cursor (like the Magic Missile); released: it freezes. At most 10 balls (the oldest disappears),
    /// no minion slot. Frozen balls about 2.5 blocks from each other are linked; balls and links
    /// deal no damage but stop walking enemies (SlimePuppetBarrier).
    /// </summary>
    public class SlimePuppetBall : ModProjectile
    {
        public const int MaxBalls = 10;
        /// <summary>"Approximately 2.5 blocks" between two balls (edges), i.e. about 3.9 blocks between centers.</summary>
        public const float LinkDistance = 2.5f * 16f + 22f;
        private const float FollowSpeed = 12f;

        /// <summary>ai[0]: 0 while it follows the cursor, 1 once frozen.</summary>
        public bool Stuck => Projectile.ai[0] == 1f;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // The oldest disappears beyond 10
            var mine = new List<Projectile>();
            foreach (var p in Main.ActiveProjectiles)
                if (p.type == Type && p.owner == Projectile.owner && p.whoAmI != Projectile.whoAmI)
                    mine.Add(p);
            if (mine.Count >= MaxBalls)
            {
                mine.Sort((a, b) => a.identity.CompareTo(b.identity));
                mine[0].Kill();
            }
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<SlimePuppetStaff>() && !Stuck)
            {
                Projectile.Kill();
                return;
            }
            // Stays as long as the player is there; disappears if the mode changes (reload) or if they go far away
            if (FandomMode.IsFull && Projectile.Distance(owner.Center) < 3000f)
                Projectile.timeLeft = 2;
            Projectile.frame = Stuck ? 1 : 0;
            if (Stuck)
            {
                Projectile.velocity = Vector2.Zero;
                return;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            if (!owner.channel)
            {
                Projectile.ai[0] = 1f;
                Projectile.velocity = Vector2.Zero;
                Projectile.netUpdate = true;
                return;
            }
            Vector2 toMouse = Main.MouseWorld - Projectile.Center;
            Vector2 wanted = toMouse.Length() < FollowSpeed ? toMouse : Vector2.Normalize(toMouse) * FollowSpeed;
            if (Vector2.Distance(Projectile.velocity, wanted) > 0.5f)
                Projectile.netUpdate = true;
            Projectile.velocity = wanted;
        }

        /// <summary>Links between the frozen balls of a single player.</summary>
        public static IEnumerable<(Vector2 a, Vector2 b)> Links()
        {
            int type = ModContent.ProjectileType<SlimePuppetBall>();
            var balls = new List<Projectile>();
            // (iterator method: no Main.ActiveProjectiles here)
            for (int k = 0; k < Main.maxProjectiles; k++)
                if (Main.projectile[k].active && Main.projectile[k].type == type && Main.projectile[k].ai[0] == 1f)
                    balls.Add(Main.projectile[k]);
            for (int i = 0; i < balls.Count; i++)
                for (int j = i + 1; j < balls.Count; j++)
                    if (balls[i].owner == balls[j].owner && balls[i].Distance(balls[j].Center) <= LinkDistance)
                        yield return (balls[i].Center, balls[j].Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            // Links are drawn by the oldest ball of each pair (only once)
            if (Stuck)
            {
                foreach (var p in Main.ActiveProjectiles)
                {
                    if (p.type != Type || p.ai[0] != 1f || p.owner != Projectile.owner || p.identity <= Projectile.identity
                        || p.Distance(Projectile.Center) > LinkDistance)
                        continue;
                    DrawLink(Projectile.Center, p.Center, lightColor);
                }
            }
            Rectangle frame = texture.Frame(1, Main.projFrames[Type], 0, Projectile.frame, 0, -2);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, lightColor, 0f, frame.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }

        /// <summary>Link: pink slime strip (sprite color), slightly translucent.</summary>
        private static void DrawLink(Vector2 a, Vector2 b, Color light)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 diff = b - a;
            float length = diff.Length();
            Color color = new Color(230, 110, 180).MultiplyRGBA(light) * 0.85f;
            Main.EntitySpriteDraw(pixel, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, diff.ToRotation(),
                new Vector2(0f, 0.5f), new Vector2(length, 6f), SpriteEffects.None);
        }
    }

    /// <summary>The wiki's Slime Puppet Staff (Full Fandom): places balls instead of summoning Calamity's puppets.</summary>
    public class SlimePuppetStaffFandom : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<SlimePuppetStaff>();

        public override void SetDefaults(Item item)
        {
            if (!FandomMode.IsFull)
                return;
            item.channel = true;
            item.autoReuse = false;
            item.shoot = ModContent.ProjectileType<SlimePuppetBall>();
            item.shootSpeed = 0f;
        }

        public override bool Shoot(Item item, Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!FandomMode.IsFull)
                return true;
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<SlimePuppetBall>(), 0, 0f, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// "Slime balls and supports do not deal damage, but will prevent enemies from walking through them": an enemy that
    /// walks (subject to tiles, not a boss) and enters a ball or a link is put back to its previous position.
    /// </summary>
    public class SlimePuppetBarrier : GlobalNPC
    {
        public override void PostAI(NPC npc)
        {
            if (!FandomMode.IsFull || npc.friendly || npc.townNPC || npc.boss || npc.noTileCollide || npc.lifeMax <= 5)
                return;
            int type = ModContent.ProjectileType<SlimePuppetBall>();
            bool blocked = false;
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.type == type && p.ai[0] == 1f && p.Hitbox.Intersects(npc.Hitbox))
                {
                    blocked = true;
                    break;
                }
            }
            if (!blocked)
            {
                float point = 0f;
                foreach (var (a, b) in SlimePuppetBall.Links())
                {
                    if (Collision.CheckAABBvLineCollision(npc.position, npc.Size, a, b, 6f, ref point))
                    {
                        blocked = true;
                        break;
                    }
                }
            }
            if (!blocked)
                return;
            npc.position.X = npc.oldPosition.X;
            npc.velocity.X = 0f;
        }
    }
}
