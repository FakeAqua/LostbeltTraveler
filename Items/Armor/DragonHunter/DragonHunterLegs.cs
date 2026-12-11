using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Items.Armor.RedDragonKnight;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LostbeltTraveler.Items.Armor.DragonHunter
{
    [AutoloadEquip(EquipType.Legs)]
    public class DragonHunterLegs : LostbeltArmor
    {
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.ScarletRed);
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Purple);
            Item.defense = Item.FastSetArmorDefense(158, 2);
        }
        public float MoveSpeed = .30f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MoveSpeed.ToPercent());
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += MoveSpeed;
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

            base.ModifyTooltips(tooltips);
        }

        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<RedDragonKnightLegs>().
                AddIngredient<SunlightGel>(2).
                AddIngredient<EssenceofTime>(2).
                AddIngredient<EssenceofLife>(2).
                AddIngredient<EssenceofMatter>(2).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
