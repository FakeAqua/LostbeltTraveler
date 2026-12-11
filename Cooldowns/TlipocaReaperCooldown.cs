using LostbeltTraveler.Core.Cooldowns;
using Terraria;
using Terraria.Audio;

namespace LostbeltTraveler.Cooldowns
{
    public class TlipocaReaperCooldown : ScarletCooldown
    {
        public override Color BackgroundColor => Color.Lerp(Color.DarkRed, Color.Black, .6f);
        public override void Update(Player player)
        {
            base.Update(player);
        }
        public override SoundStyle? DeactiveSound => LostbeltSoundAssets.Gaia_Explosion with { Volume = .0f };
        public override void OnKill(Player player)
        {
            player.Lostbelt().maidReaperHealTime = 0;
        }

    }
}
