using LostbeltTraveler.Core.NetCode;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.Primitives.Trail;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using System.Collections.Generic;
using System.Xml.Schema;
using Terraria;

namespace LostbeltTraveler.Projs.Melee
{
    public class PrismBladeCrystal : LostbeltProjs, IPixelatedRenderer
    {

        public override string Texture => LostbeltModAssets.InvisAsset.Path;
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public List<Vector2> CenterPosList = [];
        private Vector2 TopLeftPoint = new Vector2(-500, 0);
        private Vector2 TopRightPoint = new Vector2(0, -150);
        private Vector2 BottomLeftPoint = new Vector2(0, 150);
        private Vector2 BottomRightPoint = new Vector2(-500, 0);

        public float RandOffset1;
        public float RandOffset2;
        public float RandOffset3;
        public float RandOffset4;
        public bool PostFirstFrame = false;
        public float RingRotation = 0;
        public ref float Timer => ref Projectile.ai[0];

        public override void ExSD()
        {
            Projectile.width = 600;
            Projectile.height = 600;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.timeLeft = 120;
            Projectile.noEnchantmentVisuals = true;
            Projectile.extraUpdates = 1;
            Projectile.Opacity = 0f;
        }
        public override void OnFirstFrame()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            float heldscale = Owner.HeldItem.scale * 1.75f;
            PostFirstFrame = true;
            RandOffset1 = Main.rand.NextFloat(0, 10);
            RandOffset2 = Main.rand.NextFloat(0, 10);
            RandOffset3 = Main.rand.NextFloat(0, 10);
            RandOffset4 = Main.rand.NextFloat(0, 10);
            float maxPoints = 50 * heldscale;
            float xMult = 1f * heldscale;
            float yMult = 0.57f * heldscale;
            //float yMult = 0.5f;
            for (int i = 0; i < maxPoints; i++)
            {
                float progress = i / maxPoints;
                Vector2 finalPos = Vector2.CatmullRom(TopLeftPoint, TopRightPoint, BottomLeftPoint, BottomRightPoint, progress);
                finalPos.X *= xMult;
                finalPos.Y *= yMult;
                CenterPosList.Add(finalPos.RotatedBy(Projectile.rotation));
            }

