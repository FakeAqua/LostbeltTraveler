using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Ranged;
using Terraria;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Ranged
{
    public class VineStone : LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Ranged;
        public override void ExSD()
        {
            Item.SetUpDamageItem(16, 2f, 25);
            Item.SetUpNoUseGraphicItem(false);
            Item.rare = ItemRarityID.Orange;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.buyPrice(0, 0, 50, 0);
            Item.shoot = ProjectileType<VineStoneProj>();
            Item.shootSpeed = 12f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
        }
        public override void AddRecipes()
        {
            CreateRecipe(150).
                AddIngredient(ItemID.JungleSpores).
                AddIngredient(ItemID.Boulder).
                AddTile(TileID.Anvils).
                Register();
        }
    }
}
