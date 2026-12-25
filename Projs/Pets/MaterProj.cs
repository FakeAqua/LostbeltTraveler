using LostbeltTraveler.Buffs.Pets;
using LostbeltTraveler.Globals.Classes;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace LostbeltTraveler.Projs.Pets
{
    public class MaterProj : LostbeltPetProjs
    {
        public override int LinkedBuff => BuffType<MaterBuff>();
        public int SkeletonHandCount = 6;
        public float SkeletonHandSpiningRotationOffset(int index, int max) => TwoPi / max * index;
        public void ModifySkeletonHandInfomation(int index, int max, ref Vector2 offset, out SpriteEffects effect, out float rotatingSpeed, out float angle)
        {
            rotatingSpeed = max - index;
            effect = SpriteEffects.None;
            offset.Y = Lerp(-24, 24, index / 2 / (max / 2f - 1));
            angle = Lerp(-0.35f, 0.35f, index / 2 / (max / 2f - 1));
            if (index % 2 == 1)
            {
                effect = SpriteEffects.FlipHorizontally;
                offset.X *= -1;
                rotatingSpeed *= -1;
                angle *= -1;
            }
        }
        public override void SetStaticDefaults()
        {
            LostbeltMethods.PetStaticDefaultsCommon(Type, 7 + SkeletonHandCount);
            ProjectileID.Sets.CharacterPreviewAnimations[Type] =
               ProjectileID.Sets.SimpleLoop(0, 5, 5)
               .WithOffset(4f, -16f)
               .WithCode(DelegateMethods.CharacterPreview.FloatAndSpinWhenWalking);
        }
        public override void SetDefaults()
        {
            LostbeltMethods.PetDefaultsCommon(Projectile, 20, 20);
        }
        public override void PetAI()
        {
            LostbeltMethods.PetCommonBuffCheck(Projectile, LinkedBuff);
            if (Projectile.ai[0] == -1f || Projectile.ai[0] == -2f)
                Projectile.timeLeft = 2;


            Player player3 = Main.player[Projectile.owner];
            float num66 = 0.15f;
            Projectile.tileCollide = false;
            int num67 = 150;
            Vector2 center = Projectile.Center;
            float num68 = player3.Center.X - center.X;
            float num69 = player3.Center.Y - center.Y;
            num69 -= 65f;
            num68 -= 30 * player3.direction;
            float num70 = (float)Math.Sqrt(num68 * num68 + num69 * num69);
            float num71 = 8f;
            float num72 = num70;
            float num73 = 2000f;
            bool num74 = num70 > num73;

            if (num70 < num67
                && player3.velocity.Y == 0f
                && Projectile.position.Y + Projectile.height <= player3.position.Y + player3.height
                && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height)
                && Projectile.velocity.Y < -6f)
                Projectile.velocity.Y = -6f;

            if (num70 < 10f)
            {
                Projectile.velocity *= 0.9f;
                if (Projectile.velocity.Length() < 0.5f)
                    Projectile.velocity = Vector2.Zero;

                num66 = 0f;
            }
            else
            {
                if (num70 > num67)
                {
                    num66 = 0.2f;
                    num71 = 12f;
                }

                num70 = num71 / num70;
                num68 *= num70;
                num69 *= num70;
            }

            if (num74)
            {
                int num75 = 234; // 60

                for (int n = 0; n < 12; n++)
                {
                    float speedX5 = 1f - Main.rand.NextFloat() * 2f;
                    float speedY5 = 1f - Main.rand.NextFloat() * 2f;
                    int num76 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num75, speedX5, speedY5);
                    Main.dust[num76].noLightEmittence = true;
                    Main.dust[num76].noGravity = true;
                }

                Projectile.Center = player3.Center;
                Projectile.velocity = Vector2.Zero;
                if (Main.myPlayer == Projectile.owner)
                    Projectile.netUpdate = true;
            }

            if (Projectile.velocity.X < num68)
            {
                Projectile.velocity.X += num66;
                if (Projectile.velocity.X < 0f)
                    Projectile.velocity.X += num66;
            }

            if (Projectile.velocity.X > num68)
            {
                Projectile.velocity.X -= num66;
                if (Projectile.velocity.X > 0f)
                    Projectile.velocity.X -= num66;
            }

            if (Projectile.velocity.Y < num69)
            {
                Projectile.velocity.Y += num66;
                if (Projectile.velocity.Y < 0f)
                    Projectile.velocity.Y += num66;
            }

            if (Projectile.velocity.Y > num69)
            {
                Projectile.velocity.Y -= num66;
                if (Projectile.velocity.Y > 0f)
                    Projectile.velocity.Y -= num66;
            }

            Projectile.direction = -player3.direction;
            Projectile.spriteDirection = -Projectile.direction;
            int num77 = 100;
            if (num72 >= num67)
            {
                Projectile.rotation += 0.5f;
                if (Projectile.rotation > (float)Math.PI * 2f)
                    Projectile.rotation -= (float)Math.PI * 2f;

                Projectile.frame = 6;
                Projectile.frameCounter = 0;

                Projectile.localAI[0] += 3f;
                if (Projectile.localAI[0] > num77)
                    Projectile.localAI[0] = num77;

                return;
            }

            Projectile.rotation *= 0.95f;
            if (Projectile.rotation < 0.05f)
                Projectile.rotation = 0f;

            Projectile.frameCounter++;

            Projectile.localAI[0] -= 3f;
            if (Projectile.localAI[0] < 0f)
                Projectile.localAI[0] = 0f;

            if (Projectile.frameCounter % 5 == 0)
            {
                Projectile.frame++;
                if (Projectile.frame > 5)
                    Projectile.frame = 0;
            }

            if (Projectile.frameCounter >= 40)
                Projectile.frameCounter = 0;

            return;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawProj_DrawNormalProjs(Projectile, lightColor);
            return false;
        }

        private void DrawProj_DrawNormalProjs(Projectile proj, Color projectileColor)
        {
            Vector2 vector82 = proj.position + new Vector2(proj.width, proj.height) / 2f + Vector2.UnitY * proj.gfxOffY - Main.screenPosition;
            LostbeltMethods.FastDrawCube(Main.spriteBatch, vector82);
            Texture2D texture2D4 = TextureAssets.Projectile[proj.type].Value;
            Rectangle rectangle22 = texture2D4.Frame(1, Main.projFrames[proj.type], 0, proj.frame);
            SpriteEffects dir = SpriteEffects.None;
            if (proj.spriteDirection == -1)
                dir = SpriteEffects.FlipHorizontally;

            Color color102 = Color.White * Main.mouseTextColor;
            Color color94 = proj.GetAlpha(projectileColor);
            Vector2 origin25 = rectangle22.Size() / 2f;

            Main.EntitySpriteDraw(texture2D4, vector82, rectangle22, color94, proj.rotation, origin25, proj.scale, dir);
            if (proj.isAPreviewDummy)
                return;
            int count = SkeletonHandCount;
            for (int i = 0; i < count; i++)
            {
                int num360 = 28;
                int num361 = 7 + i;
                float num362 = 100f;
                Rectangle value96 = texture2D4.Frame(1, Main.projFrames[proj.type], 0, num361);
                Vector2 value97 = vector82;
                Vector2 vector89 = vector82;
                SpriteEffects effects5 = SpriteEffects.None;
                float num363 = 0f;
                float num364 = Main.GlobalTimeWrappedHourly * 6f + SkeletonHandSpiningRotationOffset(i, count);
                num363 = num364;
                vector89 += num364.ToRotationVector2() * num360;
                if (proj.localAI[0] == num362)
                {
                    Main.EntitySpriteDraw(texture2D4, vector89, value96, color94, num363, origin25, proj.scale, effects5);
                    continue;
                }

                Vector2 vector90 = new Vector2(num360, -16f) + proj.velocity * 1.5f;
                ModifySkeletonHandInfomation(i, count, ref vector90, out effects5, out float rotatingSpeed, out float angle);

                vector90 += (Main.GlobalTimeWrappedHourly * rotatingSpeed).ToRotationVector2() * 4f;
                value97 += vector90;
                float num367 = proj.localAI[0] / num362;
                value97 = Vector2.Lerp(value97, vector89, num367);
                num363 = ((num367 > 0.5f) ? num364 : angle);
                Main.EntitySpriteDraw(texture2D4, value97, value96, color94, num363, origin25, proj.scale, effects5);
            }
        }
    }
}