            base.OnFirstFrame();
        }
        public override void ProjAI()
        {
            Timer++;
            if (Timer < Projectile.MaxUpdates * 7)
            {
                Projectile.Opacity = Lerp(Projectile.Opacity, 1f, 0.12f);
                if (Projectile.Opacity > .98f)
                    Projectile.Opacity = 1;
            }
            else
            {
                if (Projectile.timeLeft > Projectile.MaxUpdates * 50)
                    Projectile.timeLeft = Projectile.MaxUpdates * 50;
                Projectile.velocity *= 1.01f;
                if (Timer > Projectile.MaxUpdates * 21)
                {
                    Projectile.Opacity = Lerp(Projectile.Opacity, 0, 0.2f);
                    if (Projectile.Opacity < .02f)
                        Projectile.Opacity = 0;
                }

            }
            RingRotation += .1f;
            if (Projectile.IsOutScreen())
                return;
            if (!Projectile.IsOwnerSide())
                return;
            if (Projectile.Opacity < Main.rand.NextFloat())
                return;

            if (Main.rand.NextBool(4))
            {
                for (int i = 0; i < 2; i++)
                {
                    int index = Main.rand.Next(3, CenterPosList.Count - 3);
                    Vector2 pos = CenterPosList[index] + Projectile.Center;
                    ECSParticle.ShinyCrossStarSmall(pos, Projectile.velocity * .8f, RandLerpColor(Color.Violet, Color.DarkViolet), 20, 1, .30f, Main.rand.NextFloat(-.1f, .1f));
                }
            }
            if (Main.rand.NextBool(4))
            {
                for (int i = 0; i < 1; i++)
                {
                    int index = Main.rand.Next(3, CenterPosList.Count - 3);
                    Vector2 pos = CenterPosList[index] + Projectile.Center;
                    //ECSParticle.ShinyCrossStarSmall(pos, Projectile.velocity*.8f, RandLerpColor(Color.Violet, Color.DarkViolet), 20, 1, .30f, Main.rand.NextFloat(-.1f,.1f));
                    ECSParticle.CrossGlow(pos, Projectile.velocity * .8f, RandLerpColor(Color.Violet, Color.DarkViolet), 20, Projectile.Opacity, 0, 1 * .2f * Projectile.Opacity, 0);
                    ECSParticle.CrossGlow(pos, Projectile.velocity * .8f, RandLerpColor(Color.White, Color.White), 20, Projectile.Opacity, 0, 1 * .2f * .5f * Projectile.Opacity, 0);
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < CenterPosList.Count; i++)
            {
                Rectangle ProjHitbox = Utils.CenteredRectangle(CenterPosList[i] + Projectile.Center - Projectile.velocity, new Vector2(50, 50));
                if (targetHitbox.Intersects(ProjHitbox))
                    return true;
            }
            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 4; i++)
            {
                float args = TwoPi / 4f * i;
                ECSParticle.ShinyCrossStarSmall(target.Center, args.ToRotationVector2() * 3f, RandLerpColor(Color.Violet, Color.DarkViolet), 20, 1, 1f, 0);
                ECSParticle.ShinyCrossStarSmall(target.Center, args.ToRotationVector2() * 1.5f, RandLerpColor(Color.Violet, Color.DarkViolet), 20, 1, 1f, 0);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return false;
            if (Projectile.IsOutScreen())
                return false;
            PixelatedRenderManager.BeginDrawProj = true;
            return false;
        }
        public ScarletDrawLayer LayerToRenderTo => ScarletDrawLayer.BeforeDusts;
        public BlendState BlendState => BlendState.AlphaBlend;
        public void RenderPixelated(SpriteBatch sb)
        {
            if (!Projectile.Lostbelt().FirstFrame)
                return;
            if (Projectile.IsOutScreen())
                return;


            float pro = Utils.GetLerpValue(0f, Projectile.MaxUpdates * 5f, Timer, true);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Texture2D tex = LostbeltModAssets.Texture_StandardGradient.Value;
            LostbeltMethods.ApplyAlphaCut(new Vector4(.2f, .2f, 0f, .95f * Projectile.Opacity), Vector2.Zero, Vector2.One);
            DrawBaseWave(tex, Color.White * 1f, 3f);
            DrawBaseWave(tex, Color.Violet * 0.30f, 9f);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.AlphaBlend);
            DrawBaseWave(tex, Color.Lerp(Color.DarkViolet, Color.White, .15f).ToAddColor() * 0.50f, 16f);
            DrawBaseWave(tex, Color.Violet.ToAddColor() * .30f, 20f);
            LostbeltMethods.EnterShaderAreaPixel(BlendState.Additive);
            Texture2D texture2 = LostbeltModAssets.Noise_Aura.Value;
            Vector4 vector4 = new(0.25f, 0.25f, 0.05f, 0.4f);
            LostbeltMethods.ApplyAlphaCut(new Vector4(0.05f, 0.05f, 0.1f, .5f), new(0, -Main.GlobalTimeWrappedHourly * 0.19f + RandOffset1),
                new Vector2(4f, 0.2f), Color.Violet * Projectile.Opacity);
            DrawBaseWave(texture2, Color.White, 50f);

            texture2 = LostbeltModAssets.Noise_Misc.Value;
            vector4 = new(0.1f, 0.1f, 0.05f, 0.4f);
            LostbeltMethods.ApplyAlphaCut(vector4, new(0, -Main.GlobalTimeWrappedHourly * 0.25f + RandOffset2), new Vector2(4f, .5f), Color.Violet * Projectile.Opacity);
            DrawBaseWave(texture2, Color.White * 0.82f, 30f);

            LostbeltMethods.EndShaderAreaPixel();

        }
        public void DrawBaseWave(Texture2D tex, Color color, float v)
        {

            List<ScarletVertex> VertexList = [];
            Vector2 projVel = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 10;
            float heldscale = Owner.HeldItem.scale;
            float pro = 1;
            for (int i = 0; i < CenterPosList.Count; i++)
            {
                float progress = (float)i / CenterPosList.Count;
                Vector2 posHead = CenterPosList[i] + Projectile.Center - Main.screenPosition;
                Vector2 posSrc = CenterPosList[i] + Projectile.Center - Main.screenPosition - projVel * pro * Projectile.Opacity * v * heldscale;
                VertexList.Add(new ScarletVertex(posHead, color, new Vector3(progress, 0, 0)));
                VertexList.Add(new ScarletVertex(posSrc, color, new Vector3(progress, 1, 0)));
            }
            if (VertexList.Count < 3)
                return;
            GD.Textures[0] = tex;
            GD.SamplerStates[0] = SamplerState.PointWrap;
            GD.DrawUserPrimitives(PrimitiveType.TriangleStrip, VertexList.ToArray(), 0, VertexList.Count - 2);
        }
    }
}
