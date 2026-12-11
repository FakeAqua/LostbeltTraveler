using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Graphics.Particles;
using LostbeltTraveler.Globals.Handlers;
using LostbeltTraveler.Items.Weapons.Magic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace LostbeltTraveler.Projs.Magic
{
    public class VineNecklaceHeldProj : LostbeltFloatingBook
    {
        public override string Texture => GetInstance<VineNecklace>().Texture;
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override int OriginalItemID => ItemType<VineNecklace>();
        public override int ExtraUpdates => 2;
        public override void OnFirstFrame()
        {
            Timer = (int)(AttackSpeed * .9f);
            base.OnFirstFrame();
        }
        public override void HandleLeftAttack()
        {
            if (!Projectile.CanSpawnChild())
                return;

            if (Timer < AttackSpeed)
                return;
            if (!(Owner.CheckMana(Owner.HeldItem, (int)(Owner.HeldItem.mana * Owner.manaCost), true, false) && Projectile.FinalUpdate()))
                return;

            for(int i =0;i<2;i++)
            {
                int dmg = Owner.GetWeaponDamage(Owner.HeldItem);
                Projectile proj = Projectile.NewProjectileDirect(Owner.GetSource_ItemUse(Owner.HeldItem), Projectile.Center, RandDirTwoPi*7f, ProjectileType<VineNecklaceBullet>(), dmg, Projectile.knockBack, Projectile.owner);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(4.4f, 8.8f)*.72f;
                new SmokeParticle(pos, dVel, RandLerpColor(Color.Olive, Color.LimeGreen), 40, RandRotTwoPi, 1f, 0.20f * Main.rand.NextFloat(0.50f, 1.1f), RandBoolen()).Spawn();
            }
            for (int i = 0; i < 8; i++)
            {

                Vector2 pos = Projectile.Center;
                Vector2 dVel = RandDirTwoPi* Main.rand.NextFloat(4.4f, 4.8f)*.72f;
                new ShinyOrbHard(pos, dVel, RandLerpColor(Color.LimeGreen, Color.Olive), 40, Main.rand.NextFloat(0.4f, 0.8f)).Spawn();
            }

            ScarletSound(SoundID.DD2_FlameburstTowerShot, Projectile.Center);
            Timer = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            float progress1 = EaseOutBack(Helper.GetAniProgress(0));
            float progress2 = EaseOutBack(Helper.GetAniProgress(1));
            Texture2D tex = Projectile.GetTexture();
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2;
            Vector2 realDrawPos = drawPos;
            SpriteEffects se = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SB.Draw(tex, realDrawPos, null, Color.Lerp(Color.Transparent, Color.White, progress1), 0, origin, Projectile.scale * progress1, se, 0);
            SB.EnterShaderArea();
            tex = LostbeltModAssets.Particle_OpticalLineGlow.Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rot = Main.GlobalTimeWrappedHourly * 0.32f + 0;
            float ringScale = progress2 * 0.18f * Projectile.scale;
            SB.FastDraw(tex, pos, Color.Olive* .85f, rot, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.LimeGreen * .85f, rot + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            tex = LostbeltModAssets.Particle_CrossGlow.Value;
            SB.FastDraw(tex, pos, Color.Olive* .55f, 0, tex.Size() / 2f, ringScale, 0);
            SB.FastDraw(tex, pos, Color.LimeGreen * .55f, 0 + PiOver2, tex.Size() / 2f, ringScale * .96f, 0);
            SB.EndShaderArea();

            return false;
        }
    }
}
