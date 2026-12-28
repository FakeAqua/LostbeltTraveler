using LostbeltTraveler.Buffs.Debuffs;
using LostbeltTraveler.Cooldowns;
using LostbeltTraveler.Core;
using LostbeltTraveler.Core.Cooldowns;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Keybinds;
using LostbeltTraveler.Items.Accessories;
using LostbeltTraveler.Projs.General;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Players
{
    public partial class LostbeltPlayer : ModPlayer
    {
        public bool IsInsecpting = false;
        public int InsecptingItemID = 0;
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if(LostbeltKeybinds.InspectionKeybind.JustPressed&&!IsInsecpting&&!LostbeltKeybinds.InspectionKeybind.JustReleased&&Player.IsInInventory()&&Main.HoverItem.IsLegal())
            {
                IsInsecpting = true;
                InsecptingItemID = Main.HoverItem.type;
            }
            else
            if(LostbeltKeybinds.InspectionKeybind.JustPressed&&IsInsecpting&&!LostbeltKeybinds.InspectionKeybind.JustReleased)
            {
                IsInsecpting = false;
            }
            if (LostbeltNetInput.ParryCurrent)
            {
                ParryShieldHelper();
            }
            if (LostbeltNetInput.SkillJustPressed)
            {
                if (!Player.HasCooldown<VanguardEmblemCooldown>() && emblemVanguard)
                {
                    Player.GetImmnue(ImmunityCooldownID.General, GetSeconds(EmblemVanguard.InvinceTime), false);
                    ScarletSound(LostbeltSoundAssets.GrabCharge, Player.Center, instances: 0);
                    Player.AddCooldown(ScarletContent.CooldownType<VanguardEmblemCooldown>(), GetSeconds(EmblemVanguard.Cooldown + EmblemVanguard.InvinceTime));
                    for (int i = 0; i < 30; i++)
                        ECSParticle.TurbulenceShinyOrb(Player.Center.ToRandCirclePos(15), 2.4f, Color.White, 120, 1, 0.3f, RandRotTwoPi);
                    new GeneralMountedPlayerParticle(LostbeltModAssets.Particle_RingShiny.Value, Color.White, 0, .24f, .8f, GetSeconds(3), Player.whoAmI, BlendState.Additive).Spawn();
                }
                if (desterrennacht)
                {
                    int c = 0;
                    foreach (var tar in Main.ActiveNPCs)
                    {
                        if (!tar.CanBeChasedBy())
                            continue;
                        if ((Player.Center - tar.Center).LengthSquared() > 600f * 600f)
                            continue;
                        if (!tar.HasBuff<CursedHeavy>())
                            continue;
                        int index = tar.FindBuffIndex(BuffType<CursedHeavy>());
                        c++;
                        tar.DelBuff(index);
                        Projectile.NewProjectileDirect(Player.GetSource_FromThis(), tar.Center, RandVelTwoPi(10, 13), ProjectileType<DesterrannachtCursedBullet>(), 0, 0, Player.whoAmI);
                    }
                    if (c > 0)
                    {
                        ScarletSound(LostbeltSoundAssets.Gaia_Charge, Player.Center);
                        Player.AddBuff(BuffType<CursedHeavy>(), GetSeconds(60));
                        desterrannachtStack += c;
                        if (desterrannachtStack > 10)
                            desterrannachtStack = 10;
                        CombatText.NewText(Player.Hitbox, Color.Azure, $"(-{0.25 * desterrannachtStack}/帧)", false, true);
                    }
                }
            }
            if (LostbeltNetInput.ActionJustPressed)
            {
                if (tacticalExecution)
                    tacticalExecutionInputCache = 60;
            }
        }
    }
}
