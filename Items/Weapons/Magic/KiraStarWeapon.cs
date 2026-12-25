using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Magic;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Magic
{
    public class KiraStarWeapon : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Magic;
        public override void ExSD()
        {
            Item.SetUpNoUseGraphicItem(false);
            Item.SetUpRarityPrice(ItemRarityID.LightPurple);
            Item.damage = 65;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.mana = 14;
            Item.shoot = ProjectileType<KiraStarWeaponProj>();
            Item.shootSpeed = 16f;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.WoodenBoomerang).
                AddIngredient(ItemID.SoulofLight, 10).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
