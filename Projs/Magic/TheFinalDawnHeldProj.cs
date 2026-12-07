using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Magic;
using System;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class TheFinalDawnHeldProj : LostbeltHeldProj
    {
        public override string Texture => GetInstance<TheFinalDawn>().Texture;
        public override int OriginalItemID => ItemType<TheFinalDawn>();
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public ref float Timer => ref Projectile.ai[0];
        public ref float GhostSummonTime => ref Projectile.ai[1];
        public ref float WindTimer => ref Projectile.localAI[0];
        public float MaxSummonTime => Projectile.MaxUpdates * 10f;
        public float OverallGhostSummonProgress => Utils.GetLerpValue(0, MaxSummonTime, GhostSummonTime, true);
        public float OverallAnimationProgress => Utils.GetLerpValue(0, AttackSpeed, Timer, true);
        public bool DawnMode = false;
        public AnimationStruct Helper = new(5);
        public float TargetRotation = 0;
        public float EndAngle = 0;

        public override void ExSD()
        {
            Projectile.SetUpHeldProj(10);
        }

        public override void OnFirstFrame()
        {
            Helper.MaxProgress[0] = (int)(AttackSpeed * .67f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * .7f);
            Helper.MaxProgress[2] = (int)(AttackSpeed * .5f);
            Helper.MaxProgress[3] = (int)(AttackSpeed * .18f);
            TargetRotation = Owner.direction > 0 ? 0 : Pi; ;
            ScarletSound(SoundID.DD2_FlameburstTowerShot, Projectile.Center);
            base.OnFirstFrame();
        }

        public override void ProjAI()
        {
            if (!Helper.IsDone[0])
            {
                Helper.UpdateAniState(0);
                float easedProgress = EaseOutCubic(Helper.GetAniProgress(0));
                float beginAngle = 0f;
                float endAngle = 125f;
                float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
                Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * 1;
                Projectile.scale = tarPos.Length();
                Projectile.rotation = tarPos.ToRotation() + TargetRotation;
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, ArmRotationSet);
            }
            else if (!Helper.IsDone[1])
            {
                if (Helper.OnAnimationBegin(1))
                {
                    ScarletSound(LostbeltSoundAssets.EndlessWar_SmashReady, Projectile.Center, 1, 1, -.4f);

                    for (int i = 0; i < 20; i++)
                        ECSParticle.TurbulenceShinyOrb(Owner.LocalMouseWorld().ToRandCirclePosEdge(18), Main.rand.NextFloat(1.2f, 2.4f) * .24f, RandLerpColor(Color.Orange, Color.OrangeRed), 120, 1, Main.rand.NextFloat(.9f, 1.15f) * .1f);
                    Vector2 drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Quarter, ArmRotationSet);
                    drawPosition.Y += Owner.gfxOffY;
                    if (Projectile.spriteDirection == -1)
                        drawPosition += new Vector2(-5, -5).RotatedBy(Projectile.rotation);
                    else
                        drawPosition += new Vector2(-5, 0).RotatedBy(Projectile.rotation);
                    drawPosition += Projectile.rotation.ToRotationVector2() * 75;
                    //ECSParticle.CrossGlow(drawPosition, Color.White, 40, 1, 1, .2f);
                    Vector2 spawnPos = drawPosition;
                    float centerGlowScale = .362f;
                    ECSParticle.CrossGlow(drawPosition, Color.DarkOrange, 45, 1, centerGlowScale);
                    ECSParticle.CrossGlow(drawPosition, Color.OrangeRed, 45, 1, centerGlowScale * .98f);
                    ECSParticle.CrossGlow(drawPosition, Color.White, 45, 1, centerGlowScale * .96f);

                    for (int i = 0; i < 6; i++)
                    {
                        Color color = RandLerpColor(Color.OrangeRed, Color.Orange);
                        new NoiseShockRing(drawPosition, Vector2.Zero, color, 45, 1f, .70f + i * 0.02f, -1, Vector2.Zero, false).Spawn();
                    }
                    for (int i = 0; i < 40; i++)
                        ECSParticle.TurbulenceShinyOrb(drawPosition.ToRandCirclePos(120), Main.rand.NextFloat(1.2f, 2.4f) * 3f, RandLerpColor(Color.Orange, Color.OrangeRed), 120, 1, Main.rand.NextFloat(.9f, 1.15f) * .1f);
                    for (int i = 0; i < 32; i++)
                    {
                        ECSParticle.SmokeParticle(drawPosition.ToRandCirclePos(6), Projectile.SafeDirByRot().ToRandVelocity(ToRadians(15f), 1.2f, 12.8f), RandLerpColor(Color.Orange, Color.OrangeRed), 45, RandRotTwoPi, 1, 0.2f, blendstate: BlendState.Additive);
                    }


                }
                Timer++;
                if (Timer > (int)(Helper.MaxProgress[1] * .9f))
                    Timer = (int)(Helper.MaxProgress[1] * .9f);
                Helper.UpdateAniState(1);
                float easedProgress = EaseOutCubic(Helper.GetAniProgress(1));
                float beginAngle = 125f;
                float endAngle = 125;
                float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
                Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * 1;
                Projectile.scale = tarPos.Length();
                Projectile.rotation = tarPos.ToRotation() + TargetRotation;
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, ArmRotationSet);
            }
            else if (!Helper.IsDone[2])
            {
                if (Helper.OnAnimationBegin(2))
                {
                    ScarletSound(LostbeltSoundAssets.Misc_AirFlowAlt, Projectile.Center, .4f, 1, -.16f);
                }

                Helper.UpdateAniState(2, 0 * Projectile.MaxUpdates);
                float easedProgress = EaseOutBack(Helper.GetAniProgress(2));
                float beginAngle = 125f;
                float endAngle = -75;
                float rot = Helper.UpdateAngle(beginAngle, endAngle, Owner.direction, easedProgress);
                Matrix tForm = Matrix.CreateRotationZ(rot) * Matrix.CreateScale(1, 1, 1);
                Vector2 tarPos = Vector2.Transform(Vector2.UnitX, tForm) * 1;
                Projectile.scale = tarPos.Length();
                Projectile.rotation = tarPos.ToRotation() + TargetRotation;
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, ArmRotationSet);
                Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, BackArmRotationSet);

            }
            else if (!Helper.IsDone[3])
            {

                if (Helper.OnAnimationBegin(3))
                {
                    if (Projectile.CanSpawnChild())
                    {
                        ScarletSound(LostbeltSoundAssets.Misc_MagicStaffFire, Projectile.Center, .25f, 1, .4f);
                        Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Owner.LocalMouseWorld(), Vector2.Zero, ProjectileType<TheFinalDawnSun>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                    {
                        float centerGlowScale = .462f;
                        Vector2 drawPosition = Owner.LocalMouseWorld();

                        ECSParticle.CrossGlow(drawPosition, Color.DarkOrange, 45, 1, centerGlowScale);
                        ECSParticle.CrossGlow(drawPosition, Color.OrangeRed, 45, 1, centerGlowScale * .98f);
                        ECSParticle.CrossGlow(drawPosition, Color.White, 45, 1, centerGlowScale * .96f);

                        for (int i = 0; i < 60; i++)
                            ECSParticle.TurbulenceShinyOrb(drawPosition.ToRandCirclePos(190), Main.rand.NextFloat(1.2f, 2.4f) * 3f, RandLerpColor(Color.Orange, Color.OrangeRed), 120, 1, Main.rand.NextFloat(.9f, 1.15f) * .1f);
                    }

                    {
                        Vector2 drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Quarter, ArmRotationSet);
                        drawPosition.Y += Owner.gfxOffY;
                        if (Projectile.spriteDirection == -1)
                            drawPosition += new Vector2(-5, -5).RotatedBy(Projectile.rotation);
                        else
                            drawPosition += new Vector2(-5, 0).RotatedBy(Projectile.rotation);
                        drawPosition += Projectile.rotation.ToRotationVector2() * 75;
                        //ECSParticle.CrossGlow(drawPosition, Color.White, 40, 1, 1, .2f);
                        Vector2 spawnPos = drawPosition;
                        float centerGlowScale = .362f;
                        ECSParticle.CrossGlow(drawPosition, Color.DarkOrange, 45, 1, centerGlowScale);
                        ECSParticle.CrossGlow(drawPosition, Color.OrangeRed, 45, 1, centerGlowScale * .98f);
                        ECSParticle.CrossGlow(drawPosition, Color.White, 45, 1, centerGlowScale * .96f);

                        for (int i = 0; i < 6; i++)
                        {
                            Color color = RandLerpColor(Color.OrangeRed, Color.Orange);
                            new NoiseShockRing(drawPosition, Vector2.Zero, color, 45, 1f, .70f + i * 0.02f, -1, Vector2.Zero, false).Spawn();
                        }
                        for (int i = 0; i < 40; i++)
                            ECSParticle.TurbulenceShinyOrb(drawPosition.ToRandCirclePos(120), Main.rand.NextFloat(1.2f, 2.4f) * 3f, RandLerpColor(Color.Orange, Color.OrangeRed), 120, 1, Main.rand.NextFloat(.9f, 1.15f) * .1f);
                        for (int i = 0; i < 32; i++)
                        {
                            ECSParticle.SmokeParticle(drawPosition.ToRandCirclePos(6), Projectile.SafeDirByRot().ToRandVelocity(ToRadians(15f), 1.2f, 12.8f), RandLerpColor(Color.Orange, Color.OrangeRed), 45, RandRotTwoPi, 1, 0.2f, blendstate: BlendState.Additive);
                        }
                    }
                }
                Helper.UpdateAniState(3);
            }
            else
                Projectile.Kill();
            UpdatePlayerHoldout();
        }
        public void UpdatePlayerHoldout()
        {
            Projectile.Center = Owner.Center;
            Projectile.position.Y += Owner.gfxOffY;
            if (Owner.CanUseHoldout(OriginalItemID))
                Projectile.timeLeft = 2;
            else
                Projectile.Kill();
            Owner.ChangeDir(Projectile.XSignValue(Owner.LocalMouseWorld()));
            Owner.itemTime = Owner.itemAnimation = 2;
            Projectile.spriteDirection = Projectile.direction = Owner.direction;
            //Projectile.rotation = Owner.ToMouseVector2().ToRotation();
            Owner.heldProj = Projectile.owner;
        }
        public float ArmRotationSet => (Projectile.direction > 0 ? ToRadians(60) : ToRadians(-60)) + Projectile.rotation - PiOver2;
        public float BackArmRotationSet => (Projectile.direction > 0 ? ToRadians(35) : ToRadians(-35)) + Projectile.rotation - PiOver2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            DrawStaff();
            return false;
        }
        public void DrawStaff()
        {
            Projectile.GetProjDrawInfo_Melee(out Texture2D texture, out Vector2 drawPosition, out float drawRotation, out Vector2 rotationPoint, out SpriteEffects flipSprite);
            drawPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Quarter, ArmRotationSet) - Main.screenPosition;
            drawPosition.Y += Owner.gfxOffY;
            float off = 20;
            if (Projectile.spriteDirection == -1)
                drawPosition += new Vector2(-5, -5).RotatedBy(Projectile.rotation);
            else
                drawPosition += new Vector2(-5, 0).RotatedBy(Projectile.rotation);
            rotationPoint = Projectile.spriteDirection == -1 ? new Vector2(texture.Width - off, texture.Height - off) : new Vector2(off, texture.Height - off);


            SB.End();
            SB.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float progress = EaseOutCubic(Helper.GetAniProgress(0));
            if (Helper.IsDone[2])
                progress = 1 - Helper.GetAniProgress(3);
            GD.Textures[0] = texture;
            GD.SamplerStates[0] = SamplerState.PointClamp;
            GD.Textures[1] = LostbeltModAssets.Noise_Misc.Value;
            GD.SamplerStates[1] = SamplerState.PointClamp;
            Effect shader = LostbeltShaderAssets.EdgeMeltsShader;
            shader.Parameters["progress"].SetValue((1 - (progress)));
            shader.Parameters["InPutTextureSize"].SetValue(texture.Size());
            shader.Parameters["EdgeColor"].SetValue(Color.Goldenrod.ToVector4());
            shader.Parameters["EdgeWidth"].SetValue(.01f);
            shader.CurrentTechnique.Passes[0].Apply();

            SB.FastDraw(texture, drawPosition, Color.White, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
            float p2 = Clamp(EaseInOutSin(Math.Abs((float)Math.Sin(Main.GlobalTimeWrappedHourly * .15f))), 0, 1);
            p2 += OverallGhostSummonProgress;
            if (p2 > 1)
                p2 = 1;
            for (int i = 0; i < 3; i++)
            {
                SB.FastDraw(texture, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 2f * p2, Color.Goldenrod.ToAddColor() * p2 * .25f * progress, drawRotation, rotationPoint, Projectile.scale, flipSprite);
            }
            Vector2 glowPos = drawPosition + Projectile.rotation.ToRotationVector2() * 70;
            if (Helper.IsDone[0])
            {
                SB.EnterShaderArea();
                float p3 = EaseOutCubic(Utils.GetLerpValue(0, (int)(Helper.MaxProgress[1] * .9f), Timer, true));
                if (Helper.IsDone[2])
                    p3 = 1 - Helper.GetAniProgress(3);
                float scale = Projectile.scale * EaseInOutExpo(p3) * .16f;
                float p4 = LostbeltMethods.GetSeperateProgress(p3, .25f, EaseOutExpo);
                Texture2D crossGlow = LostbeltModAssets.Particle_RingShiny.Value;
                float opac = (p4);
                if (!Helper.IsDone[2])
                {
                    SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, 0, crossGlow.Size() / 2f, scale);
                    SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, PiOver2, crossGlow.Size() / 2f, scale * .95f);
                    SB.FastDraw(crossGlow, glowPos, Color.White * opac, Pi, crossGlow.Size() / 2f, scale * .9f);
                }

                crossGlow = LostbeltModAssets.Particle_OpticalLineGlow.Value;
                opac = p3;
                scale = Projectile.scale * EaseInOutExpo(p3) * .13f;
                SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, 0, crossGlow.Size() / 2f, scale);
                SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, 0, crossGlow.Size() / 2f, scale * .95f);
                SB.FastDraw(crossGlow, glowPos, Color.White * opac, 0, crossGlow.Size() / 2f, scale * .9f);
                SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, PiOver2, crossGlow.Size() / 2f, scale);
                SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, PiOver2, crossGlow.Size() / 2f, scale * .95f);
                SB.FastDraw(crossGlow, glowPos, Color.White * opac, PiOver2, crossGlow.Size() / 2f, scale * .9f);
                p3 = EaseOutCubic(Utils.GetLerpValue(0, (int)(Helper.MaxProgress[1] * .9f), Timer, true));
                if (Helper.IsDone[2])
                    p3 = EaseInCubic(1 - Helper.GetAniProgress(3));
                crossGlow = LostbeltModAssets.Particle_RingShiny.Value;
                opac = (p3);
                glowPos = Owner.LocalMouseWorld() - Main.screenPosition;

                crossGlow = LostbeltModAssets.Particle_KiraStarGlow.Value;
                Vector2 scale2 = Projectile.scale * EaseOutCubic(p3) * .23f * new Vector2(1f, .5f);
                SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, 0, crossGlow.Size() / 2f, scale2);
                SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, 0, crossGlow.Size() / 2f, scale2 * .95f);
                SB.FastDraw(crossGlow, glowPos, Color.White * opac, 0, crossGlow.Size() / 2f, scale2 * .9f);

                SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, PiOver2, crossGlow.Size() / 2f, scale2);
                SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, PiOver2, crossGlow.Size() / 2f, scale2 * .95f);
                SB.FastDraw(crossGlow, glowPos, Color.White * opac, PiOver2, crossGlow.Size() / 2f, scale2 * .9f);

                SB.EndShaderArea();
                SB.EndShaderArea();
            }
            if (Helper.IsDone[1])
            {
                SB.EnterShaderArea();
                float overall = Helper.GetAniProgress(2);
                Texture2D sharpTear = LostbeltModAssets.Particle_SharpTear;
                Vector2 tarVec = (glowPos + Main.screenPosition).GetNormalVector2(Owner.LocalMouseWorld()).ToSafeNormalize();
                glowPos -= tarVec * 20f;
                float p3 = overall;
                float scale = Projectile.scale * EaseInOutExpo(p3) * .16f;
                float p4 = LostbeltMethods.GetSeperateProgress(p3, .25f, EaseOutExpo);
                Texture2D crossGlow = LostbeltModAssets.Particle_RingShiny.Value;
                float opac = (p4);
                glowPos = Owner.LocalMouseWorld() - Main.screenPosition;

                crossGlow = LostbeltModAssets.Particle_KiraStarGlow.Value;
                opac = p3;
                Vector2 scale2 = Projectile.scale * EaseInOutExpo(p3) * .23f * new Vector2(1f, .5f);
                //SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, 0, crossGlow.Size() / 2f, scale2);
                //SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, 0, crossGlow.Size() / 2f, scale2 * .95f);
                //SB.FastDraw(crossGlow, glowPos, Color.White * opac, 0, crossGlow.Size() / 2f, scale2 * .9f);

                //SB.FastDraw(crossGlow, glowPos, Color.OrangeRed * opac, PiOver2, crossGlow.Size() / 2f, scale2);
                //SB.FastDraw(crossGlow, glowPos, Color.Orange * opac, PiOver2, crossGlow.Size() / 2f, scale2 * .95f);
                //SB.FastDraw(crossGlow, glowPos, Color.White * opac, PiOver2, crossGlow.Size() / 2f, scale2 * .9f);

                SB.EndShaderArea();
                SB.EndShaderArea();
            }
        }

    }
}
