using LostbeltTraveler.Globals.Classes;
using Terraria;

namespace LostbeltTraveler.Projs.General
{
    public class TimelessTravelerSoulFire : LostbeltProjs
    {
        public ref float Timer => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(2);
            Main.projFrames[Type] = 5;
        }
        public int FireIndex
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[1] = value;
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public float OverallProgress = 0;
        public override void ProjAI()
        {
            if (Owner.Lostbelt().timelessTravelerMagic)
            {
                Projectile.timeLeft = 51;
            }
            Projectile.AddFrames(8);
            float anglePos = (FireIndex / 7f) * TwoPi;
            Vector2 idlePos = anglePos.ToRotationVector2() * OverallProgress * 140f + Owner.MountedCenter;
            Projectile.velocity = Projectile.Center.GetNormalVector2(idlePos) * 8f;
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 ori);
            Rectangle frame = Projectile.FastFrame(true);
            ori = frame.Size() / 2f;
            SpriteEffects flipSprite = Owner.direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            SB.Draw(projTex, drawPos, frame, Color.White, Projectile.rotation, ori, Projectile.scale, flipSprite, 0);
            return false;
        }
    }
}
