using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Executor.ColdSteel;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Executor.ColdSteel
{
    public class JoustingHallowedExecutorHeldProj : ExecutorHeldProj
    {
        public override int OriginalItemID => ItemType<JoustingHallowedExecutor>();
        public float TargetRotation = 0;
        public AnimationStruct Helper = new AnimationStruct(3);
        public Vector2 IdleOffset => new Vector2(12, 4 * Owner.direction);
        public float ArmRotation = 0;
        public Vector2 HeldPos = Vector2.Zero;
        public float ChargingTimer = 0;
        public float MaxCharingTime => Projectile.MaxUpdates * 60;
        public float CharingProgress => Utils.GetLerpValue(0, MaxCharingTime, ChargingTimer, true);
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.DismountsPlayersOnHit[Type] = true;
            ProjectileID.Sets.NoMeleeSpeedVelocityScaling[Type] = true;
        }
        public override void ExSD()
        {
            Projectile.netImportant = true;
            Projectile.width = Projectile.height = 16;
            Projectile.SetupImmnuity(10);
            Projectile.ownerHitCheck = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }
        public override void OnFirstFrame()
        {
            Helper.MaxProgress[0] = 25 * Projectile.MaxUpdates;
            ScarletSound(LostbeltSoundAssets.TheSevenStar_Swing, Projectile.Center, .5f, 1, .5f);
            base.OnFirstFrame();
        }
        public bool ReadyToDash = false;
        public override void ProjAI()
        {
            if (!Helper.IsDone[0])
            {
                Helper.UpdateAniState(0);
                float p = EaseOutCubic(Helper.GetAniProgress(0));
                float rot = Helper.UpdateAngle(50, -135, Owner.direction, p);
                float startAngleOffset = ToRadians(190) * Owner.direction;
                float endAngleOffset = ToRadians(ToDegrees(Owner.ToMouseVector2().ToRotation()));
                float projRotation = Lerp(startAngleOffset, endAngleOffset, p);
                Projectile.rotation = (projRotation + TargetRotation);
                HeldPos = IdleOffset.RotatedBy(rot + Projectile.rotation);
            }
            else
            {
                Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Owner.ToMouseVector2().ToRotation(), .2f);
                ChargingTimer++;
                if (CharingProgress == 1 && !ReadyToDash)
                {
                    ScarletSound(LostbeltSoundAssets.Moonlight_Ding, Projectile.Center);
                    ReadyToDash = true;
                }
                if (Owner.direction == -1)
                {
                    HeldPos = IdleOffset.RotatedBy(Projectile.rotation + ToRadians(135) + TargetRotation);
                }
                else
                {
                    HeldPos = IdleOffset.RotatedBy(Projectile.rotation - ToRadians(135) + TargetRotation);
                }
            }

            UpdatePlayerState();
        }
        public void UpdatePlayerState()
        {
            //Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = Owner.GetArmRoot() + HeldPos;
            Projectile.position.Y += Owner.gfxOffY;
            Projectile.direction = Projectile.spriteDirection = (Owner.Center.ToMouseVector2().X > 0).ToDirectionInt();
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            ArmRotation = Owner.GetArmRoot().GetNormalVector2(Projectile.Center).ToRotation();
            Owner.ControlPlayerArm(ArmRotation);
            if (Owner.CanUseHoldout(OriginalItemID) && Owner.channel)
            {
                Owner.itemAnimation = Owner.itemTime = 2;
                Projectile.timeLeft = 2;
            }
            else
            {
                if (ReadyToDash)
                {
                    Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.rotation.ToRotationVector2() * .1f,
                        ProjectileType<JoustingHallowedExecutorDash>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }

                Projectile.Kill();
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override bool ShouldUpdatePosition()
        {
            return base.ShouldUpdatePosition();
        }
        public override bool? CanDamage()
        {
            return false;
        }
        public Vector2 HandPosOffset()
        {
            Vector2 armDir = (Projectile.rotation + PiOver2).ToRotationVector2() * 10f;
            armDir += new Vector2(4, -2);
            armDir += new Vector2(0, -3).RotatedBy(Projectile.rotation + PiOver2);
            return Owner.MountedCenter + armDir;

        }

        public Vector2 HandPosition => HandPosOffset();
        public override bool PreDraw(ref Color lightColor)
        {
            float p = EaseOutExpo(Helper.GetAniProgress(0));
            Projectile.GetProjDrawInfo_Melee(out Texture2D texture, out Vector2 _, out float drawRotation, out Vector2 _, out SpriteEffects flipSprite);

            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            drawPos += Main.rand.NextVector2Circular(1.5f, 0.5f) * CharingProgress;
            float p2 = LostbeltMethods.GetSeperateProgress(Helper.GetAniProgress(0), .49f, EaseInCubic, EaseOutCubic);
            float off = 5;
            Vector2 rotationPoint = Projectile.spriteDirection == -1 ? new Vector2(texture.Width - off, texture.Height - off) : new Vector2(off, texture.Height - off);
            for (int i = 0; i < 4; i++)
                SB.FastDraw(texture, drawPos + (TwoPi / 4f * i).ToRotationVector2() * 1.5f, Color.White.ToAddColor() * CharingProgress, drawRotation, rotationPoint, Projectile.scale * p, flipSprite);
            SB.FastDraw(texture, drawPos, Color.White, drawRotation, rotationPoint, Projectile.scale * p, flipSprite);
            SB.EnterShaderArea();
            Texture2D tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            Vector2 pos = drawPos + Projectile.rotation.ToRotationVector2() * 7f;
            float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
            float ringScale = CharingProgress * 0.20f * Projectile.scale;
            SB.FastDraw(tex, pos, Color.Goldenrod * .5f, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.Goldenrod * .5f, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            tex = LostbeltModAssets.Particle_CrossGlow.Value;
            SB.FastDraw(tex, pos, Color.LightGoldenrodYellow * .55f, 0, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.LightGoldenrodYellow * .55f, 0 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            SB.EndShaderArea();
            SB.EndShaderArea();
            DrawCharging();

            return false;
        }
        public void DrawCharging()
        {
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float drawRot = Projectile.rotation + (Projectile.spriteDirection == -1 ? Pi : 0);
            drawPos.RotatedBy(drawRot);
            float scale = Projectile.scale;

            Texture2D tex2 = LostbeltModAssets.Particle_SharpTear;
            Vector2 rotPoint2 = new Vector2(tex2.Width / 2f, tex2.Height);
            float overallAlpha = CharingProgress * .9f;

            for (int i = 0; i < 2; i++)
                DrawChargingSharp(drawPos, drawRot, scale, tex2, rotPoint2, overallAlpha);
        }

        private void DrawChargingSharp(Vector2 drawPos, float drawRot, float scale, Texture2D tex2, Vector2 rotPoint2, float overallAlpha)
        {
            Vector2 sharpPosOffset = new Vector2(215, -0) * new Vector2(Owner.direction, 1) + Main.rand.NextVector2Circular(0.5f, 0.5f);
            float rotFixer = -PiOver2 - Main.rand.NextFloat(-0.07f, 0.07f) - (Projectile.spriteDirection > 0 ? 0 : Pi);
            Vector2 sharpScale = new Vector2(0.21f * CharingProgress, 3f);
            Color c = RandLerpColor(Color.Goldenrod, Color.Gold).ToAddColor();

            Vector2 pos = drawPos + sharpPosOffset.RotatedBy(drawRot);
            SB.FastDraw(tex2, pos, c * .75f * overallAlpha, drawRot + rotFixer, rotPoint2, scale * 1.10f * sharpScale, 0);

            sharpPosOffset = new Vector2(180, 0) * new Vector2(Owner.direction, 1) + Main.rand.NextVector2Circular(1.5f, 0.5f);
            pos = drawPos + sharpPosOffset.RotatedBy(drawRot);
            SB.FastDraw(tex2, pos, Color.LightGoldenrodYellow.ToAddColor() * .75f * overallAlpha, drawRot + rotFixer, rotPoint2, scale * sharpScale, 0);
        }
    }
}
