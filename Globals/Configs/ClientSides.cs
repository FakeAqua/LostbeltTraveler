using System.ComponentModel;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LostbeltTraveler.Globals.Configs
{
    public class LostbeltConfigClient : ModConfig, ILocalizedModType
    {
        public static LostbeltConfigClient Instance;
        public override void OnLoaded()
        {
            Instance = this;
        }
        public override ConfigScope Mode => ConfigScope.ClientSide;
        public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message) => false;

        [Header("GameEffects")]
        [BackgroundColor(211, 211, 211, 192)]
        [Range(0, 10f)]
        [DefaultValue(1f)]
        public float ScreenShakeStrength { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [Range(0f, 1f)]
        [DefaultValue(1f)]
        public float ScreenDarkStrength { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [Range(0f, 1f)]
        [DefaultValue(1f)]
        public float ModSFXVolume { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(false)]
        public bool PerformanceMode { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [Range(50, 30000)]
        [Increment(1)]
        [DefaultValue(10000)]
        public int MaxParticleCounts { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        public bool SpecialRarity { get; set; }

        [Header("GameHuds")]
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        public bool DrawExecutionCounter { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [Range(-10000, 10000)]
        public int ExecutionBarOffsetX { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [Range(-10000, 10000)]
        public int ExecutionBarOffsetY { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        public bool LockExecutionBarPosition { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(false)]
        public bool UseDefaultFont { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        public bool DrawItemNameRarity { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        public bool DrawIcon { get; set; }
    }
}
