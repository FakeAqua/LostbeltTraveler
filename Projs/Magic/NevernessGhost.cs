using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class NevernessGhost : LostbeltProjs
    {
        public override string Texture => GetVanillaAssetPath(VanillaAsset.Projectile, ProjectileID.MonkStaffT2Ghast);
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public float OverallGhostSize = 0;
        public ref float Timer => ref Projectile.ai[0];
        public bool ExtraBullet
        {
            get => Projectile.ai[1] == 1;
            set => Projectile.ai[1] = value ? 1 : 0;
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            Projectile.ToTrailSetting(22);
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 3;
            Projectile.SetupImmnuity(-1);
            Projectile.penetrate = 1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }
        public override void ProjAI()
        {
            Timer++;
            if (OverallGhostSize < .98f)
                OverallGhostSize = Lerp(OverallGhostSize, 1, .1f);
            else
                OverallGhostSize = 1;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.AddFrames(3);
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            if (Projectile.GetTargetSafe(out NPC target, true, 800, true))
            {
                if (ExtraBullet)
                {
                    if (Timer > 10 * Projectile.MaxUpdates)
                    {
                        float p = Utils.GetLerpValue(10 * Projectile.MaxUpdates, 50 * Projectile.MaxUpdates, Timer, true);
                        float angleallow = Lerp(0, 12, EaseOutCubic(p));
                        float lerpSpeed = Lerp(11, 14, p);
                        Projectile.HomingTarget(target.Center, -1, lerpSpeed, 20);
                    }
                    else
                    {
                        float p = Utils.GetLerpValue(0 * Projectile.MaxUpdates, 10 * Projectile.MaxUpdates, Timer, true);
                        Projectile.velocity += Projectile.rotation.ToRotationVector2().RotatedBy(0.15f * Projectile.direction);
                        if (Projectile.velocity.LengthSquared() > 10f * 10f)
                            Projectile.velocity *= .9f;
                        else
                            Projectile.velocity *= 1.1f;
                    }

                }
                else
                {
                    if (Timer > 10 * Projectile.MaxUpdates)
                        Projectile.HomingTarget(target.Center, -1, 11f, 20f);
                }
            }

            if (Projectile.IsOutScreen() || ExtraBullet)
                return;
            if (Main.rand.NextBool(3))
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(10), Projectile.velocity / 8f, RandLerpColor(Color.DarkRed, Color.Red), 30, RandRotTwoPi, 1, 0.12f, true, BlendState.NonPremultiplied);
            if (Main.rand.NextBool(3))
                new TrailGlowBall(Projectile.Center.ToRandCirclePos(10), Projectile.velocity, Color.Red * 0.5f, Main.rand.Next(45, 65), 0.12f, true).SpawnToNonPreMult();

        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override bool? CanDamage()
        {
            if (ExtraBullet)
            {
                return Timer > Projectile.MaxUpdates * 10;
            }
            return base.CanDamage();
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.penetrate == 0 && !ExtraBullet)
            {
                Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, RandDirTwoPi.ToRandVelocity(ToRadians(20f), 8f, 10f), ProjectileType<NevernessGhost>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                p.ai[1] = 1;

            }
            float scale = .32f;
            ECSParticle.CrossGlow(Projectile.Center, Color.DarkRed, 45, 1, scale, 0.1f, BlendState.NonPremultiplied);
            ECSParticle.CrossGlow(Projectile.Center, Color.Black, 45, 1, scale * .95f, 0.1f, BlendState.NonPremultiplied);
            ECSParticle.CrossGlow(Projectile.Center, Color.Red, 45, 1, scale * .9f, 0.1f, BlendState.NonPremultiplied);

            for (int i = 0; i < 16; i++)
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f), RandVelTwoPi(0f, 9f), RandLerpColor(Color.Red, Color.DarkRed), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .34f, 0.2f, BlendState.AlphaBlend);
            for (int i = 0; i < 16; i++)
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(9f), RandLerpColor(Color.DarkRed, Color.Black), 45, RandRotTwoPi, .81f, .21f, Main.rand.NextBool(), BlendState.NonPremultiplied);
            for (int i = 0; i < 16; i++)
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(13f), RandLerpColor(Color.DarkRed, Color.Black), 45, RandRotTwoPi, .81f, .21f, true, BlendState.Additive);
            ScarletSound(LostbeltSoundAssets.Dialectics_Hit, Projectile.Center, .5f, 1, -.3f);
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SB.EnterShaderArea(BlendState.NonPremultiplied);
            DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.Black, .5f, 1f, 1);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.Red, 1f, 1f, 2f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.Crimson, 0.315f, .975f, 1.25f);
            SB.EndShaderArea();

            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 _);

            Rectangle frame = projTex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Vector2 ori = frame.Size() / 2f;
            SpriteEffects se = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotFix = Projectile.spriteDirection > 0 ? 0 : Pi;
            Vector2 ghostSize = new Vector2(1, OverallGhostSize) * Projectile.scale * .8f;
            int length = Projectile.oldPos.Length;
            for (int i = length - 1; i > 0; i--)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + rotFix;
                Color c = Color.Lerp(Color.DarkRed, Color.Black, EaseOutCubic(progress));
                Vector2 scale = (1 - EaseOutCubic(progress)) * Projectile.scale * ghostSize * 1f;
                if (ExtraBullet)
                    scale *= .95f;
                float opac = Lerp(1f, 0f, progress) * 1f;
                opac *= opac;
                for (int j = 0; j < 8; j++)
                    SB.Draw(projTex, oldPos + (TwoPi / 8f * j).ToRotationVector2() * 2f, frame, c.ToAddColor(50) * .96f * opac, oldRot, ori, scale * 1, se, 0);
                SB.Draw(projTex, oldPos, frame, Color.Lerp(Color.White, Color.Black, .9f) * opac, oldRot, ori, scale, se, 0);
                SB.Draw(projTex, oldPos, frame, Color.Lerp(Color.DarkRed, Color.Black, .15f).ToAddColor(0) * opac, oldRot, ori, scale, se, 0);
            }
            return false;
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
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 110f * offsetHeight);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * Clamp(Projectile.velocity.Length(), 0f, 1f) * OverallGhostSize);
            shader.Parameters["uFadeoutLength"].SetValue(0.9f);
            shader.Parameters["uFadeinLength"].SetValue(0.1f);
            shader.CurrentTechnique.Passes[0].Apply();

            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];
            float rad = 1;
            if (Projectile.timeLeft < 50)
                rad = Projectile.timeLeft / 50f * Projectile.Opacity;

            int posCount = (int)((Projectile.oldPos.Length) * rad * OverallGhostSize * 1);
            for (int j = 0; j < posCount; j++)
            {
                if (Projectile.oldPos[j] != Vector2.Zero)
                {
                    Vector2 drawPos = Projectile.oldPos[j] + Projectile.Size / 2 + Projectile.SafeDir() * 0f * OverallGhostSize;
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 60 * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }

    }
}
