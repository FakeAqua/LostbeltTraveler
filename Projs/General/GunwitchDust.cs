using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using ReLogic.Content;
using System.Xml.Schema;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.General
{
    public class GunwitchDust : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Typeless;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public Vector2 TargetPos = Vector2.Zero;
        public Vector2 BeginPos = Vector2.Zero;
        public float LaserLength => Vector2.Distance(BeginPos, TargetPos);
        public ref float Timer => ref Projectile.ai[0];
        public float TimeProgress = 0;
        public int Time = 0;
        public Vector2 OldPos;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1600;
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.SetupImmnuity(10);
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2400;
        }
        public override void OnFirstFrame()
        {
            TargetPos = BeginPos = Projectile.Center;
            Projectile.rotation = Projectile.velocity.ToRotation();
            ScarletSound(LostbeltSoundAssets.Misc_ManaClearUse, Projectile.Center, .5f, 1, .5f);

        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.tileCollide = false;
            Timer = 160;
            return false;
        }

        public override void ProjAI()
        {
            TargetPos = Projectile.Center;
            Timer++;
            bool activeDust = Timer > 160f || LaserLength > 1600f;
            if (activeDust)
            {
                if (Time == 0)
                {
                    ScarletSound(LostbeltSoundAssets.Dream_Toss, Owner.Center);
                }
                Projectile.velocity *= 0;
                if (Projectile.timeLeft < 50)
                {
                    TimeProgress = Utils.GetLerpValue(0, 50, Projectile.timeLeft, true);
                }
                else
                {
                    Time++;
                    TimeProgress = Utils.GetLerpValue(0, 10, Time, true);
                }
            }
            float length = LaserLength;
            Vector2 dir = Projectile.rotation.ToRotationVector2();
            if (!activeDust)
                return;
            for (int i = 0; i < LaserLength; i+=450)
            {
                Vector2 pos = BeginPos + Projectile.rotation.ToRotationVector2() * length * Main.rand.NextFloat() + Main.rand.NextVector2Circular(2, 30).RotatedBy(Projectile.rotation);
                if (LostbeltMethods.OutOffScreen(pos))
                    continue;
                ECSParticle.ShinyCrossStarECS(pos, dir * Main.rand.NextFloat(.49f, 1.1f) * 3, RandLerpColor(Color.HotPink, Color.SkyBlue), 50, 1, Main.rand.NextFloat(.9f, 1.1f) * .5f, .2f);
            }
            for (int i = 0; i < LaserLength; i+=350)
            {
                Vector2 pos = BeginPos + Projectile.rotation.ToRotationVector2() * length * Main.rand.NextFloat() + Main.rand.NextVector2Circular(2, 30).RotatedBy(Projectile.rotation);
                if (LostbeltMethods.OutOffScreen(pos))
                    continue;
                Dust d = Dust.NewDustPerfect(pos, DustID.CrystalSerpent_Pink, dir * Main.rand.NextFloat(.5f, 1.1f) * 3);
                d.noGravity = true;
            }
            for (int i = 0; i < LaserLength; i+=450)
            {
                Vector2 pos = BeginPos + Projectile.rotation.ToRotationVector2() * length * Main.rand.NextFloat() + Main.rand.NextVector2Circular(2, 30).RotatedBy(Projectile.rotation);
                if (LostbeltMethods.OutOffScreen(pos))
                    continue;
                ECSParticle.ShinyCrossStarSmall(pos, dir * Main.rand.NextFloat(.5f, 1.1f) * 3, RandLerpColor(Color.HotPink, Color.SkyBlue), 50, 1, Main.rand.NextFloat(.9f, 1.1f) * .35f, 0, BlendState.Additive);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            bool activeDust = Timer > 160f || LaserLength > 1600f;
            if (activeDust)
                return LostbeltMethods.LineThroughRect(BeginPos, TargetPos, targetHitbox, 30);
            else
                return false;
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
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            SB.EnterShaderArea();
            DrawLaser(LostbeltModAssets.Trail_TerraRayFlow.Texture, Color.SkyBlue, 0.09f);
            DrawLaser(LostbeltModAssets.Trail_ManaStreakShiny.Texture, Color.HotPink * .8f, 0.06f);
            SB.EndShaderArea();

            return false;
        }
        public void DrawLaser(Asset<Texture2D> Trails, Color colro, float height = 0.2f, float op = 0.1f, int Speed = -50)
        {
            Asset<Texture2D> trail = Trails;
            float TextureHeight = trail.Height();
            float TextureWidth = trail.Width();
            Effect shader = LostbeltShaderAssets.StandardFlowShader;
            shader.Parameters["LaserTextureSize"].SetValue(trail.Size());
            shader.Parameters["targetSize"].SetValue(new Vector2(LaserLength, TextureHeight));
            shader.Parameters["uTime"].SetValue(Main.GlobalTimeWrappedHourly * Speed);
            shader.Parameters["uColor"].SetValue(colro.ToVector4() * Projectile.Opacity);
            shader.Parameters["uFadeoutLength"].SetValue(op);
            shader.Parameters["uFadeinLength"].SetValue(op);
            shader.CurrentTechnique.Passes[0].Apply();

            Vector2 orig = new(0, TextureHeight / 2);
            float xScale = LaserLength / TextureWidth;
            SB.Draw(trail.Value, BeginPos - Main.screenPosition, null, Color.White, Projectile.rotation, orig, new Vector2(xScale, height * 3 * Lerp(.15f, 1f, TimeProgress)), SpriteEffects.None, 0);
        }

    }
}
