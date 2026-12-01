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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;

namespace LostbeltTraveler.Projs.Melee
{
    public class PrismBladeHeldProj : LostbeltHeldProj, IPixelatedRenderer
    {
        public override int OriginalItemID => ItemType<PrismBlade>();
        public override string Texture => GetInstance<PrismBlade>().Texture;
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public AnimationStruct Helper = new(3);
        public float Width = 1.15f;
        public float Height = 1;
        public float TargetRotation = 0;
        public bool Flip = false;
        public float ArmRotation = 9;
        public float SwingScale = 1.5f;
        public int SwingTime = 0;
        public float StopTiming = 0;
        public float SlashOpacity = 1;
        public float SlashProgress => Helper.GetAniProgress(2);
        public List<Vector2> OldAimPos = [];

        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(6);
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.SetUpHeldProj(10);
            Projectile.penetrate = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.SetupImmnuity(-1);
            Projectile.noEnchantmentVisuals = true;
        }
        public override void OnFirstFrame()
        {
            //SoundEngine.PlaySound(ESSoundID.HunterSwordSwing with { MaxInstances = 1, Volume = 0.3f, Pitch = .12f, PitchVariance = .2f }, Projectile.Center);
            ScarletSound(LostbeltSoundAssets.Misc_ManaClearUse, Projectile.Center,.5f,1,.65f,pitchVariance:.05f);
            Helper.MaxProgress[0] = (int)(AttackSpeed * .4f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * .6f);
            Helper.MaxProgress[2] = (int)(AttackSpeed * 1);
            TargetRotation = Owner.GetToMouseVector2(Projectile.Center).ToRotation();
            ArmRotation = TargetRotation;
            base.OnFirstFrame();
        }
        public override bool? CanDamage()
        {
            return true;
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
            Owner.heldProj = Projectile.whoAmI;
            Owner.ChangeDir(Projectile.direction);
            Projectile.spriteDirection = Flip.ToDirectionInt() * Projectile.direction;
            Owner.ControlPlayerArm(ArmRotation);

        }

