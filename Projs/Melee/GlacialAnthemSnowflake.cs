using Humanizer;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Executor.Thrown;
using Microsoft.Build.Construction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    internal class GlacialAnthemSnowflake:LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => GetInstance<FrostHammerExecution>().Texture;
        public ref float Timer => ref Projectile.ai[0];
        public float OverallScale = 0;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(25);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.MaxUpdates = 2;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            base.ExSD();
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Timer++;
            OverallScale = Lerp(OverallScale, 1, 0.12f);
            float progress = 1-Utils.GetLerpValue(0f, Projectile.MaxUpdates * 20f, Timer, true);
            Projectile.rotation += Lerp(.05f,.2f,progress) * (Projectile.velocity.X > 0 ? 1 : -1);
            Projectile.velocity *= .94f;
if (Main.rand.NextBool())
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(16) - Projectile.velocity, Projectile.velocity / 2f,
                    RandLerpColor(Color.SkyBlue, Color.White), 40, RandRotTwoPi, .65f, 0.35f * Main.rand.NextFloat(.9f, 1.1f), Main.rand.NextBool(), BlendState.Additive);
            if (Main.rand.NextBool())
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(16, 32), Vector2.UnitY * 2, RandLerpColor(Color.RoyalBlue, Color.CornflowerBlue), 40, 1, 0.74f, 0.2f);

            if (Timer > Projectile.MaxUpdates * 30f)
            {
                Projectile.Kill();
            }
        }
        public override bool? CanDamage()
        {
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for(int i =0;i<5;i++)
            {
                    float args = Projectile.rotation+ (TwoPi / 5f * i);
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, args.ToRotationVector2() * 8, 
                    ProjectileType<GlacialAnthemBullet>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                proj.ai[1] = 1;
                proj.tileCollide = false;
                proj.penetrate = 1;
                for (int j =0;j<16;j++)
                {
                    ECSParticle.LightntingGlow(Projectile.Center.ToRandCirclePos(5), args.ToRotationVector2() * Main.rand.NextFloat() * 8f, Color.LightSkyBlue, 40, 1, 0.4f);
                }
            }
             float scale = .42f;
            ECSParticle.CrossGlow(Projectile.Center, Color.RoyalBlue, 45, 1, scale, 0.1f, BlendState.Additive);
            ECSParticle.CrossGlow(Projectile.Center, Color.SkyBlue, 45, 1, scale * .95f, 0.1f, BlendState.Additive);
            ECSParticle.CrossGlow(Projectile.Center, Color.White, 45, 1, scale * .9f, 0.1f, BlendState.Additive);

            for (int i = 0; i < 16; i++)
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f), RandVelTwoPi(0f, 9f), RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .64f, 0.2f, BlendState.Additive);
            for (int i = 0; i < 16; i++)
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(9f), RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, RandRotTwoPi, .81f, .41f, Main.rand.NextBool(), BlendState.Additive);
            for (int i = 0; i < 16; i++)
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(13f), RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, RandRotTwoPi, .81f, .31f, true, BlendState.Additive);
            ScarletSound(LostbeltSoundAssets.Frostwave_LightRelease, Projectile.Center,.46f,1,pitch:-.4f);
            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
                        Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 ori);
            Texture2D star = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 starScale = new Vector2(1.35f, 1.35f);
            float rot = 0;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float scale2 = 0.75f;
            int length = Projectile.oldPos.Length;
            for (int i = length - 1; i >= 0; i--)
            {
                Vector2 lerpPos = Vector2.Lerp(Projectile.oldPos[i], Projectile.oldPos[0], .2f);
                Vector2 oldPos = lerpPos - Main.screenPosition + Projectile.Size / 2f;
                float oldRot = Projectile.oldRot[i];
                //图竖直
                float progress = i / (float)length;
                float xMult = Lerp(1f, .45f, (progress));
                float yMult = Lerp(1f, .45f, progress);
                Vector2 scale = new Vector2(xMult, yMult) * Projectile.scale;
                Color c = Color.Lerp(Color.White, Color.Lerp(Color.CornflowerBlue.ToAddColor(150), Color.RoyalBlue, .23f), EaseInOutQuad(progress));
                float opac = Lerp(1f, 0f, EaseInOutExpo(progress));
                SB.FastDraw(projTex, oldPos, c.ToAddColor() * opac * opac * .475f, oldRot, projTex.Size() / 2f, scale * .98f, 0);
            }

            SB.FastDraw(projTex, drawPos, Color.White, Projectile.rotation, projTex.Size() / 2f, Projectile.scale, 0);
            return false;
        }
    }
}
