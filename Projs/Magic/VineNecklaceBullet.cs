using ContinentOfJourney.Items.Hooks;
using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using rail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class VineNecklaceBullet : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public ref float Timer => ref Projectile.ai[0];
        public float TargetVelRotation = 0;
        public Vector2 TargetVelocity;
        public bool IsCloseEnough = false;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(16);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.MaxUpdates = 2;
            Projectile.SetupImmnuity(30);
            Projectile.penetrate = 3;
        }
        public override void OnFirstFrame()
        {
            TargetVelRotation = Main.rand.NextFloat(-PiOver4, PiOver4)*.5f;
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.ai[1]==1)
            {
                Timer++;
                if (Projectile.Center.DistanceSQ(Owner.LocalMouseWorld()) < (LostbeltMethods.TilePixel(8) * LostbeltMethods.TilePixel(8)) && !IsCloseEnough)
                    IsCloseEnough = true;
                if(!IsCloseEnough)
                    TargetVelocity = Projectile.Center.GetNormalVector2(Owner.LocalMouseWorld());
                float p=Utils.GetLerpValue(0, Projectile.MaxUpdates * 15, Timer, true);
                float rotLerping = Utils.AngleTowards(Projectile.rotation, TargetVelocity.ToRotation(), p);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, TargetVelocity.ToSafeNormalize()* 12f, .05f);

            }
            else
            {
                Timer++;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.velocity * .9f, .12f);
                if(Timer>Projectile.MaxUpdates*5)
                {
                    Projectile.ai[1] = 1;
                    TargetVelocity = Projectile.Center.GetNormalVector2(Owner.LocalMouseWorld());
                    Timer = 0;
                }

            }
            if (Projectile.IsOutScreen())
                return;
            if(Main.rand.NextBool(4))
            ECSParticle.HRShinyOrb(Projectile.Center.ToRandCirclePos(4), Projectile.velocity, RandLerpColor(Color.DarkGreen, Color.DarkOliveGreen), 20, 1, 0.1f, .1f);
            base.ProjAI();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[1]==0)
            {
                Projectile.BounceOnTile(oldVelocity, .5f, 1);
                return false;
            }
            return base.OnTileCollide(oldVelocity);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(4.4f, 8.8f)*.72f;
                new SmokeParticle(pos, dVel, RandLerpColor(Color.Olive, Color.LimeGreen), 40, RandRotTwoPi, 1f, 0.20f * Main.rand.NextFloat(0.50f, 1.1f), RandBoolen()).Spawn();
            }
            for (int i = 0; i < 8; i++)
            {

                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(4.4f, 4.8f)*.72f;
                new ShinyOrbHard(pos, dVel, RandLerpColor(Color.LimeGreen, Color.Olive), 40, Main.rand.NextFloat(0.4f, 0.8f)).Spawn();
            }
            base.OnKill(timeLeft);
        }
        public override bool PreKill(int timeLeft)
        {
            return Projectile.penetrate>0;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(4.4f, 8.8f)*.72f;
                new SmokeParticle(pos, dVel, RandLerpColor(Color.Olive, Color.LimeGreen), 40, RandRotTwoPi, 1f, 0.20f * Main.rand.NextFloat(0.50f, 1.1f), RandBoolen()).Spawn();
            }
            for (int i = 0; i < 8; i++)
            {

                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(4.4f, 4.8f)*.72f;
                new ShinyOrbHard(pos, dVel, RandLerpColor(Color.LimeGreen, Color.Olive), 40, Main.rand.NextFloat(0.4f, 0.8f)).Spawn();
            }

            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Item[ItemID.GreenDungeonChandelier].Value;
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
                float scale = Lerp(1f, .13f, EaseOutCubic(p)) * Projectile.scale;

                float oldRotSharpTear = Projectile.oldRot[i] + PiOver2;
                Vector2 sharpScale = new Vector2(.6f, 1f) * Lerp(1,.6f,EaseOutCubic(p))*Projectile.scale;
                float opacSharp = Lerp(1, 0, p);
                Color c2 = Color.Lerp(Color.LightGreen, Color.Green, p);
                SB.FastDraw(starShape, oldPos, c2 * opacSharp, oldRotSharpTear, starOri, sharpScale);
                opacSharp = Lerp(1, 0, EaseOutCubic( p));
                c2 = Color.Lerp(Color.LightGreen, Color.Green, p);
                sharpScale = new Vector2(.4f, 1f) * Lerp(1,.8f,EaseOutCubic(p))*Projectile.scale;
                SB.FastDraw(starShape, oldPos, c2.ToAddColor(150) * opacSharp, oldRotSharpTear, starOri, sharpScale*.90f);

                float oldRot = Projectile.oldRot[i] + rotFix;
                if (i == 0)
                {
                    Texture2D tex2 = LostbeltModAssets.Particle_ShinyOrb.Value;
                    Vector2 ori2 = tex2.Size() / 2f;
                    SB.FastDraw(tex2, oldPos, Color.LimeGreen.ToAddColor() * opac, oldRot, ori2, scale * .86f * new Vector2(.5f, 1f));
                }

                Color c = Color.Lerp(Color.White, Color.LimeGreen, EaseInOutQuad(p));
                SB.FastDraw(tex, oldPos, c * opac, oldRot, ori, scale);
            }
            return false;
        }
    }
}
