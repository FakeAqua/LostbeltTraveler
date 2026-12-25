using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Magic
{
    public class AbyssalWorldBolt : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public List<int> FishPickList =
        [
            ItemID.Bass,
            //ItemID.Honeyfin,
            //ItemID.Ebonkoi,
            //ItemID.Hemopiranha,
            //ItemID.Prismite,
            //ItemID.AmanitaFungifin,
            //ItemID.FrostMinnow,
            ItemID.Tuna,
            ItemID.ArmoredCavefish
        ];
        public int FishTypes
        {
            get => (int)Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }
        public override void SetStaticDefaults()
        {
            Projectile.ToTrailSetting(7);
        }
        public override void ExSD()
        {
            Projectile.extraUpdates = 8;
            Projectile.width = Projectile.height = 16;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 50;
            Projectile.penetrate = 1;
        }
        public override void OnFirstFrame()
        {
            int count = FishPickList.Count;
            FishTypes = FishPickList[Main.rand.Next(0, count)];
        }
        public override void ProjAI()
        {
            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Item[FishTypes].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float rotFix = Projectile.spriteDirection > 0 ? 0 : Pi;
            SpriteEffects flipSprite = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotation = Projectile.rotation + rotFix;
            SB.FastDraw(tex, drawPos, Color.White, rotation, tex.Size() / 2f, Projectile.scale, flipSprite);
            return false;
        }
    }
}
