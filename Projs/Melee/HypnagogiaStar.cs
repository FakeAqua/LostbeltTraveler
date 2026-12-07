
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    public class HypnagogiaStar : LostbeltProjs, IPixelatedRenderer
    {
        public float OverallProgress = 0;
        public override string Texture => LostbeltModAssets.Particle_PixelBigStar.Path;
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public List<float> StoredRotation = [];
        public List<Vector2> StoredPos = [];
        public float SpinRotation = 0;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(30);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.MaxUpdates = 3;
            Projectile.penetrate = 2;
            Projectile.SetupImmnuity(10 * Projectile.MaxUpdates);
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void OnFirstFrame()
        {
            for (int i = 0; i < 4; i++)
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f), RandVelTwoPi(0f, 9f), RandLerpColor(Color.DarkViolet, Color.Violet), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .34f, 0.2f, BlendState.Additive);
            //for (int i = 0; i < 16; i++)
            //    ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(9f), RandLerpColor(Color.DarkRed, Color.Black), 45, RandRotTwoPi, .81f, .21f, Main.rand.NextBool(), BlendState.NonPremultiplied);
            //for (int i = 0; i < 16; i++)
            //    ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(13f), RandLerpColor(Color.DarkRed, Color.Black), 45, RandRotTwoPi, .81f, .21f, true, BlendState.Additive);

            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            SpinRotation += .15f * (Projectile.velocity.X > 0).ToDirectionInt();
            OverallProgress = Lerp(OverallProgress, 1f, 0.2f);
            if (OverallProgress > .98f)
                OverallProgress = 1;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Vector2 startedPos = Projectile.Center.ToRandCirclePos(10);
            StoredPos.Add(Projectile.Center);
            StoredRotation.Add(SpinRotation);
            if (Projectile.GetTargetSafe(out NPC target, canPassWall: true))
            {
                Projectile.HomingTarget(target.Center, -1, 10f, 10f, 10);

            }
            if (StoredPos.Count > 15)
            {
                StoredPos.RemoveAt(0);
                StoredRotation.RemoveAt(0);
            }

            //if (Main.rand.NextBool(9))
            //    ECSParticle.HighResolutionThunder(startedPos, Vector2.Zero, Color.LimeGreen, 40, 1, RandRotTwoPi, .23f, 2);
            if (Main.rand.NextBool(6))
            {
                ECSParticle.ShinyCrossStarECS(startedPos, Projectile.velocity, Color.Violet, 15, 1, 0.43f);
            }
            base.ProjAI();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.numHits < 1)
            {
                Projectile.velocity = Projectile.SafeDir() * 10f;
            }
            base.OnHitNPC(target, hit, damageDone);
        }
        public BlendState BlendState => BlendState.Additive;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public void RenderPixelated(SpriteBatch spriteBatch)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 _);
            //Texture2D orb = LostbeltModAssets.Particle_HRShinyOrbSmall.Value;
            //Vector2 overallOrb = new Vector2(.9f, .61f) * .85f;
            //SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 20, Color.DarkGreen, Projectile.rotation, orb.Size() / 2f, 0.9f * OverallProgress * overallOrb);
            //SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 20, Color.LimeGreen * .95f, Projectile.rotation, orb.Size() / 2f, 0.7f * OverallProgress * overallOrb);
            //SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 20, Color.White * .85f, Projectile.rotation, orb.Size() / 2f, .5f * OverallProgress * overallOrb);
            DrawTrails(LostbeltModAssets.Trail_ManaStreakShiny.Texture, Color.Violet, 0.515f, 1f, 1.25f);
            LostbeltMethods.EndShaderAreaPixel();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overWiresUI.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            PixelatedRenderManager.BeginDrawProj = true;
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 _);
            Rectangle frame = projTex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Vector2 ori = frame.Size() / 2f;
            float rot = SpinRotation;
            int length = StoredPos.Count;
            Vector2 shrinkScale = new Vector2(OverallProgress, OverallProgress) * .85f;
            for (int i = 0; i < length; i++)
            {

                float progress = (float)i / length;
                Vector2 oldpos = StoredPos[i] - Main.screenPosition;
                float oldRot = StoredRotation[i];
                Color c = Color.Lerp(Color.Lerp(Color.DarkViolet, Color.White, .15f), Color.White * 1f, progress) * progress * progress * OverallProgress * 1;
                if (progress == 1)
                    c = Color.White.ToAddColor();
                if (i == length - 1)
                {
                    Texture2D orb = LostbeltModAssets.Particle_ShinyOrb.Value;
                    SB.FastDraw(orb, oldpos, Color.Violet.ToAddColor(), 0, orb.Size() / 2f, Projectile.scale);
                    for (int j = 0; j < 3; j++)
                        SB.Draw(projTex, oldpos + (TwoPi / 3 * j).ToRotationVector2() * 1.2f, frame, Color.LightPink.ToAddColor(0) * .5f, oldRot, ori, Projectile.scale * shrinkScale * Lerp(.26f, 1f, progress), 0, 0);
                }
                SB.Draw(projTex, oldpos, frame, c, oldRot, ori, Projectile.scale * shrinkScale * Lerp(.26f, 1f, progress), 0, 0);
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
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 210f * offsetHeight);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * Clamp(Projectile.velocity.Length(), 0f, 1f) * OverallProgress);
            shader.Parameters["uFadeoutLength"].SetValue(0.6f);
            shader.Parameters["uFadeinLength"].SetValue(0.2f);
            shader.CurrentTechnique.Passes[0].Apply();

            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];
            float rad = 1;
            if (Projectile.timeLeft < 50)
                rad = Projectile.timeLeft / 50f * Projectile.Opacity;

            int posCount = (int)((Projectile.oldPos.Length) * rad * .75f * OverallProgress);
            for (int j = 0; j < posCount; j++)
            {
                if (Projectile.oldPos[j] != Vector2.Zero)
                {
                    Vector2 drawPos = Projectile.oldPos[j] + Projectile.Size / 2 + Projectile.SafeDir() * 0.2f * OverallProgress;
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 60 * .85f * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }
    }
}
