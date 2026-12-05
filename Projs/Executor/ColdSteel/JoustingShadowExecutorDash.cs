using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.ColdSteel
{
    public class JoustingNShadowExecutorDash : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public Vector2 BeginPos;
        public Vector2 BeginDashVelocity = Vector2.Zero;
                public int BeginTime => Projectile.MaxUpdates * 70;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.MaxUpdates = 11;
            Projectile.timeLeft = 70 * Projectile.MaxUpdates;
            Projectile.SetupImmnuity(Projectile.MaxUpdates * 3);
            Projectile.netImportant = true;
            Projectile.noEnchantmentVisuals = true;
        }
        public override void OnFirstFrame()
        {
            BeginDashVelocity = Owner.velocity;
            BeginPos = Projectile.Center;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Vector2 glowbalOffset = Projectile.Center + new Vector2(1, 0).RotatedBy(Projectile.rotation) * -200f;
            for (int i = 0; i < 60; i++)
            {

                Vector2 BeginPos = glowbalOffset + new Vector2(1, 0).RotatedBy(Projectile.rotation) * Main.rand.NextFloat() * 500f + Main.rand.NextVector2Circular(30, 30);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 32 * Main.rand.NextFloat(0, 1f);
                new TrailGlowBall(BeginPos, FirVel, Color.Violet* 0.5f, Main.rand.Next(45, 65), 0.2f, true).Spawn();
            }
            for (int i = 0; i < 30; i++)
            {
                Vector2 BeginPos = glowbalOffset + new Vector2(1, 0).RotatedBy(Projectile.rotation) * Main.rand.NextFloat() * 500f + Main.rand.NextVector2Circular(30, 30);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 38 * Main.rand.NextFloat(0, 1f);
                new TrailGlowBall(BeginPos, FirVel, Color.DarkViolet* 0.5f, Main.rand.Next(45, 65), 0.2f, true).Spawn();
            }
            for (int i = 0; i < 60; i++)
            {
                Vector2 BeginPos = glowbalOffset + new Vector2(1, 0).RotatedBy(Projectile.rotation) * Main.rand.NextFloat() * 500f + Main.rand.NextVector2Circular(30, 30);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 68 * Main.rand.NextFloat(0, 1f) * 1.4f;
                new Fire(BeginPos, FirVel, Color.DarkViolet, 90, Main.rand.NextFloat(MathHelper.TwoPi), 1f, Main.rand.NextFloat(0.1f, 0.2f)).Spawn();
            }
            for (int i = 0; i < 20; i++)
            {
                Vector2 BeginPos = glowbalOffset + new Vector2(1, 0).RotatedBy(Projectile.rotation) * Main.rand.NextFloat() * 500f + Main.rand.NextVector2Circular(30, 30);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 48 * Main.rand.NextFloat(0, 1f) * 1.4f;
                new Fire(BeginPos, FirVel, Color.Purple, 90, Main.rand.NextFloat(MathHelper.TwoPi), 1f, Main.rand.NextFloat(0.2f, 0.4f)).Spawn();
            }
            for (int i = 0; i < 40; i++)
            {
                Vector2 BeginPos = glowbalOffset + new Vector2(1, 0).RotatedBy(Projectile.rotation) * Main.rand.NextFloat() * 500f + Main.rand.NextVector2Circular(30, 30);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 18 * Main.rand.NextFloat(0, 1f) * 1.4f;
                ECSParticle.KiraStar(BeginPos, FirVel, Color.Violet, 90, 1, 0, Main.rand.NextFloat(.1f, .2f) * .31f, true);
            }
            ScreenShakeSystem.AddScreenShakes(Projectile.Center, 20f, 60, Projectile.rotation, 2f, playerIndex: Owner.whoAmI);
            ScarletSound(LostbeltSoundAssets.Gaia_Smash, Projectile.Center, .8f, 1, -.16f, .1f);
            ScarletSound(LostbeltSoundAssets.DeathsToll_Toss, Projectile.Center, .88f, 1, -.16f, .1f);
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            int max = 50 * Projectile.MaxUpdates;
            //Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.timeLeft < max)
            {
                float p = Projectile.timeLeft / (float)max;
                Projectile.Opacity = Lerp(0, 1, EaseInCubic(p));
            }
            else
            {
                float p = Utils.GetLerpValue(BeginTime, max, Projectile.timeLeft, true);
                Vector2 dir = Projectile.rotation.ToRotationVector2();
                ScreenZoomSystem.MoveCameraTo(BeginPos, .5f * (1 - EaseOutCubic(p)));
                Owner.velocity = Vector2.Lerp(dir * 50f, dir * (BeginDashVelocity.Length() + 2), p);
            }
            base.ProjAI();
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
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
            float ProjRotOffset = 0;
            Texture2D texture = LostbeltModAssets.Texture_BloodStain.Value;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition + Vector2.UnitX.RotatedBy(Projectile.rotation + ProjRotOffset) * -200;
            Vector2 orig = new Vector2(0, texture.Height / 2);
            SB.Draw(texture, drawPosition, null, Color.DarkViolet* 0.84f * Projectile.Opacity, Projectile.rotation + ProjRotOffset, orig, new Vector2(3.5f,3.1f), SpriteEffects.FlipHorizontally, 0f);
            SB.Draw(texture, drawPosition, null, Color.White* 0.755f * Projectile.Opacity, Projectile.rotation + ProjRotOffset, orig, new Vector2(3f, 1.54f), SpriteEffects.FlipHorizontally, 0f);
            Vector2 drawPosition2 = Projectile.Center - Main.screenPosition + Vector2.UnitX.RotatedBy(Projectile.rotation + ProjRotOffset) * -100;
            Texture2D texture2 = LostbeltModAssets.Noise_Aura.Value;
            orig = new Vector2(0, texture2.Height / 2);
            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .3f, .2f, .2f), new Vector2(Main.GlobalTimeWrappedHourly * .5f, 0), new Vector2(2, .2f), Color.Violet);
            SB.Draw(texture2, drawPosition2, null, Color.White * Projectile.Opacity, Projectile.rotation + ProjRotOffset, orig, new Vector2(3f, 0.22f), SpriteEffects.FlipHorizontally, 0f);
            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .3f, .2f, .2f), new Vector2(Main.GlobalTimeWrappedHourly * .5f, 0), new Vector2(2.5f, 1), Color.Violet);
            Texture2D texture3 = LostbeltModAssets.Noise_Aura.Value;
            SB.Draw(texture3, drawPosition2, null, Color.White * Projectile.Opacity, Projectile.rotation + ProjRotOffset, orig, new Vector2(2f, 0.22f), SpriteEffects.FlipHorizontally, 0f);
            SB.EndShaderArea();
            return false;
        }
    }
}
