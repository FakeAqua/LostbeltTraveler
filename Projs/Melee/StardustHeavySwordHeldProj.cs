using LostbeltTraveler.Cooldowns;
using LostbeltTraveler.Core;
using LostbeltTraveler.Core.Cooldowns;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    public class StardustHeavySwordHeldProj : LostbeltHeldProj
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => GetInstance<StardustGreatsword>().Texture;
        public float Width = 1.15f;
        public float Height = 1.05f;
        public float TargetRotation = 0;
        public float SlashProgress => (Helper.GetAniProgress(2));
        public bool Flip = false;
        public float StopTiming = 0;
        public float ArmRotation = 0;
        public float SwingScale = 1;
        public int SwingTime = 0;
        public float SlashOpacity = 1;
        public AnimationStruct Helper = new(3);
        public List<Vector2> OldAimPos = [];
        public int ShootDust = 0;
        public int ShootTimer = 0;
        public Vector2 DustPos = Vector2.Zero;
        public Vector2 OldDustPos = Vector2.Zero;
        public override int ExtraUpdates => 5;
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
        }
        public override void OnFirstFrame()
        {
            ScarletSound(LostbeltSoundAssets.SodomsDisaster_Toss, Projectile.Center, .7f, 1, 0.4f, 0.1f);
            Helper.MaxProgress[0] = (int)(AttackSpeed * .45f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * .6f);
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
            if (!Owner.dead && !Owner.CCed && Owner.IsHolding(ItemType<StardustGreatsword>()))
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
            float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float beginAngle = -160f * Flip.ToDirectionInt();
            float endAngle = 145f * Flip.ToDirectionInt();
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
                if (Projectile.CanSpawnChild())
                {
                    int maxTime = Owner.HasCooldown<StardustBlessingCooldown>() ? 6 : 4;
                    int dustTime = Owner.HasCooldown<StardustBlessingCooldown>() ? 2 * Projectile.MaxUpdates : 3 * Projectile.MaxUpdates;
                    if (ShootTimer == 0 && ShootDust < maxTime)
                    {

                        Vector2 p = Owner.Center + Projectile.rotation.ToRotationVector2() * 170 + RandDirTwoPi * Main.rand.Next(10, 30);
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
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), p, laserVel,
                            ProjectileType<StardustHeavySwordStardust>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        ShootTimer = dustTime;
                        ShootDust++;
                    }
                    if (ShootTimer > 0)
                    {
                        ShootTimer--;
                    }
                }

                //下面基本上是粒子生成了。
                beginAngle = -165f * Flip.ToDirectionInt();
                endAngle = 155f * Flip.ToDirectionInt();

                float slashTrailRotation = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tFormSlash = Matrix.CreateRotationZ(slashTrailRotation) * Matrix.CreateScale(Width, Height, 1f);
                Vector2 slashTargetPos = Vector2.Transform(Vector2.UnitX, tFormSlash) * 1f * SwingScale;
                Vector2 slashPosFinal = slashTargetPos.RotatedBy(TargetRotation) * 200;
                OldAimPos.Add(slashPosFinal);

            }
            if (Projectile.IsMe() && Main.rand.NextBool(4))
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 180, Main.rand.NextFloat(0.71f, 1f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 40, 1, 0.08f, .3f);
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
            Vector2 beamEndPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * Projectile.scale * 190;
            bool c = Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), beamBeginPos, beamEndPos, 14f, ref _);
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

            if (Projectile.numHits < 1)
            {
                Owner.AddCooldown(ScarletContent.CooldownType<StardustBlessingCooldown>(), GetSeconds(3));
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
            float pro = 1;

            SB.EnterShaderArea(BlendState.Additive);
            Texture2D texture = LostbeltModAssets.Texture_StandardGradient.Value;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.31f, .3f, .6f, .15f), Vector2.Zero, Vector2.One);
            DrawSlash(texture, Color.Lerp(Color.DarkBlue, Color.RoyalBlue, .36f) * 0.90f * pro, 0.9f);
            DrawSlash(texture, Color.RoyalBlue * 0.7f * pro, 0.8f);
            DrawSlash(texture, Color.CornflowerBlue * 0.50f * pro, 0.60f);
            DrawSlash(texture, Color.SkyBlue * 0.30f * pro, 0.50f);


            texture = LostbeltModAssets.Noise_FireBurnt.Value;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.21f, .3f, .1f, .10f), new Vector2(-Main.GlobalTimeWrappedHourly * 1.395f, 0), new Vector2(2, 2), Color.CornflowerBlue);
            DrawSlash(texture, Color.RoyalBlue * 0.85f * pro, 0.95f);
            DrawSlash(texture, Color.CornflowerBlue * 0.6f * pro, 0.7f);
            DrawSlash(texture, Color.CadetBlue * 0.50f * pro, 0.60f);
            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .2f, 0f, 0), Vector2.Zero, Vector2.One);
            texture = LostbeltModAssets.Texture_SwordSlash.Value;
            DrawSlash(texture, Color.Lerp(Color.RoyalBlue, Color.White, 0.760f) * 0.75f * pro, 0.85f, 1f);
            DrawSlash(texture, Color.Lerp(Color.SkyBlue, Color.White, 0.790f) * 0.75f * pro, 0.90f, 1f);

            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .3f, .2f, .2f), new Vector2(-Main.GlobalTimeWrappedHourly * 1.395f, 0), new Vector2(1, 2), Color.RoyalBlue);
            Texture2D texture2 = LostbeltModAssets.Noise_Misc.Value;
            DrawSlash(texture2, Color.RoyalBlue * pro, 0.85f);
            texture2 = LostbeltModAssets.Noise_WaterSwirl.Value;
            DrawSlash(texture2, Color.DodgerBlue * pro, 0.70f);
            texture2 = LostbeltModAssets.Noise_Aura.Value;
            DrawSlash(texture2, Color.SkyBlue * pro, 0.5f);
            SB.EndShaderArea();
            SB.EndShaderArea();

            Projectile.GetProjDrawInfo_Melee(out Texture2D tex, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation - PiOver2) - Main.screenPosition;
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

            Color c = Color.White;
            float offset = (20);
            Vector2 ori = Projectile.spriteDirection == -1 ? new Vector2(tex.Width, tex.Height) - new Vector2(offset) : new Vector2(offset, tex.Height - offset);
            if (StopTiming > 0)
                drawPosition += Main.rand.NextVector2Circular(1f, 1f);
            Texture2D shinyOrb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 shinyOrbSize = new Vector2(1f, 1f) * Projectile.scale * .5f;
            SB.FastDraw(shinyOrb, drawPosition + Projectile.rotation.ToRotationVector2() * 50f, Color.LimeGreen.ToAddColor() * 1f * pro, Projectile.rotation + PiOver2, shinyOrb.Size() / 2f, Projectile.scale * shinyOrbSize);
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale, flipSprite, 0);
            for (int i = 0; i < 3; i++)
                SB.Draw(tex, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 3.5f, null, Color.Violet.ToAddColor(30) * pro * .4f, drawRotation, ori, Projectile.scale, flipSprite, 0);
            SB.EndShaderArea();
            SB.EndShaderArea();

            return false;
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
