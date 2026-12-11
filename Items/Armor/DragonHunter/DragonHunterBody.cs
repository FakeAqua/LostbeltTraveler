using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Executor;
using LostbeltTraveler.Items.Armor.RedDragonKnight;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.DragonHunter
{
    [AutoloadEquip(EquipType.Body)]
    public class DragonHunterBody : LostbeltArmor
    {
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.ScarletRed);
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Purple);
            Item.defense = Item.FastSetArmorDefense(158, 1);
        }
        public int Crit = 25;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(Crit + "%");
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<ExecutorDamageClass>() += Crit;
        }
        public override void UpdateInventory(Player player)
        {
            if (Main.keyState.PressingShift() && Main.mouseMiddle && Main.mouseMiddleRelease)
            {
                player.Lostbelt().dragonHunterIndex++;
                if (player.Lostbelt().dragonHunterIndex > 4)
                    player.Lostbelt().dragonHunterIndex = 0;
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.LocalPlayer.Lostbelt().dragonHunter && Main.LocalPlayer.Lostbelt().dragonHunterBan)
            {
                tooltips.RemoveAll((line) => line.Mod == "Terraria" && line.Name != "Tooltip0" && line.Name.StartsWith("Defense") && (line.Name.Contains("Defense") || line.Name.Contains("Tooltip")));
                TooltipLine getTooltip = tooltips.FirstOrDefault((x) => x.Name == "Tooltip0" && x.Mod == "Terraria");
                string formateText = GetInstance<DragonHunterHead>().GetLocalization("BanningTooltip").Value;
                Color overrideColor = Color.Red;
                if (getTooltip is not null)
                {
                    getTooltip.Text = formateText;
                    getTooltip.OverrideColor = overrideColor;
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<RedDragonKnightBody>().
                AddIngredient<SunlightGel>(6).
                AddIngredient<EssenceofTime>(6).
                AddIngredient<EssenceofLife>(6).
                AddIngredient<EssenceofMatter>(6).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
