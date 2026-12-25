using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Melee
{
    public class TepeyollotFireball : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public ref float Timer => ref Projectile.ai[0];
        public NPC MountedTarget = null;
        public float OverallProgress => EaseOutCubic(Utils.GetLerpValue(0, 30, Timer, true));
        public Vector2 SpawnPos;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(14);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.MaxUpdates = 2;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.SetupImmnuity(30);
            Projectile.penetrate = 1;
        }
        public override void OnFirstFrame()
        {
            SpawnPos = Projectile.Center;
            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Timer++;
            Projectile.GetTargetSafe(out NPC target, canPassWall: true);
            if (MountedTarget.IsLegal())
                target = MountedTarget;
            if (target.IsLegal() && Timer > 30)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.Center.GetNormalVector2(target.Center) * 18f, .05f);
            }
            if (Timer < 30)
            {
                Vector2 safeDir = Projectile.velocity.ToSafeNormalize();
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (Projectile.Center.GetNormalVector2(SpawnPos + safeDir * 150)).RotatedBy(ToRadians(2)).ToSafeNormalize() * 22f, .1f);
            }
            if (Projectile.IsOutScreen())
                return;
            for (int i = 0; i < 2; i++)
                ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(3 * OverallProgress), Projectile.velocity * .85f, RandLerpColor(Color.OrangeRed, Color.Orange), 40, RandRotTwoPi, 1, 0.2f * Main.rand.NextFloat(.9f, 1.1f) * OverallProgress, true, BlendState.Additive);
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center.ToRandCirclePos(16 * OverallProgress), DustID.Torch, Projectile.velocity * .5f);
                d.noGravity = true;
                d.scale = Main.rand.NextFloat(.9f, 1.1f) * OverallProgress;
            }

            base.ProjAI();
        }
        public override bool? CanDamage()
        {
            return Timer > 30;
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            base.ModifyDamageHitbox(ref hitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[ProjectileID.DD2FlameBurstTowerT1Shot].Value;
            Texture2D starShape = LostbeltModAssets.Particle_SharpTear;
            Vector2 ori = tex.Size() / 2f;
            Vector2 starOri = starShape.Size() / 2f;
            int length = Projectile.oldPos.Length;
            float rotFix = -PiOver2;
            for (int i = 0; i < length; i++)
            {
                float p = (float)i / (length - 1);
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float opac = Lerp(1f, 0f, EaseOutCubic(p));
                float scale = Lerp(1f, .5f, EaseOutCubic(p)) * Projectile.scale * 1.5f * OverallProgress;

                float oldRotSharpTear = Projectile.oldRot[i] - PiOver2;
                Vector2 sharpScale = new Vector2(.5f, 1f) * Lerp(1, .6f, EaseOutCubic(p)) * Projectile.scale * OverallProgress;
                float opacSharp = Lerp(1, .0f, p);
                Color c2 = Color.Lerp(Color.Orange, Color.DarkRed, p);
                SB.FastDraw(starShape, oldPos, c2 * opacSharp, oldRotSharpTear, starOri, sharpScale);
                opacSharp = Lerp(1, 0, EaseOutCubic(p));
                c2 = Color.Lerp(Color.Orange, Color.OrangeRed, p);
                sharpScale = new Vector2(.4f, 1f) * Lerp(1, .8f, EaseOutCubic(p)) * Projectile.scale;
                SB.FastDraw(starShape, oldPos, c2.ToAddColor(50) * opacSharp, oldRotSharpTear, starOri, sharpScale * .90f);

                float oldRot = Projectile.oldRot[i] - rotFix;
                if (i == 0)
                {
                    Texture2D tex2 = LostbeltModAssets.Particle_ShinyOrb.Value;
                    Vector2 ori2 = tex2.Size() / 2f;
                    SB.FastDraw(tex2, oldPos, Color.OrangeRed.ToAddColor() * opac, oldRot, ori2, scale * .96f * new Vector2(.5f, 1f));
                }

                Color c = Color.Lerp(Color.White, Color.OrangeRed, EaseInOutQuad(p));
                SB.FastDraw(tex, oldPos, c * opac * opac, oldRot, ori, scale);
            }

            return false;
        }
    }
}
