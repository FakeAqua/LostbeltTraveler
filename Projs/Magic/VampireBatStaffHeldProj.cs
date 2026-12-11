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
    public class VampireBatStaffHeldProj : LostbeltHeldProj
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => GetInstance<VampireBatStaff>().Texture;
        public ref float Timer => ref Projectile.ai[0];
        public ref float WindTimer => ref Projectile.localAI[0];
        public override int OriginalItemID => ItemType<VampireBatStaff>();
        public float AniTimer = 0;
        public ref float GhostSummonTime => ref Projectile.ai[1];
        public float MaxSummonTime => Projectile.MaxUpdates * 10f;
        public float OverallGhostSummonProgress => Utils.GetLerpValue(0, MaxSummonTime, GhostSummonTime, true);

        public AnimationStruct Helper = new(2);
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            base.ExSD();
        }
        public override void OnFirstFrame()
        {
            Helper.MaxProgress[0] = (int)(AttackSpeed * 1f);
            Timer = (int)(AttackSpeed * .9f);
            ScarletSound(LostbeltSoundAssets.Gaia_Toss, Projectile.Center, .5f, 1, -.2f, 0, 1);
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {

            UpdatePlayerHoldout();
            if (!Helper.IsDone[0])
            {
                float preAdd = Projectile.spriteDirection > 0 ? 0 : ToRadians(30);
                if (Projectile.spriteDirection > 0)
                {
                    float targetRotation = PiOver2 + ToRadians(15);
                    Projectile.rotation = Lerp(0, -targetRotation, EaseOutCubic(Helper.GetAniProgress(0))) + preAdd;
                }
                else
                {
                    float targetRotation = PiOver2 + ToRadians(15);
                    Projectile.rotation = Lerp(-targetRotation - targetRotation - ToRadians(15), -targetRotation, EaseOutCubic(Helper.GetAniProgress(0))) + preAdd;

                }
                Helper.UpdateAniState(0);
            }
            if (Owner.JustPressLeftClick() && !Owner.IsInInventory())
            {
                Timer++;
                if (GhostSummonTime < MaxSummonTime)
                    GhostSummonTime++;
                Owner.SetDummyItemTime(2);

                if (Timer > AttackSpeed)
                {
                    Vector2 pos = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotationSet);
                    pos.Y += Owner.gfxOffY;
                    pos += new Vector2(70 * Projectile.scale, 0).RotatedBy(Projectile.rotation);
                    Vector2 dir = Projectile.rotation.ToRotationVector2();
                    ScarletSound(LostbeltSoundAssets.Air_HeavyFlow, Projectile.Center, .951f, 1, .43f, .1f, 1);
                    ScarletSound(LostbeltSoundAssets.Gaia_Staff, Projectile.Center, .351f, 1, .43f, .1f);
                    for (int i = 0; i < 16; i++)
                        ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f), RandVelTwoPi(0f, 9f), RandLerpColor(Color.Red, Color.DarkRed), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .34f, 0.2f, BlendState.AlphaBlend);
                    for (int i = 0; i < 16; i++)
                        ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(9f), RandLerpColor(Color.DarkRed, Color.Black), 45, RandRotTwoPi, .81f, .21f, Main.rand.NextBool(), BlendState.NonPremultiplied);
                    for (int i = 0; i < 16; i++)
                        ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f), RandVelTwoPi(13f), RandLerpColor(Color.DarkRed, Color.Black), 45, RandRotTwoPi, .81f, .21f, true, BlendState.Additive);
                    int t = Main.rand.Next(7, 13);
                    float randRot = RandRotTwoPi;
                    for (int i = 0; i < t; i++)
                    {
                        float pro = i / (float)t;
                        pro += Main.rand.NextFloat(-.1f, .1f);
                        Vector2 vel = (randRot + Lerp(0, TwoPi, pro)).ToRotationVector2() * Main.rand.NextFloat(6, 11);
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), pos, vel, ProjectileType<VampireBatStaffBat>(), Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                        for (int j = 0; j < 16; j++)
                            ECSParticle.LiliesFire(pos, vel.ToRandVelocity(ToRadians(15), 0, 20), RandLerpColor(Color.DarkRed, Color.Red), 30, RandRotTwoPi, .85f, 0.24f * Main.rand.NextFloat(.8f, 1.1f), true);
                        for (int j = 0; j < 10; j++)
                        {
                            new TrailGlowBall(pos, vel.ToRandVelocity(ToRadians(15), 0, 15), RandLerpColor(Color.Red, Color.Crimson) * 0.35f, Main.rand.Next(45, 65), 0.15f, true).Spawn();
                        }
                    }
                    Timer = 0;
                }
            }

            else
            {
                if (GhostSummonTime > 0)
                    GhostSummonTime--;

                if (Timer < AttackSpeed)
                    Timer++;
            }
            base.ProjAI();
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
            float targetRotation = PiOver2 + ToRadians(15);
            float preAdd = Projectile.spriteDirection > 0 ? 0 : ToRadians(30);
            if (Helper.IsDone[0])
            {
                float p = (float)Math.Sin(WindTimer * .8f);
                float p2 = Utils.GetLerpValue(-1, 1, p, true);
                Projectile.rotation = -targetRotation + Lerp(ToRadians(-5), ToRadians(5), EaseInOutQuad(p2)) + preAdd;
                WindTimer += ToRadians(.85f);
            }
            Owner.heldProj = Projectile.owner;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, ArmRotationSet);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, BackArmRotationSet);
        }
        private float ArmRotAdd = 250;
        public float ArmRotationSet => (Projectile.direction > 0 ? ToRadians(180) : ToRadians(-180)) + (Projectile.direction > 0 ? Projectile.rotation : Projectile.rotation + ToRadians(15)) + PiOver2;
        public float BackArmRotationSet => (Projectile.direction > 0 ? ToRadians(ArmRotAdd - 5) : ToRadians(-(ArmRotAdd - 5))) + Projectile.rotation - PiOver2;

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotationSet) - Main.screenPosition;
            drawPosition.Y += Owner.gfxOffY;
            if (Projectile.spriteDirection == -1)
                drawPosition += new Vector2(0, 5).RotatedBy(Projectile.rotation);

            DrawStaff(drawPosition);
            DrawOrb(drawPosition);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
        public void DrawOrb(Vector2 pos)
        {
            float progress = Helper.GetAniProgress(0);
            if (progress <= .02f)
                return;
            pos += Projectile.rotation.ToRotationVector2() * 60;
            SB.EnterShaderArea(BlendState.NonPremultiplied);

            float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
            float rot2 = Main.GlobalTimeWrappedHourly * 0.12f + Projectile.rotation;
            float ringScale = EaseInOutExpo(progress) * 0.23f * Projectile.scale;
            QuickDrawThisOrb(pos, rot, ringScale, rot2);
            SB.EndShaderArea();
        }
        public void QuickDrawThisOrb(Vector2 pos, float rot, float ringScale, float rot2)
        {
            float p = Math.Abs((float)Math.Sin(Main.GlobalTimeWrappedHourly * .8f / 2));
            p = EaseInOutQuad(p) + OverallGhostSummonProgress;
            p = Clamp(p, 0, 1);
            Texture2D tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            SB.FastDraw(tex, pos, Color.DarkRed * .85f * p, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.Red * .85f * p, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            SB.EnterShaderArea(BlendState.Additive);
            tex = LostbeltModAssets.Particle_CrossGlow.Value;
            SB.FastDraw(tex, pos, Color.DarkRed * .55f * p, rot2, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.Red * .55f * p, rot2 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
        }

        public void DrawStaff(Vector2 drawPosition)
        {
            Projectile.GetProjDrawInfo_Melee(out Texture2D texture, out Vector2 _, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            float off = 30;
            rotationPoint = Projectile.spriteDirection == -1 ? new Vector2(texture.Width - off, texture.Height - off) : new Vector2(off, texture.Height - off);
            SB.End();
            SB.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float progress = Helper.GetAniProgress(0);
            GD.Textures[0] = texture;
            GD.SamplerStates[0] = SamplerState.PointClamp;
            GD.Textures[1] = LostbeltModAssets.Noise_Aura.Value;
            GD.SamplerStates[1] = SamplerState.PointClamp;
            Effect shader = LostbeltShaderAssets.EdgeMeltsShader;
            shader.Parameters["progress"].SetValue((1 - EaseOutExpo(progress)));
            shader.Parameters["InPutTextureSize"].SetValue(texture.Size());
            shader.Parameters["EdgeColor"].SetValue(Color.Red.ToVector4());
            shader.Parameters["EdgeWidth"].SetValue(.01f);
            shader.CurrentTechnique.Passes[0].Apply();

            SB.FastDraw(texture, drawPosition, Color.White, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float p2 = Math.Abs((float)Math.Sin(Main.GlobalTimeWrappedHourly * .8f / 2));
            p2 = EaseInOutQuad(p2) + OverallGhostSummonProgress;
            p2 = Clamp(p2, 0, 1);
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(texture, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 2f * p2, Color.Crimson.ToAddColor() * p2 * .25f * progress, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            }
        }
    }
}
