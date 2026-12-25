using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Executor.Thrown;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarSmasher : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public AnimationStruct Helper = new AnimationStruct(3);
        public int AttackSpeed => Owner.ApplyWeaponAttackSpeed(Owner.HeldItem, Owner.HeldItem.useTime * Projectile.MaxUpdates, 5 * Projectile.MaxUpdates);
        public bool IsPressRightClick = false;
        public ref float Timer => ref Projectile.ai[0];
        public ref float ShootTimer => ref Projectile.ai[1];
        public int ShootLaserTime = 0;
        public float OverallProgress = 0;
        public Vector2 OldDustPos = Vector2.Zero;
        public float LaserRotation = 0;
        public bool IsHoldingEndlessWar => Owner.IsHolding<EndlessWar>() && !Owner.CCed && !Owner.dead;
        public bool SoulStreamMode = false;
        public int ReleasingSoulStreamTime = 0;
        public float BallScale = 1f;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(8);
        }
        public override void ExSD()
        {
            Projectile.SetUpHeldProj(2);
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
            if (!SoulStreamMode && CheckExecutionStrike())
            {
                Timer = 0;
                ScarletSound(LostbeltSoundAssets.EndlessWar_SoulStreamCharge, Projectile.Center, .9f);
                SoulStreamMode = true;
            }
            if (SoulStreamMode)
            {
                DoSoulStreamMode();
                return;
            }
            OverallProgress++;
            if (Owner.JustPressRightClick() && IsHoldingEndlessWar && OverallProgress > 30 && !IsPressRightClick)
            {
                IsPressRightClick = true;
                OverallProgress = 30;
                ScarletSound(LostbeltSoundAssets.EndlessWar_SmashSwing, Projectile.Center);
                Vector2 spawnPos = Owner.MountedCenter - Vector2.UnitY * 100;
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), spawnPos, Vector2.Zero, ProjectileType<EndlessWarMinion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            DrawGemTrail();
            UpdateHoldoutPosition();
            UpdateAttack();
        }
        public void DoSoulStreamMode()
        {
            Projectile.timeLeft = 2;
            int dir = ((Owner.LocalMouseWorld().X - Owner.MountedCenter.X) > 0).ToDirectionInt();
            Vector2 targetPos = Owner.MountedCenter - Vector2.UnitY * 20 + dir * Vector2.UnitX * 30;
            Vector2 extraPos = (Vector2.UnitY * 3).RotatedBy((Main.GlobalTimeWrappedHourly * .5f) * 7f);
            targetPos += extraPos;
            Projectile.velocity = (targetPos - Projectile.Center) / 18f;
            Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, .05f);
            Projectile.rotation = Utils.AngleLerp(Projectile.rotation, Projectile.Center.GetNormalVector2(Owner.LocalMouseWorld()).ToRotation(), .08f / 15f);
            Timer++;
            if (ReleasingSoulStreamTime == 0)
                BallScale = Utils.GetLerpValue(0, Projectile.MaxUpdates * 20, Timer, true);
            if (Timer > Projectile.MaxUpdates * 150 && ReleasingSoulStreamTime == 0)
            {
                Projectile soulStream = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileType<EndlessWarSoulStream>(), Projectile.damage * 6, Projectile.knockBack, Projectile.owner, ai2: Projectile.whoAmI);
                ReleasingSoulStreamTime = (soulStream.timeLeft + 50) * Projectile.MaxUpdates;
            }
            if (ReleasingSoulStreamTime > 0)
            {
                ReleasingSoulStreamTime--;
                BallScale *= .9f;
                if (ReleasingSoulStreamTime == 0)
                {
                    SoulStreamMode = false;
                    Timer = 0;
                }
                Projectile.Lostbelt().ExecutionStrike = false;
            }
        }
        public void DrawGemTrail()
        {
            if (OverallProgress < 30 || IsPressRightClick)
            {
                Vector2 spawnPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * 45;
                ECSParticle.LightntingGlow(spawnPos, Projectile.velocity * .1f, Color.Violet, 40, 1, 0.5f, 6);
                ECSParticle.ShinyCrossStarSmall(spawnPos.ToRandCirclePos(8), Projectile.velocity * .1f, Color.DarkViolet, 40, 1, 0.4f);
            }
        }

        public void UpdateAttack()
        {
            if (ShootLaserTime > 0)
            {
                ShootTimer++;
                if (ShootTimer > Projectile.MaxUpdates * 3)
                {
                    ShootTimer = 0;
                    ShootLaserTime--;
                    Vector2 p = Projectile.Center - LaserRotation.ToRotationVector2() * 200 + RandDirTwoPi * Main.rand.Next(100, 200);
                    if (OldDustPos != Vector2.Zero)
                    {
                        ScarletSound(LostbeltSoundAssets.Misc_SwordHit, p, 1f, 1, .4f);
                        for (int i = 0; i < 120; i++)
                        {
                            Vector2 spawnVector2 = Vector2.Lerp(OldDustPos, p, i / 120f);
                            new TrailGlowBall(spawnVector2, Vector2.Zero, Color.RoyalBlue, 40, .08f).Spawn();
                        }
                    }
                    OldDustPos = p;
                    Vector2 laserVel = p.GetNormalVector2(Owner.LocalMouseWorld()) * 12;
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), p, laserVel, ProjectileType<EndlessWarEssence>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
            }
            if (ShootLaserTime == 0)
            {
                OldDustPos = Vector2.Zero;
                LaserRotation = 0;
                ShootTimer = 0;
            }
            if (Owner.channel)
                Timer++;
            if (Timer > AttackSpeed)
            {
                Timer = 0;
                if (!Projectile.CanSpawnChild())
                    return;
                Vector2 spawnPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * 50f * Projectile.scale;
                Vector2 dir = (spawnPos - Main.MouseWorld).ToSafeNormalize();
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), spawnPos, dir * -16f, ProjectileType<EndlessWarBeam>(), Projectile.damage, 1f, Owner.whoAmI);
                proj.rotation = proj.velocity.ToRotation();
                LaserRotation = proj.rotation;
                ((EndlessWarBeam)proj.ModProjectile).FatherIndex = Projectile.whoAmI;
                ((EndlessWarBeam)proj.ModProjectile).FatherOffset = spawnPos - Projectile.Center;
                ScarletSound(LostbeltSoundAssets.Hammer_Shoot, Projectile.Center, .6f, 2, .5f, variantType: 2);
                ShootLaserTime = 4;
            }
        }
        public void UpdateHoldoutPosition()
        {
            if (IsHoldingEndlessWar)
            {
                if (!IsPressRightClick)
                    Projectile.timeLeft = 100;
            }
            else
            {
                Projectile.Kill();
            }
            int dir = ((Owner.LocalMouseWorld().X - Owner.MountedCenter.X) > 0).ToDirectionInt();
            Vector2 targetPos = Owner.MountedCenter - Vector2.UnitY * 105 + -dir * Vector2.UnitX * 150;
            Vector2 extraPos = (Vector2.UnitY * 3).RotatedBy((Main.GlobalTimeWrappedHourly * .5f) * 7f);
            targetPos += extraPos;
            if (IsPressRightClick)
                targetPos = Owner.MountedCenter - Vector2.UnitY * 105 + -dir * Vector2.UnitX * 150 - Vector2.UnitY * 1000;
            Projectile.velocity = (targetPos - Projectile.Center) / 18f;
            if (!IsPressRightClick)
                Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, .05f);
            Projectile.rotation = Projectile.Center.GetNormalVector2(Owner.LocalMouseWorld()).ToRotation();
        }

        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public Vector2 PostRotBalloffset => new Vector2(60, 0).RotatedBy(Projectile.rotation);
        public override bool PreDraw(ref Color lightColor)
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
                float opac = Lerp(1f, 0f, progress);
                SB.FastDraw(projTex, oldPos + Main.rand.NextVector2Circular(3, 3), c.ToAddColor() * .75f * opac * opac, oldRot, ori, scale * 1.1f, flipSprite);
                Color c2 = Color.Lerp(Color.CornflowerBlue, Color.DarkSeaGreen, progress);
                SB.FastDraw(projTex, oldPos, c2.ToAddColor(150) * .9f * opac * opac, oldRot, ori, scale, flipSprite);
            }
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(projTex, drawPos + Main.rand.NextVector2Circular(3, 3), Color.LightSkyBlue.ToAddColor() * .5f, Projectile.rotation + rotFix, ori, Projectile.scale * 1.05f, flipSprite);
            }
            SB.FastDraw(projTex, drawPos, Color.White, Projectile.rotation + rotFix, ori, Projectile.scale, flipSprite);
            if (SoulStreamMode)
            {
                float progress = Utils.GetLerpValue(0, Projectile.MaxUpdates * 20, Timer, true);
                if (ReleasingSoulStreamTime < Projectile.MaxUpdates * 240 && Timer > Projectile.MaxUpdates * 150)
                    progress = Utils.GetLerpValue(0, Projectile.MaxUpdates * 240, ReleasingSoulStreamTime, true);

                SB.EnterShaderArea();
                Effect shader = LostbeltShaderAssets.UCAPolarDistortShaderColor;
                shader.Parameters["uWidthMult"].SetValue(1f);
                shader.Parameters["uRingMult"].SetValue(4f);
                shader.Parameters["uYTime"].SetValue(-Main.GlobalTimeWrappedHourly * .8f);
                shader.CurrentTechnique.Passes[0].Apply();
                GD.Textures[1] = LostbeltModAssets.Particle_FusableBall.Value;
                float Scale = .8125f * BallScale;
                Texture2D texture = LostbeltModAssets.Noise_WaterSwirl.Value;
                Vector2 orig = texture.Size() / 2;
                SB.Draw(texture, Projectile.Center - Main.screenPosition + PostRotBalloffset, null, Color.SkyBlue, 0, orig, Scale, SpriteEffects.None, 0);
                Scale *= 0.75f;
                SB.Draw(texture, Projectile.Center - Main.screenPosition + PostRotBalloffset, null, Color.LightSkyBlue, PiOver4, orig, Scale, SpriteEffects.None, 0);

                SB.EnterShaderArea();
                Texture2D tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
                Vector2 pos = Projectile.Center - Main.screenPosition + Projectile.rotation.ToRotationVector2() * 43 * Projectile.scale;
                float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
                float ringScale = progress * .8f * Projectile.scale;
                SB.FastDraw(tex, pos, Color.LightBlue * .65f, rot, tex.Size() / 2f, ringScale, 0);
                SB.FastDraw(tex, pos, Color.LightBlue * .65f, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
                tex = LostbeltModAssets.Particle_CrossGlow.Value;
                SB.FastDraw(tex, pos, Color.RoyalBlue * .85f, 0, tex.Size() / 2f, ringScale, 0);
                SB.FastDraw(tex, pos, Color.LightBlue * .85f, 0 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
                SB.EndShaderArea();
            }
            else
            {
                float progress2 = Utils.GetLerpValue(0, 30, OverallProgress, true);
                if (progress2 == 1)
                {
                    progress2 = 1 - Utils.GetLerpValue(30, 60, OverallProgress, true);
                }
                SB.EnterShaderArea();
                Texture2D tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
                Vector2 pos = Projectile.Center - Main.screenPosition + Projectile.rotation.ToRotationVector2() * 45 * Projectile.scale;
                float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
                float ringScale = progress2 * 0.53f * Projectile.scale;
                SB.FastDraw(tex, pos, Color.DarkViolet * .95f, rot, tex.Size() / 2f, ringScale, 0);
                SB.FastDraw(tex, pos, Color.Violet * .95f, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
                tex = LostbeltModAssets.Particle_CrossGlow.Value;
                SB.FastDraw(tex, pos, Color.DarkViolet * .65f, 0, tex.Size() / 2f, ringScale, 0);
                SB.FastDraw(tex, pos, Color.Violet * .65f, 0 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
                SB.EndShaderArea();
            }
            return false;
        }
    }
}
