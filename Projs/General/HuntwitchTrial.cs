using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.General
{
    public class HuntwitchTrial : LostbeltProjs, IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Typeless;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public float Progress = 0;
        public ref float Timer => ref Projectile.ai[0];
        public NPC CurTarget = null;
        public Vector2 PosOffset = Vector2.Zero;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.width = 16;
            Projectile.height = 48;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.noEnchantmentVisuals = true;
            Projectile.SetupImmnuity(10, ImmnuityType.Local);
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
        }
        public override void OnFirstFrame()
        {
            ScarletSound(LostbeltSoundAssets.Misc_AirCharge, Projectile.Center);
            ScreenShakeSystem.AddScreenShakes(Projectile.Center, 5, 5, RandRotTwoPi);
            for (int i = 0; i < 32; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center.ToRandCirclePos(15, 2) - Vector2.UnitY * Main.rand.NextFloat() * 150, DustID.Torch, RandVelTwoPi(1, 1.1f) * 5);
                d.scale *= 1.5f;
                d.noGravity = true;
            }
        }
        public override void ProjAI()
        {
            Timer++;
            if (!CurTarget.IsLegal())
            {
                CurTarget = null;
                Projectile.timeLeft = 50;
            }
            else
            {
                Projectile.Center = CurTarget.Center+PosOffset;
                CurTarget.Lostbelt().igniteHuntwitch = 3;
            }
            if(Projectile.timeLeft<50)
            {
            Progress = Lerp(0, 1, EaseOutBack(Utils.GetLerpValue(0, 50, Projectile.timeLeft, true)));
            }
            else
            {
            Progress = Lerp(0, 1, EaseOutBack(Utils.GetLerpValue(0, 20, Timer, true)));

            }
            if (Projectile.IsOutScreen())
                return;
            ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(20, 2), -Vector2.UnitY * 16, RandLerpColor(Color.Orange, Color.OrangeRed), Main.rand.Next(30, 51), RandRotTwoPi, 1, 0.23f, false, BlendState.Additive);
            Dust.NewDustPerfect(Projectile.Center.ToRandCirclePos(20, 2), DustID.Torch, -Vector2.UnitY * 5);
        }
        public override bool ShouldUpdatePosition()
        {
            return false;
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            base.ModifyDamageHitbox(ref hitbox);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public BlendState BlendState => BlendState.AlphaBlend;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public void RenderPixelated(SpriteBatch spriteBatch)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            float ProjRotOffset = PiOver2;
            Vector2 drawPosition2 = Projectile.Center - Main.screenPosition;
            Texture2D texture2 = LostbeltModAssets.Noise_HeavyAura.Value;
            Vector2 orig = new Vector2(texture2.Width / 2, texture2.Height / 2);
            float rotation = Projectile.rotation + ProjRotOffset;
            DrawPiller(spriteBatch, drawPosition2);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            LostbeltMethods.ApplyAlphaCut(new Vector4(.6f, .16f, .2f, .2f), new Vector2(Main.GlobalTimeWrappedHourly * 1.5f, 0), new Vector2(0.65f, 1.2f), Color.Orange);
            drawPosition2 -= Vector2.UnitY * 85f;
            Vector2 noiseScale = new Vector2(.35f, .08f) * 2f * new Vector2(1, Progress);
            for (int i = 0; i < 3; i++)
                spriteBatch.Draw(texture2, drawPosition2 + (TwoPi / 3f * i).ToRotationVector2() * 1.1f, null, Color.Orange * Projectile.Opacity * .85f, rotation, orig, noiseScale, 0, 0f);
            spriteBatch.Draw(texture2, drawPosition2, null, Color.OrangeRed * Projectile.Opacity, rotation, orig, noiseScale, 0, 0f);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);


            float timeScale = (float)Math.Cos(Main.GlobalTimeWrappedHourly * 15f);
            float scale1 = Lerp(1f, 1.1f, Utils.GetLerpValue(-1f, 1f, timeScale, true));
            Texture2D sharpTear = LostbeltModAssets.Particle_SharpTear;
            Vector2 drawPos = Projectile.Center - Main.screenPosition - Vector2.UnitY * 1;
            float rot = Projectile.rotation + PiOver2;
            for (float i = 0; i <= 1f; i += .1f)
            {
                Vector2 scale = new Vector2(1 - i, i) * new Vector2(1, 3) * scale1;
                Color c = Color.Lerp(Color.OrangeRed, Color.Orange, EaseInCubic(i));
                spriteBatch.Draw(sharpTear, drawPos, null, c, rot, sharpTear.Size() / 2f, scale, 0, 0);
            }
            sharpTear = LostbeltModAssets.Particle_ShinyOrb.Value;
            drawPos = Projectile.Center - Main.screenPosition - Vector2.UnitY * 1;
            Vector2 orbscale = new Vector2(.65f, .12f) * 1.35f * scale1 * new Vector2(Progress, 1);
            spriteBatch.Draw(sharpTear, drawPos, null, Color.OrangeRed, 0, sharpTear.Size() / 2f, orbscale, 0, 0);
            spriteBatch.Draw(sharpTear, drawPos, null, Color.Orange, 0, sharpTear.Size() / 2f, orbscale * .95f, 0, 0);
            sharpTear = LostbeltModAssets.Particle_CrossGlow.Value;
            Rectangle cutSrc = sharpTear.Bounds;
            cutSrc.Height /= 2;
            Vector2 curSrcOri = new Vector2(cutSrc.Width / 2, cutSrc.Height);
            Vector2 glowScale = new Vector2(.12f, .3f) * 1f * new Vector2(Progress, 1) * scale1;
            for (int i = 0; i < 3; i++)
                spriteBatch.Draw(sharpTear, drawPos + ((TwoPi / 3f) * i).ToRotationVector2() * 1.2f, cutSrc, Color.OrangeRed, 0, curSrcOri, glowScale, 0, 0);
            spriteBatch.Draw(sharpTear, drawPos, cutSrc, Color.Orange, 0, curSrcOri, glowScale * .95f, 0, 0);
            LostbeltMethods.EndShaderAreaPixel();
        }
        public void DrawPiller(SpriteBatch sb, Vector2 drawPos)
        {
            Effect shader = LostbeltShaderAssets.VolcanoEruptingShader;
            shader.Parameters["uBaseColor"].SetValue(Color.OrangeRed.ToVector4() * 0.3f);
            shader.Parameters["uTargetColor"].SetValue(Color.Orange.ToVector4() * 0.8f);
            shader.Parameters["uTime"].SetValue(-Main.GlobalTimeWrappedHourly * 50);
            shader.Parameters["uIntensity"].SetValue(0.3f);
            shader.Parameters["uNoiseScale"].SetValue(new Vector2(14f, 5f));
            shader.Parameters["UseColor"].SetValue(true);
            shader.Parameters["uFadeRange"].SetValue(0.192f);
            shader.CurrentTechnique.Passes[0].Apply();
            Main.graphics.GraphicsDevice.Textures[1] = LostbeltModAssets.Noise_HeavyAura.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointWrap;

            Texture2D tex = LostbeltModAssets.Texture_FireBallPixel.Value;
            Rectangle cutSource = tex.Bounds;
            cutSource.Height /= 2;
            Vector2 ori = new Vector2(cutSource.Width / 2, cutSource.Height);
            int drawCount = 4;
            for (int j = 0; j < drawCount; j++)
            {

                for (float i = 1; i >= 0; i -= .1f)
                {
                    shader.Parameters["uColorFactor"].SetValue(i);
                    Color c = Color.Orange;
                    Vector2 scale = new Vector2(1.5f * (1 - i), 4.6f * EaseOutCubic(i)) * Projectile.scale * .81f * new Vector2(Progress, 1f);
                    sb.Draw(tex, drawPos - Vector2.UnitY * i * .5f, cutSource, c, 0, ori, scale, 0, 0);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.Lostbelt().FirstFrame)
                PixelatedRenderManager.BeginDrawProj = true;
            return false;
        }
    }
}
