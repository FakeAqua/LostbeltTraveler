using LostbeltTraveler.Core.Cooldowns;
using LostbeltTraveler.Globals.Graphics.Particles;
using Terraria;

namespace LostbeltTraveler.Cooldowns
{
    public class StardustBlessingCooldown : ScarletCooldown
    {
        public override string Texture_OutLine => LostbeltModAssets.InvisAsset.Path;
        public override Color BackgroundColor => Color.Black;
        public override void Update(Player player)
        {
            player.statDefense += 8;
            if (player.miscCounter % 5 == 0)
            {
                Vector2 GenPos = player.Center.ToRandCirclePos(15);
                Color Firecolor = RandLerpColor(Color.SkyBlue, Color.LightSkyBlue);
                new StarLine(GenPos, Main.rand.NextFloat(MathHelper.TwoPi), Firecolor, 25, 0.05f, 1f).Spawn();
            }
        }
    }
}
