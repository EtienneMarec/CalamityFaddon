using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki: Defiled One.txt — no more wing flight or multiple jumps; a new double jump instead.
    /// [choix] The new double jump is the Cloud in a Bottle's. Source (DWN-∞, Zero) not done yet.
    /// </summary>
    public class DefiledOne : WikiDebuff
    {
        protected override void UpdatePlayer(Player player) => player.GetModPlayer<WikiDebuffs1203Player>().Defiled = true;
    }

    /// <summary>
    /// Wiki: Eradication.txt — no regeneration; -120 HP/s and -100% damage reduction (player), -1000 HP/s and
    /// -100% damage reduction (enemy). [choix] Infobox values (the text says 80 and 600).
    /// </summary>
    public class Eradication : WikiDebuff
    {
        protected override int PlayerLoss => 120;
        protected override int NPCLoss => 1000;

        protected override void UpdatePlayer(Player player) => player.endurance = 0f;

        protected override void UpdateNPC(NPC npc, int buffTime) => npc.Calamity().DR = 0f;
    }

    /// <summary>Wiki: Flight Curse.txt — wings no longer work, no form of flight at all.</summary>
    public class FlightCurse : WikiDebuff
    {
        protected override void UpdatePlayer(Player player) => player.GetModPlayer<WikiDebuffs1203Player>().NoFlight = true;
    }

    /// <summary>
    /// Wiki: Omnislime.txt — not a single debuff: Shadowflame, Slimed, Vaporfied and Whispering Death together.
    /// [choix] The debuff applies all four while it lasts (plus the Omnislime icon).
    /// </summary>
    public class Omnislime : WikiDebuff
    {
        protected override void UpdatePlayer(Player player)
        {
            player.AddBuff(BuffID.ShadowFlame, 2);
            player.AddBuff(BuffID.Slimed, 2);
            player.AddBuff(ModContent.BuffType<Vaporfied>(), 2);
            player.AddBuff(ModContent.BuffType<WhisperingDeath>(), 2);
        }

        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            npc.AddBuff(BuffID.ShadowFlame, 2);
            npc.AddBuff(BuffID.Slimed, 2);
            npc.AddBuff(ModContent.BuffType<Vaporfied>(), 2);
            npc.AddBuff(ModContent.BuffType<WhisperingDeath>(), 2);
        }
    }

    /// <summary>
    /// Wiki: Punishment.txt — -1 max HP per second, movement speed -50%, no more flight; once removed, max HP
    /// comes back at 1 per second. Source (Profaned Desert) not done yet. [choix] At most -90% of max HP.
    /// </summary>
    public class Punishment : WikiDebuff
    {
        protected override void UpdatePlayer(Player player)
        {
            var p = player.GetModPlayer<WikiDebuffs1203Player>();
            p.Punished = true;
            p.NoFlight = true;
            player.moveSpeed *= 0.5f;
            player.maxRunSpeed *= 0.5f;
            player.accRunSpeed *= 0.5f;
        }
    }

    public class WikiDebuffs1203Player : ModPlayer
    {
        public bool Defiled, NoFlight, Punished;
        /// <summary>Max HP lost under Punishment (comes back at 1 per second afterwards).</summary>
        public int PunishedLife;
        private int punishTimer;

        public override void ResetEffects() => Defiled = NoFlight = Punished = false;

        public override void PostUpdateEquips()
        {
            if (++punishTimer >= 60)
            {
                punishTimer = 0;
                if (Punished)
                    PunishedLife = Math.Min(PunishedLife + 1, (int)(Player.statLifeMax * 0.9f));
                else if (PunishedLife > 0)
                    PunishedLife--;
            }
            Player.statLifeMax2 = Math.Max(1, Player.statLifeMax2 - PunishedLife);
            if (Defiled || NoFlight)
            {
                Player.wingTimeMax = 0;
                Player.wingTime = 0f;
                Player.wings = 0;
                Player.rocketTime = 0;
                Player.rocketTimeMax = 0;
                Player.carpet = false;
            }
            if (Defiled)
            {
                // [technique] Terraria's jumps are cut; those from other mods are not affected
                foreach (ExtraJump jump in new[] { ExtraJump.SandstormInABottle, ExtraJump.BlizzardInABottle, ExtraJump.FartInAJar,
                    ExtraJump.TsunamiInABottle, ExtraJump.UnicornMount, ExtraJump.SantankMount, ExtraJump.GoatMount, ExtraJump.BasiliskMount })
                    Player.GetJumpState(jump).Disable();
                Player.GetJumpState(ExtraJump.CloudInABottle).Enable();
            }
        }

        public override void PostUpdateMiscEffects()
        {
            if (NoFlight)
            {
                Player.wingTimeMax = 0;
                Player.wingTime = 0f;
                Player.empressBrooch = false;
            }
        }

        public override void UpdateDead() => PunishedLife = 0;

        public override void SaveData(TagCompound tag)
        {
            if (PunishedLife > 0)
                tag["punishedLife"] = PunishedLife;
        }

        public override void LoadData(TagCompound tag) => PunishedLife = tag.GetInt("punishedLife");
    }
}
