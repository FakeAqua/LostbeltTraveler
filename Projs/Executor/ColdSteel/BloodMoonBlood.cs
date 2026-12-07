using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Executor.ColdSteel
{
    public class BloodMoonBlood : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(16);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.SetupImmnuity(30);
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.MaxUpdates = 2;
            Projectile.penetrate = 1;
        }
        public override void OnFirstFrame()
        {
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.AffactedByGrav(.99f, 1f, .14f);
            Lighting.AddLight(Projectile.Center, Color.Red.ToVector3() * 2);
            Dust d = Dust.NewDustPerfect(Projectile.Center.ToRandCirclePos(4), DustID.Blood);
            d.velocity = Projectile.velocity;
            d.scale = Main.rand.NextFloat(.9f, 1.1f);
            if (Main.rand.NextBool())
            {
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(4), Projectile.velocity, RandLerpColor(Color.DarkRed, Color.Red), 30, RandRotTwoPi, 1, 0.12f, true, BlendState.NonPremultiplied);
            }
            base.ProjAI();
        }
        public override bool? CanDamage()
        {
            return true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = LostbeltModAssets.Particle_SharpTear;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 ori = tex.Size() / 2f;
            Vector2 overallScale = Projectile.scale * new Vector2(.3f, 1.1f);
            float rot = Projectile.rotation + PiOver2;
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float p = (float)i / (length - 1);
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + PiOver2;
                float opac = Lerp(1, 0, p);
                Vector2 scale = overallScale * (1 - p);
                Color c = Color.Lerp(Color.DarkRed, Color.Crimson, opac);
                SB.FastDraw(tex, oldPos, c * opac, oldRot, ori, scale);
                SB.FastDraw(tex, oldPos, c.ToAddColor() * .5f * opac, oldRot, ori, scale * .55f);
            }
            SB.FastDraw(tex, pos, Color.Red, rot + PiOver2, ori, overallScale * .5f);
            SB.FastDraw(tex, pos, Color.Red, rot, ori, overallScale * .5f);
            return false;
        }
    }
}
