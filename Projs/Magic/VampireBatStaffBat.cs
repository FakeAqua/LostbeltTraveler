using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Magic
{
    public class VampireBatStaffBat : LostbeltProjs, IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public float OverallProgress = 1;
        public float BeginToHomingTime => Projectile.MaxUpdates * 30f;
        public float BeginHomingProgress => Utils.GetLerpValue(0, BeginToHomingTime, Timer, true);
        public float PreGlowRotation = 0;
        public enum State
        {
            None,
            Homing
        }
        public State AttackState
        {
            get => (State)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }
        public ref float Timer => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            Projectile.ToTrailSetting(22);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.MaxUpdates = 4;
            Projectile.penetrate = 1;
            Projectile.SetupImmnuity(-1);
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.AddFrames(3 * Projectile.MaxUpdates);
            switch (AttackState)
            {
                case State.None:
                    DoNone();
                    break;
                case State.Homing:
                    DoHoming();
                    break;
            }
        }
        public void DoNone()
        {
            Timer++;
            Projectile.velocity *= .98f;
            if (Timer > BeginToHomingTime)
            {
                AttackState = State.Homing;
                Projectile.netUpdate = true;
            }

        }
        public void DoHoming()
        {
            if (Projectile.GetTargetSafe(out NPC target, true, 1000, true))
            {
                Projectile.HomingTarget(target.Center, -1, 7, 10);
                if (Main.rand.NextBool(19))
                {
                    ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePosEdge(8), Projectile.velocity / 7f, RandLerpColor(Color.DarkRed, Color.Lerp(Color.Crimson, Color.Black, 0.2f)), 30, 1, 0.121f * Main.rand.NextFloat(.9f, 1.1f) * Projectile.scale, 0f, BlendState.NonPremultiplied);
                }
                if (Main.rand.NextBool(21))
                    ECSParticle.LightntingGlow(Projectile.Center.ToRandCirclePosEdge(8), Projectile.velocity / 7f, RandLerpColor(Color.DarkRed, Color.Red), 30, RandRotTwoPi, 0.21f * Main.rand.NextFloat(0.9f, 1.1f) * Projectile.scale, 6, BlendState.AlphaBlend);
                if (Main.rand.NextBool(12))
                    ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePosEdge(8), Projectile.velocity / 7f, RandLerpColor(Color.DarkRed, Color.Lerp(Color.Crimson, Color.Black, 0.2f)), 30, RandRotTwoPi, 1, 0.20f * Main.rand.NextFloat(.5f, 1.1f) * Projectile.scale, Main.rand.NextBool(), BlendState.NonPremultiplied);
            }
            else
            {
                Projectile.velocity *= .98f;
            }
        }
        public override void OnFirstFrame()
        {
            PreGlowRotation = RandRotTwoPi;
            base.OnFirstFrame();
        }
        public override bool? CanDamage()
        {
            return base.CanDamage();
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
            {
                Color Firecolor = RandLerpColor(Color.Red, Color.DarkRed);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SmokeParticle(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .95f, .18f * .85f, Main.rand.NextBool(), BlendState.NonPremultiplied);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 3, Color.Red, 30, 1, .6f, 0, blendstate: BlendState.NonPremultiplied);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 1.1f, RandLerpColor(Color.DarkRed, Color.Red), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .0f, BlendState.NonPremultiplied);
            }
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public BlendState BlendState => BlendState.AlphaBlend;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public void RenderPixelated(SpriteBatch spriteBatch)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return;
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            float threshold = .27f;
            float p;
            if (BeginHomingProgress > threshold)
            {
                p = 1 - Utils.GetLerpValue(threshold, 1, BeginHomingProgress, true);
                p = EaseOutCubic(p);
            }
            else
            {
                p = EaseOutCubic(Utils.GetLerpValue(0, threshold, BeginHomingProgress, true));
            }
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float ringScale = p * .25f;
            float rot = PreGlowRotation;
            float rot2 = PreGlowRotation;
            rot += Lerp(ToRadians(30), ToRadians(45), p) + (float)Main.timeForVisualEffects * .03f;
            Texture2D tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            SB.FastDraw(tex, pos, Color.DarkRed * 1f * p, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.Red * 1f * p, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            SB.FastDraw(tex, pos, Color.Violet * 1f * p, rot + PiOver2, tex.Size() / 2f, ringScale * .36f, 0);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.AlphaBlend);
            //tex = LostbeltModAssets.Particle_CrossGlow.Value;
            //SB.FastDraw(tex, pos, Color.DarkRed*.55f*p, rot2, tex.Size() / 2f, ringScale, 0);
            //SB.FastDraw(tex, pos, Color.Red*.55f*p, rot2+PiOver2, tex.Size() / 2f, ringScale * .96f, 0);

            //DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.DarkRed, 1.25f, 1f);
            //DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.Red, 1f, .85f, 1f);
            //LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            //DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.White, 0.515f, .75f, 1.25f);
            LostbeltMethods.EndShaderAreaPixel();

        }
        public void DrawTrails(Asset<Texture2D> useTex, Color drawColor, float multipleSize = 1f, float alphaValue = 1f, float offsetHeight = 1f)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return;


            if (Projectile.oldPos.Length < 3)
                return;
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(useTex.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(useTex.Width(), useTex.Height()));
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 310f * offsetHeight);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * Clamp(Projectile.velocity.Length(), 0f, 1f) * OverallProgress);
            shader.Parameters["uFadeoutLength"].SetValue(0.86f);
            shader.Parameters["uFadeinLength"].SetValue(0.051f);
            shader.CurrentTechnique.Passes[0].Apply();

            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];
            float rad = 1;
            if (Projectile.timeLeft < 50)
                rad = Projectile.timeLeft / 50f * Projectile.Opacity;

            int posCount = (int)((Projectile.oldPos.Length) * rad * OverallProgress * .7f);
            for (int j = 0; j < posCount; j++)
            {
                if (Projectile.oldPos[j] != Vector2.Zero)
                {
                    Vector2 drawPos = Projectile.oldPos[j] + Projectile.Size / 2 + Projectile.SafeDir() * 0f * OverallProgress;
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 32 * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            if (Projectile.penetrate == 0)
                return false;
            PixelatedRenderManager.BeginDrawProj = true;
            SB.EnterShaderArea(BlendState.NonPremultiplied);
            DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.Black, .5f, 1f, 1);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.Red, 1f, 1f, 2f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.Crimson, 0.315f, .975f, 1.25f);
            SB.EndShaderArea();

            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 _);
            Rectangle frame = Projectile.FastFrame();
            Vector2 ori = frame.Size() / 2f;
            //SB.Draw(tex, drawPos, rec, lightColor, 0, ori, 1f, SpriteEffects.None, 0f);
            Vector2 shrinkScale = new Vector2(OverallProgress, EaseOutBack(OverallProgress));
            int length = Projectile.oldPos.Length - 5;
            for (int i = length - 1; i >= 0; i--)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = 0;
                Color c = Color.Lerp(Color.White, Color.DarkRed, EaseOutCubic(progress));
                Vector2 scale = (1f - EaseOutCubic(progress)) * Projectile.scale * shrinkScale * .75f;
                float opac = Lerp(1f, 0f, progress) * 1;
                SB.Draw(projTex, oldPos + Main.rand.NextVector2Circular(1.5f, 1.5f), frame, c.ToAddColor(150) * 1f * opac * opac, oldRot, ori, scale * 1.015f, 0, 0);
                Color c2 = Color.Lerp(Color.White, Color.Red, EaseOutCubic(progress));
                if (i == 0)
                {
                    for (int j = 0; j < 6; j++)
                        SB.Draw(projTex, oldPos + (TwoPi / 6f * j).ToRotationVector2() * 1.5f, frame, Color.Red.ToAddColor(), oldRot, ori, Projectile.scale * .9f * shrinkScale * 1.05f, 0, 0);
                    SB.Draw(projTex, oldPos, frame, Color.White, oldRot, ori, Projectile.scale * 1f * shrinkScale, 0, 0);
                }
                else
                    SB.Draw(projTex, oldPos, frame, c2.ToAddColor(50) * 1f * opac * opac, oldRot, ori, scale, 0, 0);
            }

            return false;
        }
    }
}
