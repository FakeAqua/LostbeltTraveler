using ContinentOfJourney.Items.FielderSentries;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Items.Weapons.Ranged;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Ranged
{
    public class VineStoneProj : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Ranged;
        public override string Texture => GetInstance<VineStone>().Texture;
        public ref float Timer => ref Projectile.ai[0];
        public float OverallProgress = 0;
        public float OverallAlpha => Utils.GetLerpValue(0, Projectile.MaxUpdates * 10, Timer, true);
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(10);
        }
        public override void ExSD()
        {
            Projectile.penetrate = 1;
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.MaxUpdates = 1;
        }
        public override void ProjAI()
        {
            Timer++;
            if(Timer>20)
            Projectile.AffactedByGrav(1f, yMult: 1f, yAdd: 0.27f, maxGravSpeed: 57f);
            Projectile.rotation += 0.1f * (Projectile.velocity.X > 0).ToDirectionInt();
            if (Main.rand.NextBool(3))
                ECSParticle.SmokeParticle(Projectile.Center.ToRandCirclePos(20), Projectile.velocity / 2, RandLerpColor(Color.DarkSeaGreen, Color.DarkOliveGreen), 40, RandRotTwoPi, 1f, .4f * GetScale(), false);

        }
        public float GetScale()
        {
            float overallScale = 0;
            float threshold = .15f;
            if (OverallAlpha > threshold)
            {
                float p = Utils.GetLerpValue(threshold, 1, OverallAlpha, true);
                overallScale = Lerp(overallScale, 1f, p);
            }
            else
            {
                float p = Utils.GetLerpValue(threshold, 1, OverallAlpha, true);
                overallScale = Lerp(overallScale, 1.15f, p);
            }
            return overallScale;

        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);
        }
        public override void OnKill(int timeLeft)
        {
            ScarletSound(SoundID.Dig,Projectile.Center);
            for (int i = 0; i < 18; i++)
            {
                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(0.4f, 8.8f)*.72f;
                new SmokeParticle(pos, dVel, RandLerpColor(Color.Olive, Color.LimeGreen), 40, RandRotTwoPi, 1f, 0.20f * Main.rand.NextFloat(0.50f, 1.1f), RandBoolen()).Spawn();
            }
            for (int i = 0; i < 18; i++)
            {

                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(0.4f, 4.8f)*.72f;
                new ShinyOrbHard(pos, dVel, RandLerpColor(Color.LimeGreen, Color.Olive), 40, Main.rand.NextFloat(0.4f, 0.8f)).Spawn();
            }

            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Projectile.GetTexture();
            Texture2D starShape = LostbeltModAssets.Particle_SharpTear;
            Vector2 ori = tex.Size() / 2f;
            Vector2 starOri = starShape.Size() / 2f;
            int length = Projectile.oldPos.Length;
            float rotFix = -PiOver2;
            for (int i = length - 1; i >= 0; i--)
            {
                float p = (float)i / (length - 1);
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float opac = Lerp(1f, 0f, EaseOutCubic(p));
                float scale = Lerp(1f, .13f, EaseOutCubic(p)) * Projectile.scale * GetScale();


                float oldRot = Projectile.oldRot[i] + rotFix;
                if (i == 0)
                {
                    Texture2D tex2 = LostbeltModAssets.Particle_ShinyOrb.Value;
                    Vector2 ori2 = tex2.Size() / 2f;
                    SB.FastDraw(tex2, oldPos, Color.LimeGreen.ToAddColor() * opac, oldRot, ori2, scale * .86f * new Vector2(.5f, 1f));
                    SB.EnterShaderArea();
                    Texture2D tex1 = LostbeltModAssets.Particle_OpticalLineGlow.Value;
                    Vector2 pos = Projectile.Center - Main.screenPosition;
                    float rot = Main.GlobalTimeWrappedHourly * 0.32f + 0+oldRot;
                    float ringScale = GetScale() * 0.18f * Projectile.scale*LostbeltMethods.GetSeperateProgress(OverallAlpha,.1f);
                    SB.FastDraw(tex1, pos, Color.Olive * .85f, rot, tex1.Size() / 2f, ringScale, 0);
                    SB.FastDraw(tex1, pos, Color.LimeGreen * .85f, rot + PiOver2, tex1.Size() / 2f, ringScale * .96f, 0);
                    tex1 = LostbeltModAssets.Particle_CrossGlow.Value;
                    SB.FastDraw(tex1, pos, Color.Olive * .55f, 0, tex1.Size() / 2f, ringScale, 0);
                    SB.FastDraw(tex1, pos, Color.LimeGreen * .55f, 0 + PiOver2, tex1.Size() / 2f, ringScale * .96f, 0);
                    SB.EndShaderArea();
                }

                Color c = Color.Lerp(Color.White, Color.LimeGreen, EaseInOutQuad(p));
                SB.FastDraw(tex, oldPos, c * opac, oldRot, ori, scale);
            }
            return false;
        }
    }
}
