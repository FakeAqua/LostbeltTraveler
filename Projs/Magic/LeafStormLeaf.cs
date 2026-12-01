using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.ParticleECS;
using rail;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class LeafStormLeaf: LostbeltProjs, IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public float OverallProgress = 0;
        public bool HitTile = false;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(33);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.MaxUpdates = 3;
            Projectile.SetupImmnuity(-1);
            Projectile.timeLeft = 600;
            Projectile.penetrate = 1;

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
            Projectile.AddFrames(3, 5);
            bool useGrav = true;
            if(HitTile)
            {
                if(Projectile.GetTargetSafe(out NPC target))
                    {
                    useGrav = false;
                    Projectile.HomingTarget(target.Center, -1, 8, 10,5);
                }
            }
            if(useGrav)
            {
            Projectile.AffactedByGrav(1, 1, 0.05f);

            }
            if (Projectile.IsOutScreen())
                return;
            if (Main.rand.NextBool(8))
                ECSParticle.ShinyCrossStarSmall(Projectile.Center.ToRandCirclePos(8), Projectile.velocity, Color.GreenYellow, 15, 1, 0.2f);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            HitTile = true;
            for (int i = 0; i < 4; i++)
            {
                Color Firecolor = RandLerpColor(Color.LimeGreen, Color.Green);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .45f, .28f * .35f, BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 2, Color.LimeGreen, 30, 1, .5f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 1.1f, RandLerpColor(Color.Green, Color.GreenYellow), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .35f);
            }
            ScarletSound(SoundID.Item10, Projectile.Center);
            Projectile.BounceOnTile(oldVelocity, .8f, .8f);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Venom,300);
            Owner.AddBuff(BuffID.DryadsWard, 300);
            ScarletSound(SoundID.Grass, Projectile.Center);
            for (int i = 0; i < 4; i++)
            {
                Color Firecolor = RandLerpColor(Color.LimeGreen, Color.Green);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .45f, .28f * .35f, BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 2, Color.LimeGreen, 30, 1, .5f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 1.1f, RandLerpColor(Color.Green, Color.GreenYellow), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .35f);
            }

        }
        public void RenderPixelated(SpriteBatch sb)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.AlphaBlend);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.DarkGreen, 1.25f, 1f);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.LimeGreen, 1f, .85f, 1f);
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
            Texture2D projTex = GetVanillaAsset(VanillaAsset.Projectile, ProjectileID.Leaf);
            Rectangle frame = projTex.Frame(1, 5, 0, Projectile.frame);
            Vector2 ori = frame.Size() / 2f;
            PixelatedRenderManager.BeginDrawProj = true;
            int length = Projectile.oldPos.Length - 15;
            Vector2 shrinkScale = new Vector2(1, OverallProgress);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Texture2D orb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 overallOrb = new Vector2(1.25f, .5f) * Projectile.scale;
            SpriteEffects se = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 0, Color.DarkGreen.ToAddColor(), Projectile.rotation, orb.Size() / 2f, 0.9f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 0, Color.LimeGreen.ToAddColor() * .95f, Projectile.rotation, orb.Size() / 2f, 0.7f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * 0, Color.White.ToAddColor() * .85f, Projectile.rotation, orb.Size() / 2f, .5f * OverallProgress * overallOrb);

            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i];
                Color c = Color.Lerp(Color.Lime, Color.DarkGreen, EaseOutCubic(progress));
                Vector2 scale = (1f - (EaseOutCubic(progress) * 0.5f)) * Projectile.scale * shrinkScale * .85f;
                float opac = Lerp(.85f, 0f, progress) * .85f;
                SB.Draw(projTex, oldPos + Main.rand.NextVector2Circular(1.5f, 1.5f), frame, c.ToAddColor(50) * .6f * opac * opac, oldRot, ori, scale * 1.05f, se, 0);
                Color c2 = Color.Lerp(Color.White, Color.GreenYellow, EaseOutCubic(progress));
                if (i == 0)
                    SB.Draw(projTex, oldPos, frame, Color.White, oldRot, ori, Projectile.scale * 1.25f * shrinkScale, se, 0);
                else
                    SB.Draw(projTex, oldPos, frame, c2.ToAddColor(150) * .6f * opac * opac, oldRot, ori, scale, se, 0);
            }
            return base.PreDraw(ref lightColor);
        }
    }
}
