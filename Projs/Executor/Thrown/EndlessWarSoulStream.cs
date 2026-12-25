using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Items.Weapons.Executor.Thrown;
using System.Collections.Generic;
using Terraria;

namespace LostbeltTraveler.Projs.Executor.Thrown
{
    public class EndlessWarSoulStream : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Executor;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public Vector2 OldPos;
        public int MaxLife = 240;
        public float LaserLength = 2000;
        public int Time = 0;
        public int FatherIndex
        {
            get => (int)Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void ExSD()
        {
            Projectile.width = 128;
            Projectile.height = 128;
            Projectile.extraUpdates = 0;
            Projectile.friendly = true;
            Projectile.timeLeft = MaxLife;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 3;
            base.ExSD();
        }
        public override void OnFirstFrame()
        {
            Projectile p = Main.projectile[FatherIndex];
            ScarletSound(LostbeltSoundAssets.EndlessWar_SoulStream, Projectile.Center, 1f);
            if (p.type != ProjectileType<EndlessWarSmasher>() || !p.active || !Owner.IsHolding<EndlessWar>() || Owner.CCed || Owner.dead || p.owner != Projectile.owner)
            {
                Projectile.Kill();
                return;
            }
            Vector2 PosOffset = p.rotation.ToRotationVector2() * 45;
            Projectile.scale = 0f;
            Projectile.velocity = p.rotation.ToRotationVector2();
            Projectile.Center = p.Center + PosOffset;
            Projectile.rotation = p.rotation;
            Projectile.scale = Lerp(Projectile.scale, 1f, 0.08f);
            ScreenShakeSystem.AddScreenShakes(Projectile.Center, 250, 180, Projectile.rotation, 0.01f, true, 1000);
            for (int i = 0; i < 8; i++)
            {
                Color color = RandLerpColor(Color.SkyBlue, Color.LightSkyBlue);
                new NoiseShockRing(Projectile.Center, Vector2.Zero, color, 120, 1f, 1.58f + i * 0.12f, Projectile.whoAmI, Vector2.Zero, true).Spawn();
            }
        }

        public override void ProjAI()
        {
            Time++;
            Projectile Father = Main.projectile[FatherIndex];
            if (Father.type != ProjectileType<EndlessWarSmasher>() || !Father.active || !Owner.IsHolding<EndlessWar>() || Owner.CCed || Owner.dead || Father.owner != Projectile.owner)
            {
                Projectile.Kill();
                return;
            }
            Vector2 PosOffset = Father.rotation.ToRotationVector2() * 45;
            Projectile.Center = Father.Center + PosOffset;
            Projectile.velocity = Father.rotation.ToRotationVector2() * 1;
            Projectile.rotation = Father.rotation;
            Projectile.scale = Lerp(Projectile.scale, 1.2f, 0.08f);
            float CutMult = .5f;
            #region 生成组成主光束的粒子
            int Timeleft5 = 5;
            for (int i = 0; i < LaserLength; i += 40)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i + Main.rand.NextVector2Circular(66, 66);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;

                Color color = RandLerpColor(Color.LightSkyBlue, Color.SkyBlue);
                new TrailGlowBall(Spawn, Projectile.velocity * 6, color, Main.rand.Next(45, 65), 0.08f, true).Spawn();
                Spawn = Projectile.Center + Projectile.velocity * i + Main.rand.NextVector2Circular(80, 80);
                color = RandLerpColor(Color.LightSkyBlue, Color.SkyBlue);
                new LightningParticle(Spawn, Projectile.velocity * 6, color, 45, Projectile.rotation, .23f, 1).Spawn();
            }
            for (int i = 0; i < LaserLength; i += 20)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i + new Vector2(12, -45).RotatedBy(Projectile.rotation) + Main.rand.NextVector2Circular(3, 3);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;

                Color color = RandLerpColor(Color.LightSkyBlue, Color.LightSkyBlue);
                new LightningGlow(Spawn, Projectile.velocity * 3, color, Timeleft5, 1).Spawn();
            }
            for (int i = 0; i < LaserLength; i += 20)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i + new Vector2(12, 45).RotatedBy(Projectile.rotation) + Main.rand.NextVector2Circular(3, 3);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;
                Color color = RandLerpColor(Color.LightSkyBlue, Color.LightSkyBlue);
                new LightningGlow(Spawn, Projectile.velocity * 3, color, Timeleft5, 1).Spawn();
            }
            for (int i = 0; i < LaserLength; i += 20)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i + Main.rand.NextVector2Circular(56, 56);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;
                Color color = RandLerpColor(Color.Black, Color.MidnightBlue);
                new FusableBall(Spawn, Projectile.velocity * 3, color, Timeleft5, 1f, new Vector2(1f, 0.3f)).SpawnToPriority();
            }
            for (int i = 0; i < LaserLength; i += 40)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i + Main.rand.NextVector2Circular(74, 74);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;
                //Color color = RandLerpColor(Color.White, Color.RoyalBlue);
                Color color = RandLerpColor(Color.SkyBlue, Color.RoyalBlue);
                //ECSParticle.SmokeParticle(Spawn, Projectile.velocity * 3, color, 45, RandRotTwoPi, 1, 1f, Main.rand.NextBool(),BlendState.Additive);
                new ShinyCrossStar(Spawn, Projectile.velocity * 3, color, 45, RandRotTwoPi, 1, .5f).SpawnToPriority();
                //new Fire(Spawn, Projectile.velocity * 3, color, 45, Main.rand.NextFloat(MathHelper.TwoPi), 1f, 0.5f).SpawnToPriority();
            }
            #endregion
            #region 生成边缘的粒子
            for (int i = 0; i < LaserLength; i += 400)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i - Projectile.velocity * 200 + Main.rand.NextVector2Circular(256, 42).RotatedBy(Projectile.rotation) + new Vector2(0, 36);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;
                Color color = RandLerpColor(Color.White, Color.SkyBlue);
                new FusableBall(Spawn, Projectile.velocity * 12, color, Main.rand.Next(60, 90), 1f, new Vector2(1f, 0f)).Spawn();
            }
            for (int i = 0; i < LaserLength; i += 400)
            {
                Vector2 Spawn = Projectile.Center + Projectile.velocity * i - Projectile.velocity * 200 + Main.rand.NextVector2Circular(256, 42).RotatedBy(Projectile.rotation) + new Vector2(0, -36);
                if (LostbeltMethods.OutOffScreen(Spawn, CutMult))
                    continue;
                Color color = RandLerpColor(Color.White, Color.SkyBlue);
                new FusableBall(Spawn, Projectile.velocity * 12, color, Main.rand.Next(60, 90), 1f, new Vector2(1f, 0f)).Spawn();
            }
            #endregion
            base.ProjAI();
        }
        public void GenStarLine(Vector2 BeginPos, Vector2 EndPos, float GenStep)
        {
            for (int i = 0; i < GenStep; i++)
            {
                Vector2 SpawnVector = Vector2.Lerp(BeginPos, EndPos, i / GenStep);
                new TrailGlowBall(SpawnVector, Vector2.Zero, Color.RoyalBlue, 40, .08f).Spawn();
                //ECSParticle.TurbulenceShinyOrb(SpawnVector, 1, Color.LightSkyBlue, 40, 1, 0.2f,RandRotTwoPi,.6f);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            base.DrawBehind(index, behindNPCsAndTiles, behindNPCs, behindProjectiles, overPlayers, overWiresUI);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = float.NaN;
            Vector2 beamEndPos = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * LaserLength;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, beamEndPos, 100f, ref _);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
