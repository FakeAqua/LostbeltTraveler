using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Items.Weapons.Executor.ColdSteel;

namespace LostbeltTraveler.Projs.Executor.ColdSteel
{
    public class StellaHeldProj : LostbeltHeldProj
    {
        public override string Texture => GetInstance<Stella>().Texture;
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override void ExSD()
        {
            base.ExSD();
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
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
