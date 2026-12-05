using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Projs.Magic;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class Neverness : LostbeltWeaponoutItemClass
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override void ExSSD()
        {
            LostbeltList.ShinyRarityItemDictionary.Add(Type, ShinyRarityType.ScarletRed);
        }
        public override void ExSD()
        {
            Item.damage = 234;
            Item.mana = 8;
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2;
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.shoot = ProjectileType<NevernessHeldProj>();
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.SpectreStaff).
                AddIngredient<SpiralTissue>(15).
                AddTile(FinalAnvilTile).
                Register();
        }
    }
}
