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
    /// Wiki : Defiled One.txt — plus de vol aux ailes ni de sauts multiples ; un nouveau double saut à la place.
    /// [choix] Le nouveau double saut est celui de la Cloud in a Bottle. Source (DWN-∞, Zero) pas encore faite.
    /// </summary>
    public class DefiledOne : WikiDebuff
    {
        protected override void UpdatePlayer(Player player) => player.GetModPlayer<WikiDebuffs1203Player>().Defiled = true;
    }

    /// <summary>
    /// Wiki : Eradication.txt — pas de régénération ; -120 PV/s et -100 % de réduction des dégâts (joueur), -1000 PV/s et
    /// -100 % de réduction des dégâts (ennemi). [choix] Valeurs de l'infobox (le texte dit 80 et 600).
    /// </summary>
    public class Eradication : WikiDebuff
    {
        protected override int PlayerLoss => 120;
        protected override int NPCLoss => 1000;

        protected override void UpdatePlayer(Player player) => player.endurance = 0f;

        protected override void UpdateNPC(NPC npc, int buffTime) => npc.Calamity().DR = 0f;
    }

    /// <summary>Wiki : Flight Curse.txt — les ailes ne marchent plus, plus aucune forme de vol.</summary>
    public class FlightCurse : WikiDebuff
    {
        protected override void UpdatePlayer(Player player) => player.GetModPlayer<WikiDebuffs1203Player>().NoFlight = true;
    }

    /// <summary>
    /// Wiki : Omnislime.txt — pas un debuff unique : Shadowflame, Slimed, Vaporfied et Whispering Death ensemble.
    /// [choix] Le debuff applique les quatre tant qu'il dure (icône Omnislime en plus).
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
    /// Wiki : Punishment.txt — -1 PV max par seconde, vitesse de déplacement -50 %, plus de vol ; une fois retiré, les PV max
    /// reviennent à 1 par seconde. Source (Profaned Desert) pas encore faite. [choix] Au plus -90 % des PV max.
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
        /// <summary>PV max perdus sous Punishment (reviennent à 1 par seconde ensuite).</summary>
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
                // [technique] Sauts de Terraria coupés ; ceux d'autres mods ne sont pas touchés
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
