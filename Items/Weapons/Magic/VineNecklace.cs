using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Magic;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class VineNecklace : LostbeltWeaponoutItemClass
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override void ExSD()
        {
            Item.SetUpNoUseGraphicItem(true);
            Item.SetUpRarityPrice(ItemRarityID.Orange);
            Item.SetUpDamageItem(30, .5f, 45, 45);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shoot = ProjectileType<VineNecklaceHeldProj>();
            Item.shootSpeed = 16;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.LifeCrystal).
                AddIngredient(ItemID.HerbBag).
                AddIngredient(ItemID.JungleSpores, 10).
                AddTile(TileID.Anvils).
                Register();
        }
    }
}
