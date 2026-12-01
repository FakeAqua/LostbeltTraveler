using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    internal class VineMonumentHeldProj:LostbeltHeldProj,IPixelatedRenderer
    {
        public override int OriginalItemID => ItemType<VineMonument>();
        public override string Texture => GetInstance<VineMonument>().Texture;
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public float Width = 1.25f;
        public float Height = 1f;
        public float TargetRotation = 0;
        public float SlashProgress => (Helper.GetAniProgress(2));
        public bool Flip = false;
        public float StopTiming = 0;
        public float ArmRotation = 0;
        public float SwingScale = 1;
        public int SwingTime = 0;
        public AnimationStruct Helper = new(3);
        public override bool? CanDamage()
        {
            return true;
        }
        public override void ExSD()
        {
            Projectile.SetUpHeldProj(10);
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.noEnchantmentVisuals = true;
        }
        public override void OnFirstFrame()
        {
            //SoundEngine.PlaySound(ESSoundID.HunterSwordSwing with { MaxInstances = 1, Volume = 0.3f, Pitch = .12f, PitchVariance = .2f }, Projectile.Center);
            ScarletSound(LostbeltSoundAssets.SodomsDisaster_Toss, Projectile.Center,.7f,1,0.4f,0.1f);
            Helper.MaxProgress[0] = (int)(AttackSpeed * .45f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * 1.3f);
            Helper.MaxProgress[2] = (int)(AttackSpeed * 1);
            TargetRotation = (Main.MouseWorld - Owner.Center).SafeNormalize(Vector2.UnitX).ToRotation();
            ArmRotation = TargetRotation;
        }
        public override void ProjAI()
        {
            Projectile.velocity = Projectile.velocity.ToSafeNormalize();
            UpdateAnimation();
            UpdateHeldState();
            UpdatePlayerState();
        }
        public void UpdatePlayerState()
        {
            Projectile.velocity = TargetRotation.ToRotationVector2();
            Owner.ChangeDir(Projectile.direction);
            Projectile.spriteDirection = Flip.ToDirectionInt() * Projectile.direction;
            Owner.ControlPlayerArm(ArmRotation);

        }

        public void UpdateHeldState()
        {
            Projectile.Center = Owner.MountedCenter;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.heldProj = Projectile.whoAmI;
            Projectile.position.Y += Owner.gfxOffY;
            if (!Owner.dead && !Owner.CCed && Owner.IsHolding(OriginalItemID))
                Projectile.timeLeft = 2;
        }

        public void UpdateAnimation()
        {
            if (StopTiming > 0)
            {
                StopTiming--;
                return;
            }
            if (!Helper.IsDone[2])
            {
                UpdateSlashAnimation();
            }
            if (!Helper.IsDone[0])
            {
                UpdateBeginAnimation();
            }
            else if (!Helper.IsDone[1])
                UpdateEndAnimation();
            else
            {
                if (Helper.IsDone[0] && Helper.IsDone[1] && Helper.IsDone[2])
                {

                    Projectile.Kill();
                }
            }

        }
        public void UpdateSlashAnimation()
        {
            Helper.UpdateAniState(2);

        }
        private void UpdateEndAnimation()
        {
            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(1);
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(1));
            float beginAngle = 125f * Flip.ToDirectionInt();
            float endAngle = 150 * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            beginAngle = 35f * Flip.ToDirectionInt();
            endAngle = 50f * Flip.ToDirectionInt();
            rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
            tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale;
            ArmRotation = tarPos.ToRotation() + TargetRotation;

            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);

        }

        public void UpdateBeginAnimation()
        {
            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(0);
            float easedProgress = EaseInCubic(Helper.GetAniProgress(0));
            float beginAngle = -150f * Flip.ToDirectionInt();
            float endAngle = 125f * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            float armBeginAngle = -50f * Flip.ToDirectionInt();
            float armEndAngle = 35 * Flip.ToDirectionInt();
            float armRot = Helper.UpdateAngle(armBeginAngle, armEndAngle, Owner.direction, easedProgress);
            Matrix armTForm = Matrix.CreateRotationZ(armRot) * Matrix.CreateScale(1, 1, 1);
            Vector2 armTarPos = Vector2.Transform(Vector2.UnitX, armTForm) * SwingScale;
            ArmRotation = armTarPos.ToRotation() + TargetRotation;

            if (easedProgress < .01f)
            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .5f);
            if (Projectile.IsMe() && Main.rand.NextBool(4))
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 180, Main.rand.NextFloat(0.71f, 1f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.DarkSeaGreen, Color.SeaGreen), 40, 1, 0.08f, .3f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 dir = (target.Center - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
            Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);

            if (Projectile.numHits < 1)
            {
                StopTiming = 6 * Projectile.MaxUpdates;
                //SoundEngine.PlaySound(ESSoundID.Hit1 with { MaxInstances = 1, Volume = .54f, Pitch = .05f }, Projectile.Center);
                //SoundEngine.PlaySound(ESSoundID.HunterSwordHit with { MaxInstances = 1, Volume = .54f, Pitch = .05f }, Projectile.Center);
                ScreenShakeSystem.AddScreenShakes(Projectile.Center, 17f, 17, vel.ToRotation(), 0.1f, false, 1000, EaseOutCubic);
            }
            ScarletSound(LostbeltSoundAssets.Misc_HeavySwordHit, Projectile.Center,.7f,1,0.4f,0.1f);
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.CanSpawnChild() && Owner.JustPressLeftClick() && !Owner.dead)
            {
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, Type, Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                ((VineMonumentHeldProj)proj.ModProjectile).Flip = !Flip;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            if (easedProgress < 0.01f || Helper.IsDone[0])
                return false;
            float _ = float.NaN;
            Vector2 beamBeginPos = Owner.Center;
            Vector2 beamEndPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.scale * 230;
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 14f, ref _);
            return c;
        }
        public BlendState BlendState => BlendState.Additive;
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer .BeforeDusts;
        public void RenderPixelated(SpriteBatch spriteBatch)
        {
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            DrawThisSmear();
            LostbeltMethods.EndShaderAreaPixel();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            PixelatedRenderManager.BeginDrawProj = true;
            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2) - Main.screenPosition;
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float endPro = easedProgress;
            float pro = 0;
            float threshold = .68f;
            if (endPro < threshold)
            {
                pro = Utils.GetLerpValue(0, threshold, endPro, true);
            }
            else
                pro = 1 - Utils.GetLerpValue(threshold, 1f, endPro, true);

            Color c = Color.White;
            float offset = (17);
            Vector2 ori = Projectile.spriteDirection == -1 ? new Vector2(tex.Width, tex.Height) - new Vector2(offset) : new Vector2(offset, tex.Height - offset);
            if (StopTiming > 0)
                drawPosition += Main.rand.NextVector2Circular(1f, 1f);
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale, flipSprite, 0);
            return false;
        }
        public void DrawThisSmear()
        {
            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            float endPro = SlashProgress;
            float pro;
            float threshold = .5f;
            if (endPro < threshold)
            {
                float p = Utils.GetLerpValue(0, threshold, endPro, true);
                pro = EaseOutExpo(p);
            }
            else
            {
                float p = Utils.GetLerpValue(threshold, 1f, endPro, true);
                pro = EaseInCubic(1 - p);
            }
            Vector2 pos2 = drawPosition + Vector2.UnitX.RotatedBy(Projectile.rotation) * (0) * Projectile.scale;
            Texture2D smear = LostbeltModAssets.Particle_SmearEdge.Value;
            float glowScale2 = 2.75f * SwingScale*(1f+(pro)*.25f);
            float opac = pro * .7f;
            float lerpRotOff = Lerp(.35f, .15f, pro);
            float rot = drawRotation + Pi * lerpRotOff * Flip.ToDirectionInt() * Owner.direction;
            SB.Draw(smear, pos2, null, Color.DarkSeaGreen* opac, rot, smear.Size() / 2, glowScale2, flipSprite, 0);
            smear = LostbeltModAssets.Particle_Smear.Value;
            opac = pro * .4f;
            SB.Draw(smear, pos2, null, Color.DarkOliveGreen* opac, rot, smear.Size() / 2, glowScale2, flipSprite, 0);
            opac = pro * .3f;
            SB.Draw(smear, pos2, null, Color.SeaGreen* .85f * opac, rot, smear.Size() / 2, glowScale2, flipSprite, 0);
            SB.Draw(smear, pos2, null, Color.DarkOliveGreen* .78f * opac, rot, smear.Size() / 2, glowScale2 * 90f, flipSprite, 0);
            SB.Draw(smear, pos2, null, Color.LightSeaGreen* opac * .58f, rot, smear.Size() / 2, glowScale2 * .80f, flipSprite, 0);
        }
    }
}
