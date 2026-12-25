using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Metaballs;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarBeam : LostbeltProjs, IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public AnimationStruct Helper = new(3);
        public int FatherIndex = -1;
        public Vector2 FatherOffset = Vector2.Zero;
        public Vector2 EndPos = Vector2.Zero;
        public Vector2 BeginPos = Vector2.Zero;
        public float LaserLength = 0;
        public int LifeTimeMax = 50;
        public Vector2 SpawnPosition = Vector2.Zero;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public List<Vector2> FirePosList = new List<Vector2>();
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.extraUpdates = 0;
            Projectile.timeLeft = LifeTimeMax;
            Projectile.SetupImmnuity(-1);
            Projectile.penetrate = -1;
            Projectile.scale = 1;
            Projectile.Opacity = 0;
            Projectile.tileCollide = false;
        }
        public override void OnFirstFrame()
        {
            ScarletSound(LostbeltSoundAssets.Misc_MagicStaffFire, Projectile.Center, .2f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            BeginPos = Projectile.Center;
            EndPos = Projectile.Center;
            Helper.MaxProgress[0] = 10;
            Helper.MaxProgress[1] = 5;
            for (int i = 0; i < 250; i++)
            {
                Vector2 pos = Projectile.Center.ToRandCirclePos(3f) + Projectile.SafeDirByRot() * 45f + Projectile.SafeDirByRot() * 6f * i;
                if (LostbeltMethods.OutOffScreen(pos))
                    break;
                if (PerformanceMode && i % 4 == 0)
                    continue;
                ShinyStardust.SpawnSharpTearClean(pos, Projectile.SafeDirByRot().ToRandVelocity(0, 1.2f, 1.6f), 0.921f, 60);
            }
            int offset = PerformanceMode ? 10 : 0;
            for (int i = 0; i < 25 - offset; i++)
            {
                ShinyStardust.SpawnSharpTearClean(Projectile.Center + Projectile.SafeDirByRot() * 15f, Projectile.velocity.ToRandVelocity(ToRadians(15f), 1f, 28f), 0.56f, 90);
            }
            new CrossGlow(Projectile.Center, Color.RoyalBlue, 40, 1, 0.38f).Spawn();
            new CrossGlow(Projectile.Center, Color.CornflowerBlue, 40, 1, 0.28f).Spawn();
            new CrossGlow(Projectile.Center, Color.White, 40, 1, 0.18f).Spawn();

            offset = PerformanceMode ? 80 : 0;
            for (int i = 0; i < 160 - offset; i++)
            {
                float offsetAngle = TwoPi * i / (160f - offset);
                float unitOffsetX = (float)Math.Pow(Math.Cos(offsetAngle), 3D) * 0.5f;
                float unitOffsetY = (float)Math.Pow(Math.Sin(offsetAngle), 3D) * 0.5f;
                Vector2 puffDustVelocity = new Vector2(unitOffsetX, unitOffsetY) * 4f * 1.0f;
                ShinyStardust.SpawnCircle(Projectile.Center, puffDustVelocity, 0.13f);
            }
            for (int i = 0; i < 160 - offset; i++)
            {
                float offsetAngle = TwoPi * i / (160f - offset);
                float unitOffsetX = (float)Math.Pow(Math.Cos(offsetAngle), 3D) * 0.5f;
                float unitOffsetY = (float)Math.Pow(Math.Sin(offsetAngle), 3D) * 0.5f;
                Vector2 puffDustVelocity = new Vector2(unitOffsetX, unitOffsetY).RotatedBy(PiOver4) * 3f * 1.0f;
                ShinyStardust.SpawnCircle(Projectile.Center, puffDustVelocity, 0.13f);
            }
            for (int i = 0; i < 4; i++)
            {
                float offsetAngle = TwoPi * i / 4f + PiOver2;
                Vector2 vector = offsetAngle.ToRotationVector2() * 2f * 1.0f;
                for (int j = -8; j < 24; j++)
                    ShinyStardust.SpawnCircle(Projectile.Center, vector + vector * (j / 18f), 0.13f);
            }
        }

        public override void ProjAI()
        {
            if (FatherIndex != -1)
            {
                Projectile p = Main.projectile[FatherIndex];
            }

            if (Projectile.timeLeft == 40)
            {

            }
            if (Projectile.timeLeft < 15)
            {
                Projectile.Opacity = Lerp(Projectile.Opacity, 0, .12f);
                if (Projectile.Opacity < .02f)
                    Projectile.Opacity = 0;
            }
            else
            {
                Projectile.Opacity = Lerp(Projectile.Opacity, 1f, .2f);
                if (Projectile.Opacity > .98f)
                    Projectile.Opacity = 1;
            }
            UpdateLaserLength();
        }
        public void UpdateLaserLength()
        {
            if (Projectile.timeLeft < 15)
                return;

            LaserLength = (EndPos - BeginPos).Length();
            EndPos += new Vector2(120, 0).RotatedBy(Projectile.rotation);
            if (Projectile.timeLeft % 2 == 0)
            {
                FirePosList.Add(Projectile.Center);
            }
        }
        public void ShootBeamShard()
        {

        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overWiresUI.Add(index);
        }
        public BlendState BlendState => BlendState.AlphaBlend;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public void RenderPixelated(SpriteBatch spriteBatch)
        {

        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.Opacity < 0.1f)
                return false;
            float _ = float.NaN;
            Vector2 beamEndPos = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * BeamLength;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, beamEndPos, 24f, ref _);
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            SB.EnterShaderArea();
            DrawBeam(SB, Color.Lerp(Color.RoyalBlue, Color.SkyBlue, 0.55f), 0.10f * .35f * Projectile.scale);
            DrawBeam(SB, Color.Lerp(Color.SkyBlue, Color.RoyalBlue, 0.62f), 0.08f * Projectile.scale);
            DrawBeam(SB, Color.White, 0.05f * Projectile.scale);
            SB.EndShaderArea();

            return false;
        }
        public float BeamLength = 2200;
        public void DrawBeam(SpriteBatch sb, Color color, float height)
        {
            Asset<Texture2D> value = LostbeltModAssets.Trail_ManaStreak.Texture;
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(value.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(BeamLength, value.Height()));
            shader.Parameters["uTime"].SetValue(Main.GlobalTimeWrappedHourly * -70);
            shader.Parameters["uColor"].SetValue(color.ToVector4() * Projectile.Opacity);
            shader.Parameters["uFadeoutLength"].SetValue(0.02f);
            shader.Parameters["uFadeinLength"].SetValue(0.02f);
            shader.CurrentTechnique.Passes[0].Apply();
            Vector2 orig = new(0, value.Height() / 2);
            float xScale = LaserLength / value.Width();
            sb.Draw(value.Value, BeginPos - Main.screenPosition, null, color, Projectile.rotation, orig, new Vector2(xScale * Clamp(Projectile.scale, 0.02f, 1f), height * 0.8f), 0, 0);
        }
    }
}
