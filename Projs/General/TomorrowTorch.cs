using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.General
{
    public class TomorrowTorch : LostbeltProjs, IPixelatedRenderer
    {
        public int StickDuration = 80;
        public float StickProgress => Utils.GetLerpValue(0, StickDuration, Projectile.timeLeft, true);
        public override EnumDamageClass Category => EnumDamageClass.Typeless;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(33);
        }
        public override void ExSD()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.SetupImmnuity(10);
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
        }
        public override void ProjAI()
        {
            Projectile.velocity.Y += 0.1f;
            Projectile.velocity *= 0.995f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0f, 0.5f, 0.15f);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity *= .9f;
            if (Projectile.timeLeft > StickDuration)
                Projectile.timeLeft = StickDuration;
            return false;
        }
        public BlendState BlendState => BlendState.Additive;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public void RenderPixelated(SpriteBatch spriteBatch)
        {
            float Progress = StickProgress;
            float overallScale = .3f;
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Texture2D glow = LostbeltModAssets.Particle_CrossGlow.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float lerp = (float)Math.Sin(Main.timeForVisualEffects * .09f) * 1f;
            float Scale1 = .5f * Progress + 0.02f * lerp;
            Scale1 *= overallScale;

            SB.Draw(glow, pos, null, Color.DarkGoldenrod, 0, glow.Size() / 2f, Scale1, SpriteEffects.None, 0);
            SB.Draw(glow, pos, null, Color.OrangeRed, PiOver2, glow.Size() / 2f, Scale1, SpriteEffects.None, 0);
            SB.Draw(glow, pos, null, Color.Orange, PiOver4, glow.Size() / 2f, Scale1, SpriteEffects.None, 0);

            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);

            DrawTrails(LostbeltModAssets.Trail_ManaStreakShiny.Texture, Color.DarkOrange, 1f, 1f, 1f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreakShiny.Texture, Color.OrangeRed, .5f, 1f, 1f);
            DrawTrails(LostbeltModAssets.Trail_Lightning4.Texture, Color.Orange, 0.7f);

            LostbeltMethods.EndShaderAreaPixel();
        }
        public void DrawTrails(Asset<Texture2D> useTex, Color drawColor, float multipleSize = 1f, float alphaValue = 1f, float offsetHeight = 1f)
        {

            if (Projectile.oldPos.Length < 3)
                return;
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(useTex.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(useTex.Width(), useTex.Height()));
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 370f * offsetHeight);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * StickProgress);
            shader.Parameters["uFadeoutLength"].SetValue(0.7f);
            shader.Parameters["uFadeinLength"].SetValue(0f);
            shader.CurrentTechnique.Passes[0].Apply();

            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];

            int posCount = (int)((Projectile.oldPos.Length) * StickProgress);
            for (int j = 0; j < posCount; j++)
            {
                if (Projectile.oldPos[j] != Vector2.Zero)
                {
                    Vector2 vec = Projectile.oldRot[j].ToRotationVector2().RotatedBy(PiOver2);
                    Vector2 drawPos = Projectile.oldPos[j] + new Vector2(Projectile.width / 2, Projectile.height / 2);
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 3 * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            PixelatedRenderManager.BeginDrawProj = true;
            return false;
        }
    }
}
