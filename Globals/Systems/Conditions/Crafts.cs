using ContinentOfJourney;
using Terraria;

namespace LostbeltTraveler.Globals.Systems.Conditions
{
    public static class LostbeltCraftingConditions
    {
        public static string ConditionString => "Mods.LostbeltTraveler.Conditions.Crafting";
        public static Condition FirstTimeGaiaStriker = new Condition("Mods.LostbeltTraveler.Weapons.Executor.GaiaStriker.Conditions.FirstTime",
            () => !Main.LocalPlayer.Lostbelt().firstTimeCraftGaia && !Main.dedServ);
        public static Condition AnyAfterCrafting = new Condition("Mods.LostbeltTraveler.Weapons.Executor.GaiaStriker.Conditions.SecondTime",
            () => Main.LocalPlayer.Lostbelt().firstTimeCraftGaia || Main.dedServ);
        public static Condition IsDownSlimeGodAndInEclipse = new Condition($"{ConditionString}.{nameof(IsDownSlimeGodAndInEclipse)}",
            () => DownedBossSystem.downedSunGod && Main.eclipse);
    }

}
