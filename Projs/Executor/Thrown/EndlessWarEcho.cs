using LostbeltTraveler.Core.DeepGlowSystem;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    /// <summary>
    /// Credit: 虚空召唤(Call of Void):<br></br>
    /// https://github.com/hocha113/CalamityEntropy/blob/master/Content/Items/Books/BookMarks/BookmarkHammer.cs#L135
    /// </summary>
    public class EndlessWarEcho : LostbeltProjs
    {
        public override string Texture => GetInstance<EndlessWarProj>().Texture;
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public enum State
        {
            Idle,
            Chase,
            Strike,
            Smash,
            Stop
        }
        public ref float Timer => ref Projectile.ai[0];
        public int StrikeDirection
        {
            get => (int)Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }
        public State AttackState
        {
            get => (State)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }
        public List<Vector2> OldPos = new List<Vector2>();
        public AnimationStruct Helper = new AnimationStruct(3);
        public NPC CurTarget = null;
        public Vector2 AnchorPosition = Vector2.Zero;
        public Vector2 AnchorVelocity = Vector2.Zero;
        public Vector2 BeginRotationAndBeginDirection = new Vector2(0);
        public float OverallProgress = 0;
        public float PositionOffset = 0;
        public float IdleRotation = 0;
        public Vector2 LastStrikePos = Vector2.Zero;
        public float SmashProgress = 0;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(8);
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 3;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.width = Projectile.height = 50;
            Projectile.SetupImmnuity(30 * Projectile.MaxUpdates);
            Projectile.penetrate = -1;
        }
        public override void OnFirstFrame()
        {
            AnchorPosition = Projectile.Center;
            BeginRotationAndBeginDirection = new Vector2(Projectile.rotation, Main.rand.NextBool().ToDirectionInt());
            Timer = 50;
            IdleRotation = Projectile.velocity.ToRotation();
            float totalProgress = 180;
            Helper.MaxProgress[0] = (int)(totalProgress);
        }

        public override void ProjAI()
        {
            SmashProgress = Lerp(SmashProgress, 0, .1f);
            OverallProgress = Lerp(OverallProgress, 1f, .1f);
            if (OverallProgress > 0.98f)
                OverallProgress = 1;
            if (!CurTarget.IsLegal())
            {
                Projectile.Kill();
                return;
            }
            float distanceToCircle = (CurTarget.width + CurTarget.height) / 2f + 280;
            Projectile.netUpdate = true;
            switch (AttackState)
            {
                case State.Idle:
                    DoIdle(distanceToCircle);
                    break;
                case State.Chase:
                    DoChase(distanceToCircle);
                    break;
                case State.Strike:
                    DoStrike(distanceToCircle);
                    break;
                case State.Smash:
                    DoSmash(distanceToCircle);
                    break;
                case State.Stop:
                    DoStop(distanceToCircle);
                    break;
            }
            if (AttackState != State.Strike)
                PositionOffset *= .95f;
            Vector2 startedPos = Projectile.Center.ToRandCirclePos(60);
            if (Main.rand.NextBool(6))
                ECSParticle.HighResolutionThunder(startedPos, Vector2.Zero, Color.SkyBlue, 30, 1, RandRotTwoPi, .23f, 2);
            if (Main.rand.NextBool(4))
            {
                ECSParticle.ShinyCrossStarECS(startedPos, Vector2.Zero, Color.RoyalBlue, 20, 1, 0.26f);
            }

        }
        public void DoIdle(float distancceToCircle)
        {
            AttackState = State.Chase;
            return;
            Vector2 targetPos = CurTarget.Center + IdleRotation.ToRotationVector2() * distancceToCircle;
            float targeRot = -PiOver2 + Projectile.velocity.X * .12f;
            Projectile.velocity += (targetPos - Projectile.Center) * .001f;
            Projectile.velocity *= .98f;
            Projectile.rotation = RotateTowardsAngle(Projectile.rotation, targeRot, .2f, false);
            Timer++;
            if (Timer > 60)
            {
                AttackState = State.Chase;
                Timer = 150;
            }
        }
        public void DoChase(float distanceToCircle)
        {
            float targetRotation = (CurTarget.Center - Projectile.Center).ToRotation();
            Projectile.rotation = RotateTowardsAngle(Projectile.rotation, targetRotation, .03f, false);
            Vector2 targetPos = CurTarget.Center + CurTarget.Center.GetNormalVector2(Projectile.Center) * distanceToCircle;
            if (Projectile.Center.DistanceSQ(targetPos) > 16f * 16f)
                Projectile.velocity += Projectile.Center.GetNormalVector2(targetPos) * 1.5f;
            Projectile.velocity *= .9f;
            Timer++;
            float readyToStrike = 100;
            if (Timer > readyToStrike)
            {
                if (Projectile.numHits > 0)
                {
                    BeginRotationAndBeginDirection = new Vector2(Projectile.rotation, StrikeDirection);
                    AnchorPosition = Projectile.Center;
                    AttackState = State.Strike;
                    Timer = 0;
                }
                else
                {
                    BeginRotationAndBeginDirection = new Vector2(Projectile.rotation, StrikeDirection);
                    AnchorPosition = Projectile.Center;
                    AttackState = State.Smash;
                    Timer = 0;

                }
            }
        }
        public void DoSmash(float distanceToCircle)
        {
            Timer++;
            Projectile.rotation = Projectile.Center.GetNormalVector2(CurTarget.Center + CurTarget.velocity * 8f).ToRotation();
            if (Timer > 20)
            {
                Projectile.velocity *= .96f;
                Projectile.velocity += Projectile.rotation.ToRotationVector2() * 2.2f;
                ECSParticle.LightntingGlow(Projectile.Center, (Projectile.rotation).ToRotationVector2() * .1f, Color.SkyBlue, 40, 1f, .5f);

            }
            else
            {
                Projectile.velocity *= .94f;
                Projectile.velocity -= Projectile.rotation.ToRotationVector2() * .6f;
            }
            if (Timer > 100)
            {
                AttackState = State.Stop;
                Timer = 0;
                BeginRotationAndBeginDirection.X = 0;
            }
        }
        public void DoStop(float distanceToCircle)
        {
            Projectile.velocity *= .97f;
            float targetROtation = Projectile.Center.GetNormalVector2(CurTarget.Center).ToRotation();
            Projectile.rotation = RotateTowardsAngle(Projectile.rotation, targetROtation, .01f, false);
            Timer++;
            if (Timer > 20)
            {
                Timer = 90;
                AttackState = State.Chase;
            }
        }
        public void DoStrike(float distanceToCircle)
        {
            AnchorVelocity *= .8f;
            LastStrikePos = Projectile.Center;
            Vector2 targetPos = CurTarget.Center + CurTarget.Center.GetNormalVector2(AnchorPosition).ToSafeNormalize() * distanceToCircle;
            //这里单独更新的是圆心的位置，从而让这个锤子执行一个圆弧挥砍
            if (AnchorPosition.DistanceSQ(targetPos) > 8f * 8f)
                AnchorVelocity += AnchorPosition.GetNormalVector2(targetPos) * 1;
            //默认情况下position+velocity即可
            AnchorPosition += AnchorVelocity;
            Timer++;
            //第50帧开始，改变Offset的差值
            if (Timer > 50)
            {
                PositionOffset = Lerp(PositionOffset, distanceToCircle + 10, .04f);
            }
            //开始修改转角本身
            Projectile.rotation = BeginRotationAndBeginDirection.X - BeginRotationAndBeginDirection.Y * ToRadians(540) * GetRepeatedCosFromZeroToOne(Timer / 180f, 2);
            //然后，直接修改Projectile的Center，修改其位置来直接实现其圆弧挥砍的效果
            Projectile.Center = AnchorPosition + Projectile.rotation.ToRotationVector2() * PositionOffset;
            if (Timer > 50 && Timer < 150)
            {
                if (OldPos.Count > 30)
                    OldPos.RemoveAt(0);
                OldPos.Add(Projectile.Center + Projectile.rotation.ToRotationVector2() * 30);

                float dir = LastStrikePos.GetNormalVector2(Projectile.Center).ToRotation();
            }
            if (Timer > 150)
            {

                Projectile.Opacity = Lerp(Projectile.Opacity, 0f, .1f);
            }
            if (Timer > 180)
            {
                AttackState = State.Stop;
                Timer = 0;
                BeginRotationAndBeginDirection.X = 0;
                Projectile.Kill();
            }
        }
        public float RotateTowardsAngle(float currentRadians, float targetRadians, float rotateSpeed, bool useFixedSpeed = true)
        {
            currentRadians = WrapAngle(currentRadians);
            targetRadians = WrapAngle(targetRadians);

            float difference = targetRadians - currentRadians;
            float turnAmount = WrapAngle(difference);

            if (useFixedSpeed)
            {
                turnAmount = Clamp(turnAmount, -rotateSpeed, rotateSpeed);
            }
            else
            {
                turnAmount *= Clamp(rotateSpeed, 0f, 1f);
            }
            return currentRadians + turnAmount;
        }
        public float GetRepeatedCosFromZeroToOne(float v, int repeat)
        {
            if (repeat <= 1)
            {
                return (float)(Math.Cos(v * Pi - Pi)) * 0.5f + 0.5f;
            }
            return (float)(Math.Cos(GetRepeatedCosFromZeroToOne(v, repeat - 1) * Pi - Pi)) * 0.5f + 0.5f;
        }
        public override bool? CanDamage()
        {
            return AttackState == State.Strike || AttackState == State.Smash;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ScarletSound(LostbeltSoundAssets.Smash_Ground, Projectile.Center, 1, 0, .3f);
            ScreenShakeSystem.AddScreenShakes(Projectile.Center, 10, 10, RandRotTwoPi);
            if (AttackState == State.Smash)
            {
                SmashProgress = 1;
                for (int i = 0; i < 36; i++)
                {
                    Vector2 dir2 = ToRadians(i * 10f).ToRotationVector2();
                    dir2.X /= 6.6f;
                    dir2 = dir2.RotatedBy(Projectile.rotation);
                    Vector2 pos = Projectile.Center + dir2 * 18f;
                    ECSParticle.HRShinyOrb(pos, dir2 * 5f, Color.RoyalBlue, 40, 1, .08f * (3.5f - Math.Abs(18f - i) / 6f), .5f);
                }
                for (int i = 0; i < 20; i++)
                {
                    ECSParticle.KiraStar(Projectile.Center.ToRandCirclePos(4, 2), (Projectile.velocity).ToRandVelocity(ToRadians(15f), 1f, 16f), Color.SkyBlue, 30, 1, 0, 0.3f);
                }

                if (Timer < 100)
                    Timer = 100;
                Projectile.velocity *= -.8f;
            }
            else
            {
                for (int i = 0; i < 36; i++)
                {
                    Vector2 dir2 = ToRadians(i * 10f).ToRotationVector2();
                    dir2.X /= 6.6f;
                    dir2 = dir2.RotatedBy(Projectile.rotation + PiOver2);
                    Vector2 pos = Projectile.Center + dir2 * 18f;
                    ECSParticle.HRShinyOrb(pos, dir2 * 5f, Color.RoyalBlue, 40, 1, .08f * (3.5f - Math.Abs(18f - i) / 6f), .5f);
                }

            }
        }
        public void DrawTrails(Asset<Texture2D> useTex, Color drawColor, float multipleSize = 1f, float alphaValue = 1f, float offsetHeight = 1f)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return;

            if (OldPos.Count < 3)
                return;
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(useTex.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(useTex.Width(), useTex.Height()));
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 170f);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * Clamp(Projectile.velocity.Length(), 0f, 1f));
            shader.Parameters["uFadeoutLength"].SetValue(0.8f);
            shader.Parameters["uFadeinLength"].SetValue(0.06f);
            shader.CurrentTechnique.Passes[0].Apply();

            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];
            float rad = Projectile.Opacity;

            int posCount = (int)((OldPos.Count) * rad);
            for (int j = posCount - 2; j >= 0; j--)
            {
                if (OldPos[j] != Vector2.Zero)
                {
                    float vec = (OldPos[j + 1] - OldPos[j]).ToRotation();
                    Vector2 drawPos = OldPos[j];
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 30 * multipleSize * Projectile.scale), vec));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 ori);
            float rotFix = Projectile.spriteDirection > 0 ? PiOver4 : PiOver4 + Pi;
            SpriteEffects flipSprite = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + rotFix;
                Color c = Color.Lerp(Color.SkyBlue, Color.DarkSeaGreen, progress);
                Vector2 scale = (1f - (progress * 0.45f)) * Projectile.scale * new Vector2(Lerp(1f, 1.2f, SmashProgress), Lerp(1f, .8f, SmashProgress)) * OverallProgress * .8f;
                float opac = Lerp(1f, 0f, progress) * Projectile.Opacity;
                SB.FastDraw(projTex, oldPos + Main.rand.NextVector2Circular(3, 3), c.ToAddColor() * .75f * opac * opac, oldRot, ori, scale * 1.1f, flipSprite);
                Color c2 = Color.Lerp(Color.CornflowerBlue, Color.DarkSeaGreen, progress);
                SB.FastDraw(projTex, oldPos, c2.ToAddColor(150) * .9f * opac * opac, oldRot, ori, scale, flipSprite);
            }
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(projTex, drawPos + Main.rand.NextVector2Circular(3, 3), Color.LightSkyBlue.ToAddColor() * Projectile.Opacity * .5f, Projectile.rotation + rotFix, ori, Projectile.scale * 1.05f * new Vector2(Lerp(1f, 1.2f, SmashProgress), Lerp(1f, .8f, SmashProgress)) * OverallProgress * .8f, flipSprite);
            }
            SB.FastDraw(projTex, drawPos, Color.White.ToAddColor(200) * Projectile.Opacity, Projectile.rotation + rotFix, ori, Projectile.scale * new Vector2(Lerp(1f, 1.2f, SmashProgress), Lerp(1f, .8f, SmashProgress)) * OverallProgress * .8f, flipSprite);
            if (AttackState != State.Strike)
                return false;
            DeepGlow.SubmitCustomGlow(() =>
            {
                SB.EnterShaderArea(SpriteSortMode.Immediate, BlendState.NonPremultiplied);
                DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.CornflowerBlue, 1.2f);
            });
            SB.EnterShaderArea();
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.SkyBlue, 1f);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.White, 0.85f, offsetHeight: 0f);
            SB.EndShaderArea();

            return false;
        }
    }
}
