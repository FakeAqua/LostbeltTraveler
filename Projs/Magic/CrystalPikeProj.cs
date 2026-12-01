using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class CrystalPikeProj:LostbeltProjs,IPixelatedRenderer
    {
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public ref float Timer => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(22);
        }
        public override void ExSD()
        {
            Projectile.SetupImmnuity(-1);
            Projectile.width = Projectile.height = 30;
            Projectile.MaxUpdates = 2;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public Vector2 OriginalSpeed = Vector2.Zero;
        public override void ProjAI()
        {
            if (Projectile.damage > 0)
            {
                if (OverallProgress < .98f)
                    OverallProgress = Lerp(OverallProgress, 1, .2f);
                else
                    OverallProgress = 1;
            }
            else
            {
                if (Projectile.timeLeft >  50)
                    Projectile.timeLeft =  50;
                float progress = Clamp(Projectile.timeLeft / 50f, 0, 1);
                OverallProgress = progress;
                Projectile.velocity *= .6f;
                    
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Main.rand.NextBool(8))
            {
                float progress = Clamp(Projectile.timeLeft / 50f, 0, 1);
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(6), Projectile.velocity, Color.RoyalBlue*progress, 20, 1, .24f);
            }
            if (Timer == 0)
            {
                OriginalSpeed = Projectile.velocity;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            //for(int i =0;i<4;i++)
            {
                ECSParticle.ShinyCrossStarSmall(Projectile.Center, Vector2.Zero, Color.CornflowerBlue, 40, 1, 0.52f);
            }
            base.OnHitNPC(target, hit, damageDone);
        }
        public float OverallProgress = 0;
        public BlendState BlendState => BlendState.Additive;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
                public void RenderPixelated(SpriteBatch sb)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 _);
            Texture2D orb = LostbeltModAssets.Particle_HRShinyOrbSmall.Value;
            Vector2 overallOrb = new Vector2(.9f*OverallProgress, .61f) * .97f*.5f;
            float rot = Projectile.rotation ;
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * -10, Color.RoyalBlue* OverallProgress, Projectile.rotation, orb.Size() / 2f, 0.9f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * -10, Color.CornflowerBlue* .95f * OverallProgress, Projectile.rotation, orb.Size() / 2f, 0.7f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * -10, Color.White * .85f * OverallProgress, Projectile.rotation, orb.Size() / 2f, .5f * OverallProgress * overallOrb);
            orb = LostbeltModAssets.Particle_HRStarWhite.Value;
            overallOrb = new Vector2(.9f*OverallProgress, .36f) * .4f*.75f;
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * -10, Color.RoyalBlue* OverallProgress, rot, orb.Size() / 2f, 0.9f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * -10, Color.CornflowerBlue* .95f * OverallProgress, rot, orb.Size() / 2f, 0.7f * OverallProgress * overallOrb);
            SB.FastDraw(orb, drawPos + Projectile.SafeDir() * -10, Color.White * .85f * OverallProgress, rot, orb.Size() / 2f, .5f * OverallProgress * overallOrb);

            DrawTrails(LostbeltModAssets.Trail_ManaStreakShiny.Texture, Color.RoyalBlue, 1.15f*.5f, 0.95f);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.SkyBlue*.75f, 1.25f, .95f, 1.5f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreak.Texture, Color.White*.5f, 0.315f, .895f, 1.25f);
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
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 210f * offsetHeight);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * Clamp(Projectile.velocity.Length(), 0f, 1f) * OverallProgress);
            shader.Parameters["uFadeoutLength"].SetValue(0.86f);
            shader.Parameters["uFadeinLength"].SetValue(0.05f);
            shader.CurrentTechnique.Passes[0].Apply();

            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];
            float rad = 1;
            if (Projectile.timeLeft < 50)
                rad = Projectile.timeLeft / 50f * Projectile.Opacity;

            int posCount = (int)((Projectile.oldPos.Length) * rad * OverallProgress * .75f);
            for (int j = 0; j < posCount; j++)
            {
                if (Projectile.oldPos[j] != Vector2.Zero)
                {
                    Vector2 drawPos = Projectile.oldPos[j] + Projectile.Size / 2 + Projectile.SafeDir() * OverallProgress;
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 15 * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            PixelatedRenderManager.BeginDrawProj = true;
            
            return false;
        }
    }
}
