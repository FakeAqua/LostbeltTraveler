using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class UndyingFlameFireball : LostbeltProjs, IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public float OverallProgress = 0;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(33);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.MaxUpdates = 3;
            Projectile.SetupImmnuity(-1);
            Projectile.timeLeft = 300;
            Projectile.penetrate = 4;
            base.ExSD();
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            if (OverallProgress < .98f)
                OverallProgress = Lerp(OverallProgress, 1, .12f);
            else
                OverallProgress = 1;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.AddFrames(3, 4);
            if (Projectile.IsOutScreen())
                return;
            if (Main.rand.NextBool())
                ECSParticle.ShinyCrossStarSmall(Projectile.Center.ToRandCirclePos(8), Projectile.velocity, Color.DarkViolet, 15, 1, 0.2f);
        }
        public bool HitTile = false;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center.ToRandCirclePos(10), -oldVelocity.ToRandVelocity(ToRadians(15f),8f,11f)*.5f, ProjectileType<UndyingFlameSpirit>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                proj.MaxUpdates = 2;
                proj.timeLeft = 400 * Projectile.MaxUpdates;
            Projectile.timeLeft -= 50;
            for (int i = 0; i < 4; i++)
            {
                Color Firecolor = RandLerpColor(Color.DarkViolet, Color.Violet);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .45f, .28f * .35f, BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 2, Color.Violet, 30, 1, .5f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 1.1f, RandLerpColor(Color.DarkViolet, Color.Violet), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .35f);
            }
            ScarletSound(SoundID.Item10, Projectile.Center);
            Projectile.BounceOnTile(oldVelocity, 1f, 1f);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center.ToRandCirclePos(10), RandDirTwoPi.ToRandVelocity(ToRadians(15f),8f,11f)*.5f, ProjectileType<UndyingFlameSpirit>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                proj.MaxUpdates = 2;
                proj.timeLeft = 400 * Projectile.MaxUpdates;

            target.AddBuff(BuffID.ShadowFlame,300);
            ScarletSound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 16; i++)
            {
                Vector2 pos = Projectile.Center.ToRandCirclePosEdge(8);
                Vector2 vel = Projectile.SafeDir().ToRandVelocity(ToRadians(0), 1.2f, 18f);
                ECSParticle.LightntingGlow(pos, vel, RandLerpColor(Color.DarkViolet, Color.Violet), Main.rand.Next(20, 30), 1f, Main.rand.NextFloat(.75f, 1.1f) * .55f, 2);
            }

            for (int i = 0; i < 16; i++)
            {
                Vector2 pos = Projectile.Center.ToRandCirclePos(2);
                Vector2 vel = Projectile.SafeDir().ToRandVelocity(ToRadians(15), 1.2f, 11.8f);
                ECSParticle.SmokeParticle(pos, vel, RandLerpColor(Color.DarkViolet, Color.Violet), Main.rand.Next(35, 55), RandRotTwoPi, .45f, 0.30f * Main.rand.NextFloat(.7f, 1.1f), true, BlendState.Additive);
            }
            for (int i = 0; i < 16; i++)
            {
                Vector2 pos = Projectile.Center.ToRandCirclePos(2);
                Vector2 vel = Projectile.SafeDir().ToRandVelocity(ToRadians(15), 1.2f, 11.8f);
                ECSParticle.ShinyCrossStarECS(pos, vel, RandLerpColor(Color.DarkViolet, Color.Violet), 35, .585f, 0.45f * Main.rand.NextFloat(.75f, 1f), 0.2f);
            }
        }
        public void RenderPixelated(SpriteBatch sb)
        {
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 _);
            Texture2D orb = LostbeltModAssets.Particle_HRShinyOrbSmall.Value;
            Vector2 overallOrb = new Vector2(.9f, .61f) * .85f;
            LostbeltMethods.EnterShaderAreaPixel(BlendState.AlphaBlend);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.DarkViolet, 1.25f, 1f);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.Purple, 1f, .85f, 1f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.White, 0.515f, .75f, 1.25f);
            LostbeltMethods.EndShaderAreaPixel();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overWiresUI.Add(index);
        }
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public BlendState BlendState => BlendState.Additive;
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
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 15 * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D projTex = GetVanillaAsset(VanillaAsset.Projectile, ProjectileID.SpiritFlame);
            Rectangle frame = projTex.Frame(1, 4, 0, Projectile.frame);
            Vector2 ori = frame.Size() / 2f;
            PixelatedRenderManager.BeginDrawProj = true;
            int length = Projectile.oldPos.Length - 15;
            Vector2 shrinkScale = new Vector2(OverallProgress, EaseOutBack(OverallProgress));
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Texture2D orb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 overallOrb = new Vector2(1.25f, .5f) * Projectile.scale;
            SpriteEffects se = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 0, Color.DarkViolet.ToAddColor(), Projectile.rotation, orb.Size() / 2f, 0.9f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 0, Color.Violet.ToAddColor() * .95f, Projectile.rotation, orb.Size() / 2f, 0.7f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 0, Color.White.ToAddColor() * .85f, Projectile.rotation, orb.Size() / 2f, .5f * OverallProgress * overallOrb);

            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] - PiOver2;
                Color c = Color.Lerp(Color.SkyBlue, Color.CornflowerBlue, EaseOutCubic(progress));
                Vector2 scale = (1f - (EaseOutCubic(progress) * 0.5f)) * Projectile.scale * shrinkScale * .85f;
                float opac = Lerp(.85f, 0f, progress) * .85f;
                SB.Draw(projTex, oldPos + Main.rand.NextVector2Circular(1.5f, 1.5f), frame, c.ToAddColor(50) * .6f * opac * opac, oldRot, ori, scale * 1.05f, se, 0);
                Color c2 = Color.Lerp(Color.White, Color.DarkViolet, EaseOutCubic(progress));
                if (i == 0)
                    SB.Draw(projTex, oldPos, frame, Color.White, oldRot, ori, Projectile.scale * 1.25f * shrinkScale, se, 0);
                else
                    SB.Draw(projTex, oldPos, frame, c2.ToAddColor(150) * .6f * opac * opac, oldRot, ori, scale, se, 0);
            }
            return base.PreDraw(ref lightColor);
        }
    }
}
