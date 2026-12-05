using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Weapons.Magic;
using Terraria.ModLoader;

namespace LostbeltTraveler.Projs.Magic
{
    public class AbyssalWorldHeldProj : LostbeltHeldProj
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override int OriginalItemID => ItemType<AbyssalWorld>();
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting();
        }
        public override void ExSD()
        {
            Projectile.SetUpHeldProj(10);
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            base.ProjAI();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
