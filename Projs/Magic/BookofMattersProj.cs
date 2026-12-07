using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Magic
{
    public class BookofMattersProj : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => "ContinentOfJourney/NPCs/Boss_TheMaterealizer/TheMaterealizer";
        public AnimationStruct Helper = new AnimationStruct(2);
        public float TargetRotation = 0;
        public bool Flip = false;
        public float Height = 1f;
        public float Width = 1f;
        public float StopTiming = 0;
        /// <summary>
        /// 这个格挡的动画时间，以帧
        /// <br>会自动计算<see cref="Projectile.MaxUpdates"/></br>
        /// </summary>
        public int AnimationTime => 28;
        /// <summary>
        /// 格挡的最大更新
        /// <br>默认为5</br>
        /// </summary>
        public int MaxUpdates => 5;
        /// <summary>
        /// 格挡的最大水平距离
        /// <br>不过，这里的实现方式可能和实际看起来不太一样，如果想的话可以阅读基类代码</br>
        /// </summary>
        public float ParryRange => LostbeltMethods.TilePixel(16);
        /// <summary>
        /// 存残影的点位数量
        /// </summary>
        public int TrailCounts => 10;
        /// <summary>
        /// 命中冻结帧，对射弹。默认为5帧*<see cref="Projectile.MaxUpdates"/>
        /// </summary>
        public float HitStopFrame => 5 * Projectile.MaxUpdates;
        /// <summary>
        /// 格挡盾的大小
        /// </summary>
        public float ParryShieldScale => 1.3f;
        /// <summary>
        /// 这个字段有点绕：它表示格挡盾达到 <see cref="ParryRange"/> 所允许的最大水平距离时，
        /// 格挡动画的归一化进度应该所在的阈值。
        /// <br>也就是说，动画进度到达这个值时，归一化进度就被视为 1f（最大值）。</br>
        /// <br>它和自动管理方案 <see cref="UpdateAnimation"/> 与<see cref="ApplyParryShieldHorizonalRangeScale(float)"/> 是绑在一起的，想搞明白的话建议直接去读那部分的默认实现。</br>
        /// <br>换句话说，如果你把 <see cref="PreUpdateAnimation"/> 重写成返回 <see langword="false"/>，
        /// 那包括这个字段在内的一大堆动画状态，你都得自己手动管了。</br>
        /// </summary>
        public float ParryProgressScaleThreshold => .5f;
        /// <summary>
        /// 格挡成功时向上的挑飞力度，默认为15
        /// </summary>
        public float ParryPower => 15f;
        /// <summary>
        /// 格挡动画的角度范围，以度，而非弧度
        /// <br>X：起始角度相对于格挡生成时鼠标角度的偏移量。</br>
        /// <br>Y：结束角度相对于格挡生成时鼠标角度的偏移量。</br>
        /// </summary>
        public Vector2 ParryAngleRange => new Vector2(-185f, 185f);
        public Vector2 _parryRange => new Vector2(ParryRange * ApplyParryShieldHorizonalRangeScale(), 0).RotatedBy(Projectile.rotation);
        private int AttackSpeed => AnimationTime * Projectile.MaxUpdates;
        public List<Vector2> OldParryShieldPos = new List<Vector2>();
        public List<float> OldParryShieldRot = new List<float>();
        public float OldRotationStored = 0;
        protected float PrevParryProgress = 0f;
        /// <summary>
        /// 获取格挡时动画进程的归一化比率
        /// <br>如果你不想使用默认管理方案，可以复写这个</br>
        /// <br>记住格挡的动画使用了<see cref="Helper"/>这一全局变量去管理</br>
        /// </summary>
        /// <returns></returns>
        protected float ApplyingParryingProgress() =>
            (EaseOutCubic(Helper.GetAniProgress(0)));
        public float ApplyParryShieldHorizonalRangeScale()
        {
            float lerp;
            float pro = ApplyingParryingProgress();
            if (pro <= ParryProgressScaleThreshold)
            {
                lerp = Lerp(0f, 1f, EaseInOutQuad((Utils.GetLerpValue(0, ParryProgressScaleThreshold, pro, true))));
            }
            else
                lerp = Lerp(1f, 0f, (Utils.GetLerpValue(ParryProgressScaleThreshold, 1f, pro, true)));
            return lerp;
        }
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(33);
        }
        public override void ExSD()
        {
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.ignoreWater = true;
            Projectile.MaxUpdates = MaxUpdates;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.width = Projectile.height = 16;
        }
        public override void OnFirstFrame()
        {
            OldRotationStored = Projectile.rotation;
            Helper.MaxProgress[0] = AttackSpeed;
            TargetRotation = Owner.ToMouseVector2().ToRotation();
        }
        public override void ProjAI()
        {
            Projectile.velocity = Projectile.velocity.ToSafeNormalize();
            Projectile.Center = Owner.MountedCenter;
            Projectile.position.Y += Owner.gfxOffY;
            if (Owner.dead)
                Projectile.Kill();
            else
                Projectile.timeLeft = 2;
            UpdateAnimation();
            Projectile.velocity = TargetRotation.ToRotationVector2();
            Projectile.spriteDirection = Flip.ToDirectionInt() * Projectile.direction;
        }
        public void UpdateAnimation()
        {
            if (OldParryShieldPos.Count > TrailCounts)
            {
                OldParryShieldPos.RemoveAt(0);
                OldParryShieldRot.RemoveAt(0);
            }
            //控制卡肉效果
            if (StopTiming > 0)
            {
                //卡肉时，射弹的位置会抖动一会
                Projectile.position += Main.rand.NextVector2Circular(5, 5);
                StopTiming--;
                return;
            }
            if (!Helper.IsDone[0])
            {
                Helper.UpdateAniState(0);
                float easedProgress = ApplyingParryingProgress();
                float beginAngle = ParryAngleRange.X * Flip.ToDirectionInt();
                float endAngle = ParryAngleRange.Y * Flip.ToDirectionInt();
                float rot = Helper.UpdateAngle(beginAngle, endAngle, Projectile.direction, easedProgress);
                Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
                Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * ParryShieldScale;
                Projectile.scale = tarPos.Length();
                Projectile.rotation = tarPos.ToRotation() + TargetRotation;
                if (easedProgress < .01f)
                    TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .5f);
                else
                {
                    OldParryShieldPos.Add(Owner.MountedCenter + new Vector2(0f, Owner.gfxOffY) - Projectile.Size / 2f + _parryRange);
                    OldParryShieldRot.Add(Projectile.rotation);
                    //OnActuallyGoingParry(easedProgress, tarPos, _parryRange);
                }
                PrevParryProgress = easedProgress;
            }
            else
                Projectile.Kill();
        }
        public override bool ShouldUpdatePosition()
        {
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            float easedProgress = ApplyingParryingProgress();
            if (easedProgress < .01f)
                return false;
            float _ = float.NaN;
            Vector2 beamBeginPos = Owner.Center;
            Vector2 beamEndPos = Projectile.Center + (Projectile.rotation).ToRotationVector2() * Projectile.scale * ParryRange * ApplyParryShieldHorizonalRangeScale();
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 34f, ref _);
            return c;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.numHits < 1)
            {

                StopTiming = HitStopFrame;
                Vector2 offset = _parryRange;
                Vector2 dir = ((Projectile.Center + offset).GetNormalVector2(target.Center)).ToSafeNormalize(Vector2.UnitX);
                Vector2 finalDir = Owner.Center.GetNormalVector2(target.Center) - dir * ParryPower;
                target.PunchTarget(dir, ParryPower);
                //target.AddParry(Owner, GetSeconds(3));
                //new ParryParticle(target.Center, 1, 40).Spawn();
                ScreenShakeSystem.AddScreenShakes(target.Center, 20, 20, RandRotTwoPi, RandRotTwoPi);
                ScarletSound(LostbeltSoundAssets.Smash_AirHeavy, target.Center, pitch: .24f, pitchVariance: .1f, variantType: 2);
                //PostOnHitNPC(target, hit, damageDone, finalDir.ToSafeNormalize());
            }


            for (int i = 0; i < 34; i++)
            {
                Color Firecolor = RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue);
                Vector2 spawnPos = target.Center + RandVelTwoPi(0f, 30f);
                Vector2 vel = (target.Center - spawnPos).ToSafeNormalize() * Main.rand.NextFloat(1f, 10f);
                ECSParticle.SnowCloud(spawnPos, vel, Firecolor, 40, RandRotTwoPi, .75f, .28f * .5f, BlendState.Additive);
            }
            for (int i = 0; i < 34; i++)
            {
                ECSParticle.StarShape(target.Center, RandVelTwoPi(0.3f, 1.4f) * 10, Color.LightSkyBlue, 30, 1, .85f, blendstate: BlendState.Additive);
            }
            for (int i = 0; i < 34; i++)
            {
                ECSParticle.HRShinyOrb(target.Center.ToRandCirclePos(10), RandVelTwoPi(0.6f, 3.2f) * 5f, RandLerpColor(Color.RoyalBlue, Color.LightSkyBlue), 40, 1, Main.rand.NextFloat(.8f, 1.1f) * Projectile.scale * .12f, .35f);
            }
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Projectile.GetTexture();
            Rectangle frame = tex.Frame(1, 2, 0, 0);
            Vector2 rotationPoint = frame.Size() / 2f;
            int length = OldParryShieldPos.Count;
            float lerp = ApplyParryShieldHorizonalRangeScale();
            float overallScale = lerp * .8f;

            for (int i = length - 1; i >= 0; i--)
            {
                float ratios = i / (float)length;
                Vector2 pos = OldParryShieldPos[i] - Main.screenPosition + Projectile.Size / 2f;
                float rot = OldParryShieldRot[i];
                float opac = Lerp(0f, 1f, ratios) * .954f;
                Color c = Color.Lerp(Color.WhiteSmoke, Color.RoyalBlue, ratios).ToAddColor(10);
                SB.Draw(tex, pos, frame, c * opac * lerp, rot, rotationPoint, Projectile.scale * overallScale, 0, 0);

                /*
                主盾必须放在循环的最后一轮里绘制，
                才能保证它是最后一个被画上去的对象，从而压在所有残影之上。
                如果把它挪到循环外面，它会被先画，然后被所有残影覆盖，
                视觉上就会出现主盾好像退到了残影后面的错觉——
                位置本身没动，只是被盖住了。
                老实说，我也不知道为什么这样，丢到外面的话就会出现残影在主盾位置前方的问题。
                我仍然估计的是可能和取点位置有关系，但是格挡盾的运作速度本身足够快，判定也非常宽松，所以或许，并不需要进一步考虑细化了。
                */
                if (i == 0)
                {
                    pos = OldParryShieldPos[length - 1] - Main.screenPosition + Projectile.Size / 2f;
                    rot = OldParryShieldRot[length - 1];
                    for (int j = 0; j < 8; j++)
                    {
                        SB.Draw(tex, pos + (TwoPi / 8f * i).ToRotationVector2() * 1.1f, frame, Color.White.ToAddColor() * lerp * lerp, rot, rotationPoint, Projectile.scale * overallScale, 0, 0);
                    }
                    SB.Draw(tex, pos, frame, Color.White * lerp, rot, rotationPoint, Projectile.scale * overallScale, 0, 0);
                    SB.EnterShaderArea();
                    Texture2D tex2 = LostbeltModAssets.Particle_Smear.Value;
                    float rot2 = rot + PiOver4 + (Projectile.direction < 0).ToInt() * -Pi;
                    float scale = Projectile.scale * .96f * overallScale;
                    for (int k = 0; k < 8; k++)
                    {
                        float arg = (TwoPi / 8) * k;
                        SB.FastDraw(tex2, pos, Color.RoyalBlue * ApplyParryShieldHorizonalRangeScale() * 0.5f, rot2 + arg, tex2.Size() / 2f, scale, 0);
                        SB.FastDraw(tex2, pos, Color.CornflowerBlue * ApplyParryShieldHorizonalRangeScale() * 0.5f, rot2 + arg, tex2.Size() / 2f, scale * .9f, 0);
                    }
                    SB.EndShaderArea();
                }
            }
            return false;
        }
    }
}
