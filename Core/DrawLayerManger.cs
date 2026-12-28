using LostbeltTraveler.Core.DeepGlowSystem;
using LostbeltTraveler.Core.MetaballSystem;
using LostbeltTraveler.Core.ParticleECS;
using LostbeltTraveler.Core.ParticleSystem;
using LostbeltTraveler.Core.PixelatedRender;
using LostbeltTraveler.Core.ScreenEffect;
using LostbeltTraveler.Core.SeperateVisualEffect;
using LostbeltTraveler.Globals.Huds;
using LostbeltTraveler.Globals.Huds.Inspection;
using LostbeltTraveler.Globals.Systems;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace LostbeltTraveler.Core
{
    public class DrawLayerManger : ModSystem
    {
        public override void Load()
        {
            //屏幕暗化效果
            On_Main.DrawBackground += ScreenDarknessSystem.DrawScreenDarkness;
            //Metaball层级，可以考虑直接分离出去
            On_Main.DrawDust += MetaballManager.DrawRenderTarget;
            //ECS粒子
            On_Main.DrawDust += ECSParticleDataManager.DrawParticle_ECS;
            //使用类射弹的实例化粒子
            On_Main.DrawDust += BaseParticleManager.DrawParticles;
            On_Main.DrawProjectiles += SeperateVisualManager.SeperateVisual_PreProjectiles;
            On_Main.DrawDust += SeperateVisualManager.SeperateVisual_PostDust;
            //像素化渲染
            On_Main.DrawDust += PixelatedRenderManager.DrawTarget_BeforeDust;
            On_Main.DrawPlayers_AfterProjectiles += PixelatedRenderManager.DrawTarget_BeforePlayers;
            //指针绘制
            //DeepGlow
            On_Main.DrawProjectiles += DeepGlow.Hook_AfterProjectile;
            On_Main.DoDraw_Tiles_Solid += DeepGlow.Hook_BeforeTile;
            On_Main.DrawDust += DeepGlow.Hook_AfterDust;
            On_Main.DrawInterface_41_InterfaceLogic4 += InspectionManager.DrawInspectionHud;
            On_FilterManager.EndCapture += DeepGlow.DrawDeepGlow;
            On_FilterManager.EndCapture += ExecutionHudManager.DrawExecutorHud;
        }

        public override void Unload()
        {
            //屏幕暗化效果
            On_Main.DrawBackground -= ScreenDarknessSystem.DrawScreenDarkness;
            //Metaball层级，可以考虑直接分离出去
            On_Main.DrawDust -= MetaballManager.DrawRenderTarget;
            //ECS粒子
            On_Main.DrawDust -= ECSParticleDataManager.DrawParticle_ECS;
            //使用类射弹的实例化粒子
            On_Main.DrawDust -= BaseParticleManager.DrawParticles;
            On_Main.DrawProjectiles -= SeperateVisualManager.SeperateVisual_PreProjectiles;
            On_Main.DrawDust -= SeperateVisualManager.SeperateVisual_PostDust;
            //像素化渲染
            On_Main.DrawDust -= PixelatedRenderManager.DrawTarget_BeforeDust;
            On_Main.DrawPlayers_AfterProjectiles -= PixelatedRenderManager.DrawTarget_BeforePlayers;
            //指针绘制
            On_Main.DrawInterface_36_Cursor -= LostbeltCustomCursor.On_Main_DrawInterface_36_Cursor;
            //DeepGlow
            On_Main.DrawProjectiles -= DeepGlow.Hook_AfterProjectile;
            On_Main.DoDraw_Tiles_Solid -= DeepGlow.Hook_BeforeTile;
            On_Main.DrawDust -= DeepGlow.Hook_AfterDust;
            On_Main.DrawInterface_41_InterfaceLogic4 -= InspectionManager.DrawInspectionHud;
            On_FilterManager.EndCapture -= DeepGlow.DrawDeepGlow;
            On_FilterManager.EndCapture -= ExecutionHudManager.DrawExecutorHud;
        }
    }
}
