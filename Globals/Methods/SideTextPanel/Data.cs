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
    public struct SideTextColorData(Color backgroundColor = default, Color backgroundEdgeColor = default, Color titleEdgeColor = default, Color titleTextColor = default)
    {
        public Color BackgroundColor = backgroundColor;
        public Color BackgroundEdgeColor = backgroundEdgeColor;
        public Color TitleEdgeColor = titleEdgeColor;
        public Color TitleTextColor = titleTextColor;
    }
}
