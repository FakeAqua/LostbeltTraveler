using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Magic;
using System;
using Terraria;
using Terraria.ModLoader;
using Terraria.Modules;

namespace LostbeltTraveler.Projs.Magic
{
    public class TheFinalDawnHeldProj : LostbeltHeldProj
    {
        public override string Texture => GetInstance<TheFinalDawn>().Texture;
        public override int OriginalItemID => ItemType<TheFinalDawn>();
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public ref float Timer => ref Projectile.ai[0];
        public ref float GhostSummonTime => ref Projectile.ai[1];
        public ref float WindTimer => ref Projectile.localAI[0];
        public float MaxSummonTime => Projectile.MaxUpdates * 10f;
        public float OverallGhostSummonProgress => Utils.GetLerpValue(0, MaxSummonTime, GhostSummonTime, true);
        public float OverallAnimationProgress => Utils.GetLerpValue(0, AttackSpeed, Timer, true);
        public bool DawnMode = false; 
        public AnimationStruct Helper = new(2);
        public float TargetRotation = 0;
        public float EndAngle = 0;

        public override void ExSD()
        {
            base.ExSD();
        }
        
        public override void OnFirstFrame()
        {
            Helper.MaxProgress[0] = AttackSpeed;
            Helper.MaxProgress[1] = AttackSpeed*1;
            base.OnFirstFrame();
        }

        public override void ProjAI()
        {
            if (!Helper.IsDone[0])
            {
                float p = Helper.GetAniProgress(0);
                Helper.UpdateAniState(0);
            }
            if (!DawnMode && Owner.JustPressLeftClick())
            {
                DawnMode = true;
                TargetRotation = Projectile.rotation;
                EndAngle = (Projectile.direction>0? -60f:-120) + ToDegrees(Projectile.rotation);

            }
            if (DawnMode)
            {
                if (!Helper.IsDone[1])
                {
                    Helper.UpdateAniState(1);
                    float easedProgress = EaseInBack(Helper.GetAniProgress(1));
                    float beginAngle = 0;
                    float endAngle = EndAngle;
                    float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                    Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
                    Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * 1;
                    Projectile.scale = tarPos.Length();
                    Projectile.rotation = tarPos.ToRotation() + (Owner.direction > 0 ? TargetRotation :  (Pi- TargetRotation));
                }
            }
            UpdatePlayerHoldout();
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
            if (!DawnMode)
            {
                float preAdd = Projectile.spriteDirection > 0 ? ToRadians(50) : ToRadians(130);
                float p1 = (float)Math.Sin(WindTimer * .8f);
                float p2 = Utils.GetLerpValue(-1, 1, p1, true);
                //Projectile.rotation = Lerp(ToRadians(-5), ToRadians(5), EaseInOutQuad(p2)) + preAdd;
                WindTimer += ToRadians(1f);
                Projectile.rotation = Owner.ToMouseVector2().ToRotation();
            }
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
        public float BackArmRotationSet => (Projectile.direction > 0 ? ToRadians(35) : ToRadians(-35)) + Projectile.rotation - PiOver2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            DrawStaff();
            return false;
        }
        public void DrawStaff()
        {
            Projectile.GetProjDrawInfo_Melee(out Texture2D texture, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Quarter, ArmRotationSet) - Main.screenPosition;
            drawPosition.Y += Owner.gfxOffY;
            float off = 20;
            if (Projectile.spriteDirection == -1)
                drawPosition += new Vector2(-15, -10).RotatedBy(Projectile.rotation);
            else
                drawPosition += new Vector2(-15, 0).RotatedBy(Projectile.rotation);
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
            shader.Parameters["EdgeColor"].SetValue(Color.Goldenrod.ToVector4());
            shader.Parameters["EdgeWidth"].SetValue(.01f);
            shader.CurrentTechnique.Passes[0].Apply();

            SB.FastDraw(texture, drawPosition, Color.White, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float p2 = Clamp(EaseInOutSin(Math.Abs((float)Math.Sin(Main.GlobalTimeWrappedHourly * .15f))), 0, 1);
            p2 += OverallGhostSummonProgress;
            if (p2 > 1)
                p2 = 1;
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(texture, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 2f * p2, Color.Goldenrod.ToAddColor() * p2 * .25f * progress, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            }
        }

    }
}
