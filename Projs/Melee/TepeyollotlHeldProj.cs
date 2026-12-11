using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Melee;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Melee
{
    public class TepeyollotlHeldProj: LostbeltHeldProj
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => GetInstance<Tepeyollotl>().Texture;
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
        public int ShootDust = 0;
        public int ShootTimer = 0;
        public Vector2 DustPos = Vector2.Zero;
        public Vector2 OldDustPos = Vector2.Zero;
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
            ScarletSound(LostbeltSoundAssets.SodomsDisaster_Toss, Projectile.Center, .7f, 1, 0.64f, 0.1f);
            Helper.MaxProgress[0] = (int)(AttackSpeed * .5f);
            Helper.MaxProgress[1] = (int)(AttackSpeed * .7f);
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
            Projectile.localAI[0]++; // Current time that the projectile has been alive.
            Player player = Main.player[Projectile.owner];
            float percentageOfLife = Projectile.localAI[0] / Projectile.ai[1]; // The current time over the max time.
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

            if (Projectile.numHits > 0)
            {
                if (Projectile.CanSpawnChild())
                {
                    int maxTime = 3;
                    int dustTime = 3 * Projectile.MaxUpdates;
                    if (ShootTimer == 0 && ShootDust < maxTime)
                    {

                        Vector2 p = Owner.LocalMouseWorld() - Vector2.UnitY * 900f + Main.rand.NextVector2Circular(300, 10);
                        Vector2 laserVel = p.GetNormalVector2(Owner.LocalMouseWorld()) * 16;
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), p, laserVel,
                            ProjectileType<MeteoriteHeavySwordMeteor>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        ShootTimer = dustTime;
                        ShootDust++;
                    }
                    if (ShootTimer > 0)
                    {
                        ShootTimer--;
                    }
                }

            }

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

            }
            if (Projectile.IsMe() && Main.rand.NextBool(4))
            {
                Vector2 pos = Vector2.Lerp(Projectile.Center, Projectile.Center + tarPos.RotatedBy(TargetRotation) * 180, Main.rand.NextFloat(0.71f, 1f));
                Vector2 dir = (pos - Projectile.Center).ToSafeNormalize(Vector2.UnitX);
                Vector2 vel = dir.RotatedBy(PiOver2 * Projectile.spriteDirection);
                Vector2 orbVel = vel * Main.rand.NextFloat(.5f, 1.1f) * 10f;
                ECSParticle.HRShinyOrb(pos, orbVel, RandLerpColor(Color.OrangeRed, Color.DarkOrange), 40, 1, 0.08f, .3f);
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
            ShootDust = 0;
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
            //DrawThisSmear();
            DrawSlash(pro);

            Color c = Color.White;
            float offset = (20);
            Vector2 ori = Projectile.spriteDirection == -1 ? new Vector2(tex.Width, tex.Height) - new Vector2(offset) : new Vector2(offset, tex.Height - offset);
            if (StopTiming > 0)
                drawPosition += Main.rand.NextVector2Circular(1f, 1f);
            Texture2D shinyOrb = LostbeltModAssets.Particle_ShinyOrb.Value;
            Vector2 shinyOrbSize = new Vector2(1f, 1f) * Projectile.scale * .5f;
            SB.FastDraw(shinyOrb, drawPosition + Projectile.rotation.ToRotationVector2() * 50f, Color.OrangeRed.ToAddColor() * 1f * pro, Projectile.rotation + PiOver2, shinyOrb.Size() / 2f, Projectile.scale * shinyOrbSize);
            SB.Draw(tex, drawPosition, null, c, drawRotation, ori, Projectile.scale, flipSprite, 0);
            for (int i = 0; i < 3; i++)
                SB.Draw(tex, drawPosition + (TwoPi / 3f * i).ToRotationVector2() * 3.5f, null, Color.Orange.ToAddColor(30) * pro * .4f, drawRotation, ori, Projectile.scale, flipSprite, 0);

            return false;
        }
                public void DrawThisSmear()
        {
            SB.EnterShaderArea();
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
            Vector2 pos2 = drawPosition + Vector2.UnitX.RotatedBy(Projectile.rotation) * (10) * Projectile.scale;
            Texture2D smear = LostbeltModAssets.Particle_SmearEdge.Value;
            float glowScale2 = 4.15f * SwingScale * (1f);
            float opac = pro * .7f;
            float lerpRotOff = Lerp(1,1, pro);
            float rot = drawRotation +ToRadians(100) * lerpRotOff * Flip.ToDirectionInt() * Owner.direction;
            SB.Draw(smear, pos2, null, Color.White * opac, rot, smear.Size() / 2, glowScale2, flipSprite, 0);
            smear = LostbeltModAssets.Particle_Smear.Value;
            opac = pro * .84f;
            SB.Draw(smear, pos2, null, Color.Lerp(Color.OrangeRed, Color.Orange, .15f)* opac, rot, smear.Size() / 2, glowScale2, flipSprite, 0);
            opac = pro * .3f;
            SB.Draw(smear, pos2, null, Color.Lerp(Color.OrangeRed, Color.DarkOrange, .4f)* .85f * opac, rot, smear.Size() / 2, glowScale2, flipSprite, 0);
            SB.Draw(smear, pos2, null, Color.Lerp(Color.DarkRed, Color.Orange, .25f)* .78f * opac, rot, smear.Size() / 2, glowScale2 * 90f, flipSprite, 0);
            SB.Draw(smear, pos2, null, Color.Red* opac * .58f, rot, smear.Size() / 2, glowScale2 * .80f, flipSprite, 0);
            SB.EndShaderArea();
            SB.EndShaderArea();
        }
        //public void drawSlash(float pro)
        //{
        //    Vector2 position = Projectile.Center - Main.screenPosition + Projectile.rotation.ToRotationVector2()*10;
        //    Texture2D texture = LostbeltModAssets.Texture_EnergySword.Value;
        //    Rectangle sourceRectangle = texture.Frame(1, 4); // The sourceRectangle says which frame to use.
        //    Vector2 origin = sourceRectangle.Size() / 2f;
        //    float origScale = 4f;
        //    SpriteEffects spriteEffects = (Projectile.spriteDirection < 0) ? SpriteEffects.FlipVertically : SpriteEffects.None;
        //    float offDir = (Projectile.spriteDirection < 0) ? 1 : -1;
        //    float offRot = Pi * 0.9f / 4 * offDir;
        //    float lightingColor = 1;
        //    float lifeSpan = lightingColor * 0.5f;
        //    float trailL = 1;
        //    lightingColor *= 0.8f;

        //    //Color backDarkColor = Color.LightGoldenrodYellow;
        //    //Color middleMediumColor = Color.Orange;
        //    //Color frontLightColor = Color.Goldenrod;

        //    Color backDarkColor= Color.Lerp(Color.DarkRed, Color.OrangeRed, .44f); // Original Excalibur color: Color(255, 240, 150)
        //    Color middleMediumColor = Color.Lerp(Color.OrangeRed, Color.DarkOrange, .6f); // Original Excalibur color: Color(255, 255, 80)
        //    Color frontLightColor= Color.Lerp(Color.OrangeRed, Color.Orange, .55f); // Original Excalibur color: Color(180, 160, 60)


        //    Color whiteTimesLerpTime = Color.White * 0.15f;
        //    whiteTimesLerpTime.A = (byte)(whiteTimesLerpTime.A * (1f - lightingColor));
        //    Color faintLightingColor = whiteTimesLerpTime * lightingColor * 0.5f;
        //    faintLightingColor.G = (byte)(faintLightingColor.G * lightingColor);
        //    faintLightingColor.B = (byte)(faintLightingColor.R * (0.25f + lightingColor * 0.75f));
        //    float scale = 1f;
        //    for (int i = 0; i < 2; i++)
        //    {
        //        scale = origScale * (i == 0 ? 0.4f : 1f);
        //        Main.EntitySpriteDraw(texture, position, sourceRectangle, backDarkColor * lightingColor*pro,
        //            Projectile.rotation + offRot - offDir * 0.2f, origin, scale, spriteEffects, 0f);
        //        Main.EntitySpriteDraw(texture, position, sourceRectangle, faintLightingColor * 0.15f*pro,
        //            Projectile.rotation + offRot + offDir * 0.1f, origin, scale, spriteEffects, 0f);
        //        Main.EntitySpriteDraw(texture, position, sourceRectangle, middleMediumColor * 0.3f * pro,
        //            Projectile.rotation + offRot - offDir * 0.1f, origin, scale, spriteEffects, 0f);
        //        Main.EntitySpriteDraw(texture, position, sourceRectangle, frontLightColor * lightingColor * 0.5f *pro,
        //            Projectile.rotation + offRot + offDir * 0.2f, origin, scale * 0.975f, spriteEffects, 0f);
        //        Main.EntitySpriteDraw(texture, position, sourceRectangle, frontLightColor * lightingColor * 0.35f*pro,
        //            Projectile.rotation + offRot + offDir * trailL * 0.9f, origin, scale * 0.975f, spriteEffects, 0f);
        //        Main.EntitySpriteDraw(texture, position, sourceRectangle, frontLightColor * lightingColor * 0.1f * pro,
        //            Projectile.rotation + offRot + offDir * trailL * 1.8f, origin, scale * 0.975f, spriteEffects, 0f);
        //    }
        //    scale = origScale;
        //    Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.6f * lightingColor*pro, Projectile.rotation + offRot + offDir * 0.01f, origin, scale, spriteEffects, 0f);
        //    Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.5f * lightingColor*pro, Projectile.rotation + offRot - offDir * 0.05f, origin, scale * 0.8f, spriteEffects, 0f);
        //    Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.4f * lightingColor*pro, Projectile.rotation + offRot - offDir * 0.1f, origin, scale * 0.6f, spriteEffects, 0f);
        //    for (float i = 0f; i < 10f; i += 1f)
        //    {
        //        float edgeRotation = Projectile.rotation + i * (Pi * 2f) * 0.035f * offDir;
        //        Vector2 drawPos = position + edgeRotation.ToRotationVector2() * ((float)texture.Width * 0.5f - 6f) * scale;
        //        DrawPrettyStarSparkle(Projectile.Opacity, SpriteEffects.None, drawPos,
        //            new Color(255, 255, 255, 0) * (i / 9f) * lightingColor * 0.5f*pro, middleMediumColor*pro, lifeSpan, 0f, 0.5f, 0.5f, 1f, edgeRotation, new Vector2(.41f, 1.5f) * origScale, Vector2.One * scale);
        //    }
        //}
        //private static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawPos, Color drawColor,
        //    Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        //{
        //    Texture2D sparkleTexture = LostbeltModAssets.Particle_SharpTear;
        //    Color bigColor = shineColor * opacity * 0.5f;
        //    bigColor.A = 0;
        //    Vector2 origin = sparkleTexture.Size() / 2f;
        //    Color smallColor = drawColor * 0.5f;
        //    float lerpValue = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) *
        //        Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
        //    Vector2 scaleLeftRight = new Vector2(fatness.X * 0.25f, scale.X) * lerpValue;
        //    Vector2 scaleUpDown = new Vector2(fatness.Y * 0.25f, scale.Y) * lerpValue;
        //    bigColor *= lerpValue;
        //    smallColor *= lerpValue;
        //    // Bright, large part
        //    Main.EntitySpriteDraw(sparkleTexture, drawPos, null, bigColor, ToRadians(10) + rotation, origin, scaleLeftRight, dir);
        //    Main.EntitySpriteDraw(sparkleTexture, drawPos, null, bigColor, 0f + rotation, origin, scaleUpDown, dir);
        //    // Dim, small part
        //    Main.EntitySpriteDraw(sparkleTexture, drawPos, null, smallColor, ToRadians(10) + rotation, origin, scaleLeftRight * 0.86f, dir);
        //    Main.EntitySpriteDraw(sparkleTexture, drawPos, null, smallColor, 0f + rotation, origin, scaleUpDown * 0.56f, dir);
        //}

        public void DrawSlash(float pro)
        {
            Vector2 position = Projectile.Center - Main.screenPosition;
            position += Projectile.rotation.ToRotationVector2() * 25f;
            Texture2D texture = LostbeltModAssets.Texture_EnergySword.Value;
            Rectangle sourceRectangle = texture.Frame(1, 4, 0); // The sourceRectangle says which frame to use.
            Vector2 origin = sourceRectangle.Size() / 2f;
            float scale = Projectile.scale * 3.10f;
            SpriteEffects spriteEffects = ((!(Projectile.ai[0] >= 0f)) ? SpriteEffects.FlipVertically : SpriteEffects.None); // Flip the sprite based on the direction it is facing.
            float percentageOfLife = EaseOutCubic(Helper.GetAniProgress(2)); // The current time over the max time.
            float lerpTime = Utils.Remap(percentageOfLife, 0f, 0.6f, 0f, 1f) * Utils.Remap(percentageOfLife, 0.6f, 1f, 1f, 0f) * pro;
            float lightingColor = Color.OrangeRed.ToVector3().Length() / (float)Math.Sqrt(3.0);
            lightingColor = Utils.Remap(lightingColor, 0.2f, 1f, 0f, 1f);

            //Color backDarkColor = Color.Lerp(Color.OrangeRed, Color.Orange, .15f); // Original Excalibur color: Color(180, 160, 60)
            //Color middleMediumColor = Color.Lerp(Color.OrangeRed, Color.DarkOrange, .4f); // Original Excalibur color: Color(255, 255, 80)
            //Color frontLightColor = Color.Lerp(Color.DarkRed, Color.Orange, .25f); // Original Excalibur color: Color(255, 240, 150)

            Color backDarkColor= Color.Lerp(Color.DarkRed, Color.OrangeRed, .44f); // Original Excalibur color: Color(255, 240, 150)
            Color middleMediumColor = Color.Lerp(Color.OrangeRed, Color.DarkOrange, .6f); // Original Excalibur color: Color(255, 255, 80)
            Color frontLightColor= Color.Lerp(Color.OrangeRed, Color.Orange, .55f); // Original Excalibur color: Color(180, 160, 60)

            Color whiteTimesLerpTime = Color.White * lerpTime * 0.5f;
            whiteTimesLerpTime.A = (byte)(whiteTimesLerpTime.A * (1f - lightingColor));
            Color faintLightingColor = whiteTimesLerpTime * lightingColor * 0.5f;
            faintLightingColor.G = (byte)(faintLightingColor.G * lightingColor);
            faintLightingColor.B = (byte)(faintLightingColor.R * (0.25f + lightingColor * 0.75f));

            // Back part
            Main.EntitySpriteDraw(texture, position, sourceRectangle, backDarkColor * lightingColor * lerpTime, Projectile.rotation + Projectile.ai[0] * MathHelper.PiOver4 * -1f * (1f - percentageOfLife), origin, scale, spriteEffects, 0f);
            // Very faint part affected by the light color
            Main.EntitySpriteDraw(texture, position, sourceRectangle, faintLightingColor * 0.15f, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, spriteEffects, 0f);
            // Middle part
            Main.EntitySpriteDraw(texture, position, sourceRectangle, middleMediumColor * lightingColor * lerpTime * 0.3f, Projectile.rotation, origin, scale, spriteEffects, 0f);
            // Front part
            Main.EntitySpriteDraw(texture, position, sourceRectangle, frontLightColor * lightingColor * lerpTime * 0.5f, Projectile.rotation, origin, scale * 0.975f, spriteEffects, 0f);
            // Thin top line (final frame)
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.6f * lerpTime, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, spriteEffects, 0f);
            // Thin middle line (final frame)
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.5f * lerpTime, Projectile.rotation + Projectile.ai[0] * -0.05f, origin, scale * 0.8f, spriteEffects, 0f);
            // Thin bottom line (final frame)
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.4f * lerpTime, Projectile.rotation + Projectile.ai[0] * -0.1f, origin, scale * 0.6f, spriteEffects, 0f);

            // This draws some sparkles around the circumference of the swing.
            for (float i = 0f; i < 10f; i += 1f)
            {
                float edgeRotation = Projectile.rotation + ToRadians(0)+ Projectile.ai[0] * i * (Pi * -2f) * 0.025f + Utils.Remap(percentageOfLife, 0f, 1f, 0f, MathHelper.PiOver4) * Projectile.ai[0];
                Vector2 drawPos = position + edgeRotation.ToRotationVector2() * ((float)texture.Width * 0.5f - 6f) * scale;
                DrawPrettyStarSparkle(Projectile.Opacity, SpriteEffects.None, drawPos, new Color(255, 255, 255, 0) * lerpTime * (i / 9f), middleMediumColor, percentageOfLife, 0f, 0.5f, 0.5f, 1f, edgeRotation, new Vector2(0f, Utils.Remap(percentageOfLife, 0f, 1f, 3f, 0f)) * scale, Vector2.One * scale);
            }

            // This draws a large star sparkle at the front of the projectile.
            Vector2 drawPos2 = position + (Projectile.rotation + Utils.Remap(percentageOfLife, 0f, 1f, 0f, MathHelper.PiOver4) * Projectile.ai[0]).ToRotationVector2() * ((float)texture.Width * 0.5f - 4f) * scale;
            DrawPrettyStarSparkle(Projectile.Opacity, SpriteEffects.None, drawPos2, new Color(255, 255, 255, 0) * lerpTime * 0.5f, middleMediumColor, percentageOfLife, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(percentageOfLife, 0f, 1f, 4f, 1f)) * scale, Vector2.One * scale);
            // Uncomment this line for a visual representation of the projectile's size.
            // Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, position, sourceRectangle, Color.Orange * 0.75f, 0f, origin, scale, spriteEffects);
        }

        // Copied from Main.DrawPrettyStarSparkle() which is private
        private static void DrawPrettyStarSparkle(float opacity, SpriteEffects dir, Vector2 drawPos, Color drawColor, Color shineColor, float flareCounter, float fadeInStart, float fadeInEnd, float fadeOutStart, float fadeOutEnd, float rotation, Vector2 scale, Vector2 fatness)
        {
            Texture2D sparkleTexture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Color bigColor = shineColor * opacity * 0.5f;
            bigColor.A = 0;
            Vector2 origin = sparkleTexture.Size() / 2f;
            Color smallColor = drawColor * 0.5f;
            float lerpValue = Utils.GetLerpValue(fadeInStart, fadeInEnd, flareCounter, clamped: true) * Utils.GetLerpValue(fadeOutEnd, fadeOutStart, flareCounter, clamped: true);
            Vector2 scaleLeftRight = new Vector2(fatness.X * 0.5f, scale.X) * lerpValue;
            Vector2 scaleUpDown = new Vector2(fatness.Y * 0.5f, scale.Y) * lerpValue;
            bigColor *= lerpValue;
            smallColor *= lerpValue;
            // Bright, large part
            Main.EntitySpriteDraw(sparkleTexture, drawPos, null, bigColor, MathHelper.PiOver2 + rotation, origin, scaleLeftRight, dir);
            Main.EntitySpriteDraw(sparkleTexture, drawPos, null, bigColor, 0f + rotation, origin, scaleUpDown, dir);
            // Dim, small part
            Main.EntitySpriteDraw(sparkleTexture, drawPos, null, smallColor, MathHelper.PiOver2 + rotation, origin, scaleLeftRight * 0.6f, dir);
            Main.EntitySpriteDraw(sparkleTexture, drawPos, null, smallColor, 0f + rotation, origin, scaleUpDown * 0.6f, dir);
        }

    }
}
