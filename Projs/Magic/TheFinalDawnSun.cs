using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class TheFinalDawnSun : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public ref float Timer => ref Projectile.ai[0];
        public float TimeToRelease => Projectile.MaxUpdates * 30;
        public AnimationStruct Helper = new AnimationStruct(2);
        public float OverallProgress = 0;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(16);
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4800;
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 10;
            Projectile.width = Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.SetupImmnuity(30);
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.noEnchantmentVisuals = true;
            Projectile.timeLeft = Projectile.MaxUpdates * GetSeconds(30);
        }
        public override void OnFirstFrame()
        {
            Projectile.rotation = (Vector2.UnitY).ToRotation();
            Helper.MaxProgress[0] = Projectile.MaxUpdates * 30;
            Helper.MaxProgress[1] = Projectile.MaxUpdates * 20;
            ScarletSound(LostbeltSoundAssets.DeathsToll_Toss, Projectile.Center);
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            OverallProgress = Utils.GetLerpValue(0, TimeToRelease, Timer, true);
            if (!Helper.IsDone[0])
            {
                Helper.UpdateAniState(0);
            }
            else if (!Helper.IsDone[1])
            {
                Helper.UpdateAniState(1);
            }
            if (Helper.IsDone[0])
            {
                if (Helper.OnAnimationBegin(1))
                {

                    ScarletSound(LostbeltSoundAssets.Misc_AirCharge, Projectile.Center);
                    ScreenDarknessSystem.AddScreenDarkness(.8f, 2, 20, 30, Owner, EaseInCubic, EaseInOutQuad);
                    ScreenShakeSystem.AddScreenShakes(Owner.Center, 10, 10, RandRotTwoPi, RandRotTwoPi);
                }
                Rectangle r = Utils.CenteredRectangle(Projectile.Center, new Vector2(600, Main.screenHeight * 10));
                float opacProgress = EaseInOutQuad(Helper.GetAniProgress(1));
                if (Main.rand.NextFloat() > opacProgress)
                    return;
                if (Main.rand.NextBool(2))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 p = Main.rand.NextVector2FromRectangle(r);
                        if (LostbeltMethods.OutOffScreen(p))
                            continue;
                        ECSParticle.SmokeParticle(p, -Vector2.UnitY * 16f * Main.rand.NextFloat(.6f, 1.2f), RandLerpColor(Color.Orange, Color.OrangeRed), 30, RandRotTwoPi, 1, 0.4f, Main.rand.NextBool(), BlendState.Additive);

                    }
                }
                if (Main.rand.NextBool(3))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 p = Main.rand.NextVector2FromRectangle(r);
                        if (LostbeltMethods.OutOffScreen(p))
                            continue;
                        ECSParticle.ShinyCrossStarSmall(p, -Vector2.UnitY * 16f * Main.rand.NextFloat(.6f, 1.2f), RandLerpColor(Color.OrangeRed, Color.Orange), 40, 1, Main.rand.NextFloat(.6f, .9f), Main.rand.NextFloat(-.1f, .1f));
                    }
                }
            }
        }
        public override bool? CanDamage()
        {
            return Helper.IsDone[0];
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Rectangle rec = Utils.CenteredRectangle(Projectile.Center, new Vector2(600, Main.screenHeight * 10));
            if (!Helper.IsDone[0])
                return false;
            return rec.Intersects(targetHitbox);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            SB.EnterShaderArea();
            for (int i = -1; i < 2; i += 2)
                DrawTwoSide(i);
            if (Helper.IsDone[0])
                DrawMain();
            SB.EndShaderArea();
            SB.EndShaderArea();
            return false;
        }
        public void DrawTwoSide(int direction = 1)
        {
            float aniProgress = EaseOutCubic(Helper.GetAniProgress(0));
            float opacProgress = EaseInOutQuad(Helper.GetAniProgress(0));
            if (Projectile.timeLeft <= 50 * Projectile.MaxUpdates)
            {

                float p = Utils.GetLerpValue(0, Projectile.MaxUpdates * 50, Projectile.timeLeft, true);
                //aniProgress = EaseOutCubic(p);
                opacProgress = EaseInOutQuad(p);
            }
            Vector2 basePos = Projectile.Center - Main.screenPosition;
            Texture2D sideTex = LostbeltModAssets.Texture_LiliesHoodTrail.Value;
            Vector2 drawPos = basePos + Vector2.UnitX * direction * 300f * aniProgress + Vector2.UnitY * 100;
            Vector2 ori = sideTex.Size() / 2f;
            float opac = Projectile.Opacity * opacProgress;
            float rot = Projectile.rotation;
            Vector2 scale = new Vector2(45f, .3f);
            SB.FastDraw(sideTex, drawPos, Color.OrangeRed * opac, rot, ori, scale);
            scale = new Vector2(45f, .2f);
            SB.FastDraw(sideTex, drawPos, Color.Orange * .95f * opac, rot, ori, scale);
        }
        public void DrawMain()
        {
            float aniProgress = EaseOutExpo(Helper.GetAniProgress(1));
            float opacProgress = EaseOutExpo(Helper.GetAniProgress(1));
            if (Projectile.timeLeft < 50 * Projectile.MaxUpdates)
            {

                float p = Utils.GetLerpValue(0, Projectile.MaxUpdates * 50, Projectile.timeLeft, true);
                aniProgress = EaseOutExpo(p);
                opacProgress = EaseOutExpo(p);

            }

            SB.EnterShaderArea();
            Vector2 basePos = Projectile.Center - Main.screenPosition;
            for (int i = -15; i < 16; i++)
            {
                Texture2D sideTex = LostbeltModAssets.Texture_LiliesHoodTrail.Value;
                float lerp = Utils.GetLerpValue(-15, 15, i, true);
                for (int j = 0; j < 2; j++)
                {
                    Vector2 drawPos = basePos + Vector2.UnitX * Lerp(-290, 290, lerp) + Vector2.UnitY * 100f * j;
                    Vector2 ori = sideTex.Size() / 2f;
                    float opac = Projectile.Opacity * .2f * opacProgress;
                    float rot = Projectile.rotation;
                    Vector2 scale = new Vector2(44f, 1.5f * aniProgress);
                    SB.FastDraw(sideTex, drawPos, Color.DarkOrange * opac, rot, ori, scale);
                    scale = new Vector2(44f, 1.4f * aniProgress);
                    SB.FastDraw(sideTex, drawPos, Color.OrangeRed * .95f * opac, rot, ori, scale);
                }
            }

            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .3f, .2f, .2f), new Vector2(Main.GlobalTimeWrappedHourly * .105f + 10, 0), new Vector2(10, 1f), Color.Orange);
            Texture2D noiseTex = LostbeltModAssets.Noise_FireBurnt.Value;
            Vector2 noiseOri = noiseTex.Size() / 2f;
            Vector2 noiseScale = new Vector2(25, 0.08f);
            for (int i = -1; i < 2; i += 2)
            {
                Vector2 drawPos = basePos + Vector2.UnitX * i * 300f + Vector2.UnitY * 100;
                SB.FastDraw(noiseTex, drawPos, Color.OrangeRed * opacProgress, Projectile.rotation, noiseOri, noiseScale);
                SB.FastDraw(noiseTex, drawPos, Color.Orange * .95f * opacProgress, Projectile.rotation, noiseOri, noiseScale * .95f);
            }
            LostbeltMethods.ApplyAlphaCut(new Vector4(.1f, .1f, .1f, .1f), new Vector2(Main.GlobalTimeWrappedHourly * .6f, 0), new Vector2(5, 1.5f), Color.Orange);
            noiseTex = LostbeltModAssets.Noise_FireBurnt.Value;
            Vector2 noisePos = basePos + Vector2.UnitY * 100;
            noiseOri = noiseTex.Size() / 2f;
            noiseScale = new Vector2(25, 1.3f);
            SB.FastDraw(noiseTex, noisePos, Color.Orange * .65f * opacProgress, Projectile.rotation, noiseOri, noiseScale);

            LostbeltMethods.ApplyAlphaCut(new Vector4(.1f, .1f, .1f, .1f), new Vector2(Main.GlobalTimeWrappedHourly * 1, 0), new Vector2(4, 1.5f), Color.Orange);
            noiseTex = LostbeltModAssets.Trail_FadedStreak.Value;
            noisePos = basePos + Vector2.UnitY * 100;
            noiseOri = noiseTex.Size() / 2f;
            noiseScale = new Vector2(25, 1f * 2.6f);
            SB.FastDraw(noiseTex, noisePos, Color.DarkOrange * .95f * opacProgress, Projectile.rotation, noiseOri, noiseScale);
        }
    }
}
