using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Magic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace LostbeltTraveler.Projs.Magic
{
    public class LeafStormHeldProj : LostbeltFloatingBook
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override int OriginalItemID => ItemType<LeafStorm>();
        public override string Texture => GetInstance<LeafStorm>().Texture;
        public override void ExSD()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.tileCollide = true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }
        public override void HandleLeftAttack()
        {
            if (!Projectile.CanSpawnChild())
                return;
            if ((Timer % (AttackSpeed / 2) == 0))
            {
                Vector2 dir = Owner.GetToMouseVector2(Projectile.Center);
                for (int i = -1; i < (2); i++)
                {
                    Vector2 randomVelocity = dir.ToSafeNormalize().RotatedByRandom(ToRadians(12.5f)) * Main.rand.NextFloat(0.88f, 1.12f);
                    Projectile proj = Projectile.NewProjectileDirect(Owner.GetSource_ItemUse(Owner.HeldItem), Projectile.Center, randomVelocity* 8, ProjectileType<LeafStormLeaf>(), Projectile.originalDamage, Projectile.knockBack, Owner.whoAmI);
                }
                ScarletSound(LostbeltSoundAssets.Shotgun_EvaAuto, Projectile.Center);
                for (int i = 0; i < 8; i++)
                    ECSParticle.SmokeParticle(Projectile.Center + new Vector2(0, 20 * Main.rand.NextFloat(-1, 1)), dir.ToRandVelocity(ToRadians(16), 1, 16f),
                        RandLerpColor(Color.GreenYellow, Color.LimeGreen), 45, RandRotTwoPi, 1, 0.54f, false, BlendState.Additive);
                for (int i = 0; i < 8; i++)
                    ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f) + new Vector2(0, 20 * Main.rand.NextFloat(-1, 1)), dir.ToRandVelocity(ToRadians(16), 1, 16),
                        RandLerpColor(Color.GreenYellow, Color.LimeGreen), 45, RandRotTwoPi, .81f, .4f, true, BlendState.Additive);
                for (int i = 0; i < 8; i++)
                    ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f) + new Vector2(0, 20 * Main.rand.NextFloat(-1, 1)), dir.ToRandVelocity(ToRadians(16), 1, 16),
                        RandLerpColor(Color.GreenYellow, Color.LimeGreen), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .64f, 0.4f, BlendState.Additive);
            }
            if (Timer > AttackSpeed)
            {
            if (!(Owner.CheckMana(Owner.HeldItem, (int)(Owner.HeldItem.mana * Owner.manaCost), true, false) && Projectile.FinalUpdate()))
                return;

                Timer = 0;
            }

            base.HandleLeftAttack();
        }
        protected override void GlobalReset()
        {
            base.GlobalReset();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            float progress1 = EaseOutBack(Helper.GetAniProgress(0));
            float progress2 = EaseOutBack(Helper.GetAniProgress(1));
            float globalTimeProgress = Lerp(0.95f, 1.05f, (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 0.5f)));
            Texture2D tex = Projectile.GetTexture();
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float rotation = Projectile.rotation - PiOver4+ (Projectile.spriteDirection == -1 ? Pi+PiOver2 : 0);
            Vector2 origin = tex.Size() / 2;
            Vector2 realDrawPos = drawPos;
            SpriteEffects se = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            for (int i = 0; i < 16; i++)
                SB.Draw(tex, realDrawPos + (TwoPi / 16f * i).ToRotationVector2() * 1.2f * progress2, null, Color.LimeGreen.ToAddColor() * progress2, rotation, origin, Projectile.scale * progress2, se, 0);
            SB.Draw(tex, realDrawPos, null, Color.Lerp(Color.Transparent, Color.White, progress1), rotation, origin, Projectile.scale * progress1, se, 0);
            //return base.PreDraw(ref lightColor);
            SB.EnterShaderArea();
            tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
            float ringScale = progress2 * 0.23f * Projectile.scale;
            SB.FastDraw(tex, pos, Color.GreenYellow* .85f, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.LimeGreen* .85f, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            tex = LostbeltModAssets.Particle_CrossGlow.Value;
            SB.FastDraw(tex, pos, Color.GreenYellow* .55f, 0, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.LimeGreen* .55f, 0 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            SB.EndShaderArea();
            return false;
        }
    }
}
