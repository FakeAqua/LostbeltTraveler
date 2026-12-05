using LostbeltTraveler.Buffs.Debuffs;
using LostbeltTraveler.Buffs.GoodBuffs;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    public class GlacialAnthemProj : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public ref float Timer => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(16);
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 3;
            Projectile.width = Projectile.height = 16;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.penetrate = 1;
            Projectile.SetupImmnuity(-1);
            Projectile.timeLeft = 450 * Projectile.MaxUpdates;


        }
        public override void OnFirstFrame()
        {
            for (int i = 0; i < 16; i++)
                ECSParticle.SmokeParticle(Projectile.Center, Projectile.velocity.ToRandVelocity(ToRadians(16), 1, 16f), RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue), 45, RandRotTwoPi, 1, 0.4f, false, BlendState.Additive);
            for (int i = 0; i < 16; i++)
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f), Projectile.velocity.ToRandVelocity(ToRadians(16), 1, 16), RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue), 45, RandRotTwoPi, .51f, .31f, true, BlendState.Additive);
            for (int i = 0; i < 16; i++)
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f), Projectile.velocity.ToRandVelocity(ToRadians(16), 1, 16), RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .64f, 0.2f, BlendState.Additive);

            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Timer++;
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.IsOutScreen())
                return;
            if (Main.rand.NextBool())
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(16) - Projectile.velocity, Projectile.velocity / 2f,
                    RandLerpColor(Color.SkyBlue, Color.White), 40, RandRotTwoPi, .65f, 0.35f * Main.rand.NextFloat(.9f, 1.1f), Main.rand.NextBool(), BlendState.Additive);
            if (Main.rand.NextBool())
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(16, 32), Vector2.UnitY * 2, RandLerpColor(Color.RoyalBlue, Color.CornflowerBlue), 40, 1, 0.74f, 0.2f);
        }
        public override void OnKill(int timeLeft)
        {
            float scale = .42f;
            ECSParticle.CrossGlow(Projectile.Center, Color.RoyalBlue, 45, 1, scale, 0.1f, BlendState.Additive);
            ECSParticle.CrossGlow(Projectile.Center, Color.SkyBlue, 45, 1, scale * .95f, 0.1f, BlendState.Additive);
            ECSParticle.CrossGlow(Projectile.Center, Color.White, 45, 1, scale * .9f, 0.1f, BlendState.Additive);

            for (int i = 0; i < 16; i++)
                ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f), RandVelTwoPi(0f, 9f), RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .64f, 0.2f, BlendState.AlphaBlend);
            for (int i = 0; i < 16; i++)
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(9f), RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, RandRotTwoPi, .81f, .41f, Main.rand.NextBool(), BlendState.Additive);
            for (int i = 0; i < 16; i++)
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(13f), RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, RandRotTwoPi, .81f, .31f, true, BlendState.Additive);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float rot = RandRotTwoPi;
            target.AddBuff(BuffType<AbsoluteZeroBuff>(), 120);
            Owner.AddBuff(BuffType<GlacialAnthemBuff>(), 120);
            if (Owner.HasBuff<GlacialAnthemBuff>() && target.lifeRegen < 0)
            {
                Owner.Lostbelt().frostHealing = Math.Abs(target.lifeRegen / 2);
            }
            for (int i = 0; i < 3; i++)
            {
                float args = rot + (TwoPi / 3f * i);
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, args.ToRotationVector2() * 18,
                    ProjectileType<GlacialAnthemSnowflake>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                //proj.ai[1] = 1;
                //proj.tileCollide = false;
                //proj.penetrate = 1;
                for (int j = 0; j < 16; j++)
                {
                    ECSParticle.LightntingGlow(Projectile.Center.ToRandCirclePos(15), args.ToRotationVector2() * Main.rand.NextFloat() * 8f, Color.LightSkyBlue, 40, 1, 0.4f);
                }
            }
            ScarletSound(LostbeltSoundAssets.Frostwave_Boom, Projectile.Center, .46f, 1, pitch: -.4f);

            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {

            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 ori);
            //不要试图理解这里的码，我测，我一直热重载调试出来的，直接拿过去抄然后自己改改参数就行了
            Texture2D line = LostbeltModAssets.Particle_SharpTear;
            Vector2 offset2 = Projectile.velocity.ToSafeNormalize() * 0f;
            float OverallScale = 1 * Projectile.scale;
            int dir = (Projectile.velocity.X > 0).ToDirectionInt();
            for (int i = 0; i < Projectile.oldRot.Length; i++)
            {
                float progress = 1 - (float)i / Projectile.oldRot.Length;
                Color col = Color.Lerp(Color.White, Color.CornflowerBlue * 1f, progress) * 1f;
                col = col.ToAddColor();
                Vector2 lineScale = new Vector2(0.45f * OverallScale * progress, 2f * (progress));
                float rot = Projectile.oldRot[i] - PiOver2;
                Vector2 AfterImagePos = Projectile.oldPos[i] + Projectile.Size / 2f +
                    new Vector2(-50, 0f * dir).RotatedBy(Projectile.rotation) - Main.screenPosition;
                Vector2 offset = Main.rand.NextVector2Circular(1.5f, 1f + (2f * (1f - progress))).RotatedBy(Projectile.velocity.ToRotation()) - offset2;
                Vector2 innerScale = new Vector2(0.75f * OverallScale * progress, 1.99f * (progress));
                SB.FastDraw(line, AfterImagePos + offset, col * 0.75f * progress * 1f,
                    rot, line.Size() / 2f, lineScale * 1.41f * 1.5f);
                SB.FastDraw(line, AfterImagePos + offset, Color.White * 0.75f * progress * 1f,
                   rot, line.Size() / 2f, innerScale * 1.4f);
            }
            drawPos -= Projectile.SafeDir() * 100f;
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition - Projectile.SafeDir() * 100f;
                float oldRot = Projectile.oldRot[i] + PiOver4;
                Color c = Color.Lerp(Color.SkyBlue, Color.CornflowerBlue, EaseOutCubic(progress));
                float scale = (1f - (EaseOutCubic(progress) * 0.5f)) * Projectile.scale;
                float opac = Lerp(1f, 0f, progress);
                SB.FastDraw(projTex, oldPos + Main.rand.NextVector2Circular(1.5f, 1.5f), c.ToAddColor(50) * .95f * opac * opac, oldRot, ori, scale * 1.05f, 0);
                Color c2 = Color.Lerp(Color.White, Color.RoyalBlue, EaseOutCubic(progress));
                SB.FastDraw(projTex, oldPos, c2.ToAddColor(100) * .9f * opac * opac, oldRot, ori, scale, 0);
            }
            for (int i = 0; i < 8; i++)
                SB.FastDraw(projTex, drawPos + Main.rand.NextVector2Circular(1.5f, 1.5f) + (TwoPi / 8f * i).ToRotationVector2() * 1.5f,
                    Color.CornflowerBlue.ToAddColor(), Projectile.rotation + PiOver4, ori, Projectile.scale, 0);
            SB.FastDraw(projTex, drawPos, Color.White, Projectile.rotation + PiOver4, ori, Projectile.scale, 0);
            return false;
        }
    }
}
