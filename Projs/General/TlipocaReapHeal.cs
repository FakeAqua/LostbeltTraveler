using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Metaballs;
using Terraria;

namespace LostbeltTraveler.Projs.General
{
    public class TlipocaReapHeal : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Typeless;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public ref float Timer => ref Projectile.ai[0];
        public int AttackType
        {
            get => (int)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }
        public bool IsHeal = false;
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 6;
            Projectile.penetrate = 1;
            Projectile.SetupImmnuity(-1);
            Projectile.timeLeft = 300;
        }
        public override void ProjAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (AttackType == 0)
            {
                float p = Utils.GetLerpValue(0, 15 * Projectile.MaxUpdates, Timer, true);
                for (int i = 0; i < 2; i++)
                    BloodyMetaball.SpawnParticle(Projectile.Center.ToRandCirclePos(7), Projectile.SafeDir() * p, Lerp(0.21f, 0.12f, p), Projectile.velocity.ToRotation(), false);
                BloodyMetaball.SpawnParticle(Projectile.Center.ToRandCirclePos(2), Projectile.SafeDir(), 0.10f * (EaseOutBack(p)), Projectile.rotation, true);
                Projectile.velocity *= .98f;
                Timer++;
                if (Timer > Projectile.MaxUpdates * 20)
                {
                    Timer = 0;
                    AttackType = 1;
                    Projectile.timeLeft = 600;
                    Projectile.netUpdate = true;
                }
            }
            if (AttackType == 1)
            {
                float p = Utils.GetLerpValue(0, Projectile.MaxUpdates * 30, Timer, true);
                float angle = Lerp(1, 90, p);
                float st = Lerp(0, 35, p);
                Timer++;
                for (int i = 0; i < 2; i++)
                    BloodyMetaball.SpawnParticle(Projectile.Center.ToRandCirclePos(7), Projectile.SafeDir(), 0.12f, Projectile.velocity.ToRotation(), false);
                BloodyMetaball.SpawnParticle(Projectile.Center, Projectile.SafeDir(), Lerp(0.12f, 0.17f, p), Projectile.rotation, true);
                Projectile.HomingTarget(Owner.Center, -1, Lerp(6, 9, p), st, angle);
                if (Projectile.Hitbox.Intersects(Owner.Hitbox))
                {
                    Owner.ScarletHeal((int)Projectile.ai[2]);
                    Projectile.Kill();
                }

            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 15; i++)
            {
                Vector2 spawnVec = (Projectile.velocity).RotateRandom(0.3f) * Main.rand.NextFloat(0.1f, 1.6f) * 1.5f;
                BloodyMetaball.SpawnParticle(Projectile.Center, spawnVec, Main.rand.NextFloat(0.15f, 0.23f) * 2f, spawnVec.ToRotation(), false);
            }
        }
        public override bool? CanDamage()
        {
            return false;
        }
    }
}
