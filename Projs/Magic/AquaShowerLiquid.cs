using ContinentOfJourney.Buffs;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class AquaShowerLiquid : LostbeltProjs, IPixelatedRenderer
    {
        public List<Vector2> OldPositionList = new();
        public List<float> OldRotationList = new();
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public override void SetStaticDefaults()
        {
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.MaxUpdates = 2;
            Projectile.SetupImmnuity(15);
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            OldRotationList.Add(Projectile.rotation);
            OldPositionList.Add(Projectile.Center);
            if (OldRotationList.Count > 30)
                OldRotationList.RemoveAt(0);
            if (OldPositionList.Count > 30)
                OldPositionList.RemoveAt(0);
            Projectile.velocity.Y += 0.2f;
            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
            if (Projectile.IsOutScreen())
                return;
            if (Main.rand.NextBool())
                ECSParticle.ShinyCrossStarSmall(Projectile.Center.ToRandCirclePos(8), Projectile.velocity, Color.RoyalBlue, 15, 1, 0.2f);
            if (Main.rand.NextBool())
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center.ToRandCirclePos(8), DustID.UnusedWhiteBluePurple);
                d.velocity = Projectile.velocity.ToRandVelocity(ToRadians(15), 4f, 6f);
                d.noGravity = true;
            }    

        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
            {
                Color Firecolor = RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .45f, .28f * .35f, BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 2, Color.LightSkyBlue, 30, 1, .5f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 1.1f, RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .35f);
            }
            ScarletSound(SoundID.Item10, Projectile.Center);

            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<VulnerableBuff>(), 120);
            for (int i = 0; i < 4; i++)
            {
                Color Firecolor = RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .45f, .28f * .35f, BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 2, Color.LightSkyBlue, 30, 1, .5f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 4; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 1.1f, RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .35f);
            }

            base.OnHitNPC(target, hit, damageDone);
        }
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public BlendState BlendState => BlendState.AlphaBlend;
        public void RenderPixelated(SpriteBatch sb)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.AlphaBlend);
            Texture2D line = LostbeltModAssets.Particle_SharpTear;
            int count = OldPositionList.Count;
            float overallScale = 1f;
            float overallAlpha = 1f;

            //Copy-right:VFX
            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;

                float sineScale = MathF.Sin((float)Main.timeForVisualEffects * 0.45f) * 0.1f;

                Vector2 AfterImagePos = OldPositionList[i] - Main.screenPosition + Main.rand.NextVector2Circular(1.5f, 1.5f);

                float startScale = 1.1f + sineScale;

                float rot = OldRotationList[i] + PiOver2;
                Color between = Color.Lerp(Color.RoyalBlue, Color.DeepSkyBlue, 0.15f);
                Color col = Color.Lerp(between, Color.CornflowerBlue, 1f - progress);

                float easedFadeValue = progress * progress * overallAlpha;
                Vector2 lineScale = new Vector2(0.2f + 0.34f * progress, 1.25f);
                lineScale.Y *= overallScale;
                Vector2 lineScale2 = new Vector2(0.05f + 0.1f * progress, 1.25f);
                lineScale2.Y *= overallScale;
                SB.FastDraw(line, AfterImagePos, Color.Black * .4f * easedFadeValue, rot, line.Size() / 2f, lineScale * startScale, SpriteEffects.None);
                SB.FastDraw(line, AfterImagePos, col.ToAddColor() * .985f * easedFadeValue, rot, line.Size() / 2f, lineScale * startScale, SpriteEffects.None);
                SB.FastDraw(line, AfterImagePos, Color.White.ToAddColor() * .5f * easedFadeValue, rot, line.Size() / 2f, lineScale2 * startScale, SpriteEffects.None);
            }
            
            LostbeltMethods.EndShaderAreaPixel();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            PixelatedRenderManager.BeginDrawProj = true;
            return false;
        }
    }
}
