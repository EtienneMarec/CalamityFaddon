using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Elements
{
    /// <summary>
    /// Elemental affinities of the player (WikiData/elements.json -> armors): the full armor set (helmet, chestplate
    /// and leggings whose class starts with the set's prefix) gives its resistances (50% damage) and
    /// vulnerabilities (200%) against enemies' elemental attacks (ElementData.AttackElements).
    /// </summary>
    public class ElementArmorPlayer : ModPlayer
    {
        /// <summary>Current affinity (-1 resistant, +1 vulnerable), null without an elemental set.</summary>
        public sbyte[] Affinity;

        public override void PostUpdateEquips()
        {
            Affinity = null;
            string head = Player.armor[0].ModItem?.Name, body = Player.armor[1].ModItem?.Name, legs = Player.armor[2].ModItem?.Name;
            if (head == null || body == null || legs == null)
                return;
            foreach (var (prefix, row) in ElementData.ArmorAffinity)
            {
                if (head.StartsWith(prefix, System.StringComparison.Ordinal) && body.StartsWith(prefix, System.StringComparison.Ordinal)
                    && legs.StartsWith(prefix, System.StringComparison.Ordinal))
                {
                    Affinity = row;
                    return;
                }
            }
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (Affinity != null)
                modifiers.FinalDamage *= ElementData.Multiplier(ElementData.AttackElements(npc.type), Affinity);
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (Affinity != null)
                modifiers.FinalDamage *= ElementData.Multiplier(ElementGlobalProjectile.Of(proj), Affinity);
        }
    }
}
