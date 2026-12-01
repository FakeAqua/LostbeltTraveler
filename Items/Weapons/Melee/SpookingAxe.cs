using LostbeltTraveler.Globals.Classes;
using LostbeltTraveler.Globals.Database.Enums;
using LostbeltTraveler.Projs.Melee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace LostbeltTraveler.Items.Weapons.Melee
{
    public class SpookingAxe:LostbeltWeapon
    {
        public override EnumDamageClass Category => EnumDamageClass.Melee;
        public override void ExSD()
        {
            Item.damage = 142;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.SetUpNoUseGraphicItem(false);
            Item.SetUpRarityPrice(ItemRarityID.Lime);
            Item.useTime = Item.useAnimation = 24;
            Item.shoot = ProjectileType<SpookingAxeProj>();
            Item.shootSpeed = 16;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient(ItemID.Pumpkin, 50).
                AddIngredient(ItemID.SpookyWood, 150).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }
}
