using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.General
{
    public class FragmentLight : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Typeless;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public float OverallProgress => EaseOutCubic(Utils.GetLerpValue(0, 10 * Projectile.MaxUpdates, SpawnProgress, true));
        public ref float Timer => ref Projectile.ai[0];
        public ref float SpawnProgress => ref Projectile.ai[2];

        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(20);
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 5;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 3;
            Projectile.SetupImmnuity(Projectile.MaxUpdates * 10);
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            SpawnProgress++;
            Timer++;
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.ai[1] == 1)
            {
                Timer++;
                NPC target = Projectile.Center.FindClosestTarget(600, false, false);
                Vector2 TargetVelocity = Projectile.velocity * .1f;
                if (target.IsLegal())
                {
                    Vector2 vel = Projectile.Center.GetNormalVector2(target.Center);
                    TargetVelocity = vel * 16f;
                }
                float p = Utils.GetLerpValue(0, Projectile.MaxUpdates * 15, Timer, true);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, TargetVelocity, .05f);

            }
            else
            {
                Timer++;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.velocity * .9f, .12f);
                if (Timer > Projectile.MaxUpdates * 5)
                {
                    Projectile.ai[1] = 1;
                    Timer = 0;
                }
            }
            base.ProjAI();
        }
        public override bool PreKill(int timeLeft)
        {
            return base.PreKill(timeLeft);
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D starShape = TextureAssets.Projectile[ProjectileID.FairyQueenMagicItemShot].Value;
            Vector2 starOri = starShape.Size() / 2f;
            int length = Projectile.oldPos.Length;
            for (int i = length - 1; i >= 0; i--)
            {
                float p = (float)i / (length - 1);
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float opac = Lerp(1f, 0f, EaseOutCubic(p));

                float oldRotSharpTear = Projectile.oldRot[i] - PiOver2;
                Vector2 sharpScale = new Vector2(1f, 1.1f) * Lerp(1, .6f, EaseOutCubic(p)) * Projectile.scale * OverallProgress;
                float opacSharp = Lerp(1, .0f, p);
                Color c2 = Color.Lerp(Color.LightSkyBlue, Color.RoyalBlue, p);
                SB.FastDraw(starShape, oldPos, c2 * opacSharp, oldRotSharpTear, starOri, sharpScale * 1.1f);
                opacSharp = Lerp(1, 0, EaseOutCubic(p));
                c2 = Color.Lerp(Color.SkyBlue, Color.CornflowerBlue, p);
                sharpScale = new Vector2(1f, 1.1f) * Lerp(1, .8f, EaseOutCubic(p)) * Projectile.scale * OverallProgress;
                SB.FastDraw(starShape, oldPos, c2.ToAddColor(50) * opacSharp, oldRotSharpTear, starOri, sharpScale * 1f);

                if (i == 0)
                {
                    Texture2D sharp = LostbeltModAssets.Particle_SharpTear;
                    Vector2 glowSharpScale = new Vector2(.10f, 1.5f) * Projectile.scale * OverallProgress;
                    SB.FastDraw(sharp, oldPos, Color.LightSkyBlue.ToAddColor(), 0, sharp.Size() / 2f, glowSharpScale);
                    SB.FastDraw(sharp, oldPos, Color.LightSkyBlue.ToAddColor(), PiOver2, sharp.Size() / 2f, glowSharpScale);
                    SB.FastDraw(starShape, oldPos, Color.White * opac * opac, oldRotSharpTear, starOri, sharpScale);
                }
            }
            return false;
        }
    }
}