        public void UpdateHeldState()
        {
            Projectile.Center = Owner.MountedCenter;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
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
                    if (Projectile.CanSpawnChild() && Owner.JustPressLeftClick() && !Owner.dead)
                    {
                        Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, Type, Projectile.originalDamage, Projectile.knockBack, Projectile.owner);
                        ((PrismBladeHeldProj)proj.ModProjectile).Flip = !Flip;
                    }
                    _vertexCache.Clear();
                    OldAimPos.Clear();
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
            if (OldAimPos.Count > 0 && Projectile.FinalUpdate())
                OldAimPos.RemoveAt(0);
            SlashOpacity *= .98f;
            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(1);
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(1));
            float beginAngle = 155f * Flip.ToDirectionInt();
            float endAngle = 170 * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            beginAngle = 45f * Flip.ToDirectionInt();
            endAngle = 60f * Flip.ToDirectionInt();
            rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
            tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale;
            ArmRotation = tarPos.ToRotation() + TargetRotation;

            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);

        }
        public bool SpawnProj = false;
        public void UpdateBeginAnimation()
        {
            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(0);
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float beginAngle = -170f * Flip.ToDirectionInt();
            float endAngle = 155f * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            float armBeginAngle = -60f * Flip.ToDirectionInt();
            float armEndAngle = 45 * Flip.ToDirectionInt();
            float armRot = Helper.UpdateAngle(armBeginAngle, armEndAngle, Owner.direction, easedProgress);
            Matrix armTForm = Matrix.CreateRotationZ(armRot) * Matrix.CreateScale(1, 1, 1);
            Vector2 armTarPos = Vector2.Transform(Vector2.UnitX, armTForm) * SwingScale;
            ArmRotation = armTarPos.ToRotation() + TargetRotation;

            if (easedProgress < .01f)
                TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .5f);
            else
            {
                if (!SpawnProj)
                {
                    SpawnProj = true;
                    for (int i = -1; i < 2; i++)
                    {
                        Vector2 dir = Owner.ToMouseVector2().RotatedBy(ToRadians(15) * i);
                        Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, dir * Owner.HeldItem.shootSpeed * 1f, ProjectileType<PrismBladeCrystal>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
                //下面基本上是粒子生成了。
                easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
                beginAngle = -180f * Flip.ToDirectionInt();
                endAngle = 165f * Flip.ToDirectionInt();

                float slashTrailRotation = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tFormSlash = Matrix.CreateRotationZ(slashTrailRotation) * Matrix.CreateScale(Width, Height, 1f);
                Vector2 slashTargetPos = Vector2.Transform(Vector2.UnitX, tFormSlash) * 1.2f * SwingScale;
                Vector2 slashPosFinal = slashTargetPos.RotatedBy(TargetRotation) * 90;
                OldAimPos.Add(slashPosFinal);
            }
            easedProgress = EaseInOutQuad(Helper.GetAniProgress(0));
            beginAngle = -170f * Flip.ToDirectionInt();
            endAngle = 155f * Flip.ToDirectionInt();
            rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;

            if (Projectile.IsMe() && Main.rand.NextBool(8))
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 100, Main.rand.NextFloat(0.71f, 1f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.DarkViolet, Color.Violet), 40, 1, 0.08f, .3f);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            if (easedProgress < 0.01f || Helper.IsDone[0])
                return false;
            float _ = float.NaN;
            Vector2 beamBeginPos = Owner.Center;
            Vector2 beamEndPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.scale * 110;
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 14f, ref _);
            return c;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 dir = (target.Center - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
            Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);

            if (Projectile.numHits < 1)
            {
                StopTiming = 10 * Projectile.MaxUpdates;
            if (CanMoreDamage(target))
                ScarletSound(LostbeltSoundAssets.Misc_SwordHit, target.Center, .74f, pitch: .75f, pitchVariance: .1f);
            if (CanHeal(target))
                ScarletSound(LostbeltSoundAssets.Heal_Minor, target.Center, .5f, pitch: 0, pitchVariance: .1f);
                ScarletSound(LostbeltSoundAssets.Smash_Ground, target.Center, .74f, pitch: .75f, pitchVariance: .1f);
                ScreenShakeSystem.AddScreenShakes(Projectile.Center, 15f, 15, vel.ToRotation(), RandRotTwoPi, false, 1000, EaseOutCubic);
            }
            if (CanMoreDamage(target))
            {
                for (int i = 0; i < 36; i++)
                {
                    Vector2 dir2 = ToRadians(i * 10f).ToRotationVector2();
                    dir2.X /= 6.6f;
                    dir2 = dir2.RotatedBy(-PiOver2);
                    Vector2 pos = target.Center + dir2 * 18f;
                    ECSParticle.HRShinyOrb(pos, dir2 * 5f, Color.Violet, 40, 1, .08f * (3.5f - Math.Abs(18f - i) / 6f), .5f);
                }
                for (int i = 0; i < 20; i++)
                {
                    ECSParticle.KiraStar(target.Center.ToRandCirclePos(4, 2), (-Vector2.UnitY).ToRandVelocity(ToRadians(15f), 1f, 16f), Color.Violet, 30, 1, 0, 0.3f);
                }

            }
            if (CanHeal(target))
            {
                for (int i = 0; i < 15; i++)
                {
                      ECSParticle.TurbulenceShinyOrb(target.Center.ToRandCirclePos(30), 3f, Color.Violet, 80, 1, 0.18f*Main.rand.NextFloat(.9f,1.1f),RandRotTwoPi,.5f);
                }

            }
            base.OnHitNPC(target, hit, damageDone);
        }
        public bool CanMoreDamage(NPC target) =>
            target.IsLegal() && target.life > (int)(target.lifeMax * PrismBlade.HighDamageLifeRatios);
        public bool CanHeal(NPC target) =>
             target.IsLegal() && target.life < (int)(target.lifeMax * PrismBlade.HealLifeRatios);
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (CanMoreDamage(target))
            {
                modifiers.SourceDamage *= PrismBlade.HighDamageLifeRatios;
            }
            if(CanHeal(target))
            {
                Owner.ScarletHeal((int)(Owner.statLifeMax2 * PrismBlade.HealMult), Color.Violet);
            }
        }
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforePlayer;
        public BlendState BlendState => BlendState.Additive;
        public void RenderPixelated(SpriteBatch sb)
        {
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
            pro = 1;

            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Texture2D texture = LostbeltModAssets.Texture_StandardGradient.Value;
            Effect effect = LostbeltShaderAssets.AlphaFade;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.31f, .3f, 1f, 0), Vector2.Zero, Vector2.One);
            DrawSlash(texture, Color.DarkViolet * 0.90f * pro, 0.85f);
            DrawSlash(texture, Color.Purple * 0.7f * pro, 0.60f);
            DrawSlash(texture, Color.Violet * 0.50f * pro, 0.30f);
            DrawSlash(texture, Color.Pink * 0.30f * pro, 0.10f);


            texture = LostbeltModAssets.Texture_SwordSlash.Value;
            effect = LostbeltShaderAssets.AlphaFade;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.21f, .3f, 0f, 0), Vector2.Zero, Vector2.One);
            DrawSlash(texture, Color.DarkViolet * 0.85f * pro, 0.95f);
            DrawSlash(texture, Color.Violet * 0.6f * pro, 0.5f);
            DrawSlash(texture, Color.Purple * 0.50f * pro, 0.30f);
            LostbeltMethods.ApplyAlphaCut(new Vector4(.1f, .05f, 0f, 0), Vector2.Zero, Vector2.One);
            DrawSlash(texture, Color.Lerp(Color.Violet, Color.White, 0.760f) * 0.75f * pro, 0.85f, 1f);
            DrawSlash(texture, Color.Lerp(Color.Pink, Color.White, 0.790f) * 0.75f * pro, 0.90f, 1f);

            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .3f, 0, 0), new Vector2(-Main.GlobalTimeWrappedHourly * 1.395f, 0), new Vector2(1, 2), Color.DarkViolet);
            Texture2D texture2 = LostbeltModAssets.Noise_Misc.Value;
            DrawSlash(texture2, Color.DarkViolet * pro, 0.80f);
            texture2 = LostbeltModAssets.Noise_Distortion.Value;
            DrawSlash(texture2, Color.Purple * pro, 0.60f);
            texture2 = LostbeltModAssets.Noise_Aura.Value;
            DrawSlash(texture2, Color.Violet * pro, 0.4f);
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
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2) - Main.screenPosition;
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float endPro = easedProgress;
            float pro = 0;
            if (!Helper.IsDone[0])
                pro = easedProgress;
            else if (!Helper.IsDone[1])
            {
                endPro = EaseInCubic(Helper.GetAniProgress(1));
                pro = 1 - Utils.GetLerpValue(0, 1, endPro, true);
            }

            Color c = Color.White;
            float offset = (10);
            Vector2 ori = Projectile.spriteDirection == -1 ? new Vector2(tex.Width, tex.Height) - new Vector2(offset) : new Vector2(offset, tex.Height - offset);
            if (StopTiming > 0)
                drawPosition += Main.rand.NextVector2Circular(1f, 1f);
            Texture2D shinyOrb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 shinyOrbSize = new Vector2(1f, 1f) * Projectile.scale * .5f;
            SB.FastDraw(shinyOrb, drawPosition + Projectile.rotation.ToRotationVector2() * 50f, Color.LimeGreen.ToAddColor() * 1f * pro, Projectile.rotation + PiOver2, shinyOrb.Size() / 2f, Projectile.scale * shinyOrbSize);
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale, flipSprite, 0);
            for (int i = 0; i < 3; i++)
                SB.Draw(tex, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 3.5f, null, Color.Violet.ToAddColor(30) * pro * .4f, drawRotation, ori, Projectile.scale, flipSprite, 0);
            PixelatedRenderManager.BeginDrawProj = true;

            return false;
        }
    }
}
