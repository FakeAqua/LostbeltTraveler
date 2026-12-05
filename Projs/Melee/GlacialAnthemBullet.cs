using LostbeltTraveler.Buffs.Debuffs;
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
    public class GlacialAnthemBullet : LostbeltProjs, IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public ref float Timer => ref Projectile.ai[0];
        public bool IsHoming
        {
            get => Projectile.ai[1] == 1;
            set => Projectile.ai[1] = value ? 1 : 0;
        }
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(30);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.MaxUpdates = 4;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.SetupImmnuity(10 * Projectile.MaxUpdates);
            Projectile.timeLeft = 600;
            Projectile.penetrate = 4;
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return base.OnTileCollide(oldVelocity);
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (!IsHoming)
                Projectile.AffactedByGrav(yAdd: 1.1f / 2f);
            else
            {
                Timer++;
                if (Projectile.MaxUpdates * 7 < Timer)
                {
                    if (Projectile.GetTargetSafe(out NPC target, canPassWall: true))
                        Projectile.HomingTarget(target.Center, -1, 8f, 20f, 10);
                    else
                    {
                        if (Projectile.velocity.LengthSquared() > 8 * 8f)
                            Projectile.velocity *= .9f;
                        else
                            Projectile.velocity *= 1.1f;
                    }
                }

            }

            if (Projectile.IsOutScreen())
                return;
            if (Main.rand.NextBool(4))
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(8) - Projectile.velocity, Projectile.velocity / 2f,
                    RandLerpColor(Color.SkyBlue, Color.White), 40, RandRotTwoPi, .65f, 0.35f * Main.rand.NextFloat(.9f, 1.1f), Main.rand.NextBool(), BlendState.Additive);
            if (Main.rand.NextBool(4))
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(8, 8) + Projectile.SafeDir() * 15f, Projectile.velocity, RandLerpColor(Color.RoyalBlue, Color.CornflowerBlue), 10, 1, 0.64f, 0.2f);

            base.ProjAI();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<AbsoluteZeroBuff>(), 120);
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void OnKill(int timeLeft)
        {
            ScarletSound(LostbeltSoundAssets.Misc_Ding, Projectile.Center, .4f, 0, .4f);
            for (int i = 0; i < 8; i++)
            {
                Color Firecolor = RandLerpColor(Color.White, Color.RoyalBlue);
                Vector2 spawnPos = Projectile.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (Projectile.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .45f, .28f * .35f, BlendState.Additive);
            }
            for (int i = 0; i < 5; i++)
            {
                ECSParticle.StarShape(Projectile.Center, RandVelTwoPi(0.3f, 1.4f) * 2, Color.RoyalBlue, 30, 1, .5f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 8; i++)
            {
                ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f), RandLerpColor(Color.RoyalBlue, Color.AliceBlue), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .08f, .35f);
            }
            for (int i = 0; i < 22; i++)
            {
                ECSParticle.LightntingGlow(Projectile.Center.ToRandCirclePos(8),
                    -Projectile.oldVelocity.ToSafeNormalize() * Main.rand.NextFloat(-.1f, 1f) * 10f, RandLerpColor(Color.CornflowerBlue, Color.LightSkyBlue), 40, 1, 0.4f);
            }
            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            PixelatedRenderManager.BeginDrawProj = true;
            Texture2D tex = Projectile.GetTexture();
            Vector2 ori = tex.Size() / 2;
            //绘制残影
            Texture2D orb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 sc = new Vector2(1.25f, .5f) * 1.2f;
            SB.FastDraw(orb, pos, Color.RoyalBlue.ToAddColor(), Projectile.rotation, orb.Size() / 2f, Projectile.scale * 1 * sc);
            SB.FastDraw(orb, pos, Color.SkyBlue.ToAddColor(), Projectile.rotation, orb.Size() / 2f, Projectile.scale * 1 * sc * .95f);

            int length = Projectile.oldPos.Length / 2;
            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + PiOver2;
                Color c = Color.Lerp(Color.SkyBlue, Color.CornflowerBlue, EaseOutCubic(progress));
                float scale = (1f - (EaseOutCubic(progress) * 0.5f)) * Projectile.scale;
                float opac = Lerp(.85f, 0f, progress);
                SB.FastDraw(tex, oldPos + Main.rand.NextVector2Circular(1.5f, 1.5f), c.ToAddColor(50) * .6f * opac * opac, oldRot, ori, scale * 1.05f, 0);
                Color c2 = Color.Lerp(Color.White, Color.RoyalBlue, EaseOutCubic(progress));
                if (i == 0)
                    SB.FastDraw(tex, oldPos, Color.White, oldRot, ori, Projectile.scale, 0);
                else
                    SB.FastDraw(tex, oldPos, c2.ToAddColor(150) * .6f * opac * opac, oldRot, ori, scale, 0);
            }
            return false;
        }
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public BlendState BlendState => BlendState.Additive;

        public void RenderPixelated(SpriteBatch sb)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            DrawTrails(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.RoyalBlue, 1.5f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreakTiny.Texture, Color.DeepSkyBlue, .95f);
            DrawTrails(LostbeltModAssets.Trail_ManaStreakTiny.Texture, Color.White, .85f);
            LostbeltMethods.EndShaderAreaPixel();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overWiresUI.Add(index);
        }
        public void DrawTrails(Asset<Texture2D> useTex, Color drawColor, float multipleSize = 1f, float alphaValue = 1f, float offsetHeight = 1f)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return;

            if (Projectile.oldPos.Length < 3)
                return;
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            float laserLength = 10;
            shader.Parameters["LaserTextureSize"].SetValue(useTex.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(laserLength, useTex.Height()));
            shader.Parameters["uTime"].SetValue(Main.GlobalTimeWrappedHourly * -150.2f);
            shader.Parameters["uColor"].SetValue(drawColor.ToVector4() * Projectile.Opacity * alphaValue * Clamp(Projectile.velocity.Length(), 0f, 1f));
            shader.Parameters["uFadeoutLength"].SetValue(0.9f);
            shader.Parameters["uFadeinLength"].SetValue(0.1f);
            shader.CurrentTechnique.Passes[0].Apply();
            GD.Textures[1] = LostbeltModAssets.Texture_Spirite.Value;
            GD.SamplerStates[1] = SamplerState.PointWrap;
            DrawSetting drawSetting = new(useTex.Value);
            List<TrailDrawDate> trailDrawDates = [];
            int posCount = (int)(Projectile.oldPos.Length * Projectile.Opacity * 0.950f);
            for (int j = 0; j < posCount - 1; j++)
            {
                if (Projectile.oldPos[j] != Vector2.Zero)
                {
                    Vector2 drawPos = Projectile.oldPos[j] + new Vector2(Projectile.width / 2, Projectile.height / 2);
                    trailDrawDates.Add(new(drawPos, drawColor, new Vector2(0, 45 * multipleSize * Projectile.scale), Projectile.oldRot[j]));
                }
            }
            TrailRender.RenderTrail([.. trailDrawDates], drawSetting);
        }
    }
}
