using Terraria.ModLoader;

namespace LostbeltTraveler.Globals.Methods.SideTextPanel
{
    public struct SideTextPanelData(TooltipLine line, float scale = 1f, Texture2D buffIcon = null)
    {
        public TooltipLine Line = line;
        public float Size = scale;
        //public int buffIcon = buffIcon;
        public Texture2D buffIcon = buffIcon;
    }
}
