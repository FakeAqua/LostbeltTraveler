using LostbeltTraveler.Globals.Database.Enums;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Core.PixelatedRender
{
    public class PixelatedRenderManager : ModSystem
    {
        public static bool BeginDrawProj = false;
        public static RenderTarget2D BeforePlayerTarget;
        public static RenderTarget2D BeforePlayerTarget_Additive;
        public static RenderTarget2D BeforePlayerTarget_NonPremult;
        public static RenderTarget2D BeforeDustTarget;
        public static RenderTarget2D BeforeDustTarget_Additive;
        public static RenderTarget2D BeforeDustTarget_NonPremult;

        #region Alpha
        public static List<IPixelatedRenderer> BeforePlayers = [];
        public static List<IPixelatedRenderer> BeforeDusts = [];
        public static bool BeginDrawBeforePlayers = false;
        public static bool BeginDrawBeforeDusts = false;
        #endregion

        #region Additive
        public static List<IPixelatedRenderer> BeforePlayers_Additive = [];
        public static List<IPixelatedRenderer> BeforeDusts_Additive = [];
        public static bool BeginDrawBeforePlayers_Additive = false;
        public static bool BeginDrawBeforeDusts_Additive = false;
        #endregion
        #region Nonpremult
        public static List<IPixelatedRenderer> BeforePlayers_NonPremult = [];
        public static List<IPixelatedRenderer> BeforeDusts_NonPremult = [];
        public static bool BeginDrawBeforePlayers_NonPremult = false;
        public static bool BeginDrawBeforeDusts_NonPremult = false;
        #endregion

        // public static Matrix PixelRenderMatrix;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            Main.QueueMainThreadAction(() =>
            {
                BeforePlayerTarget = LostbeltMethods.NewRT2D();
                BeforePlayerTarget_Additive = LostbeltMethods.NewRT2D();
                BeforePlayerTarget_NonPremult = LostbeltMethods.NewRT2D();

                BeforeDustTarget = LostbeltMethods.NewRT2D();
                BeforeDustTarget_Additive = LostbeltMethods.NewRT2D();
                BeforeDustTarget_NonPremult = LostbeltMethods.NewRT2D();
            });
            On_Main.CheckMonoliths += PrepareRenderTarget;
        }
        public override void Unload()
        {
            if (Main.dedServ)
                return;
            Main.QueueMainThreadAction(() =>
            {
                BeforePlayerTarget?.Dispose();
                BeforePlayerTarget_Additive?.Dispose();
                BeforePlayerTarget_NonPremult?.Dispose();
                BeforePlayerTarget = null;
                BeforePlayerTarget_Additive = null;
                BeforePlayerTarget_NonPremult = null;

                BeforeDustTarget?.Dispose();
                BeforeDustTarget_Additive?.Dispose();
                BeforeDustTarget_NonPremult?.Dispose();
                BeforeDustTarget = null;
                BeforeDustTarget_Additive = null;
                BeforeDustTarget_NonPremult = null;
            });
            On_Main.CheckMonoliths -= PrepareRenderTarget;
        }
        public static void PrepareRenderTarget(On_Main.orig_CheckMonoliths orig)
        {
            orig();
            if (Main.dedServ || Main.gameMenu)
                return;
            // 收集所有接口的信息
            BeforePlayers.Clear();
            BeforePlayers_Additive.Clear();
            BeforePlayers_NonPremult.Clear();
            BeforeDusts.Clear();
            BeforeDusts_Additive.Clear();
            BeforeDusts_NonPremult.Clear();
            // 创建像素化矩阵，暂时用不到
            // float pixelScale = 2f;
            // Matrix shrinkMatrix = Matrix.CreateScale(1f / pixelScale, 1f / pixelScale, 1f);
            if (BeginDrawProj)
            {
                //检查所有弹幕，如果弹幕继承了接口，那就会把这个添加到对应图层表单中
                foreach (Projectile projectile in Main.ActiveProjectiles)
                {
                    if (projectile.ModProjectile != null && projectile.ModProjectile is IPixelatedRenderer pRPlayer)
                    {
                        if (pRPlayer.BlendState == BlendState.AlphaBlend)
                        {
                            if (pRPlayer.LayerToRenderTo.HasFlag(ScarletDrawLayer.BeforePlayer))
                                BeforePlayers.Add(pRPlayer);
                            if (pRPlayer.LayerToRenderTo.HasFlag(ScarletDrawLayer.BeforeDusts))
                                BeforeDusts.Add(pRPlayer);
                        }
                        if (pRPlayer.BlendState == BlendState.Additive)
                        {
                            if (pRPlayer.LayerToRenderTo.HasFlag(ScarletDrawLayer.BeforePlayer))
                                BeforePlayers_Additive.Add(pRPlayer);
                            if (pRPlayer.LayerToRenderTo.HasFlag(ScarletDrawLayer.BeforeDusts))
                                BeforeDusts_Additive.Add(pRPlayer);
                        }
                        if (pRPlayer.BlendState == BlendState.NonPremultiplied)
                        {
                            if (pRPlayer.LayerToRenderTo.HasFlag(ScarletDrawLayer.BeforePlayer))
                                BeforePlayers_NonPremult.Add(pRPlayer);
                            if (pRPlayer.LayerToRenderTo.HasFlag(ScarletDrawLayer.BeforeDusts))
                                BeforeDusts_NonPremult.Add(pRPlayer);
                        }
                    }
                }

                //收集绘制图层，然后开始绘制
                if (BeforePlayers.Count != 0)
                {
                    DrawRT(BeforePlayerTarget, BeforePlayers);
                    BeginDrawBeforePlayers = true;
                }
                if (BeforePlayers_Additive.Count != 0)
                {
                    DrawRT_Additive(BeforePlayerTarget_Additive, BeforePlayers_Additive);
                    BeginDrawBeforePlayers_Additive = true;
                }
                if (BeforePlayers_NonPremult.Count != 0)
                {
                    DrawRT_NonPreMult(BeforePlayerTarget_NonPremult, BeforePlayers_NonPremult);
                    BeginDrawBeforePlayers_NonPremult = true;
                }

                if (BeforeDusts.Count != 0)
                {
                    DrawRT(BeforeDustTarget, BeforeDusts);
                    BeginDrawBeforeDusts = true;
                }
                if (BeforeDusts_Additive.Count != 0)
                {
                    DrawRT_Additive(BeforeDustTarget_Additive, BeforeDusts_Additive);
                    BeginDrawBeforeDusts_Additive = true;
                }
                if (BeforeDusts_NonPremult.Count != 0)
                {
                    DrawRT_NonPreMult(BeforeDustTarget_NonPremult, BeforeDusts_NonPremult);
                    BeginDrawBeforeDusts_NonPremult = true;
                }

                Main.graphics.GraphicsDevice.SetRenderTarget(null);
                BeginDrawProj = false;
            }
        }
        public static void DrawRT(RenderTarget2D renderTarget, List<IPixelatedRenderer> pixelPrimitives)
        {
            renderTarget.SwapToTarget();
            if (pixelPrimitives.Count != 0)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null);
                foreach (var pixelPrimitiveDrawer in pixelPrimitives)
                    pixelPrimitiveDrawer.RenderPixelated(Main.spriteBatch);
                Main.spriteBatch.End();
            }
        }
        public static void DrawRT_Additive(RenderTarget2D renderTarget, List<IPixelatedRenderer> pixelPrimitives)
        {
            renderTarget.SwapToTarget();
            if (pixelPrimitives.Count != 0)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null);
                foreach (var pixelPrimitiveDrawer in pixelPrimitives)
                    pixelPrimitiveDrawer.RenderPixelated(Main.spriteBatch);
                Main.spriteBatch.End();
            }
        }
        public static void DrawRT_NonPreMult(RenderTarget2D renderTarget, List<IPixelatedRenderer> pixelPrimitives)
        {
            renderTarget.SwapToTarget();
            if (pixelPrimitives.Count != 0)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null);
                foreach (var pixelPrimitiveDrawer in pixelPrimitives)
                    pixelPrimitiveDrawer.RenderPixelated(Main.spriteBatch);
                Main.spriteBatch.End();
            }
        }

        public static void DrawTarget_BeforePlayers(On_Main.orig_DrawPlayers_AfterProjectiles orig, Main self)
        {
            // 只有当前面标记启用时才会尝试画出
            if (BeginDrawBeforePlayers)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
                Effect effect = LostbeltShaderAssets.Pixelation;
                effect.Parameters["uTargetResolution"].SetValue(LostbeltMethods.GetScreenSize / 2);
                effect.CurrentTechnique.Passes[0].Apply();
                Main.spriteBatch.Draw(BeforePlayerTarget, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                Main.spriteBatch.End();
                BeginDrawBeforePlayers = false;
            }
            if (BeginDrawBeforePlayers_Additive)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
                Effect effect = LostbeltShaderAssets.Pixelation;
                effect.Parameters["uTargetResolution"].SetValue(LostbeltMethods.GetScreenSize / 2);
                effect.CurrentTechnique.Passes[0].Apply();
                Main.spriteBatch.Draw(BeforePlayerTarget_Additive, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                Main.spriteBatch.End();
                BeginDrawBeforePlayers_Additive = false;
            }
            if (BeginDrawBeforePlayers_NonPremult)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
                Effect effect = LostbeltShaderAssets.Pixelation;
                effect.Parameters["uTargetResolution"].SetValue(LostbeltMethods.GetScreenSize / 2);
                effect.CurrentTechnique.Passes[0].Apply();
                Main.spriteBatch.Draw(BeforePlayerTarget_NonPremult, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                Main.spriteBatch.End();
                BeginDrawBeforePlayers_NonPremult = false;
            }

            orig(self);
        }
        public static void DrawTarget_BeforeDust(On_Main.orig_DrawDust orig, Main self)
        {
            // 只有当前面标记启用时才会尝试画出
            if (BeginDrawBeforeDusts)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
                Effect effect = LostbeltShaderAssets.Pixelation;
                effect.Parameters["uTargetResolution"].SetValue(LostbeltMethods.GetScreenSize / 2);
                effect.CurrentTechnique.Passes[0].Apply();
                Main.spriteBatch.Draw(BeforeDustTarget, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                Main.spriteBatch.End();
                BeginDrawBeforeDusts = false;
            }
            if (BeginDrawBeforeDusts_Additive)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
                Effect effect = LostbeltShaderAssets.Pixelation;
                effect.Parameters["uTargetResolution"].SetValue(LostbeltMethods.GetScreenSize / 2);
                effect.CurrentTechnique.Passes[0].Apply();
                Main.spriteBatch.Draw(BeforeDustTarget_Additive, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                Main.spriteBatch.End();
                BeginDrawBeforeDusts_Additive = false;
            }
            if (BeginDrawBeforePlayers_NonPremult)
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
                Effect effect = LostbeltShaderAssets.Pixelation;
                effect.Parameters["uTargetResolution"].SetValue(LostbeltMethods.GetScreenSize / 2);
                effect.CurrentTechnique.Passes[0].Apply();
                Main.spriteBatch.Draw(BeforeDustTarget_NonPremult, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                Main.spriteBatch.End();
                BeginDrawBeforePlayers_NonPremult = false;

            }
            orig(self);
        }
    }
}
