using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;

namespace LostbeltTraveler.Projs.Magic
{
    public class KiraStarStar : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            base.ExSD();
        }
        public override void ProjAI()
        {
            base.ProjAI();
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
