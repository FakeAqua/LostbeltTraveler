using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.General
{
    internal class WanderingHealingShuriken : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Typeless;
        public override string Texture => GetVanillaAssetPath(VanillaAsset.Item, ItemID.Shuriken);
        public float OverallProgress = 0;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(16);
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.SetupImmnuity(1);
            Projectile.timeLeft = 600;
        }
        public override void ProjAI()
        {
            OverallProgress = Lerp(OverallProgress, 1f, 0.2f);
            Projectile.rotation += 0.2f * Projectile.XSignValue();
            if (Projectile.IsOutScreen())
                return;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile.GetProjDrawData(out Texture2D projTex, out Vector2 _, out Vector2 ori);
            int length = Projectile.oldPos.Length;
            for (int i = 0; i < length; i++)
            {
                float p = (float)i / (length - 1);
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float opac = Lerp(1f, 0f, EaseOutCubic(p));
                float scale = Lerp(1f, .5f, EaseOutCubic(p)) * Projectile.scale * 1f * OverallProgress;

                float oldRot = Projectile.oldRot[i];

                Color c = Color.Lerp(Color.White, Color.Silver, EaseInOutQuad(p));
                SB.FastDraw(projTex, oldPos, c * opac * opac, oldRot, ori, scale);

            }
            return false;
        }
    }
}
