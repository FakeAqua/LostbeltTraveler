using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Handlers;
using Terraria;
using Terraria.ID;
using Terraria.Localization;

namespace LostbeltTraveler.Items.Accessories
{
    public class RocketCharm : LostbeltItemClass
    {
        public override string AssetPath => AssetHandler.Equips;
        public static int HealingCooldown = 30;
        public override void ExSD()
        {
            Item.SetUpRarityPrice(ItemRarityID.Lime);
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.accessory = true;
        }
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(HealingCooldown);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.Lostbelt().rocketCharmLevel = 1;
            //承受伤害时的治疗
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<DeepBar>(10).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
