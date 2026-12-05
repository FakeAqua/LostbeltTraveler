using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Magic;
using System;
using Terraria;

namespace LostbeltTraveler.Projs.Magic
{
    public class NevernessHeldProj : LostbeltHeldProj
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => GetInstance<Neverness>().Texture;
        public override int OriginalItemID => ItemType<Neverness>();
        public ref float Timer => ref Projectile.ai[0];
        public ref float GhostSummonTime => ref Projectile.ai[1];
        public float MaxSummonTime => Projectile.MaxUpdates * 10f;
        public float OverallGhostSummonProgress => Utils.GetLerpValue(0, MaxSummonTime, GhostSummonTime, true);
        public float OverallAnimationProgress => Utils.GetLerpValue(0, AttackSpeed, Timer, true);
        public AnimationStruct Helper = new AnimationStruct(2);
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
        }
        public override void OnFirstFrame()
        {
            ScarletSound(LostbeltSoundAssets.Gaia_Charge, Projectile.Center);
            Projectile.rotation = Owner.ToMouseVector2().ToRotation();
            for (int i = 0; i < 60; i++)
            {
                Vector2 BeginPos = Projectile.Center + new Vector2(1, 0).RotatedBy(Projectile.rotation) * 24 + Main.rand.NextVector2Circular(18, 18);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 7 * Main.rand.NextFloat(0, 1f);
                new TrailGlowBall(BeginPos, FirVel, Color.Red * 0.5f, Main.rand.Next(45, 65), 0.2f, true).SpawnToNonPreMult();
            }
            for (int i = 0; i < 30; i++)
            {
                Vector2 BeginPos = Projectile.Center + new Vector2(1, 0).RotatedBy(Projectile.rotation) * 24 + Main.rand.NextVector2Circular(18, 18);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * -7 * Main.rand.NextFloat(0, 1f);
                new TrailGlowBall(BeginPos, FirVel, Color.Red * 0.5f, Main.rand.Next(45, 65), 0.2f, true).SpawnToNonPreMult();
            }
            for (int i = 0; i < 40; i++)
            {
                Vector2 BeginPos = Projectile.Center + new Vector2(1, 0).RotatedBy(Projectile.rotation) * 24 + Main.rand.NextVector2Circular(18, 18);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 10 * Main.rand.NextFloat(0, 1f) * 1.4f;
                new Fire(BeginPos, FirVel, Color.Black, 50, RandRotTwoPi, 1f, Main.rand.NextFloat(0.1f, 0.2f)).SpawnToNonPreMult();
            }
            for (int i = 0; i < 20; i++)
            {
                Vector2 BeginPos = Projectile.Center + new Vector2(1, 0).RotatedBy(Projectile.rotation) * 24 + Main.rand.NextVector2Circular(18, 18);
                Vector2 FirVel = Projectile.rotation.ToRotationVector2() * -8 * Main.rand.NextFloat(0, 1f) * 1.4f;
                new Fire(BeginPos, FirVel, Color.DarkRed, 50, RandRotTwoPi, 1f, Main.rand.NextFloat(0.2f, 0.4f)).SpawnToNonPreMult();
            }

            Helper.MaxProgress[0] = (int)(AttackSpeed * .55f);
        }
        public override void ProjAI()
        {
            if (!Helper.IsDone[0])
                Helper.UpdateAniState(0);
            UpdatePlayerHoldout();
            UpdateAttack();

            Vector2 drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotationSet);
            Vector2 BeginPos = drawPosition + new Vector2(1, 0).RotatedBy(Projectile.rotation) * 24 * Main.rand.NextFloat(-1, 1) + Main.rand.NextVector2Circular(18, 18);
            Vector2 FirVel = Projectile.rotation.ToRotationVector2() * 12 * Main.rand.NextFloat(0, 1f) * 1.4f;
            ECSParticle.LiliesFire(BeginPos, FirVel, RandLerpColor(Color.DarkRed, Color.Black), 30, RandRotTwoPi, 1, 0.14f, true);
            base.ProjAI();
        }

        public void UpdateAttack()
        {
            if (Owner.JustPressLeftClick() && !Owner.IsInInventory())
            {
                Owner.SetDummyItemTime(2);
                if (GhostSummonTime < MaxSummonTime)
                    GhostSummonTime++;
                Timer++;
                if (Timer < AttackSpeed)
                    return;
                Vector2 pos = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotationSet);
                pos.Y += Owner.gfxOffY;
                pos += new Vector2(70 * Projectile.scale, 0).RotatedBy(Projectile.rotation);
                Vector2 dir = Projectile.rotation.ToRotationVector2();
                for (int i = 0; i < 32; i++)
                    ECSParticle.LiliesFire(pos, dir.ToRandVelocity(ToRadians(15), 0, 20), RandLerpColor(Color.DarkRed, Color.Red), 30, RandRotTwoPi, .85f, 0.24f * Main.rand.NextFloat(.8f, 1.1f), true);
                ScarletSound(LostbeltSoundAssets.Air_HeavyFlow, Projectile.Center, .951f, 1, -.43f, .1f, 1);
                ScarletSound(LostbeltSoundAssets.Gaia_Staff, Projectile.Center, .351f, 1, -.43f, .1f);
                for (int i = 0; i < 30; i++)
                {
                    new TrailGlowBall(pos, dir.ToRandVelocity(ToRadians(15), 0, 15), RandLerpColor(Color.Red, Color.Crimson) * 0.35f, Main.rand.Next(45, 65), 0.15f, true).Spawn();
                }
                for (int i = 0; i < 4; i++)
                {
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), pos, dir.ToRandVelocity(ToRadians(20f), 8f, 10f), ProjectileType<NevernessGhost>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                }
                Timer = 0;
            }
            else
            {
                if (Timer < AttackSpeed)
                    Timer++;
                if (GhostSummonTime > 0)
                    GhostSummonTime--;
            }
        }
        public void UpdatePlayerHoldout()
        {
            Projectile.Center = Owner.Center;
            Projectile.position.Y += Owner.gfxOffY;
            if (Owner.CanUseHoldout(OriginalItemID))
                Projectile.timeLeft = 2;
            else
                Projectile.Kill();
            Owner.ChangeDir(Projectile.XSignValue(Owner.LocalMouseWorld()));
            Projectile.spriteDirection = Projectile.direction = Owner.direction;
            Projectile.rotation = Projectile.Center.ToMouseVector2().ToRotation();
            float threshold = .25f;
            if (OverallAnimationProgress > threshold)
            {
                float p = 1 - Utils.GetLerpValue(threshold, 1, OverallAnimationProgress, true);
                Projectile.rotation += ToRadians(-3.5f * Projectile.direction) * EaseInCubic(p);
            }
            else
            {
                float p = Utils.GetLerpValue(0, threshold, OverallAnimationProgress, true);
                Projectile.rotation += ToRadians(-3.5f * Projectile.direction) * EaseOutExpo(p);
            }
            float rotAdd = Projectile.direction > 0 ? ToRadians(45) : ToRadians(45);
            Owner.heldProj = Projectile.owner;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, ArmRotationSet);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, BackArmRotationSet);
        }
        public float ArmRotationSet => (Projectile.direction > 0 ? ToRadians(60) : ToRadians(-60)) + Projectile.rotation - PiOver2;
        public float BackArmRotationSet => (Projectile.direction > 0 ? ToRadians(55) : ToRadians(-55)) + Projectile.rotation - PiOver2;
        public override bool PreDraw(ref Color lightColor)
        {
            DrawOrb();
            DrawStaff();
            return false;
        }
        public void DrawStaff()
        {
            Projectile.GetProjDrawInfo_Melee(out Texture2D texture, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotationSet) - Main.screenPosition;
            drawPosition.Y += Owner.gfxOffY;
            float off = 30;
            if (Projectile.spriteDirection == -1)
                drawPosition += new Vector2(0, -20).RotatedBy(Projectile.rotation);
            rotationPoint = Projectile.spriteDirection == -1 ? new Vector2(texture.Width - off, texture.Height - off) : new Vector2(off, texture.Height - off);
            SB.End();
            SB.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float progress = Helper.GetAniProgress(0);
            GD.Textures[0] = texture;
            GD.SamplerStates[0] = SamplerState.PointClamp;
            GD.Textures[1] = LostbeltModAssets.Noise_Misc.Value;
            GD.SamplerStates[1] = SamplerState.PointClamp;
            Effect shader = LostbeltShaderAssets.EdgeMeltsShader;
            shader.Parameters["progress"].SetValue((1 - EaseOutCubic(progress)));
            shader.Parameters["InPutTextureSize"].SetValue(texture.Size());
            shader.Parameters["EdgeColor"].SetValue(Color.Crimson.ToVector4());
            shader.Parameters["EdgeWidth"].SetValue(.01f);
            shader.CurrentTechnique.Passes[0].Apply();

            SB.FastDraw(texture, drawPosition, Color.White, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float p2 = Clamp(EaseInOutSin(Math.Abs((float)Math.Sin(Main.GlobalTimeWrappedHourly * .5f))), 0, 1);
            p2 += OverallGhostSummonProgress;
            if (p2 > 1)
                p2 = 1;
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(texture, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 2f * p2, Color.Red.ToAddColor() * p2 * .5f * progress, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            }
        }
        public void DrawOrb()
        {
            if (OverallGhostSummonProgress <= .02f)
                return;
            SB.EnterShaderArea(BlendState.NonPremultiplied);
            Vector2 pos = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotationSet) - Main.screenPosition;
            pos.Y += Owner.gfxOffY;
            pos += new Vector2(70 * Projectile.scale, 0).RotatedBy(Projectile.rotation);
            if (Projectile.spriteDirection == -1)
                pos += new Vector2(0, -20).RotatedBy(Projectile.rotation);

            float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
            float rot2 = Main.GlobalTimeWrappedHourly * 0.12f + Projectile.rotation;
            float ringScale = EaseInOutExpo(OverallGhostSummonProgress) * 0.23f * Projectile.scale;
            QuickDrawThisOrb(pos, rot, ringScale, rot2);
            SB.EndShaderArea();
        }
        public void QuickDrawThisOrb(Vector2 pos, float rot, float ringScale, float rot2)
        {
            Texture2D tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            SB.FastDraw(tex, pos, Color.DarkRed * .85f, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.Red * .85f, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            tex = LostbeltModAssets.Particle_CrossGlow.Value;
            SB.FastDraw(tex, pos, Color.DarkRed * .55f, rot2, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.Red * .55f, rot2 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
        }
    }
}
