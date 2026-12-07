using ReLogic.Content;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace LostbeltTraveler.Core.Cooldowns
{
    public class ScarletCooldownManager : ModSystem
    {
        public static List<Asset<Texture2D>> CooldownTexture = [];
        public static List<Asset<Texture2D>> CooldownTextureOutLine = [];
        /// <summary>
        /// 这个合集只是用来存已经有的CD列表
        /// <br>并且也会用于在卸载时的更新</br>
        /// </summary>
        public static List<ScarletCooldown> CooldownCollection = [];
        public static List<ScarletCooldown> ActiveCooldown => Main.LocalPlayer.CDPlayer().ActiveCooldown;
        public static float OverallAlpha = 0;
        public static int FadeInOut;
        public static int MaxFade = 30;
        public static int CDXSpacing = 64;
        public static int AllCDY = 264;
        public static ScarletCooldown HoverCooldown;
        /// <summary>
        /// 一个画板
        /// <br>主要是方便让CD整体偏移位置</br>
        /// </summary>
        public static RenderTarget2D RT2D;
        public override void Unload()
        {
            CooldownCollection.Clear();
        }
        public override void Load()
        {
            if (Main.dedServ)
                return;

            MaxFade = 30;
            OverallAlpha = 0;
            Main.QueueMainThreadAction(() =>
            {
                RT2D = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, 540);
            });
            On_Main.CheckMonoliths += DrawCooldown;
        }
        public override void OnWorldLoad()
        {
            if (Main.dedServ)
                return;
            MaxFade = 30;
            OverallAlpha = 0;
        }
        public override void OnModUnload()
        {
            Main.QueueMainThreadAction(() =>
            {
                RT2D?.Dispose();
                RT2D = null;
            });
            CooldownCollection.Clear();
            CooldownTexture.Clear();
            On_Main.CheckMonoliths -= DrawCooldown;


        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (Main.LocalPlayer.whoAmI != Main.myPlayer)
                return;
            AllCDY = (int)Lerp(AllCDY, 166, .15f);
            UpdateFadeInOut();
            UpdateCDPart();
            HoverCooldown = null;
            for (int i = 0; i < ActiveCooldown.Count; i++)
            {
                ActiveCooldown[i].MouseHover = false;
                ScarletCooldown cd = ActiveCooldown[i];
                Vector2 ThisDrawPos = cd.DrawPosition;
                Vector2 ActiveBuffCount = Vector2.UnitY * 50 * MathF.Ceiling(Main.LocalPlayer.CountBuffs() / 11f);
                //if (!LAPUIConfig.Instance.CDChangePosByBuffCount)
                //    ActiveBuffCount = Vector2.Zero;ni
                Vector2 ThisRealDrawPos = ThisDrawPos + Vector2.Zero + ActiveBuffCount;
                if (Main.MouseScreen.Distance(ThisRealDrawPos) < 30)
                {
                    HoverCooldown = cd;
                    ActiveCooldown[i].MouseHover = true;
                }
                ActiveCooldown[i].UpdateHover();
            }
        }
        public static void UpdateCDPart()
        {
            //第一个CD的位置
            Vector2 targetPos = new Vector2(24, AllCDY);
            for (int i = 0; i < ActiveCooldown.Count; i++)
            {
                targetPos.X = 56 + CDXSpacing * i;//每一个CD的目标位置
                ActiveCooldown[i].DrawPosition = Vector2.Lerp(ActiveCooldown[i].DrawPosition, targetPos, 0.15f);
            }
        }
        public static void UpdateFadeInOut()
        {
            if (ActiveCooldown.Count == 0)
            {
                if (FadeInOut > 0)
                    FadeInOut--;
            }
            else
            {
                if (FadeInOut < MaxFade)
                    FadeInOut++;
            }
            OverallAlpha = Utils.GetLerpValue(0, MaxFade, FadeInOut, true);
        }
        public static void DrawCooldown(On_Main.orig_CheckMonoliths orig)
        {
            orig();
            if (Main.dedServ || Main.gameMenu)
                return;
            if (OverallAlpha < .02f)
                return;
            LostbeltMethods.SwapToTarget(RT2D);
            SpriteBatch sb = Main.spriteBatch;
            sb.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null);
            //绘制背景本身
            Texture2D bg = LostbeltModAssets.Hud_CooldownFrame.Value;
            DynamicSpriteFont font = LostbeltModAssets.Font_MGR.Value;
            for (int i = 0; i < ActiveCooldown.Count; i++)
            {
                Effect shader = LostbeltShaderAssets.CDUIMeltShader;
                shader.Parameters["NoiseTextureSize"].SetValue(new Vector2(0.5f, 0.5f));
                shader.Parameters["progress"].SetValue(ActiveCooldown[i].Opacity);
                shader.CurrentTechnique.Passes[0].Apply();
                Main.graphics.GraphicsDevice.Textures[1] = LostbeltModAssets.Noise_MiscNoise.Value;
                if (ActiveCooldown[i].PreDraw())
                {
                    Texture2D cdtOver = CooldownTextureOutLine[ActiveCooldown[i].Type].Value;
                    //先底图本身
                    Rectangle frame = bg.Frame(2, 1, 1);
                    sb.Draw(bg, ActiveCooldown[i].DrawPosition, frame, Color.Lerp(Color.Black, Color.White, .10f), 0, frame.Size() / 2f, 1, 0, 0);
                    frame = bg.Frame(2, 1);
                    sb.Draw(bg, ActiveCooldown[i].DrawPosition, frame, Color.White, 0, frame.Size() / 2f, 1, 0, 0);
                    //sb.Draw(cdt, ActiveCooldown[i].DrawPosition, null, Color.White, 0, cdt.Size() / 2f, ActiveCooldown[i].Scale, 0, 0);
                    sb.Draw(cdtOver, ActiveCooldown[i].DrawPosition, null, Color.White, 0, cdtOver.Size() / 2f, 1f, 0, 0);
                }
                if (ActiveCooldown[i].PreDrawTime(font))
                {
                    int thisCDRemain = ActiveCooldown[i].Time;
                    thisCDRemain = thisCDRemain / 60;
                    if (ActiveCooldown[i].Time == 0)
                        thisCDRemain = -1;
                    string count = $"{thisCDRemain + 1}";
                    Vector2 stringSize = ChatManager.GetStringSize(font, count, Vector2.One);
                    ChatManager.DrawColorCodedStringWithShadow(sb, font, count, ActiveCooldown[i].DrawPosition + new Vector2(0, 24), Color.White, 0, stringSize / 2f, new Vector2(1) * .4f);
                }
                ActiveCooldown[i].PostDraw();
            }
            sb.End();
            Main.graphics.GraphicsDevice.SetRenderTargets(null);
        }
        public static Vector2 FinalDrawPos = Vector2.Zero;
        public static void DrawAllCooldown()
        {
            if (Main.playerInventory)
                return;
            Vector2 activeBuffCount = Vector2.UnitY * 50 * MathF.Ceiling(Main.LocalPlayer.CountBuffs() / 11f);
            Vector2 targetDrawPos = Vector2.Zero + activeBuffCount;
            Vector2 orig = Vector2.Zero;
            FinalDrawPos = Vector2.Lerp(FinalDrawPos, targetDrawPos, .2f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, SamplerState.LinearWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.UIScaleMatrix);
            Effect shader = LostbeltShaderAssets.CDUIMeltShader;
            shader.Parameters["NoiseTextureSize"].SetValue(new Vector2(0.5f, 0.5f));
            shader.Parameters["progress"].SetValue(OverallAlpha);
            shader.CurrentTechnique.Passes[0].Apply();
            Main.graphics.GraphicsDevice.Textures[1] = LostbeltModAssets.Noise_MiscNoise.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointClamp;
            Main.spriteBatch.Draw(RT2D, FinalDrawPos, null, Color.White, 0, orig, 1f, SpriteEffects.None, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.UIScaleMatrix);
        }
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            if (OverallAlpha != 0)
            {
                int mouseIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
                if (mouseIndex != -1)
                {
                    if (OverallAlpha != 0)
                    {
                        layers.Insert(mouseIndex, new LegacyGameInterfaceLayer("ScarletCooldownHud", delegate ()
                        {
                            DrawAllCooldown();
                            if (HoverCooldown is not null)
                                Main.instance.MouseText(HoverCooldown.DisplayName().ToString());
                            return true;
                        }, InterfaceScaleType.UI));
                    }
                }
            }
        }
    }
}
