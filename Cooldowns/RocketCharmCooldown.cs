using LostbeltTraveler.Core.Cooldowns;
using Terraria;

namespace LostbeltTraveler.Cooldowns
{
    public class RocketCharmCooldown : ScarletCooldown
    {
        public override Color BackgroundColor => Color.DarkGreen;
        public override string Texture_OutLine => LostbeltModAssets.InvisAsset.Path;
        public override void Update(Player player)
        {
            player.Lostbelt().lifeRegenPool += player.Lostbelt().rocketCharmLevel == 1 ? 4 : 8;
        }
        public override void OnKill(Player player)
        {
            base.OnKill(player);
        }
    }
}
