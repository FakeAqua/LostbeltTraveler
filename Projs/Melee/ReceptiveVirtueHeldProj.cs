using ContinentOfJourney.Projectiles;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader.Config;

namespace LostbeltTraveler.Projs.Melee
{
    public class ReceptiveVirtueHeldProj : LostbeltHeldProj,IPixelatedRenderer
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public float Width = 1.1f;
        public float Height = 0.21f;
        public float TargetRotation = 0;
        public bool Flip = false;
        public float StopTiming = 0;
        public float ArmRotation = 0;
        public float SwingScale = 1;
        public int SwingTime = 0;
        public float SlashOpacity = 1;
        public AnimationStruct Helper = new(3);
        public int ShootDust = 0;
        public Vector2 DustPos = Vector2.Zero;
        public List<Vector2> OldAimPos = [];
        public override int ExtraUpdates => 5;
        public override void SetStaticDefaults()
        {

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
            ScarletSound(LostbeltSoundAssets.Tlipoca_Swing, Projectile.Center, .7f, 1, 0.64f, 0.1f,2);
            Helper.MaxProgress[0] = (int)(AttackSpeed * .3f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * .7f);
            Helper.MaxProgress[2] = (int)(AttackSpeed * 1);
            TargetRotation = (Main.MouseWorld - Owner.Center).SafeNormalize(Vector2.UnitX).ToRotation();
            ArmRotation = TargetRotation;
        }
        public override void ProjAI()
        {
            Projectile.velocity = Projectile.velocity.ToSafeNormalize();
            UpdateHeldState();
            UpdatePlayerState();
            UpdateAnimation();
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
            if (!Owner.dead && !Owner.CCed && Owner.IsHolding(ItemType<ReceptiveVirtue>()))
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
            SlashOpacity *= .98f;

            Helper.UpdateAniState(1);
            float heldScale = Owner.HeldItem.scale;
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(1));
            float beginAngle = 150f * Flip.ToDirectionInt();
            float endAngle = 160 * Flip.ToDirectionInt();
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
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            Helper.UpdateAniState(0);
            float beginAngle = -160f * Flip.ToDirectionInt();
            float endAngle = 150f * Flip.ToDirectionInt();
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
            else
            {
                easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
                beginAngle = -170 * Flip.ToDirectionInt();
                endAngle = 170 * Flip.ToDirectionInt();
                float slashTrailRotation = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tFormSlash = Matrix.CreateRotationZ(slashTrailRotation) * Matrix.CreateScale(Width, Height, 1f);
                Vector2 slashTargetPos = Vector2.Transform(Vector2.UnitX, tFormSlash) * 1f * SwingScale;
                Vector2 slashPosFinal = slashTargetPos.RotatedBy(TargetRotation) * 300;
                OldAimPos.Add(slashPosFinal);
                easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
                                slashTrailRotation = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                tFormSlash = Matrix.CreateRotationZ(slashTrailRotation) * Matrix.CreateScale(Width, Height, 1f);
                slashTargetPos = Vector2.Transform(Vector2.UnitX, tFormSlash) * 1f * SwingScale;

                if (easedProgress < .95f)
                {
                    if (Projectile.IsMe() && Main.rand.NextBool(4))
                    {
                        Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + slashTargetPos.RotatedBy(TargetRotation) * 300, Main.rand.NextFloat(0.71f, 1f));
                        Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                        Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                        Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                        ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.White, Color.LightGray), 40, 1, 0.08f, .3f);
                    }
                    if (Projectile.IsMe())
                    {
                        Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + slashTargetPos.RotatedBy(TargetRotation) * 290, Main.rand.NextFloat(0.71f, 1f));
                        Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                        Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                        Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                        ECSParticle.LiliesFire(pos, orbVel, RandLerpColor(Color.White, Color.LightSkyBlue), 40, RandRotTwoPi, 0.8f, Main.rand.NextFloat(.9f, 1.1f) * .75f, true, BlendState.Additive);
                    }
                }
            }

            
        }
        public override bool? CanDamage()
        {
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            if (easedProgress < 0.01f || Helper.IsDone[0])
                return false;
            float _ = float.NaN;
            Vector2 beamBeginPos = Owner.Center;
            Vector2 beamEndPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.scale * 310;
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 36f, ref _);
            return c;

        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 dir = (target.Center - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
            Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
            ShootDust = 0;
            if (target.IsLegal())
            {
                //Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<TepeyollotBomb>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                //((TepeyollotBomb)p.ModProjectile).MountedCenter = target;
            }
            if (Projectile.numHits < 1)
            {
                if (Projectile.CanSpawnChild())
                    DustPos = Owner.LocalMouseWorld();
                StopTiming = 6 * Projectile.MaxUpdates;
                ScarletSound(LostbeltSoundAssets.Misc_SwordHit, target.Center, .74f, pitch: .75f, pitchVariance: .1f);
                ScarletSound(LostbeltSoundAssets.Smash_Ground, target.Center, .74f, pitch: .75f, pitchVariance: .1f);
                ScreenShakeSystem.AddScreenShakes(Projectile.Center, 15f, 15, vel.ToRotation(), RandRotTwoPi, false, 1000, EaseOutCubic);
            }

            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            PixelatedRenderManager.BeginDrawProj = true;
            float pro = 1;
            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2) - Main.screenPosition;
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float endPro;
            pro = 0;
            if (!Helper.IsDone[0])
                pro = easedProgress;
            else if (!Helper.IsDone[1])
            {
                endPro = EaseOutCubic(Helper.GetAniProgress(1));
                pro = 1 - Utils.GetLerpValue(0, 1, endPro, true);
            }
            //DrawSlash(pro);

            Color c = Color.White;
            float offset = (20);
            Vector2 ori = new Vector2(tex.Width / 2f, tex.Height * .85f);
            drawRotation = Projectile.rotation + PiOver2;
            if (StopTiming > 0)
                drawPosition += Main.rand.NextVector2Circular(1f, 1f);
            Texture2D shinyOrb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 shinyOrbSize = new Vector2(1f, 1f) * Projectile.scale * .5f;
            SB.FastDraw(shinyOrb, drawPosition + Projectile.rotation.ToRotationVector2() * 50f, Color.White.ToAddColor() * 1f * pro, Projectile.rotation + PiOver2, shinyOrb.Size() / 2f, Projectile.scale * shinyOrbSize);
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale, flipSprite, 0);
            for (int i = 0; i < 3; i++)
                SB.Draw(tex, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 3.5f, null, Color.White.ToAddColor(30) * pro * .4f, drawRotation, ori, Projectile.scale, flipSprite, 0);

            return false;
        }
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforePlayer;
        public BlendState BlendState => BlendState.Additive;
        public void RenderPixelated(SpriteBatch sb)
        {
            float pro = 1;

            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Texture2D texture = LostbeltModAssets.Texture_StandardGradient.Value;
            Effect effect = LostbeltShaderAssets.AlphaFade;
            effect.Parameters["uFadeoutLeftLength"].SetValue(0.7f);
            effect.Parameters["uFadeinRigtLength"].SetValue(0.3f);
            effect.Parameters["uFadeinTopLength"].SetValue(0);
            effect.Parameters["uFadeinBottomLength"].SetValue(.2f);

            effect.Parameters["UVMult"].SetValue(new Vector2(1f, 1f));
            effect.CurrentTechnique.Passes[0].Apply();
            DrawSlash(texture, Color.White* 0.5f, 0.96f);
            DrawSlash(texture, Color.Lerp(Color.LightSkyBlue,Color.White,.6f)* 0.9f, 0.65f);
            DrawSlash(texture, Color.White* 0.5f, 0.4f);
            DrawSlash(texture, Color.White* 0.3f, 0.2f);

            Effect effect2 = LostbeltShaderAssets.AlphaFadeNoiseColor;
            effect2.Parameters["uFadeoutLeftLength"].SetValue(0.5f);
            effect2.Parameters["uFadeinRigtLength"].SetValue(0.13f);
            effect.Parameters["uFadeinTopLength"].SetValue(0);
            effect.Parameters["uFadeinBottomLength"].SetValue(.2f);
            effect2.Parameters["UVOffset"].SetValue(new Vector2(-Main.GlobalTimeWrappedHourly * .4f, 0));
            effect2.Parameters["UVMult"].SetValue(new Vector2(.5f, 1.86f));
            effect2.Parameters["OverlayColor"].SetValue(Color.Lerp(Color.LightSkyBlue,Color.White,.65f).ToVector4());
            effect2.CurrentTechnique.Passes[0].Apply();
            Texture2D texture2 = LostbeltModAssets.Noise_MiscNoise.Value;
            DrawSlash(texture2, Color.White * 1f, 0.76f);

            texture2 = LostbeltModAssets.Noise_Aura.Value;
            Effect effect3 = LostbeltShaderAssets.AlphaFadeNoiseColor;
            effect3.Parameters["uFadeoutLeftLength"].SetValue(0.5f);
            effect3.Parameters["uFadeinRigtLength"].SetValue(0.13f);
            effect.Parameters["uFadeinTopLength"].SetValue(0);
            effect.Parameters["uFadeinBottomLength"].SetValue(.2f);

            effect3.Parameters["UVOffset"].SetValue(new Vector2(-Main.GlobalTimeWrappedHourly * .4f, 0));
            effect3.Parameters["UVMult"].SetValue(new Vector2(.51f, 1.72f));
            effect3.Parameters["OverlayColor"].SetValue(Color.Lerp(Color.LightSkyBlue,Color.White,.4f).ToVector4());
            effect3.CurrentTechnique.Passes[0].Apply();
            DrawSlash(texture2, Color.White * 1f, 0.6f);
            LostbeltMethods.EndShaderAreaPixel();
        }
               private List<ScarletVertex> _vertexCache = new List<ScarletVertex>(); // 类级别缓存
        public void DrawSlash(Texture2D texture, Color drawcolor, float mult = 0.8f, float beginMult = 1)
        {
            if (OldAimPos.Count < 3)
                return;
            _vertexCache.Clear();
            List<ScarletVertex> Vertexlist = new List<ScarletVertex>();
            for (int i = 0; i < OldAimPos.Count; i++)
            {
                float progress = (float)i / OldAimPos.Count;
                Vector2 DrawPos_Head = OldAimPos[i] * beginMult + Projectile.Center - Main.screenPosition;
                Vector2 DrawPos_Source = OldAimPos[i] * mult + Projectile.Center - Main.screenPosition;
                _vertexCache.Add(new ScarletVertex(DrawPos_Head, drawcolor * 1 * SlashOpacity, new Vector3(progress, 0, 0)));
                _vertexCache.Add(new ScarletVertex(DrawPos_Source, drawcolor * 1 * SlashOpacity, new Vector3(progress, 1, 0)));
            }
            GD.Textures[0] = texture;
            GD.SamplerStates[0] = SamplerState.PointWrap;
            GD.DrawUserPrimitives(PrimitiveType.TriangleStrip, _vertexCache.ToArray(), 0, _vertexCache.Count - 2);
        }
       
    }
}
