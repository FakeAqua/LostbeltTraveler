using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Handlers;
using System;
using Terraria;

namespace LostbeltTraveler.Globals.Classes
{
    public abstract class LostbeltGeneralSword : LostbeltHeldProj
    {
        public AnimationStruct Helper = new AnimationStruct(2);
        public float TargetRotation = 0;
        protected virtual Vector2 SwordSize => new Vector2(1);
        protected virtual float SwordScale => 1;
        protected virtual Vector2 SwordSwingBeginEndAngle => new Vector2(0);
        protected virtual Vector2 ArmSwingBeginEndAngle => new Vector2(0);
        protected virtual Vector2 SwingBeginEndAnimationRatios => new Vector2(.3f, .7f);
        protected virtual int SwordEU => 10;
        protected virtual Func<float, float> BeginSwingEasingFunc => EaseOutCubic;
        protected virtual Func<float, float> EndSwingEasingFunc => EaseOutCubic;
        protected float StopTiming = 0;
        public bool Flip
        {
            get => Projectile.ai[2] == 1f;
            set => Projectile.ai[2] = value ? 1 : 0;
        }
        public float ArmRotation = 0;
        public override void ExSD()
        {
            Projectile.SetUpHeldProj(SwordEU);
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override void OnFirstFrame()
        {
            Helper.MaxProgress[0] = (int)(AttackSpeed * SwingBeginEndAnimationRatios.X);
            Helper.MaxProgress[1] = (int)(AttackSpeed * SwingBeginEndAnimationRatios.Y);
            TargetRotation = Owner.GetToMouseVector2(Projectile.Center).ToRotation();
            ArmRotation = TargetRotation;
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Projectile.velocity = Projectile.velocity.ToSafeNormalize();
            UpdatePlayerState();
            base.ProjAI();
        }
        protected virtual void UpdateAnimation()
        {
            if (StopTiming > 0)
            {
                StopTiming--;
                return;
            }
            if (!Helper.IsDone[0])
            {

                UpdateBeginAnimation();
            }
            else if (!Helper.IsDone[1])
            {
                UpdateEndAnimation();
            }
            else
            {
                Projectile.Kill();
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (Owner.JustPressLeftClick() && Projectile.CanSpawnChild())
            {
                int dmg = (int)Owner.GetTotalDamage(SetDamageClass).ApplyTo(Owner.HeldItem.damage);
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, Type, dmg, Projectile.knockBack, Projectile.owner);
                proj.ai[2] = -Flip.ToDirectionInt();
            }
        }
        protected virtual void UpdateBeginAnimation()
        {
            Helper.UpdateAniState(0);
            float heldScale = Owner.HeldItem.scale;
            float easedProgress = BeginSwingEasingFunc(Helper.GetAniProgress(0));
            float beginAngle = SwordSwingBeginEndAngle.X * Flip.ToDirectionInt();
            float endAngle = SwordSwingBeginEndAngle.Y * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(SwordSize.X, SwordSize.Y, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwordScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            float armBeginAngle = ArmSwingBeginEndAngle.X * Flip.ToDirectionInt();
            float armEndAngle = ArmSwingBeginEndAngle.Y * Flip.ToDirectionInt();
            float armRot = Helper.UpdateAngle(armBeginAngle, armEndAngle, Owner.direction, easedProgress);
            Matrix armTForm = Matrix.CreateRotationZ(armRot) * Matrix.CreateScale(1, 1, 1);
            Vector2 armTarPos = Vector2.Transform(Vector2.UnitX, armTForm) * SwordScale;
            ArmRotation = armTarPos.ToRotation() + TargetRotation;

            if (easedProgress < .01f)
                TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .5f);
            else
            {
                OnSwingBlade();
            }
        }
        protected virtual void OnSwingBlade()
        {

        }
        protected virtual void UpdateEndAnimation()
        {
            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(1);
            float easedProgress = EndSwingEasingFunc(Helper.GetAniProgress(1));
            float beginAngle = SwingBeginEndAnimationRatios.Y * Flip.ToDirectionInt();
            float endAngle = -SwingBeginEndAnimationRatios.X * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(SwordSize.X, SwordSize.Y, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwordScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            beginAngle = ArmSwingBeginEndAngle.Y * Flip.ToDirectionInt();
            endAngle = -ArmSwingBeginEndAngle.X * Flip.ToDirectionInt();
            rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
            tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwordScale;
            ArmRotation = tarPos.ToRotation() + TargetRotation;

            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);
        }
        protected virtual void UpdatePlayerState()
        {
            Projectile.velocity = TargetRotation.ToRotationVector2();
            Owner.heldProj = Projectile.whoAmI;
            Owner.ChangeDir(Projectile.direction);
            Projectile.spriteDirection = Flip.ToDirectionInt() * Projectile.direction;
            Owner.ControlPlayerArm(ArmRotation);
            Projectile.Center = Owner.MountedCenter;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Projectile.position.Y += Owner.gfxOffY;
            if (!Owner.dead && !Owner.CCed && Owner.IsHolding(OriginalItemID))
                Projectile.timeLeft = 2;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float easedProgress = BeginSwingEasingFunc(Helper.GetAniProgress(0));
            if (easedProgress < 0.01f || Helper.IsDone[0])
                return false;
            float _ = float.NaN;
            Vector2 beamBeginPos = Owner.Center;
            Vector2 beamEndPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.scale * 110;
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 14f, ref _);
            return c;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2) - Main.screenPosition;
            Color c = Color.White;
            float offset = (10);
            Vector2 ori = Projectile.spriteDirection == -1 ? new Vector2(tex.Width, tex.Height) - new Vector2(offset) : new Vector2(offset, tex.Height - offset);
            if (StopTiming > 0)
                drawPosition += Main.rand.NextVector2Circular(1f, 1f);
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale, flipSprite, 0);
            return false;
        }
    }
}
