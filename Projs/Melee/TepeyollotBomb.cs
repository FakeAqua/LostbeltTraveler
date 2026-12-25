using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Melee
{
    public class TepeyollotBomb : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public NPC MountedCenter = null;
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting();
        }
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.timeLeft = 30;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.SetupImmnuity(10);
            Projectile.penetrate = -1;
        }
        public override void ProjAI()
        {
            if (MountedCenter.IsLegal())
            {
                Projectile.Center = MountedCenter.Center;
            }
            if (Projectile.CanSpawnChild())
            {
                if (Projectile.timeLeft % 6 == 0)
                {

                    Vector2 p = Projectile.Center;
                    ScarletSound(LostbeltSoundAssets.HymnFireball_Release, p, 1f, 1, .4f);
                    Vector2 laserVel = RandDirTwoPi * 16;
                    Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), p, laserVel,
                        ProjectileType<TepeyollotFireball>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
            }
            base.ProjAI();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 150; i++)
            {
                Vector2 dir = Vector2.One * Main.rand.NextFloat(0.1f, 4f);
                dir = dir.RotatedByRandom(MathHelper.TwoPi);
                Dust d = Dust.NewDustPerfect(target.Center, DustID.Torch, Velocity: dir, Scale: 1.5f);
                d.noGravity = true;
            }
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
