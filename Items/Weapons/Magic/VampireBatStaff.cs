using ContinentOfJourney.Items.Material;
using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Globals.Database.List;
using LostbeltTraveler.Projs.Magic;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class VampireBatStaff : LostbeltWeaponoutItemClass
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
            Item.knockBack = 2;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.Lostbelt().drawBuffIconAndDetail = true;
            Item.shoot = ProjectileType<VampireBatStaffHeldProj>();
        }
        public override void HoldItem(Player player)
        {
            base.HoldItem(player);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.BatScepter).
                AddIngredient<TankOfThePastCrimson>(10).
                AddTile(FinalAnvilTile).
                Register();

            CreateRecipe().
                AddIngredient(ItemID.BatScepter).
                AddIngredient<TankOfThePastCorruption>(10).
                AddTile(FinalAnvilTile).
                Register();

        }
    }
}
