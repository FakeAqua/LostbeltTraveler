using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Executor.ColdSteel
{
    public class JoustingShadowExecutorScythe:LostbeltProjs,IPixelatedRenderer
    {
        public override string Texture => GetVanillaAssetPath(VanillaAsset.Projectile, ProjectileID.DeathSickle);
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(32);
        }
        public override void ExSD()
        {
            base.ExSD();
        }
        public override void ProjAI()
        {
            base.ProjAI();
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public void RenderPixelated(SpriteBatch spriteBatch)
        {
            
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
