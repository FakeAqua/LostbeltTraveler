using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Melee
{
    public class PanopticonPestleEssence : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public ref float Timer => ref Projectile.ai[0];
        public ref float SpawnProgress => ref Projectile.ai[1];
        public float OverallProgress => EaseOutCubic(Utils.GetLerpValue(0, 10 * Projectile.MaxUpdates, SpawnProgress, true));
        public Vector2 BeginTargetPosition = Vector2.Zero;
        public Vector2 FatherPosition = Vector2.Zero;
        public Projectile FatherProj = null;
        public int FatherProjIndex
        {
            get => (int)Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(24);
        }
        public override void ExSD()
        {
            Projectile.MaxUpdates = 5;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.SetupImmnuity(-1);
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            SpawnProgress++;
            Timer += ToRadians(3 * Projectile.direction);
            Vector2 offset = new Vector2(0, 15 * (float)Math.Cos(Timer)).RotatedBy(Projectile.rotation);
            Projectile p = Main.projectile[FatherProjIndex];
            if (p != null && p.type == ProjectileType<PanopticonPestleProj>() && p.owner == Projectile.owner)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (Projectile.Center.GetNormalVector2(p.Center) * 1f).ToSafeNormalize() * 8f, .05f);
            }
            if (Main.rand.NextBool(9))
                ECSParticle.ShinyCrossStarSmall(Projectile.Center.ToRandCirclePos(6), Projectile.velocity * 2f, Color.RoyalBlue, 20, 1, 0.35f, Main.rand.NextFloat(-.1f, .1f) * 0f);
        }
        public override bool? CanDamage()
        {
            return base.CanDamage();
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D starShape = TextureAssets.Projectile[ProjectileID.FairyQueenMagicItemShot].Value;
            Vector2 starOri = starShape.Size() / 2f;
            int length = Projectile.oldPos.Length;
            for (int i = length - 1; i >= 0; i--)
            {
                float p = (float)i / (length - 1);
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                float opac = Lerp(1f, 0f, EaseOutCubic(p));

                float oldRotSharpTear = Projectile.oldRot[i] - PiOver2;
                Vector2 sharpScale = new Vector2(1f, 1.1f) * Lerp(1, .6f, EaseOutCubic(p)) * Projectile.scale * OverallProgress;
                float opacSharp = Lerp(1, .0f, p);
                Color c2 = Color.Lerp(Color.LightSkyBlue, Color.RoyalBlue, p);
                SB.FastDraw(starShape, oldPos, c2 * opacSharp, oldRotSharpTear, starOri, sharpScale * 1.1f);
                opacSharp = Lerp(1, 0, EaseOutCubic(p));
                c2 = Color.Lerp(Color.SkyBlue, Color.CornflowerBlue, p);
                sharpScale = new Vector2(1f, 1.1f) * Lerp(1, .8f, EaseOutCubic(p)) * Projectile.scale * OverallProgress;
                SB.FastDraw(starShape, oldPos, c2.ToAddColor(50) * opacSharp, oldRotSharpTear, starOri, sharpScale * 1f);

                if (i == 0)
                {
                    Texture2D sharp = LostbeltModAssets.Particle_SharpTear;
                    Vector2 glowSharpScale = new Vector2(.10f, 1.5f) * Projectile.scale * OverallProgress;
                    SB.FastDraw(sharp, oldPos, Color.LightSkyBlue.ToAddColor(), 0, sharp.Size() / 2f, glowSharpScale);
                    SB.FastDraw(sharp, oldPos, Color.LightSkyBlue.ToAddColor(), PiOver2, sharp.Size() / 2f, glowSharpScale);
                    SB.FastDraw(starShape, oldPos, Color.White * opac * opac, oldRotSharpTear, starOri, sharpScale);
                }
            }
            return false;
        }
    }
}
