namespace LostbeltTraveler.Globals.Methods.SideTextPanel
{
    public static class SideTextPresets
    {
        public static SideTextColorData StardustSideText
        {
            get
            {
                return new SideTextColorData(Color.Lerp(Color.RoyalBlue, Color.DarkBlue, .5f), Color.White, Color.DodgerBlue);
            }
        }
        public static SideTextColorData SolarSideText
        {
            get
            {
                return new SideTextColorData(Color.OrangeRed, Color.LightGoldenrodYellow, Color.DarkOrange);
            }
        }
        public static SideTextColorData FrostSideText
        {
            get
            {
                return new SideTextColorData(Color.DodgerBlue, Color.LightBlue, Color.CornflowerBlue);
            }
        }
        public static SideTextColorData ScarletSideText
        {
            get
            {
                return new SideTextColorData(Color.Lerp(Color.DarkRed, Color.Black, .6f), Color.Lerp(Color.DarkRed, Color.Crimson, 5f), Color.DarkRed);
            }
        }
        public static SideTextColorData GoldenSideText
        {
            get
            {
                return new SideTextColorData(Color.Lerp(Color.DarkGoldenrod, Color.Black, .6f), Color.LightGoldenrodYellow, Color.DarkGoldenrod);
            }
        }
        public static SideTextColorData NebulaSideText
        {
            get
            {
                return new SideTextColorData(Color.Lerp(Color.Purple, Color.Black, .575f), Color.Lerp(Color.Purple, Color.White, .5f), Color.Lerp(Color.MediumPurple, Color.HotPink, .2f));
            }
        }
    }
}
