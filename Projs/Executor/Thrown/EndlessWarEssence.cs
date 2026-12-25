using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarEssence : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public Vector2 BeginPos = Vector2.Zero;
        public Vector2 EndPos = Vector2.Zero;
        public float LaserLength => Vector2.Distance(BeginPos, EndPos);
        public float Opacity = 0;
        public float LifeProgress => Utils.GetLerpValue(0, 150, Projectile.timeLeft, true);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4400;
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 8;
            Projectile.width = Projectile.height = 16;
            Projectile.penetrate = 3;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.SetupImmnuity(10);
            Projectile.timeLeft = 300;
            Projectile.Opacity = 0;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override bool? CanDamage()
        {
            return base.CanDamage();
        }
        public override void OnFirstFrame()
        {
            ECSParticle.CrossGlow(Projectile.Center, Color.LightSkyBlue, 60, 1, .25f * .75f, .2f);
            ECSParticle.CrossGlow(Projectile.Center, Color.RoyalBlue, 60, 1, .3f * .75f, .2f);
            for (int i = 0; i < 16; i++)
            {
                ECSParticle.TurbulenceShinyOrb(Projectile.Center.ToRandCirclePosEdge(10), 1.4f, RandLerpColor(Color.CornflowerBlue, Color.SkyBlue), 40, 1, .1f, RandRotTwoPi, .5f);
            }
            for (int i = 0; i < 16; i++)
            {
                ECSParticle.ShinyCrossStarSmall(Projectile.Center, RandVelTwoPi(1.6f, 2.1f), Color.RoyalBlue, 40, 1, 0.35f, Main.rand.NextFloat(-.1f, .1f) * 0f);
            }
            BeginPos = Projectile.Center - Projectile.velocity.ToSafeNormalize() * 30f;
            EndPos = Projectile.Center;
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            EndPos = Projectile.Center;
            Projectile.rotation = BeginPos.GetNormalVector2(EndPos).ToRotation();
            if ((Projectile.damage == 0 && Projectile.penetrate == -1) || Projectile.timeLeft <= 150)
            {
                if (Projectile.timeLeft > 150)
                    Projectile.timeLeft = 150;
                Projectile.Opacity = LifeProgress;
                Projectile.velocity *= .8f;
            }
            if (Projectile.timeLeft > 150)
            {
                Projectile.Opacity = Lerp(Projectile.Opacity, 1f, .2f);
                if (Projectile.Opacity > .98f)
                    Projectile.Opacity = 1;
                if (Main.rand.NextFloat() > Projectile.Opacity)
                    return;
                if (Main.rand.NextBool(8))
                    ECSParticle.ShinyCrossStarSmall(Projectile.Center.ToRandCirclePos(9), Projectile.velocity / 4f, RandLerpColor(Color.RoyalBlue, Color.CornflowerBlue), 40, LifeProgress, 0.25f * LifeProgress, 0);
                if (Main.rand.NextBool(4))
                    ECSParticle.TurbulenceShinyOrb(Projectile.Center.ToRandCirclePos(5), 1.4f, RandLerpColor(Color.CornflowerBlue, Color.SkyBlue), 40, 1, .1f, RandRotTwoPi, .5f);

            }

        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            SB.EnterShaderArea();
            DrawLaser(Color.RoyalBlue, 0.13f);
            DrawLaser(Color.SkyBlue, 0.06f);
            DrawLaser(Color.White, 0.03f);
            SB.EndShaderArea();
            return false;
        }
        public void DrawLaser(Color colro, float height = 0.2f, float op = 0.1f, int Speed = -50)
        {
            Asset<Texture2D> trail = LostbeltModAssets.Trail_TerraRayFlow.Texture;
            float TextureHeight = trail.Height();
            float TextureWidth = trail.Width();
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(trail.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(LaserLength, TextureHeight));
            shader.Parameters["uTime"].SetValue(Main.GlobalTimeWrappedHourly * Speed);
            shader.Parameters["uColor"].SetValue(colro.ToVector4() * Projectile.Opacity);
            shader.Parameters["uFadeoutLength"].SetValue(op);
            shader.Parameters["uFadeinLength"].SetValue(op);
            shader.CurrentTechnique.Passes[0].Apply();

            Vector2 orig = new(0, TextureHeight / 2);
            float xScale = LaserLength / TextureWidth;
            SB.Draw(trail.Value, BeginPos - Main.screenPosition, null, Color.White, Projectile.rotation, orig, new Vector2(xScale, height), SpriteEffects.None, 0);
        }
    }
}
