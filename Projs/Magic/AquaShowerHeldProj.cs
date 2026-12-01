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
    public class AquaShowerHeldProj:LostbeltFloatingBook
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override int OriginalItemID => ItemType<AquaShower>();
        public override string Texture => GetInstance<AquaShower>().Texture;
        public int Count = 0;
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
            if (Timer % (AttackSpeed / 3) == 0)
            {

                Vector2 dir = Owner.GetToMouseVector2(Projectile.Center);
                for (int i = 0; i < (2); i++)
                {
                    //Vector2 randomVelocity = dir.ToSafeNormalize().RotatedByRandom(ToRadians(12.5f)) * Main.rand.NextFloat(0.88f, 1.12f);
                    if (i == 0)
                    {
                        Projectile proj = Projectile.NewProjectileDirect(Owner.GetSource_ItemUse(Owner.HeldItem),
                            Projectile.Center, dir.ToRandVelocity(ToRadians(5f)).ToSafeNormalize() * 18, ProjectileType<AquaShowerLiquid>(), Projectile.originalDamage, Projectile.knockBack, Owner.whoAmI);
                    }
                    else
                    {
                        Projectile proj = Projectile.NewProjectileDirect(Owner.GetSource_ItemUse(Owner.HeldItem),
                                               Projectile.Center, dir.ToRandVelocity(ToRadians(15), 1, 1.1f).ToSafeNormalize() * 18, ProjectileType<AquaShowerLiquid>(), Projectile.originalDamage, Projectile.knockBack, Owner.whoAmI);
                    }
                }
                ScarletSound(LostbeltSoundAssets.Gaia_Staff, Projectile.Center, 0.6f, 1, 0.4f);
                for (int i = 0; i < 4; i++)
                    ECSParticle.SmokeParticle(Projectile.Center + new Vector2(0, 20 * Main.rand.NextFloat(-1, 1)), dir.ToRandVelocity(ToRadians(16), 1, 16f),
                        RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, RandRotTwoPi, 1, 0.54f, false, BlendState.Additive);
                for (int i = 0; i < 4; i++)
                    ECSParticle.LiliesFire(Projectile.Center.ToRandCirclePos(2f) + new Vector2(0, 20 * Main.rand.NextFloat(-1, 1)), dir.ToRandVelocity(ToRadians(16), 1, 16),
                        RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, RandRotTwoPi, .81f, .4f, true, BlendState.Additive);
                for (int i = 0; i < 4; i++)
                    ECSParticle.ShinyCrossStarECS(Projectile.Center.ToRandCirclePos(1.2f) + new Vector2(0, 20 * Main.rand.NextFloat(-1, 1)), dir.ToRandVelocity(ToRadians(16), 1, 16),
                        RandLerpColor(Color.RoyalBlue, Color.SkyBlue), 45, 1, Main.rand.NextFloat(.85f, 1.15f) * .64f, 0.4f, BlendState.Additive);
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
            if (Timer < AttackSpeed)
                Timer++;
            base.GlobalReset();
        }
        public override bool PreDraw(ref Color lightColor)
        {
                        float progress1 = EaseOutBack(Helper.GetAniProgress(0));
            float progress2 = EaseOutBack(Helper.GetAniProgress(1));
            float globalTimeProgress = Lerp(0.95f, 1.05f, (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 0.5f)));
            Texture2D tex = Projectile.GetTexture();
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2;
            Vector2 realDrawPos = drawPos;
            SpriteEffects se = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float rotation = Projectile.rotation - PiOver4+ (Projectile.spriteDirection == -1 ? Pi+PiOver2 : 0);
            for (int i = 0; i < 16; i++)
                SB.Draw(tex, realDrawPos + (TwoPi / 16f * i).ToRotationVector2() * 1.2f * progress2, null, Color.RoyalBlue.ToAddColor() * progress2, rotation, origin, Projectile.scale * progress2, se, 0);
            SB.Draw(tex, realDrawPos, null, Color.Lerp(Color.Transparent, Color.White, progress1), rotation, origin, Projectile.scale * progress1, se, 0);
            //return base.PreDraw(ref lightColor);
            SB.EnterShaderArea();
            tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rot = Main.GlobalTimeWrappedHourly * 0.32f + Projectile.rotation;
            float ringScale = progress2 * 0.23f * Projectile.scale;
            SB.FastDraw(tex, pos, Color.RoyalBlue*.85f, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.CornflowerBlue*.85f, rot+PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            tex = LostbeltModAssets.Particle_CrossGlow.Value;
            SB.FastDraw(tex, pos, Color.RoyalBlue*.55f, 0, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.CornflowerBlue*.55f, 0+PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            SB.EndShaderArea();

            return false;
        }
    }
}
