using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace LostbeltTraveler.Assets.Registers
{
    public class LostbeltShaderAssets : ModSystem
    {
        private const string ShaderPath = "LostbeltTraveler/Assets/Effects/";
        internal const string ShaderPrefix = "LostbeltTraveler";
        public static Effect AlphaFade;
        public static Effect AlphaFadeNoiseColor;
        public static Effect DeepGlow;
        public static Effect EdgeMeltsShader;
        public static Effect LightningShader;
        public static Effect MetaBallShader;
        public static Effect Pixelation;
        public static Effect SlashTrailShader;
        public static Effect SolarBladeShader;
        public static Effect StandardFlowShader;
        public static Effect TerrarRayLaser;
        /// <summary>
        /// 从UCA模组偷来的shader
        /// </summary>
        public static Effect UCAPolarDistortShaderColor;
        public static Effect VolcanoEruptingShader;
        public static Effect CDUIMeltShader;
        public override void Load()
        {
            if (Main.dedServ)
                return;

            static Effect LoadShader(string path)
            {
                return Request<Effect>($"{ShaderPath}{path}", AssetRequestMode.ImmediateLoad).Value;
            }
            AlphaFade = LoadShader(nameof(AlphaFade));
            AlphaFadeNoiseColor = LoadShader("AlphaFade_Noise_OColor");
            DeepGlow = LoadShader(nameof(DeepGlow));
            EdgeMeltsShader = LoadShader(nameof(EdgeMeltsShader));
            LightningShader = LoadShader(nameof(LightningShader));
            MetaBallShader = LoadShader(nameof(MetaBallShader));
            Pixelation = LoadShader(nameof(Pixelation));
            SlashTrailShader = LoadShader(nameof(SlashTrailShader));
            SolarBladeShader = LoadShader(nameof(SolarBladeShader));
            StandardFlowShader = LoadShader(nameof(StandardFlowShader));
            TerrarRayLaser = LoadShader(nameof(TerrarRayLaser));
            UCAPolarDistortShaderColor = LoadShader("PolarDistortShaderWithR");
            VolcanoEruptingShader = LoadShader(nameof(VolcanoEruptingShader));
            CDUIMeltShader = LoadShader(nameof(CDUIMeltShader));
        }
        public static string ToPassName(string oriShadername) => ShaderPrefix + oriShadername + "Pass";
        public override void Unload()
        {
            AlphaFade = null;
            AlphaFadeNoiseColor = null;
            DeepGlow = null;
            EdgeMeltsShader = null;
            LightningShader = null;
            MetaBallShader = null;
            Pixelation = null;
            SlashTrailShader = null;
            SolarBladeShader = null;
            StandardFlowShader = null;
            TerrarRayLaser = null;
            UCAPolarDistortShaderColor = null;
            VolcanoEruptingShader = null;
            CDUIMeltShader = null;
        }
    }
}
