using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Items.Weapons.Executor.Thrown;
using System;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarMinion : LostbeltProjs
    {
        public bool ReadyToSwitchDifferentMode = false;
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override string Texture => GetInstance<EndlessWarProj>().Texture;
        public float OverallProgress = 0;
        public NPC CurTarget = null;
        public Vector2 SkySpawnPos = Vector2.UnitY;
        public bool JustPressRight = false;
        public enum State
        {
            Idle,
            Attack,
            Strike,
            Return
        }
        public State AttackState
        {
            get => (State)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(8);
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.MaxUpdates = 4;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.noEnchantmentVisuals = true;
            Projectile.SetupImmnuity(32);
            Projectile.penetrate = -1;
        }
        public bool IsHoldingEndlessWar => Owner.IsHolding<EndlessWar>() && !Owner.CCed && !Owner.dead;
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public bool CheckExecutionStrike()
        {
            if (Owner.GetExecutionSrike() && !Projectile.Lostbelt().ExecutionStrike)
            {
                Projectile.Lostbelt().ExecutionStrike = true;
                Owner.RemoveExecutionProgress(ItemType<EndlessWar>());
                return true;
            }
            return false;
        }
        public override void ProjAI()
        {
            UpdateProjectileStatement();
            NPC tar = Owner.MountedCenter.FindClosestTarget(1200, false, true);
            if (tar.IsLegal() && OverallProgress == 1 && !ReadyToSwitchDifferentMode)
            {
                CurTarget = tar;
                AttackState = State.Attack;
            }
            else
                AttackState = State.Idle;
            if (OverallProgress == 1)
            {
                if (Owner.JustPressRightClick() && IsHoldingEndlessWar && !JustPressRight && !ReadyToSwitchDifferentMode && Projectile.CanSpawnChild())
                {
                    Projectile.velocity *= .1f;
                    ReadyToSwitchDifferentMode = true;
                    Vector2 off = Projectile.rotation.ToRotationVector2() * 25 * Projectile.scale;
                    for (int i = 0; i < 16; i++)
                    {
                        Vector2 pos = (Projectile.Center + off).ToRandCirclePosEdge(30);
                        Vector2 vel = (Projectile.Center + off).GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 7f);
                        ECSParticle.LightntingGlow(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), Main.rand.Next(20, 30), 1f, Main.rand.NextFloat(.75f, 1.1f) * .55f, 2);
                    }
                    for (int i = 0; i < 36; i++)
                    {
                        Vector2 pos = (Projectile.Center + off).ToRandCirclePos(30);
                        Vector2 vel = (Projectile.Center + off).GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                        ECSParticle.SmokeParticle(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), Main.rand.Next(35, 55), RandRotTwoPi, .45f, 0.30f * Main.rand.NextFloat(.7f, 1.1f), true, BlendState.Additive);
                    }
                    for (int i = 0; i < 14; i++)
                    {
                        Vector2 pos = (Projectile.Center + off).ToRandCirclePos(30);
                        Vector2 vel = (Projectile.Center + off).GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                        ECSParticle.SnowCloud(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), Main.rand.Next(35, 55), RandRotTwoPi, .41f, 0.09f * Main.rand.NextFloat(.7f, 1.1f), BlendState.Additive);
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        Vector2 pos = Projectile.Center.ToRandCirclePosEdge(20) + off;
                        new TurbulenceGlowOrb(pos, 6.4f, RandLerpColor(Color.Violet, Color.SkyBlue), 60, 0.23f * Main.rand.NextFloat(.7f, .9f), RandRotTwoPi).Spawn();
                    }
                    for (int i = 0; i < 24; i++)
                    {
                        Vector2 pos = Projectile.Center.ToRandCirclePos(20) + off;
                        Vector2 vel = Projectile.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 11.8f);
                        ECSParticle.ShinyCrossStarECS(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), 35, .585f, 0.45f * Main.rand.NextFloat(.75f, 1f), 0.2f);
                    }
                    new CrossGlow(Projectile.Center + off, Color.DarkViolet, 30, .81f, 0.48f, false).Spawn();
                    new CrossGlow(Projectile.Center + off, Color.White, 30, .81f, 0.45f, false).Spawn();

                    ScarletSound(LostbeltSoundAssets.EndlessWar_SmashReady, Projectile.Center);
                    Vector2 spawnPos = Owner.MountedCenter - Vector2.UnitY * 1000;
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), spawnPos, Vector2.Zero, ProjectileType<EndlessWarSmasher>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    JustPressRight = true;
                }
                if (CheckExecutionStrike())
                    if (IsHoldingEndlessWar && !ReadyToSwitchDifferentMode && Projectile.Lostbelt().ExecutionStrike && Projectile.CanSpawnChild())
                    {
                        Projectile.Lostbelt().ExecutionStrike = true;
                        ReadyToSwitchDifferentMode = true;
                        Vector2 off = Projectile.rotation.ToRotationVector2() * 25 * Projectile.scale;
                        Projectile.velocity *= .1f;
                        for (int i = 0; i < 16; i++)
                        {
                            Vector2 pos = (Projectile.Center + off).ToRandCirclePosEdge(30);
                            Vector2 vel = (Projectile.Center + off).GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 7f);
                            ECSParticle.LightntingGlow(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), Main.rand.Next(20, 30), 1f, Main.rand.NextFloat(.75f, 1.1f) * .55f, 2);
                        }
                        for (int i = 0; i < 36; i++)
                        {
                            Vector2 pos = (Projectile.Center + off).ToRandCirclePos(30);
                            Vector2 vel = (Projectile.Center + off).GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                            ECSParticle.SmokeParticle(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), Main.rand.Next(35, 55), RandRotTwoPi, .45f, 0.30f * Main.rand.NextFloat(.7f, 1.1f), true, BlendState.Additive);
                        }
                        for (int i = 0; i < 14; i++)
                        {
                            Vector2 pos = (Projectile.Center + off).ToRandCirclePos(30);
                            Vector2 vel = (Projectile.Center + off).GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                            ECSParticle.SnowCloud(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), Main.rand.Next(35, 55), RandRotTwoPi, .41f, 0.09f * Main.rand.NextFloat(.7f, 1.1f), BlendState.Additive);
                        }
                        for (int i = 0; i < 8; i++)
                        {
                            Vector2 pos = Projectile.Center.ToRandCirclePosEdge(20) + off;
                            new TurbulenceGlowOrb(pos, 6.4f, RandLerpColor(Color.Violet, Color.SkyBlue), 60, 0.23f * Main.rand.NextFloat(.7f, .9f), RandRotTwoPi).Spawn();
                        }
                        for (int i = 0; i < 24; i++)
                        {
                            Vector2 pos = Projectile.Center.ToRandCirclePos(20) + off;
                            Vector2 vel = Projectile.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 11.8f);
                            ECSParticle.ShinyCrossStarECS(pos, vel, RandLerpColor(Color.Violet, Color.DarkViolet), 35, .585f, 0.45f * Main.rand.NextFloat(.75f, 1f), 0.2f);
                        }
                        new CrossGlow(Projectile.Center + off, Color.DarkViolet, 30, .81f, 0.48f, false).Spawn();
                        new CrossGlow(Projectile.Center + off, Color.White, 30, .81f, 0.45f, false).Spawn();
                        Vector2 spawnPos = Owner.MountedCenter;
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), spawnPos, Vector2.Zero, ProjectileType<EndlessWarHeavySmasher>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
            }
            switch (AttackState)
            {
                case State.Idle:
                    UpdateIdle();
                    break;
                case State.Attack:
                    UpdateAttack();
                    break;
            }
        }
        public void UpdateAttack()
        {
            if (Projectile.GetTargetSafe(out NPC target, true, 1200, true))
            {
                Projectile.rotation += .1f;
                Projectile.HomingTarget(target.Center, -1, 16f, 10);
                return;
            }
        }
        public void UpdateIdle()
        {
            if (ReadyToSwitchDifferentMode)
            {
                Projectile.velocity *= .9f;
                return;
            }
            float threshold = Projectile.MaxUpdates * 95;
            Vector2 targetPos = Owner.MountedCenter - Vector2.UnitX * Owner.direction * 80;
            Vector2 extraPos = (Vector2.UnitY * 3).RotatedBy((Main.GlobalTimeWrappedHourly * .5f) * 7f);
            targetPos += extraPos;
            Projectile.velocity = (targetPos - Projectile.Center) / 18f;
            Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, .05f);
            Projectile.rotation = Projectile.velocity.X / 6 - (PiOver2 + ToRadians((float)Math.Cos(Main.GlobalTimeWrappedHourly * 1f) * 3));
        }
        public void UpdateProjectileStatement()
        {
            if (IsHoldingEndlessWar && !ReadyToSwitchDifferentMode)
            {
                Projectile.timeLeft = 1500;
                OverallProgress = Lerp(OverallProgress, 1f, 0.2f / Projectile.MaxUpdates);
                if (OverallProgress > .99f)
                    OverallProgress = 1;
            }
            else
            {
                OverallProgress = Lerp(OverallProgress, 0, 0.23f / Projectile.MaxUpdates);
                if (OverallProgress < .02f)
                {
                    OverallProgress = 0;
                    Projectile.Kill();
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (OverallProgress != 1)
                return false;
            return base.Colliding(projHitbox, targetHitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.IsLegal() && !Owner.HasProj<EndlessWarEcho>())
            {
                Vector2 dir = RandDirTwoPi;
                int dire = Main.rand.NextBool().ToDirectionInt();
                for (int i = -1; i < 2; i += 2)
                {
                    Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, dir * i * 16f, ProjectileType<EndlessWarEcho>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    ((EndlessWarEcho)p.ModProjectile).CurTarget = target;
                    ((EndlessWarEcho)p.ModProjectile).StrikeDirection = dire;
                }
            }
            ScarletSound(SoundID.Item88, Projectile.Center, .7f, 1, 0, .1f);
            for (int i = 0; i < 3; i++)
            {
                Vector2 spawnThunderPos = Projectile.Center.ToRandCirclePos(1200, 10);
            }

            for (int i = 0; i < 15; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(30);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(4.2f, 11.8f);
                ECSParticle.SmokeParticle(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), Main.rand.Next(35, 55), RandRotTwoPi, .45f, 0.30f * Main.rand.NextFloat(.7f, 1.1f), true, BlendState.Additive);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePosEdge(20);
                new TurbulenceGlowOrb(pos, 6.4f, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), 60, 0.23f * Main.rand.NextFloat(.7f, .9f), RandRotTwoPi).Spawn();
            }
            for (int i = 0; i < 16; i++)
            {
                Vector2 pos = target.Center.ToRandCirclePos(20);
                Vector2 vel = target.Center.GetNormalVector2(pos) * Main.rand.NextFloat(1.2f, 11.8f);
                ECSParticle.ShinyCrossStarECS(pos, vel, RandLerpColor(Color.LightSkyBlue, Color.SkyBlue), 35, .585f, 0.45f * Main.rand.NextFloat(.75f, 1f), 0.2f);
            }
            new CrossGlow(target.Center, Color.LightSkyBlue, 25, .81f, 0.48f, false).Spawn();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (OverallProgress < 1 && !JustPressRight)
            {
                LostbeltMethods.ApplyMeltShader(Projectile.GetTexture(), Color.SkyBlue, 1 - OverallProgress, .001f);
                DrawHammer();
                SB.EndShaderArea();
            }
            else
                DrawHammer();
            return false;
        }
        public void DrawHammer()
        {
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 drawPos, out Vector2 ori);
            float rotFix = Projectile.spriteDirection > 0 ? PiOver4 : PiOver4 + Pi;
            SpriteEffects flipSprite = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + rotFix;
                Color c = Color.Lerp(Color.SkyBlue, Color.DarkSeaGreen, progress);
                float scale = (1f - (progress * 0.45f)) * Projectile.scale;
                float opac = Lerp(1f, 0f, progress) * OverallProgress;
                SB.FastDraw(projTex, oldPos + Main.rand.NextVector2Circular(3, 3), c.ToAddColor() * .75f * opac * opac, oldRot, ori, scale * 1.1f, flipSprite);
                Color c2 = Color.Lerp(Color.CornflowerBlue, Color.DarkSeaGreen, progress);
                SB.FastDraw(projTex, oldPos, c2.ToAddColor(150) * .9f * opac * opac, oldRot, ori, scale, flipSprite);
            }
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(projTex, drawPos + Main.rand.NextVector2Circular(3, 3), Color.LightSkyBlue.ToAddColor() * .5f * OverallProgress, Projectile.rotation + rotFix, ori, Projectile.scale * 1.05f, flipSprite);
            }
            SB.FastDraw(projTex, drawPos, Color.White * OverallProgress, Projectile.rotation + rotFix, ori, Projectile.scale, flipSprite);

        }
    }
}
