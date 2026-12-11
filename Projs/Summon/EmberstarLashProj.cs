using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Summon
{
    public class EmberstarLashProj : LostbeltProjs
    {
        public override EnumDamageClass Category => EnumDamageClass.Summon;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }
        public override void ExSD()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.Segments = 17;
            Projectile.WhipSettings.RangeMultiplier = 1.2f;
            Projectile.SetupImmnuity(30);
        }
        public ref float Timer => ref Projectile.ai[0];
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }
        public override void ProjAI()
        {
            List<Vector2> controlPoints = [];
            Projectile.FillWhipControlPoints(Projectile, controlPoints);
            if (controlPoints.Count > 0)
            {
                Vector2 whipEnd = controlPoints[^1];
                int dustCount = Main.rand.Next(1, 2);
                for (int i = 0; i < dustCount; i++)
                {
                    Vector2 velocity = Main.rand.NextVector2Circular(1.2f, 1.2f);
                    float scale = Main.rand.NextFloat(0.8f, 1.8f);
                    int dust = Dust.NewDust(whipEnd, 0, 0, DustID.Torch, velocity.X, velocity.Y, 100, new Color(80, 0, 0), scale);
                    Main.dust[dust].noGravity = true;
                }
            }
            base.ProjAI();
        }
        private static void DrawLine(List<Vector2> list)// 绘制鞭子线
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.Green);
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = [];
            Projectile.FillWhipControlPoints(Projectile, list);

            DrawLine(list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 pos = list[0];

            for (int i = 0; i < list.Count - 1; i++)
            {
                Rectangle frame = new(0, 0, 18, 18); // 鞭子手柄
                Vector2 origin = new(9, 8); // 玩家手开始位置相对于图像左上角的偏移。
                float scale = 1;

                if (i == list.Count - 2)//末端
                {
                    frame.Y = 74; // 头起始
                    frame.Height = 18; // 头
                    Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
                    float t = Timer / timeToFlyOut;
                    scale = MathHelper.Lerp(0.5f, 1.2f, Utils.GetLerpValue(0.1f, 0.7f, t, true) * Utils.GetLerpValue(0.9f, 0.7f, t, true));
                }
                else if (i > 10)
                {
                    // 3
                    frame.Y = 58;
                    frame.Height = 16;
                }
                else if (i > 5)
                {
                    // 2
                    frame.Y = 42;
                    frame.Height = 16;
                }
                else if (i > 1)
                {
                    // 1
                    frame.Y = 26;
                    frame.Height = 16;
                }

                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates());

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale * 1f, flip, 0);

                pos += diff;
            }
            return false;
        }
    }
}
