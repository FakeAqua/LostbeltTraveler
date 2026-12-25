using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Items.Weapons.Melee;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    public class PanopticonPestleProj : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => GetInstance<PanopticonPestle>().Texture;
        public ref float Timer => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(14);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.MaxUpdates = 3;
            Projectile.penetrate = 10;
            Projectile.SetupImmnuity(10);

        }
        public override void OnFirstFrame()
        {
            for (int i = -2; i < 3; i++)
            {
            }

            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Timer++;
            float divi = Projectile.MaxUpdates * 3;
            if (Timer % (divi) == 0)
            {
                Vector2 spawnp = Owner.Center.ToRandCirclePosEdge(Main.rand.Next(10, 70)) - Projectile.velocity.ToSafeNormalize() * 150f;
                Vector2 vel = spawnp.GetNormalVector2(Projectile.Center) * 13;
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), spawnp, vel,
                    ProjectileType<PanopticonPestleEssence>(), Projectile.damage, 1);
                proj.ai[2] = Projectile.whoAmI;
                ECSParticle.CrossGlow(spawnp, Color.LightSkyBlue, 60, 1, .25f * .65f, .2f);
                ECSParticle.CrossGlow(spawnp, Color.RoyalBlue, 60, 1, .3f * .65f, .2f);
                for (int i = 0; i < 4; i++)
                {
                    ECSParticle.TurbulenceShinyOrb(spawnp.ToRandCirclePos(10), 1.4f, RandLerpColor(Color.CornflowerBlue, Color.SkyBlue), 40, 1, .1f, RandRotTwoPi, .5f);
                }
                for (int i = 0; i < 4; i++)
                {
                    ECSParticle.ShinyCrossStarSmall(spawnp, RandVelTwoPi(0.6f, 2.1f), Color.RoyalBlue, 40, 1, 0.35f, Main.rand.NextFloat(-.1f, .1f) * 0f);
                }
            }
            if (Timer > divi * 5)
                Timer = (divi * 5 + 1);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Projectile.GetTexture();
            Texture2D sharp = LostbeltModAssets.Particle_SharpTear;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rotFix = (Projectile.spriteDirection == -1 ? PiOver2 + PiOver4 : PiOver4);
            float rot = Projectile.rotation + rotFix;
            Vector2 rotPoint = tex.Size() / 2f;
            SpriteEffects se = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float progress = (float)i / length;
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float oldRot = Projectile.oldRot[i] + rotFix;
                Color sharpColor = Color.Lerp(Color.RoyalBlue, Color.CornflowerBlue, progress);
                Color c = Color.Lerp(Color.RoyalBlue, Color.SkyBlue, progress);
                float scale = Lerp(1f, .45f, progress) * .8f;
                float opac = Lerp(1f, 0f, progress);
                Vector2 sharpScale = new Vector2(Lerp(.75f, .25f, progress), Lerp(1.35f, 0.35f, progress));
                SB.FastDraw(sharp, oldPos, sharpColor.ToAddColor(0) * opac * opac, Projectile.oldRot[i] + PiOver2, sharp.Size() / 2f, sharpScale * 1f, 0);
                SB.FastDraw(sharp, oldPos, Color.White.ToAddColor(0) * .35f * opac * opac, Projectile.oldRot[i] + PiOver2, sharp.Size() / 2f, sharpScale, 0);
                SB.FastDraw(tex, oldPos + Main.rand.NextVector2Circular(3, 3), c.ToAddColor() * .7f * opac, oldRot, rotPoint, scale * 1.1f, se);
                Color c2 = Color.Lerp(Color.DarkBlue, Color.DodgerBlue, progress);
                SB.FastDraw(tex, oldPos, c2.ToAddColor(20) * 1f * opac * opac, oldRot, rotPoint, scale, se);
            }
            SB.EnterShaderArea();
            Texture2D orb = LostbeltModAssets.Particle_KiraStar.Value;
            float scale2 = Projectile.scale * .5f;
            SB.FastDraw(orb, pos, Color.RoyalBlue, 0, orb.Size() / 2f, scale2, 0, 0);
            SB.FastDraw(orb, pos, Color.White, 0, orb.Size() / 2f, scale2 * .9f, 0, 0);
            SB.EndShaderArea();
            for (int i = 0; i < 8; i++)
            {
                SB.FastDraw(tex, pos + (TwoPi / 8 * i).ToRotationVector2() * 1.5f + Main.rand.NextVector2Circular(3, 3), Color.CornflowerBlue.ToAddColor(), rot, rotPoint, Projectile.scale, se);
            }
            SB.FastDraw(tex, pos, Color.White, rot, rotPoint, Projectile.scale, se);

            return false;
        }
    }
}
