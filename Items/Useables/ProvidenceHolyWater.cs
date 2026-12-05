using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Globals.Handlers;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Items.Useables
{
    public class ProvidenceHolyWater : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Useables;
        public override void SetStaticDefaults()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.FateWhite);
        }
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Cyan);
            Item.Lostbelt().drawFlavorTooltip = true;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useTime = Item.useAnimation = 30;
            Item.consumable = true;
        }
        public override bool CanUseItem(Player player)
        {
            return !player.Lostbelt().providenceHolyWater;
        }
        public override bool? UseItem(Player player)
        {
            if (player.Lostbelt().providenceHolyWater)
                return null;
            player.Lostbelt().providenceHolyWater = true;
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.ManaFlower).
                AddIngredient(ItemID.GreaterManaPotion, 30).
                AddIngredient(ItemID.FragmentNebula, 30).
                AddTile(TileID.LunarCraftingStation).
                Register();
        }
    }
}
