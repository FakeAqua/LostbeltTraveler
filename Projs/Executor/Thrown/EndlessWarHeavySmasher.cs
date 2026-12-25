using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Executor.Thrown;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarHeavySmasher : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public float Width = 1.15f;
        public float Height = 1.05f;
        public float TargetRotation = 0;
        public bool Flip = false;
        public float StopTiming = 0;
        public float ArmRotation = 0;
        public float SwingScale = 1;
        public float SlashOpacity = 1;
        public AnimationStruct Helper = new(3);
        public List<Vector2> OldAimPos = [];
        public bool FirstTimeSpawn = false;
        public ref float SpawnProgress => ref Projectile.ai[1];
        public int AttackSpeed => 25 * Projectile.MaxUpdates;
        public ref float FinalSwingEndingProgress => ref Projectile.ai[2];
        public int SwingTime = 0;
        public bool ShouldSetDisappear = false;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.SetUpHeldProj(10);
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.timeLeft = Projectile.MaxUpdates * 1500;
        }
        public override void OnFirstFrame()
        {
            if (FirstTimeSpawn)
                ScarletSound(LostbeltSoundAssets.EndlessWar_SmashSwing, Projectile.Center, .47f, 1, 0.4f, 0.1f);
            else
                ScarletSound(LostbeltSoundAssets.EndlessWar_MinionReady, Projectile.Center, .47f, 1, 0.4f, 0.1f);
            Helper.MaxProgress[0] = (int)(AttackSpeed * .3f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * .6f);
            Helper.MaxProgress[2] = (int)(AttackSpeed * .9f);
            TargetRotation = (Main.MouseWorld - Owner.Center).SafeNormalize(Vector2.UnitX).ToRotation();
            ArmRotation = TargetRotation;
            FinalSwingEndingProgress = Helper.MaxProgress[2];
            SwingScale = Lerp(1, 1.5f, SwingTime / 10f);
            if (SwingTime >= 10)
            {
                //TargetRotation = ((Vector2.UnitX * Owner.direction).ToRotation());
                ShouldSetDisappear = true;
            }

        }
        public override void ProjAI()
        {
            Projectile.velocity = Projectile.velocity.ToSafeNormalize();
            UpdatePlayerState();
            UpdateHeldState();
            if (ShouldSetDisappear)
            {
                UpdateFinalSwing();
            }
            else
                UpdateAnimation();
        }
        public void UpdatePlayerState()
        {
            Projectile.velocity = TargetRotation.ToRotationVector2();
            Projectile.spriteDirection = Flip.ToDirectionInt() * Projectile.direction;
            Owner.ChangeDir(Projectile.direction);
        }

        public void UpdateHeldState()
        {
            Projectile.Center = Owner.MountedCenter;
            Projectile.position.Y += Owner.gfxOffY;
            if (!Owner.dead && !Owner.CCed && Owner.IsHolding<EndlessWar>())
            {

            }
            else
            {
                Projectile.Kill();
            }
        }
        #region 最后一次的大轮砸
        public void UpdateFinalSwing()
        {
            Projectile.timeLeft = 2;
            if (!Helper.IsDone[2])
                UpdateReadyFinalSwing();
            else if (!Helper.IsDone[0])
            {
                UpdateReadyFinalSwingSwinging();
            }
            else if (!Helper.IsDone[1])
            {
                UpdateEndAnimationSwinging();
            }
            else
            {
                if (SpawnProgress == 1)
                {
                }
                SpawnProgress -= .01f;
                if (SpawnProgress < .02f)
                    Projectile.Kill();

            }
        }
        private void UpdateEndAnimationSwinging()
        {
            if (OldAimPos.Count > 0 && Projectile.numUpdates % 2 == 0)
                OldAimPos.RemoveAt(0);
            SlashOpacity *= .98f;

            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(1);
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(1));
            float beginAngle = -360f * Flip.ToDirectionInt();
            float endAngle = -370 * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);
        }


        public void UpdateReadyFinalSwing()
        {
            Helper.UpdateAniState(2, 5 * Projectile.MaxUpdates);
            float heldScale = Owner.HeldItem.scale;
            float easedProgress = EaseInOutQuad(Helper.GetAniProgress(2));
            float beginAngle = -160f * Flip.ToDirectionInt();
            float endAngle = -120f * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);
        }
        public void UpdateReadyFinalSwingSwinging()
        {
            Helper.UpdateAniState(0);
            float heldScale = Owner.HeldItem.scale;
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float beginAngle = -120f * Flip.ToDirectionInt();
            float endAngle = -360f * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            if (easedProgress < .02f)
                TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);
            //TargetRotation = TargetRotation.AngleTowards((Vector2.UnitX * Owner.direction).ToRotation(), .01f);
            else
            {
                //下面基本上是粒子生成了。
                float slashTrailRotation = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tFormSlash = Matrix.CreateRotationZ(slashTrailRotation) * Matrix.CreateScale(Width, Height, 1f);
                Vector2 slashTargetPos = Vector2.Transform(Vector2.UnitX, tFormSlash) * 1f * SwingScale;
                Vector2 slashPosFinal = slashTargetPos.RotatedBy(TargetRotation) * 300;
                OldAimPos.Add(slashPosFinal);

            }
            if (Projectile.IsMe() && Main.rand.NextBool(4))
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 180 * SwingScale, Main.rand.NextFloat(0.71f, 1f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 40, 1, 0.08f, .3f);
            }
            for (int i = 1; i <= 2; i++)
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 240 * SwingScale, Main.rand.NextFloat(.40f, 1f));
                if (i == 2)
                    pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 200 * SwingScale, Main.rand.NextFloat(.20f, .98f));
                float scale = .64f * Main.rand.NextFloat(0.8f, 1.3f);

                Vector2 dir = (pos - Projectile.Center).SafeNormalize(Vector2.UnitX);
                Vector2 vel = Owner.velocity * Main.rand.NextFloat(0.1f, 1.5f) + dir * Main.rand.NextFloat(0.1f, 44f);
                ECSParticle.SnowCloud(pos, vel * .05f, RandLerpColor(Color.Lerp(Color.SkyBlue, Color.WhiteSmoke, 0.5f), Color.RoyalBlue), 20, RandRotTwoPi, .150f + 0.050f * i, scale * (0.40f + i * 0.2f));
            }
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 240 * SwingScale, Main.rand.NextFloat(.01f, 1.08f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = Owner.velocity * 0.95f + dir.RotatedBy((PiOver2 + ToRadians(10)) * Owner.direction * (Flip.ToDirectionInt())) * Main.rand.NextFloat(12f, 20.5f);
                ECSParticle.HRShinyOrb(pos, vel, RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 40, 1f, .1f * Projectile.scale * Main.rand.NextFloat(.8f, 1.1f), glowMult: .51f);
            }


        }

        #endregion
        #region 普通挥舞
        public void UpdateAnimation()
        {
            if (StopTiming > 0)
            {
                StopTiming--;
                return;
            }
            if (!FirstTimeSpawn)
            {
                UpdateSlashAnimation();
                FirstTimeSpawn = Helper.IsDone[2];
                return;
            }
            if (!Helper.IsDone[0])
                UpdateBeginAnimation();
            else if (!Helper.IsDone[1])
                UpdateEndAnimation();
            else
            {
                _vertexCache.Clear();
                Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, Type, Projectile.damage, Projectile.knockBack, Projectile.owner);
                p.timeLeft = Projectile.timeLeft;
                ((EndlessWarHeavySmasher)p.ModProjectile).Flip = !Flip;
                ((EndlessWarHeavySmasher)p.ModProjectile).FirstTimeSpawn = true;
                ((EndlessWarHeavySmasher)p.ModProjectile).SpawnProgress = 1;
                ((EndlessWarHeavySmasher)p.ModProjectile).SwingTime = SwingTime;
                Projectile.Kill();
            }
        }
        public void UpdateSlashAnimation()
        {
            Helper.UpdateAniState(2, 5 * Projectile.MaxUpdates);
            float heldScale = Owner.HeldItem.scale;
            float easedProgress = EaseInOutSin(Helper.GetAniProgress(2));
            float beginAngle = -155f * Flip.ToDirectionInt();
            float endAngle = -165f * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;
            SpawnProgress = Helper.GetAniProgress(2);
            TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .01f);
        }
        private void UpdateEndAnimation()
        {
            if (OldAimPos.Count > 0 && Projectile.numUpdates % 2 == 0)
                OldAimPos.RemoveAt(0);
            SlashOpacity *= .98f;

            float heldScale = Owner.HeldItem.scale;
            Helper.UpdateAniState(1);
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(1));
            float beginAngle = 145f * Flip.ToDirectionInt();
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
            Helper.UpdateAniState(0);
            float easedProgress = EaseInOutQuad(Helper.GetAniProgress(0));
            float beginAngle = -160f * Flip.ToDirectionInt();
            float endAngle = 145f * Flip.ToDirectionInt();
            float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
            Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(Width, Height, 1);
            Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * SwingScale * heldScale;
            Projectile.scale = tarPos.Length();
            Projectile.rotation = tarPos.ToRotation() + TargetRotation;

            if (easedProgress < .01f)
                TargetRotation = TargetRotation.AngleTowards(Owner.GetToMouseVector2(Projectile.Center).ToRotation(), .5f);
            else
            {
                //下面基本上是粒子生成了。
                beginAngle = -165f * Flip.ToDirectionInt();
                endAngle = 155f * Flip.ToDirectionInt();

                float slashTrailRotation = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tFormSlash = Matrix.CreateRotationZ(slashTrailRotation) * Matrix.CreateScale(Width, Height, 1f);
                Vector2 slashTargetPos = Vector2.Transform(Vector2.UnitX, tFormSlash) * 1f * SwingScale;
                Vector2 slashPosFinal = slashTargetPos.RotatedBy(TargetRotation) * 300;
                OldAimPos.Add(slashPosFinal);

            }
            if (Projectile.IsMe() && Main.rand.NextBool(4))
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 180 * SwingScale, Main.rand.NextFloat(0.71f, 1f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 40, 1, 0.08f, .3f);
            }
            for (int i = 1; i <= 2; i++)
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 240 * SwingScale, Main.rand.NextFloat(.40f, 1f));
                if (i == 2)
                    pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 200 * SwingScale, Main.rand.NextFloat(.20f, .98f));
                float scale = .64f * Main.rand.NextFloat(0.8f, 1.3f);

                Vector2 dir = (pos - Projectile.Center).SafeNormalize(Vector2.UnitX);
                Vector2 vel = Owner.velocity * Main.rand.NextFloat(0.1f, 1.5f) + dir * Main.rand.NextFloat(0.1f, 44f);
                ECSParticle.SnowCloud(pos, vel * .05f, RandLerpColor(Color.Lerp(Color.SkyBlue, Color.WhiteSmoke, 0.5f), Color.RoyalBlue), 20, RandRotTwoPi, .150f + 0.050f * i, scale * (0.40f + i * 0.2f));
            }
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 240 * SwingScale, Main.rand.NextFloat(.01f, 1.08f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = Owner.velocity * 0.95f + dir.RotatedBy((PiOver2 + ToRadians(10)) * Owner.direction * (Flip.ToDirectionInt())) * Main.rand.NextFloat(12f, 20.5f);
                ECSParticle.HRShinyOrb(pos, vel, RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 40, 1f, .1f * Projectile.scale * Main.rand.NextFloat(.8f, 1.1f), glowMult: .51f);
            }
        }
        #endregion
        public override bool? CanDamage()
        {
            return true;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            if (easedProgress < 0.01f || Helper.IsDone[0])
                return false;
            float _ = float.NaN;
            Vector2 beamBeginPos = Owner.Center;
            Vector2 beamEndPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.scale * 300;
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 60f, ref _);
            return c;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            float damage = Lerp(2f, 8f, SwingTime / 9f);
            if (SwingTime == 10)
                damage = 10;
            modifiers.SetCrit();
            modifiers.SourceDamage *= damage;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ScarletSound(LostbeltSoundAssets.Lightning_Strike, target.Center, .6f, pitch: .6f);
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<EndlessWarThunder>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

            Vector2 dir = (target.Center - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
            Vector2 vel2 = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);

            for (int i = 0; i < 16; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePosEdge(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 7f);
                ECSParticle.LightntingGlow(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(20, 30), 1f, Main.rand.NextFloat(.75f, 1.1f) * .55f, 2);
            }
            for (int i = 0; i < 36; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                ECSParticle.SmokeParticle(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(35, 55), RandRotTwoPi, .45f, 0.30f * Main.rand.NextFloat(.7f, 1.1f), true, BlendState.Additive);
            }
            for (int i = 0; i < 14; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                ECSParticle.SnowCloud(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(35, 55), RandRotTwoPi, .41f, 0.09f * Main.rand.NextFloat(.7f, 1.1f), BlendState.Additive);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePosEdge(20);
                new TurbulenceGlowOrb(pos, 6.4f, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), 60, 0.23f * Main.rand.NextFloat(.7f, .9f), RandRotTwoPi).Spawn();
            }
            for (int i = 0; i < 24; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(20);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 11.8f);
                ECSParticle.ShinyCrossStarECS(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), 35, .585f, 0.45f * Main.rand.NextFloat(.75f, 1f), 0.2f);
            }
            new CrossGlow(target.Center, Color.LightSkyBlue, 30, .81f, 0.48f, false).Spawn();

            if (Projectile.numHits < 1)
            {
                StopTiming = 6 * Projectile.MaxUpdates;
                SwingTime++;
                float ratios = Clamp(SwingTime / 11f, 0, 1);
                float piOne = Lerp(.5f, .9f, ratios);
                float piTwo = Lerp(.05f, .59f, ratios);
                ScarletSound(LostbeltSoundAssets.Smash_Ground, target.Center, 1f, pitch: piOne, pitchVariance: .1f);
                if (ShouldSetDisappear)
                {
                    ScarletSound(LostbeltSoundAssets.Smash_GroundHeavy, target.Center, 1, pitch: .1f, pitchVariance: .1f);
                    ScarletSound(LostbeltSoundAssets.Misc_SwordHit, target.Center, 1, pitch: .1f, pitchVariance: .1f);
                    short HigherDust = DustID.BlueFlare;
                    short BottemDust = DustID.FrostHydra;

                    Vector2 scale = new Vector2(80, 30);
                    Vector2 spawnCenter = target.Center;
                    for (int i = 0; i < 65; i++)
                    {
                        float rnd = Main.rand.NextFloat(-1, 1);
                        Dust side = Dust.NewDustPerfect(spawnCenter, Main.rand.NextBool() ? HigherDust : BottemDust);
                        side.noGravity = true;
                        side.position.X += rnd * 5 * scale.X;
                        side.velocity = new Vector2(rnd * 15, -Main.rand.NextFloat(3));
                        side.scale *= 2f;
                    }
                    for (int i = 0; i < 130; i++)
                    {
                        float rnd = Main.rand.NextFloat(-1, 1);
                        Dust side = Dust.NewDustPerfect(spawnCenter, Main.rand.NextBool() ? HigherDust : BottemDust);
                        side.noGravity = true;
                        side.position.X += rnd * 3 * scale.X;
                        side.velocity = new Vector2(rnd * 15, -Main.rand.NextFloat(2));
                        side.scale *= 2f;
                    }
                    for (int i = 0; i < 360; i++)
                    {
                        float height = Main.rand.NextFloat();
                        Dust flame = Dust.NewDustPerfect(spawnCenter, Main.rand.NextFloat() >= height ? HigherDust : BottemDust);
                        flame.noGravity = true;
                        flame.position += new Vector2(Main.rand.NextFloat(height - 1, 1 - height) * 2 * scale.X, -height * 10 * scale.Y);
                        flame.velocity.Y -= 10f;
                        if (Main.rand.NextBool(4))
                        {
                            flame.position.X -= 12;
                            flame.velocity.X += 0.02f;
                            flame.scale *= 2f;
                        }
                        else
                            flame.velocity.Y -= Main.rand.NextFloat(5f, 12f);
                    }
                    for (int i = 0; i < 260; i++)
                    {
                        float height = Main.rand.NextFloat();
                        Dust flame = Dust.NewDustPerfect(spawnCenter, Main.rand.NextFloat() >= height ? HigherDust : BottemDust);
                        flame.noGravity = true;
                        flame.position += new Vector2(Main.rand.NextFloat(height - 1, 1 - height) * 1 * scale.X, -height * 10 * scale.Y);
                        flame.velocity.Y -= 10f;
                        if (Main.rand.NextBool(4))
                        {
                            flame.position.X -= 12;
                            flame.velocity.X += 0.02f;
                            flame.scale *= 2f;
                        }
                        else
                            flame.velocity.Y -= Main.rand.NextFloat(5f, 12f);
                    }


                }
                else
                {
                    ScarletSound(LostbeltSoundAssets.Smash_GroundHeavy, target.Center, 1f, pitch: piTwo, pitchVariance: .1f);
                }
                float power = Lerp(15f, 25f, ratios);
                float dark = Lerp(.4f, .9f, ratios);
                ScreenShakeSystem.AddScreenShakes(Projectile.Center, power, (int)power, vel2.ToRotation(), RandRotTwoPi, false, 1000, EaseOutCubic);
                ScreenDarknessSystem.AddScreenDarkness(dark, 10, 30, 10, Owner);
            }
        }
        public void DrawSlashTrail()
        {
            if (!FirstTimeSpawn)
                return;
            float pro = 1;
            SB.EnterShaderArea(BlendState.Additive);
            Texture2D texture = LostbeltModAssets.Texture_StandardGradient.Value;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.31f, .3f, .6f, .15f), Vector2.Zero, Vector2.One);
            DrawSlash(texture, Color.Lerp(Color.DarkBlue, Color.RoyalBlue, .36f) * 0.90f * pro, 0.95f);
            DrawSlash(texture, Color.RoyalBlue * 0.7f * pro, 0.93f);
            DrawSlash(texture, Color.CornflowerBlue * 0.50f * pro, 0.90f);
            DrawSlash(texture, Color.SkyBlue * 0.30f * pro, 0.86f);


            texture = LostbeltModAssets.Noise_FireBurnt.Value;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.21f, .3f, .1f, .10f), new Vector2(-Main.GlobalTimeWrappedHourly * 1.395f, 0), new Vector2(2, 2), Color.CornflowerBlue);
            DrawSlash(texture, Color.RoyalBlue * 0.85f * pro, 0.95f);
            DrawSlash(texture, Color.CornflowerBlue * 0.6f * pro, 0.9f);
            DrawSlash(texture, Color.CadetBlue * 0.50f * pro, 0.86f);
            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .2f, 0f, 0), Vector2.Zero, Vector2.One);
            texture = LostbeltModAssets.Texture_SwordSlash.Value;
            DrawSlash(texture, Color.Lerp(Color.RoyalBlue, Color.White, 0.560f) * 0.675f * pro, 0.85f, 1f);
            DrawSlash(texture, Color.Lerp(Color.SkyBlue, Color.White, 0.290f) * 0.675f * pro, 0.95f, 1f);

            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .3f, .2f, .2f), new Vector2(-Main.GlobalTimeWrappedHourly * 1.395f, 0), new Vector2(1, 2), Color.RoyalBlue);
            Texture2D texture2 = LostbeltModAssets.Noise_Misc.Value;
            DrawSlash(texture2, Color.RoyalBlue * pro, 0.95f);
            texture2 = LostbeltModAssets.Noise_WaterSwirl.Value;
            DrawSlash(texture2, Color.LightSkyBlue * pro, 0.90f);
            texture2 = LostbeltModAssets.Noise_Aura.Value;
            DrawSlash(texture2, Color.SkyBlue * pro, 0.86f);
            SB.EndShaderArea();
        }
        public Vector2 HammerTargetOffset => Projectile.rotation.ToRotationVector2() * 120f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            DrawSlashTrail();
            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 _, out float drawRotation, out Vector2 _, out SpriteEffects flipSprite);
            Vector2 drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2) - Main.screenPosition;
            drawPosition += HammerTargetOffset * Lerp(.5f, 1f, EaseOutBack(SpawnProgress));

            DrawBaseHammer(drawPosition, tex, drawRotation, flipSprite, out Vector2 posOffset);
            drawPosition += posOffset;
            SB.EnterShaderArea();
            DrawFakeGlowingHand(drawPosition);

            DrawBeam(SB, drawPosition, Color.RoyalBlue, .125f);
            DrawBeam(SB, drawPosition, Color.LightSkyBlue * .5f, .10f);
            DrawBeam(SB, drawPosition, Color.White * .5f, .085f);
            SB.EndShaderArea();
            return false;
        }
        public void DrawBaseHammer(Vector2 drawPosition, Texture2D tex, float drawRotation, SpriteEffects flipSprite, out Vector2 posOffset)
        {
            float pro = 1;
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float endPro;
            pro = 0;
            if (!Helper.IsDone[0])
                pro = easedProgress;
            else if (!Helper.IsDone[1])
            {
                endPro = EaseInCubic(Helper.GetAniProgress(1));
                pro = 1 - Utils.GetLerpValue(0, 1, endPro, true);
            }
            if (!FirstTimeSpawn || Projectile.timeLeft == 2)
                pro = EaseInCubic(SpawnProgress);

            Color c = Color.White * SpawnProgress;
            float offset = 20;
            Vector2 ori = Projectile.spriteDirection == -1 ? new Vector2(tex.Width, tex.Height) - new Vector2(offset) : new Vector2(offset, tex.Height - offset);
            posOffset = Vector2.Zero;
            if (StopTiming > 0)
            {
                Vector2 rand = Main.rand.NextVector2Circular(1f, 1f);
                drawPosition += rand;
                posOffset = rand;
            }
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale * 1.34f * Lerp(.5f, 1f, EaseInCubic(SpawnProgress)), flipSprite, 0);
            for (int i = 0; i < 3; i++)
                SB.Draw(tex, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 3.5f, null, Color.SkyBlue.ToAddColor(30) * pro * .4f, drawRotation, ori, Projectile.scale * 1.34f * Lerp(.5f, 1f, EaseInCubic(SpawnProgress)), flipSprite, 0);

        }
        public void DrawFakeGlowingHand(Vector2 drawPosition)
        {
            Texture2D glow = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            Vector2 pos = drawPosition;
            pos += Projectile.rotation.ToRotationVector2() * 30 * Lerp(.5f, 1f, SpawnProgress);
            float rot = PiOver2 + Projectile.rotation;
            Vector2 ringScale = .68f * Projectile.scale * new Vector2(SpawnProgress, 1);
            SB.FastDraw(glow, pos, Color.LightBlue * .65f, rot, glow.Size() / 2f, ringScale * .35f, 0);
            SB.FastDraw(glow, pos, Color.LightBlue * .65f, rot + PiOver2, glow.Size() / 2f, ringScale * .96f * .35f, 0);
            SB.EnterShaderArea();
            Effect shader = LostbeltShaderAssets.UCAPolarDistortShaderColor;
            shader.Parameters["uWidthMult"].SetValue(1f);
            shader.Parameters["uRingMult"].SetValue(3.2f);
            shader.Parameters["uYTime"].SetValue(Main.GlobalTimeWrappedHourly * .8f);
            shader.CurrentTechnique.Passes[0].Apply();
            GD.Textures[1] = LostbeltModAssets.Particle_FusableBall.Value;
            Vector2 Scale = .25f * 1 * new Vector2(.15f * EaseInCubic(SpawnProgress), 1.15f * EaseOutCubic(SpawnProgress));
            Texture2D texture = LostbeltModAssets.Noise_MiscNoise.Value;
            Vector2 orig = texture.Size() / 2;
            SB.Draw(texture, pos, null, Color.LightSkyBlue * EaseOutCubic(SpawnProgress), Projectile.rotation, orig, Scale, SpriteEffects.None, 0);
            texture = LostbeltModAssets.Noise_Distortion.Value;
            orig = texture.Size() / 2;
            Scale *= 0.85f;
            SB.Draw(texture, pos, null, Color.White * EaseOutCubic(SpawnProgress), Projectile.rotation, orig, Scale, SpriteEffects.None, 0);
            SB.EnterShaderArea();
        }
        public void DrawBeam(SpriteBatch sb, Vector2 drawPos, Color color, float height)
        {
            Vector2 armPos1 = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2);
            Vector2 armPos = armPos1 + Projectile.rotation.ToRotationVector2() * 100f * SpawnProgress;
            drawPos += Projectile.rotation.ToRotationVector2() * 100 * SpawnProgress;
            float LaserLength = ((drawPos + Main.screenPosition) - armPos).Length();
            Asset<Texture2D> value = LostbeltModAssets.Trail_MegaBeam.Texture;
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(value.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(120, value.Height()));
            shader.Parameters["uTime"].SetValue(Main.GlobalTimeWrappedHourly * -70);
            shader.Parameters["uColor"].SetValue(color.ToVector4() * Projectile.Opacity);
            shader.Parameters["uFadeoutLength"].SetValue(0.72f);
            shader.Parameters["uFadeinLength"].SetValue(0.52f);
            shader.CurrentTechnique.Passes[0].Apply();
            Vector2 orig = new(0, value.Height() / 2);
            float xScale = LaserLength / value.Width();
            sb.Draw(value.Value, armPos - Main.screenPosition, null, color, Projectile.rotation, orig, new Vector2(xScale * Clamp(Projectile.scale, 0.02f, 1f), height * 1f * SpawnProgress), 0, 0);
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
