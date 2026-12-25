using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Items.Weapons.Executor.Thrown;
using System;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarProj : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public ref float Timer => ref Projectile.ai[0];
        public enum State
        {
            Shoot,
            Return
        }
        public State AttackState
        {
            get => (State)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(8);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.MaxUpdates = 4;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.noEnchantmentVisuals = true;
            Projectile.SetupImmnuity(30);
            Projectile.penetrate = -1;

        }
        public override void ProjAI()
        {
            Projectile.rotation += .1f * Math.Sign(Projectile.velocity.X);
            if (AttackState == State.Shoot)
            {
                Timer++;
                if (Timer > Projectile.MaxUpdates * 15)
                {
                    Timer = 0;
                    AttackState = State.Return;
                }
            }
            else
            {
                Projectile.HomingTarget(Owner.Center, -1, 16, 20);
                if (Projectile.Hitbox.Intersects(Owner.Hitbox))
                {
                    Projectile.Kill();
                }
            }
            if (Projectile.IsOutScreen())
                return;
            Vector2 startedPos = Projectile.Center.ToRandCirclePos(60);
            if (Main.rand.NextBool(4))
                ECSParticle.HighResolutionThunder(startedPos, Vector2.Zero, Color.SkyBlue, 30, 1, RandRotTwoPi, .23f, 2);
            if (Main.rand.NextBool(2))
            {
                ECSParticle.ShinyCrossStarECS(startedPos, Projectile.velocity, Color.RoyalBlue, 20, 1, 0.6f);
            }

        }
        public bool HasExecutionProj => Owner.HasProj<EndlessWarHeavySmasher>() || Owner.HasProj<EndlessWarSoulStream>();
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!HasExecutionProj)
            {
                Projectile.AddExecutionTimeImmediate<EndlessWar>();
            }
            ScarletSound(LostbeltSoundAssets.Smash_Ground, Projectile.Center, 1, 0, .3f);
            ScarletSound(LostbeltSoundAssets.Lightning_Strike, target.Center, .6f, pitch: .6f);
            Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<EndlessWarThunder>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            for (int i = 0; i < 16; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePosEdge(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 7f);
                ECSParticle.LightntingGlow(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(20, 30), 1f, Main.rand.NextFloat(.75f, 1.1f) * .55f, 2);
            }
            for (int i = 0; i < 36; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                ECSParticle.SmokeParticle(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(35, 55), RandRotTwoPi, .45f, 0.30f * Main.rand.NextFloat(.7f, 1.1f), true, BlendState.Additive);
            }
            for (int i = 0; i < 14; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                ECSParticle.SnowCloud(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(35, 55), RandRotTwoPi, .41f, 0.09f * Main.rand.NextFloat(.7f, 1.1f), BlendState.Additive);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePosEdge(20);
                new TurbulenceGlowOrb(pos, 6.4f, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), 60, 0.23f * Main.rand.NextFloat(.7f, .9f), RandRotTwoPi).Spawn();
            }
            for (int i = 0; i < 24; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(20);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 11.8f);
                ECSParticle.ShinyCrossStarECS(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), 35, .585f, 0.45f * Main.rand.NextFloat(.75f, 1f), 0.2f);
            }
            new CrossGlow(target.Center, Color.LightSkyBlue, 30, .81f, 0.48f, false).Spawn();

        }
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 ori);
            float rotFix = Projectile.spriteDirection > 0 ? PiOver4 : PiOver4 + Pi;
            SpriteEffects flipSprite = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + rotFix;
                Color c = Color.Lerp(Color.SkyBlue, Color.DarkSeaGreen, progress);
                float scale = (1f - (progress * 0.45f)) * Projectile.scale;
                float opac = Lerp(1f, 0f, progress);
                SB.FastDraw(projTex, oldPos + Main.rand.NextVector2Circular(3, 3), c.ToAddColor() * .75f * opac * opac, oldRot, ori, scale * 1.1f, flipSprite);
                Color c2 = Color.Lerp(Color.CornflowerBlue, Color.DarkSeaGreen, progress);
                SB.FastDraw(projTex, oldPos, c2.ToAddColor(150) * .9f * opac * opac, oldRot, ori, scale, flipSprite);
            }
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(projTex, drawPos + Main.rand.NextVector2Circular(3, 3), Color.LightSkyBlue.ToAddColor() * .5f, Projectile.rotation + rotFix, ori, Projectile.scale * 1.05f, flipSprite);
            }
            SB.FastDraw(projTex, drawPos, Color.White, Projectile.rotation + rotFix, ori, Projectile.scale, flipSprite);

            return false;
        }
    }
}
