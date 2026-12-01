using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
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

            RegisterMiscShader(AlphaFade, ToPassName(nameof(AlphaFade)), nameof(AlphaFade));
            RegisterMiscShader(AlphaFadeNoiseColor, ToPassName("AlphaFade_Noise_OColor"), "AlphaFade_Noise_OColor");
            RegisterMiscShader(DeepGlow, ToPassName(nameof(DeepGlow)), nameof(DeepGlow));
            RegisterMiscShader(EdgeMeltsShader, ToPassName(nameof(EdgeMeltsShader)), nameof(EdgeMeltsShader));
            RegisterMiscShader(LightningShader, ToPassName(nameof(LightningShader)), nameof(LightningShader));
            RegisterMiscShader(MetaBallShader, ToPassName(nameof(MetaBallShader)), nameof(MetaBallShader));
            RegisterMiscShader(Pixelation, ToPassName(nameof(Pixelation)), nameof(Pixelation));
            RegisterMiscShader(SlashTrailShader, ToPassName(nameof(SlashTrailShader)), nameof(SlashTrailShader));
            RegisterMiscShader(SolarBladeShader, ToPassName(nameof(SolarBladeShader)), nameof(SolarBladeShader));
            RegisterMiscShader(StandardFlowShader, ToPassName(nameof(StandardFlowShader)), nameof(StandardFlowShader));
            RegisterMiscShader(TerrarRayLaser, "HJScarletReworkTerrarRayLaserPass", nameof(TerrarRayLaser));
            RegisterMiscShader(UCAPolarDistortShaderColor, ToPassName("PolarDistortShaderWithR"), "PolarDistortShaderWithR");
            RegisterMiscShader(VolcanoEruptingShader, ToPassName(nameof(VolcanoEruptingShader)), nameof(VolcanoEruptingShader));
        }
        public static string ToPassName(string oriShadername) => ShaderPrefix + oriShadername + "Pass";
        public static void RegisterMiscShader(Effect shader, string passName, string registrationName)
        {
            Ref<Effect> shaderPointer = new(shader);
            MiscShaderData passParamRegistration = new(shaderPointer, passName);
            GameShaders.Misc[$"{ShaderPrefix}:{registrationName}"] = passParamRegistration;
        }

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
        }
    }
}
